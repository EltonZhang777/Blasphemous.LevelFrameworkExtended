using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;
using Xunit;
using Xunit.Abstractions;

namespace Blasphemous.LevelFrameworkExtended.Tests;

/// <summary>
/// Advisory audit of the type ids registered by the mod.
/// </summary>
/// <remarks>
/// This test reads source text, not the game assemblies, so it runs in the existing net48
/// project at the repository root and adds no reference. It is gated on <c>BFLE_ID_AUDIT=1</c>: a normal test run does
/// not evaluate the convention, and a violation never fails a build. When the gate is open the
/// audit collects every violation and reports them in one assertion message, one
/// <c>id: rule: detail</c> line each.
/// </remarks>
public class TypeIdConventionTests
{
    private const string AuditEnvironmentVariable = "BFLE_ID_AUDIT";
    private const string ModSourceDirectory = "Blasphemous.LevelFrameworkExtended";
    private const string MainSourceFile = "LevelFrameworkExtended.cs";
    private const string EnemySourceFile = "Components/EnemySpawnObjects.cs";
    private const string ElderBrotherSourceFile = "Components/ElderBrotherObjects.cs";

    private static readonly Regex LevelObjectRegex = new(
        @"new\s+LevelObject\s*\(\s*""([^""]+)""",
        RegexOptions.CultureInvariant);
    private static readonly Regex ObjectIdConstantRegex = new(
        @"internal\s+const\s+string\s+ObjectId\s*=\s*""([^""]+)""",
        RegexOptions.CultureInvariant);
    private static readonly Regex DisplayNameRegex = new(
        @"new\s+(?:NoModifier|CenteredColliderModifier|StaticMovingPlatformModifier|LeverModifier|GlassSwitchModifier)\s*\(\s*""([^""]*)""",
        RegexOptions.CultureInvariant);

    // Ids removed from the creator sources, with the reason each one is gone. Two different cleanups
    // put them here, and the message names which one, because "ticket #165 deleted it" would be
    // wrong for the last entry.
    //
    // Ticket #165 proved these could not work as a distinct creator, so none may come back:
    //   collectible -- Level Framework already provides the ground collectible as item-ground;
    //   sprite-albero-stone -- its path resolved to decoration the shop scene already places;
    //   enemy-EN10 / enemy-EN18 -- the same spawners as the live enemy-headThrower / enemy-reekLeader;
    //   enemy-EV05 -- the exploding HeadThrower variant, not a distinct enemy identity.
    //
    // The lostdreams live review deleted this one for a different reason, and it is not a judgement
    // that the registration was broken: the platform is an art duplicate of an id that already
    // exists, so the product owner dropped it. It may not be resurrected either.
    //
    // This list records those two cleanups. It is not a census of the registry: ids added or removed
    // by other specs are out of scope.
    private static readonly Dictionary<string, string> DeletedTypeIds = new(StringComparer.Ordinal)
    {
        ["collectible"] =
            "removed by ticket #165 because Level Framework already provides item-ground",
        ["sprite-albero-stone"] =
            "removed by ticket #165 because its path resolved to decoration the shop scene places",
        ["enemy-EN10"] =
            "removed by ticket #165 because it named the same spawner as the live enemy-headThrower",
        ["enemy-EN18"] =
            "removed by ticket #165 because it named the same spawner as the live enemy-reekLeader",
        ["enemy-EV05"] =
            "removed by ticket #165 because it named the exploding HeadThrower variant, not a " +
            "distinct enemy identity",
        ["platform-droppable-wasteland-rock"] =
            "removed by the lostdreams live review because it loads the same " +
            "churches-field-spritesheet-improved_0 sub-sprite as platform-solid-wasteland-floor, " +
            "so the product owner dropped it as an art duplicate"
    };

    private readonly ITestOutputHelper _output;

    public TypeIdConventionTests(ITestOutputHelper output)
    {
        _output = output;
    }

    [Fact]
    public void RegisteredTypeIdsFollowTheConvention()
    {
        if (Environment.GetEnvironmentVariable(AuditEnvironmentVariable) != "1")
        {
            return;
        }

        // Walk up from the test assembly to the repository checkout so the audit reads source text.
        string? root = FindRepositoryRoot(AppContext.BaseDirectory);
        if (root == null)
        {
            Assert.True(
                false,
                "The type-id audit could not find the repository root. It walks up from " +
                $"'{AppContext.BaseDirectory}' looking for " +
                $"{ModSourceDirectory}/{MainSourceFile}. The audit only works inside a checkout.");
            return;
        }

        List<RegisteredId> registered = ReadRegisteredIds(root);
        List<string> violations = [];
        List<string> information = [];

        CheckPatternAndFamily(registered, violations, information);
        CheckCasing(registered, violations);
        CheckFrameworkCollisions(registered, violations);
        CheckDeletedCreatorIds(registered, violations);
        CheckFixtures(root, registered, violations);
        CheckDisplayNames(root, violations);

        int familyCount = registered
            .Select(entry => FamilyOf(entry.Id))
            .Distinct(StringComparer.Ordinal)
            .Count();
        _output.WriteLine(
            $"id-audit: {registered.Count} registered ids across {familyCount} families; " +
            $"{violations.Count} violation(s).");
        foreach (string line in information)
        {
            _output.WriteLine(line);
        }

        Assert.True(violations.Count == 0, string.Join(Environment.NewLine, violations));
    }

    private static string? FindRepositoryRoot(string startDirectory)
    {
        DirectoryInfo? directory = new(startDirectory);
        while (directory != null)
        {
            string candidate = Path.Combine(directory.FullName, ModSourceDirectory, MainSourceFile);
            if (File.Exists(candidate))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        return null;
    }

    private static List<RegisteredId> ReadRegisteredIds(string root)
    {
        List<RegisteredId> registered = [];
        ReadIdsFromSource(
            registered,
            Path.Combine(root, ModSourceDirectory, MainSourceFile),
            $"{ModSourceDirectory}/{MainSourceFile}",
            LevelObjectRegex);
        ReadIdsFromSource(
            registered,
            Path.Combine(root, ModSourceDirectory, EnemySourceFile),
            $"{ModSourceDirectory}/{EnemySourceFile}",
            LevelObjectRegex);
        ReadIdsFromSource(
            registered,
            Path.Combine(root, ModSourceDirectory, ElderBrotherSourceFile),
            $"{ModSourceDirectory}/{ElderBrotherSourceFile}",
            ObjectIdConstantRegex);
        return registered;
    }

    private static void ReadIdsFromSource(
        List<RegisteredId> registered,
        string path,
        string source,
        Regex regex)
    {
        string[] lines = File.ReadAllLines(path);
        for (int index = 0; index < lines.Length; index++)
        {
            string line = lines[index];
            if (line.TrimStart().StartsWith("//", StringComparison.Ordinal))
            {
                continue;
            }

            Match match = regex.Match(line);
            if (match.Success)
            {
                registered.Add(new RegisteredId(match.Groups[1].Value, source, index + 1));
            }
        }
    }

    private static void CheckPatternAndFamily(
        List<RegisteredId> registered,
        List<string> violations,
        List<string> information)
    {
        foreach (RegisteredId entry in registered)
        {
            if (!KnownTypeIds.IdRegex.IsMatch(entry.Id))
            {
                violations.Add(
                    $"{entry.Id}: pattern: does not match {KnownTypeIds.Pattern} " +
                    $"({entry.Source}:{entry.Line})");
            }

            // The family vocabulary is open. An unknown leading segment means a family was added
            // and this table has not caught up, not that the tree is broken.
            string family = FamilyOf(entry.Id);
            if (!KnownTypeIds.KnownFamilies.Contains(family))
            {
                information.Add(
                    $"{entry.Id}: family: '{family}' is not one of the 13 known families " +
                    $"({entry.Source}:{entry.Line}); the family list is informational and open.");
            }
        }
    }

    private static void CheckCasing(List<RegisteredId> registered, List<string> violations)
    {
        foreach (IGrouping<string, RegisteredId> group in registered
                     .GroupBy(entry => entry.Id, StringComparer.OrdinalIgnoreCase))
        {
            RegisteredId[] entries = [.. group];
            if (entries.Length < 2)
            {
                continue;
            }

            string[] distinctIds = [.. entries
                .Select(entry => entry.Id)
                .Distinct(StringComparer.Ordinal)];
            string locations = string.Join(
                ", ",
                entries.Select(entry => $"{entry.Source}:{entry.Line}"));
            string detail = distinctIds.Length > 1
                ? $"appears under more than one casing ({string.Join(", ", distinctIds.Select(id => $"'{id}'"))}) at {locations}"
                : $"is registered more than once at {locations}";
            foreach (string id in distinctIds)
            {
                violations.Add($"{id}: casing: {detail}");
            }
        }
    }

    private static void CheckFrameworkCollisions(List<RegisteredId> registered, List<string> violations)
    {
        foreach (RegisteredId entry in registered)
        {
            if (KnownTypeIds.FrameworkTypeIds.Contains(entry.Id))
            {
                violations.Add(
                    $"{entry.Id}: framework collision: Level Framework also registers this id " +
                    $"({entry.Source}:{entry.Line}); the second registration is dropped silently.");
            }
        }
    }

    // The ids in DeletedTypeIds were removed on purpose. A registration that reappears is a deletion
    // being undone, so the audit names the id, why it went, and the line it moved back to.
    private static void CheckDeletedCreatorIds(List<RegisteredId> registered, List<string> violations)
    {
        foreach (RegisteredId entry in registered)
        {
            if (DeletedTypeIds.TryGetValue(entry.Id, out string? reason))
            {
                violations.Add(
                    $"{entry.Id}: deleted id: {reason}; no creator may register it again " +
                    $"({entry.Source}:{entry.Line})");
            }
        }
    }

    private static void CheckFixtures(string root, List<RegisteredId> registered, List<string> violations)
    {
        // Read the fixtures from the checkout, not from the test output directory: only one fixture
        // is copied to bin, so reading there would silently audit almost nothing.
        string testRoot = Path.Combine(root, "test");
        List<FixtureType> fixtureTypes = [];
        string[] fixtureFiles = Directory.GetFiles(testRoot, "*.json", SearchOption.AllDirectories);
        Array.Sort(fixtureFiles, StringComparer.Ordinal);

        foreach (string file in fixtureFiles)
        {
            // Path.GetRelativePath is not available on net48; every path comes from the checkout root.
            string relative = file.Substring(root.Length).TrimStart('\\', '/').Replace('\\', '/');
            if (relative.Split('/').Any(segment => segment is "bin" or "obj"))
            {
                continue;
            }

            try
            {
                using JsonDocument document = JsonDocument.Parse(File.ReadAllText(file));
                CollectFixtureTypes(document.RootElement, relative, fixtureTypes, violations);
            }
            catch (JsonException exception)
            {
                violations.Add($"{relative}: fixture: not valid JSON ({exception.Message})");
            }
        }

        HashSet<string> registeredIds = [.. registered.Select(entry => entry.Id)];
        HashSet<string> namedIds = new(StringComparer.Ordinal);
        foreach (FixtureType fixtureType in fixtureTypes)
        {
            namedIds.Add(fixtureType.Type);
            if (DeletedTypeIds.TryGetValue(fixtureType.Type, out string? deletedReason))
            {
                // The specific message replaces the generic "neither registered nor provided" one:
                // this id is not merely missing from the registry, it was deliberately deleted.
                violations.Add(
                    $"{fixtureType.Type}: deleted id: {fixtureType.Source} names an id {deletedReason}");
            }
            else if (!registeredIds.Contains(fixtureType.Type) && !KnownTypeIds.FrameworkTypeIds.Contains(fixtureType.Type))
            {
                violations.Add(
                    $"{fixtureType.Type}: fixture: {fixtureType.Source} names a type that is neither " +
                    "registered by the mod nor provided by Level Framework");
            }
        }

        foreach (RegisteredId entry in registered)
        {
            if (!namedIds.Contains(entry.Id))
            {
                violations.Add(
                    $"{entry.Id}: fixture: no *.json file under test/ names this registered id " +
                    $"({entry.Source}:{entry.Line})");
            }
        }
    }

    private static void CollectFixtureTypes(
        JsonElement element,
        string source,
        List<FixtureType> fixtureTypes,
        List<string> violations)
    {
        if (element.ValueKind == JsonValueKind.Object)
        {
            foreach (JsonProperty property in element.EnumerateObject())
            {
                if (property.NameEquals("type"))
                {
                    if (property.Value.ValueKind == JsonValueKind.String)
                    {
                        fixtureTypes.Add(new FixtureType(source, property.Value.GetString()!));
                    }
                    else
                    {
                        violations.Add($"{source}: fixture: a 'type' value is not a string");
                    }
                }

                CollectFixtureTypes(property.Value, source, fixtureTypes, violations);
            }
        }
        else if (element.ValueKind == JsonValueKind.Array)
        {
            foreach (JsonElement item in element.EnumerateArray())
            {
                CollectFixtureTypes(item, source, fixtureTypes, violations);
            }
        }
    }

    // This is the check that would have caught the 70 registrations the naming spec corrects:
    // each creator passed a display name that differed from the id it was registered under.
    private static void CheckDisplayNames(string root, List<string> violations)
    {
        string path = Path.Combine(root, ModSourceDirectory, MainSourceFile);
        string source = $"{ModSourceDirectory}/{MainSourceFile}";
        string[] lines = File.ReadAllLines(path);
        string? currentId = null;
        for (int index = 0; index < lines.Length; index++)
        {
            string line = lines[index];
            if (line.TrimStart().StartsWith("//", StringComparison.Ordinal))
            {
                continue;
            }

            Match idMatch = LevelObjectRegex.Match(line);
            if (idMatch.Success)
            {
                currentId = idMatch.Groups[1].Value;
            }

            Match nameMatch = DisplayNameRegex.Match(line);
            if (!nameMatch.Success)
            {
                continue;
            }

            string name = nameMatch.Groups[1].Value;
            if (currentId == null)
            {
                violations.Add(
                    $"{name}: display name: no preceding non-comment LevelObject registration " +
                    $"({source}:{index + 1})");
            }
            else if (!string.Equals(name, currentId, StringComparison.Ordinal))
            {
                violations.Add(
                    $"{currentId}: display name: the creator passes '{name}' instead of its id " +
                    $"({source}:{index + 1})");
            }
        }
    }

    private static string FamilyOf(string id)
    {
        int separator = id.IndexOf('-');
        return separator < 0 ? id : id.Substring(0, separator);
    }

    private readonly record struct RegisteredId(string Id, string Source, int Line);

    private readonly record struct FixtureType(string Source, string Type);
}
