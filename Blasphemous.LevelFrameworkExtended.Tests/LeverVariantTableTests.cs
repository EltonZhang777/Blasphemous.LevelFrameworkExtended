using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Blasphemous.LevelFrameworkExtended.ObjectModifiers.Flags;
using Blasphemous.LevelFrameworkExtended.ObjectModifiers.Levers;
using Xunit;

namespace Blasphemous.LevelFrameworkExtended.Tests;

/// <summary>
/// Compares the switch and lever section of the documented type-id table with the registry source
/// as text.
/// </summary>
/// <remarks>
/// This is a text-level comparison only: it reads the registration lines in
/// <c>LevelFrameworkExtended.cs</c> and the documented rows in
/// <c>docs/level-object-type-ids.md</c>, and fails when the two disagree on id, scene, object, lever
/// mode or flag family. It does not execute <c>LeverModifier.Apply</c>, so it cannot prove that the
/// mode or the flag family is assigned at runtime; it proves only that the strings the creator
/// passes and the table a level author reads agree.
/// </remarks>
public class LeverVariantTableTests
{
    private const string ModSourceDirectory = "Blasphemous.LevelFrameworkExtended";
    private const string MainSourceFile = "LevelFrameworkExtended.cs";
    private const string DocumentationFile = "docs/level-object-type-ids.md";
    private const string SectionHeading = "## Glass-cover switches and levers";

    // One lever registration spans three lines: the id, the scene loader and the lever modifier.
    private static readonly Regex LeverRegistrationRegex = new(
        @"new\s+LevelObject\s*\(\s*""([^""]+)"",\s*" +
        @"new\s+SceneLoader\s*\(\s*""([^""]+)"",\s*""([^""]+)""\s*\),\s*" +
        @"new\s+LeverModifier\s*\(\s*""([^""]+)"",\s*LeverMode\.(\w+)\s*\)\s*\)",
        RegexOptions.CultureInvariant | RegexOptions.Singleline);

    // A glass-cover registration names no lever mode: its modifier takes only the display name.
    private static readonly Regex GlassRegistrationRegex = new(
        @"new\s+LevelObject\s*\(\s*""([^""]+)"",\s*" +
        @"new\s+SceneLoader\s*\(\s*""([^""]+)"",\s*""([^""]+)""\s*\),\s*" +
        @"new\s+GlassSwitchModifier\s*\(\s*""([^""]+)""\s*\)\s*\)",
        RegexOptions.CultureInvariant | RegexOptions.Singleline);

    // One documented row: id, marker, scene, object, lever mode (absent for glass), flag family.
    private static readonly Regex DocumentedRowRegex = new(
        @"^\|\s*`([^`]+)`\s*\((?:preserved|new)\)\s*" +
        @"\|\s*`([^`]+)`\s*\|\s*`([^`]+)`\s*" +
        @"\|\s*(?:`(\w+)`|[—–-]|&mdash;)\s*\|\s*([^|]+?)\s*\|\s*$",
        RegexOptions.CultureInvariant);

    /// <summary>
    /// Every documented switch and lever row is registered, and every such registration is
    /// documented, with the same scene, object, mode and flag family.
    /// </summary>
    [Fact]
    public void EveryDocumentedSwitchAndLeverRowMatchesTheRegistry()
    {
        string root = FindRepositoryRoot();
        Dictionary<string, Registration> registered = ReadRegistrations(root);
        DocumentedTable documented = ReadDocumentedRows(root);

        Assert.True(
            documented.Problems.Count == 0,
            "The documentation contains switch or lever table rows this test could not use, so " +
            "they would have been silently skipped:" + Environment.NewLine +
            string.Join(Environment.NewLine, documented.Problems));

        List<string> differences = [];
        foreach (KeyValuePair<string, Registration> entry in registered)
        {
            if (!documented.Rows.TryGetValue(entry.Key, out DocumentedRow row))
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

            if (!string.Equals(registration.DisplayName, entry.Key, StringComparison.Ordinal))
            {
                differences.Add(
                    $"{entry.Key}: display name is '{registration.DisplayName}' instead of the id");
            }

            SwitchFlagKind expectedKind = KindForFamily(row.FlagFamily);
            if (registration.IsGlass)
            {
                // A glass-cover row has no lever mode; documenting one would be a contradiction.
                if (row.Mode != null)
                {
                    differences.Add(
                        $"{entry.Key}: is a glass cover but documents lever mode {row.Mode}");
                }

                if (expectedKind != SwitchFlagKind.OneShotGlassCover)
                {
                    differences.Add(
                        $"{entry.Key}: flag family is {SwitchFlagKind.OneShotGlassCover} " +
                        $"but documented as {expectedKind}");
                }

                continue;
            }

            if (row.Mode == null)
            {
                differences.Add($"{entry.Key}: is a lever but documents no lever mode");
            }
            else if (!string.Equals(row.Mode, registration.Mode, StringComparison.Ordinal))
            {
                differences.Add(
                    $"{entry.Key}: mode is {registration.Mode} but documented as {row.Mode}");
            }

            if (!LeverFlagKindMap.TryFor(entry.Key, out SwitchFlagKind actualKind))
            {
                differences.Add($"{entry.Key}: registered as a lever but has no flag family");
            }
            else if (expectedKind != actualKind)
            {
                differences.Add(
                    $"{entry.Key}: flag family is {actualKind} but documented as {expectedKind}");
            }
        }

        foreach (string id in documented.Rows.Keys)
        {
            if (!registered.ContainsKey(id))
            {
                differences.Add($"{id}: documented but not registered");
            }
        }

        Assert.True(
            differences.Count == 0,
            "The switch and lever creators and the documented table disagree:" +
            Environment.NewLine + string.Join(Environment.NewLine, differences));
    }

    /// <summary>The lever family covers the eleven base-shape and mode pairs the spec enumerates.</summary>
    [Fact]
    public void TheRegisteredLeverVariantsCoverEveryDocumentedModeOnce()
    {
        string root = FindRepositoryRoot();
        Dictionary<string, Registration> leverRegistrations = ReadRegistrations(root)
            .Where(entry => !entry.Value.IsGlass)
            .ToDictionary(entry => entry.Key, entry => entry.Value, StringComparer.Ordinal);
        DocumentedTable documented = ReadDocumentedRows(root);

        Assert.Equal(11, leverRegistrations.Count);
        Assert.Equal(11, documented.Rows.Values.Count(row => row.Mode != null));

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
        foreach (Registration registration in leverRegistrations.Values)
        {
            string name = registration.ObjectPath.Substring(registration.ObjectPath.LastIndexOf('/') + 1);
            actual.Add((name, registration.Mode!));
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
        foreach (Match match in LeverRegistrationRegex.Matches(text))
        {
            registered[match.Groups[1].Value] = new Registration(
                match.Groups[2].Value,
                match.Groups[3].Value,
                match.Groups[4].Value,
                match.Groups[5].Value,
                isGlass: false);
        }

        foreach (Match match in GlassRegistrationRegex.Matches(text))
        {
            registered[match.Groups[1].Value] = new Registration(
                match.Groups[2].Value,
                match.Groups[3].Value,
                match.Groups[4].Value,
                mode: null,
                isGlass: true);
        }

        return registered;
    }

    private static DocumentedTable ReadDocumentedRows(string root)
    {
        string path = Path.Combine(root, DocumentationFile);
        DocumentedTable table = new();
        bool inSection = false;

        foreach (string line in File.ReadAllLines(path))
        {
            string trimmed = line.Trim();
            if (trimmed.StartsWith("## ", StringComparison.Ordinal))
            {
                inSection = string.Equals(trimmed, SectionHeading, StringComparison.Ordinal);
                continue;
            }

            if (!inSection || !trimmed.StartsWith("|", StringComparison.Ordinal))
            {
                continue;
            }

            if (IsTableFraming(trimmed))
            {
                continue;
            }

            Match match = DocumentedRowRegex.Match(trimmed);
            if (!match.Success)
            {
                table.Problems.Add($"unreadable row: {trimmed}");
                continue;
            }

            string id = match.Groups[1].Value;
            if (table.Rows.ContainsKey(id))
            {
                table.Problems.Add($"duplicate documented id '{id}': {trimmed}");
                continue;
            }

            table.Rows[id] = new DocumentedRow(
                match.Groups[2].Value,
                match.Groups[3].Value,
                match.Groups[4].Success ? match.Groups[4].Value : null,
                match.Groups[5].Value);
        }

        return table;
    }

    private static bool IsTableFraming(string line)
    {
        if (line.Contains("| id |", StringComparison.Ordinal))
        {
            return true;
        }

        foreach (char character in line)
        {
            if (character != '|' && character != '-' && character != ':' && character != ' ')
            {
                return false;
            }
        }

        return true;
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

    private sealed class Registration(
        string scene,
        string objectPath,
        string displayName,
        string? mode,
        bool isGlass)
    {
        public string Scene { get; } = scene;
        public string ObjectPath { get; } = objectPath;
        public string DisplayName { get; } = displayName;
        public string? Mode { get; } = mode;
        public bool IsGlass { get; } = isGlass;
    }

    private sealed class DocumentedRow(string scene, string objectPath, string? mode, string flagFamily)
    {
        public string Scene { get; } = scene;
        public string ObjectPath { get; } = objectPath;
        public string? Mode { get; } = mode;
        public string FlagFamily { get; } = flagFamily;
    }

    private sealed class DocumentedTable
    {
        public Dictionary<string, DocumentedRow> Rows { get; } = new(StringComparer.Ordinal);
        public List<string> Problems { get; } = [];
    }
}
