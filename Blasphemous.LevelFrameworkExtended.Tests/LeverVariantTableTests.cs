using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using Blasphemous.LevelFrameworkExtended.ObjectModifiers.Flags;
using Blasphemous.LevelFrameworkExtended.ObjectModifiers.Levers;
using Xunit;

namespace Blasphemous.LevelFrameworkExtended.Tests;

/// <summary>
/// Checks that every lever creator assigns the mode its type id promises, by comparing the
/// registration source with the documented variant table.
/// </summary>
/// <remarks>
/// The serialised <c>Lever.mode</c> of a source object cannot be read from the shipped assets, so
/// the id — not the scene it was cloned from — decides the behaviour, and the mode is assigned by
/// the modifier rather than inherited. That leaves two places able to drift: the registry and the
/// table a level author reads. This test reads both as text and fails on any difference, which is
/// the offline guarantee a level author has that an id behaves as documented.
/// </remarks>
public class LeverVariantTableTests
{
    private const string ModSourceDirectory = "Blasphemous.LevelFrameworkExtended";
    private const string MainSourceFile = "LevelFrameworkExtended.cs";
    private const string DocumentationFile = "docs/level-object-type-ids.md";

    // One registration spans three lines: the id, the scene loader and the lever modifier.
    private static readonly Regex RegistrationRegex = new(
        @"new\s+LevelObject\s*\(\s*""([^""]+)"",\s*" +
        @"new\s+SceneLoader\s*\(\s*""([^""]+)"",\s*""([^""]+)""\s*\),\s*" +
        @"new\s+LeverModifier\s*\(\s*""([^""]+)"",\s*LeverMode\.(\w+)\s*\)\s*\)",
        RegexOptions.CultureInvariant | RegexOptions.Singleline);

    // One row of the documented table: id, marker, scene, object, mode, flag family.
    private static readonly Regex DocumentedRowRegex = new(
        @"^\|\s*`([^`]+)`\s*\((?:preserved|new)\)\s*" +
        @"\|\s*`([^`]+)`\s*\|\s*`([^`]+)`\s*" +
        @"\|\s*`(\w+)`\s*\|\s*([^|]+?)\s*\|\s*$",
        RegexOptions.CultureInvariant);

    /// <summary>The registry and the documented table agree on every lever id.</summary>
    [Fact]
    public void EveryLeverRegistrationMatchesTheDocumentedTable()
    {
        string root = FindRepositoryRoot();
        Dictionary<string, Registration> registered = ReadRegistrations(root);
        Dictionary<string, DocumentedRow> documented = ReadDocumentedRows(root);

        List<string> differences = [];
        foreach (KeyValuePair<string, Registration> entry in registered)
        {
            if (!documented.TryGetValue(entry.Key, out DocumentedRow row))
            {
                differences.Add($"{entry.Key}: registered but not documented");
                continue;
            }

            Registration registration = entry.Value;
            if (!string.Equals(row.Scene, registration.Scene, StringComparison.Ordinal))
            {
                differences.Add(
                    $"{entry.Key}: scene is '{registration.Scene}' but documented as '{row.Scene}'");
            }

            if (!string.Equals(row.ObjectPath, registration.ObjectPath, StringComparison.Ordinal))
            {
                differences.Add(
                    $"{entry.Key}: object is '{registration.ObjectPath}' " +
                    $"but documented as '{row.ObjectPath}'");
            }

            if (!string.Equals(row.Mode, registration.Mode, StringComparison.Ordinal))
            {
                differences.Add(
                    $"{entry.Key}: mode is {registration.Mode} but documented as {row.Mode}");
            }

            SwitchFlagKind expectedKind = KindForFamily(row.FlagFamily);
            SwitchFlagKind actualKind = LeverFlagKindMap.For(entry.Key);
            if (expectedKind != actualKind)
            {
                differences.Add(
                    $"{entry.Key}: flag family is {actualKind} but documented as {expectedKind}");
            }

            if (!string.Equals(registration.DisplayName, entry.Key, StringComparison.Ordinal))
            {
                differences.Add(
                    $"{entry.Key}: display name is '{registration.DisplayName}' instead of the id");
            }
        }

        foreach (string id in documented.Keys)
        {
            if (!registered.ContainsKey(id))
            {
                differences.Add($"{id}: documented but not registered");
            }
        }

        Assert.True(
            differences.Count == 0,
            "The lever creators and the documented variant table disagree:" + Environment.NewLine +
            string.Join(Environment.NewLine, differences));
    }

    /// <summary>The lever family covers the eleven base-shape and mode pairs the spec enumerates.</summary>
    [Fact]
    public void TheRegisteredLeverVariantsCoverEveryDocumentedModeOnce()
    {
        string root = FindRepositoryRoot();
        Dictionary<string, Registration> registered = ReadRegistrations(root);
        Dictionary<string, DocumentedRow> documented = ReadDocumentedRows(root);

        Assert.Equal(11, registered.Count);
        Assert.Equal(11, documented.Count);

        HashSet<(string Base, string Mode)> expected = new()
        {
            ("ACT_Lever", "OneActivation"),
            ("ACT_Lever", "MultipleActivation"),
            ("ACT_LeverTop", "MultipleActivation"),
            ("ACT_LeverTop", "Elevator"),
            ("ACT_LeverTop2", "MultipleActivation"),
            ("ACT_LeverBottom", "MultipleActivation"),
            ("ACT_LeverBottom", "Elevator"),
            ("ACT_LeverDown", "MultipleActivation"),
            ("ACT_LeverUp", "Elevator"),
            ("ACT_Lever_Golden", "OneActivation"),
            ("ACT_Lever_Golden", "MultipleActivation"),
        };

        HashSet<(string Base, string Mode)> actual = [];
        foreach (Registration registration in registered.Values)
        {
            string name = registration.ObjectPath.Substring(registration.ObjectPath.LastIndexOf('/') + 1);
            actual.Add((name, registration.Mode));
        }

        Assert.Equal(expected, actual);
    }

    private static SwitchFlagKind KindForFamily(string family)
    {
        switch (family.Trim())
        {
            case "one-shot lever":
                return SwitchFlagKind.OneShotLever;
            case "multiple-activation lever":
                return SwitchFlagKind.MultipleActivationLever;
            case "elevator lever":
                return SwitchFlagKind.ElevatorLever;
            case "one-shot glass":
                return SwitchFlagKind.OneShotGlassCover;
            default:
                throw new InvalidOperationException("Unknown documented flag family: " + family);
        }
    }

    private static Dictionary<string, Registration> ReadRegistrations(string root)
    {
        string path = Path.Combine(root, ModSourceDirectory, MainSourceFile);
        string text = File.ReadAllText(path);

        Dictionary<string, Registration> registered = new(StringComparer.Ordinal);
        foreach (Match match in RegistrationRegex.Matches(text))
        {
            registered[match.Groups[1].Value] = new Registration(
                match.Groups[2].Value,
                match.Groups[3].Value,
                match.Groups[4].Value,
                match.Groups[5].Value);
        }

        return registered;
    }

    private static Dictionary<string, DocumentedRow> ReadDocumentedRows(string root)
    {
        string path = Path.Combine(root, DocumentationFile);
        Dictionary<string, DocumentedRow> documented = new(StringComparer.Ordinal);

        foreach (string line in File.ReadAllLines(path))
        {
            Match match = DocumentedRowRegex.Match(line);
            if (!match.Success)
            {
                continue;
            }

            string id = match.Groups[1].Value;
            if (!id.StartsWith("trap-lever", StringComparison.Ordinal) &&
                !id.StartsWith("trap-switch-convent-golden", StringComparison.Ordinal))
            {
                continue;
            }

            documented[id] = new DocumentedRow(
                match.Groups[2].Value,
                match.Groups[3].Value,
                match.Groups[4].Value,
                match.Groups[5].Value);
        }

        return documented;
    }

    private static string FindRepositoryRoot()
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        while (directory != null)
        {
            string candidate = Path.Combine(directory.FullName, ModSourceDirectory, MainSourceFile);
            if (File.Exists(candidate))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        throw new InvalidOperationException(
            "Could not find the repository root from '" + AppContext.BaseDirectory + "'.");
    }

    private sealed class Registration(string scene, string objectPath, string displayName, string mode)
    {
        public string Scene { get; } = scene;
        public string ObjectPath { get; } = objectPath;
        public string DisplayName { get; } = displayName;
        public string Mode { get; } = mode;
    }

    private sealed class DocumentedRow(string scene, string objectPath, string mode, string flagFamily)
    {
        public string Scene { get; } = scene;
        public string ObjectPath { get; } = objectPath;
        public string Mode { get; } = mode;
        public string FlagFamily { get; } = flagFamily;
    }
}
