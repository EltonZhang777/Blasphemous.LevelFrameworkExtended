using System;
using System.Collections.Generic;
using System.Globalization;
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
/// <para>
/// The climbable-wall registration and art checks in this class are deliberately ungated because
/// those associations are shipped contracts. A synthetic parser regression for accepted
/// registration forms also runs without the gate. See <c>docs/agents/id-audit.md</c>.
/// </para>
/// </remarks>
public class TypeIdConventionTests
{
    private const string AuditEnvironmentVariable = "BFLE_ID_AUDIT";
    private const string ModSourceDirectory = "Blasphemous.LevelFrameworkExtended";
    private const string MainSourceFile = "LevelFrameworkExtended.cs";
    private const string EnemySourceFile = "Components/EnemySpawnObjects.cs";
    private const string ElderBrotherSourceFile = "Components/ElderBrotherObjects.cs";

    // Registrations in the main source use either the direct LevelObject form or the explicit
    // platform opt-in wrapper. Keep both forms visible to the advisory convention audit.
    private static readonly Regex CreatorRegistrationRegex = new(
        @"(?:new\s+LevelObject|LedgeGrabPlatformRegistration\.Create)\s*\(\s*""([^""]+)""",
        RegexOptions.CultureInvariant);
    private static readonly Regex ObjectIdConstantRegex = new(
        @"internal\s+const\s+string\s+ObjectId\s*=\s*""([^""]+)""",
        RegexOptions.CultureInvariant);
    private static readonly Regex DisplayNameRegex = new(
        @"new\s+(?:NoModifier|CenteredColliderModifier|StaticMovingPlatformModifier|LeverModifier|GlassSwitchModifier)\s*\(\s*""([^""]*)""",
        RegexOptions.CultureInvariant);
    private static readonly Regex WallClimbModifierRegex = new(
        @"new\s+WallClimbModifier\s*\(",
        RegexOptions.CultureInvariant);
    private static readonly Regex SceneLoaderRegex = new(
        @"new\s+SceneLoader\s*\(\s*""(?<scene>[^""]*)""\s*,\s*""(?<path>[^""]*)""\s*\)",
        RegexOptions.CultureInvariant);
    private static readonly Regex FloatLiteralRegex = new(
        @"^[+-]?(?:[0-9]+(?:\.[0-9]*)?|\.[0-9]+)(?:[eE][+-]?[0-9]+)?[fF]$",
        RegexOptions.CultureInvariant);

    // The climbable-wall family the wall-climb modifier is delivered for. Each id must keep a
    // WallClimbModifier: reverting one to a pass-through modifier must fail a normal test run, so this
    // list is asserted, not merely reported. A new climbable-wall registration is added here
    // deliberately. The modifier takes its own size and offset, so a registration tuned for its art
    // passes those arguments and still satisfies this check.
    private static readonly string[] ClimbableWallIds =
    [
        "climbableWall-oliveWither-1",
        "climbableWall-oliveWither-2",
        "climbableWall-peaks",
        "climbableWall-duskMountains",
        "climbableWall-duskMountains-2",
        "climbableWall-cathedral",
        "climbableWall-dawning",
        "climbableWall-prison",
        "climbableWall-arena"
    ];

    // The source SpriteRenderer measured for each climbable-wall id, read offline from the installed
    // game's data bundle. A tile wider than tall is authored horizontally and its registration must
    // turn the art by exactly one quarter turn; a tile taller than wide is already upright and its
    // registration must pass no art rotation. Scene and object path identify the measured tile by its
    // exact literal GameObject names.
    private static readonly ClimbableWallArtExpectation[] ClimbableWallArtExpectations =
    [
        new("climbableWall-oliveWither-1", "D02Z01S01_DECO", "MIDDLEGROUND/AfterPlayer/WallClimb/snow-mountain-spritesheet_41", 2.25f, 0.6875f),
        new("climbableWall-oliveWither-2", "D02Z01S06_DECO", "MIDDLEGROUND/AfterPlayer/WallClimb/cave_spritesheet_51", 0.6875f, 2.0625f),
        new("climbableWall-peaks", "D02Z02S01_DECO", "MIDDLEGROUND/AfterPlayer/WallClimb/vertical-graveyard-spritesheet_9", 2.0f, 0.9375f),
        new("climbableWall-duskMountains", "D03Z01S02_DECO", "MIDDLEGROUND/AfterPlayer/WallClimb/the-border-spritesheet_3", 0.875f, 2.0625f),
        new("climbableWall-duskMountains-2", "D03Z01S03_DECO", "MIDDLEGROUND/AfterPlayer/Wallclimb/inverted-bell-spritesheet_13", 0.5f, 2.125f),
        new("climbableWall-cathedral", "D04Z02S06_DECO", "MIDDLEGROUND/AfterPlayer/WallClimb/archcathedral-spritesheet_49", 0.75f, 2.0625f),
        new("climbableWall-dawning", "D08Z03S02_DECO", "MIDDLEGROUND/AfterPlayer/Gameplay/WallClimb/tree-metal-tower-spritesheet-remake_30", 0.9375f, 2.0f),
        new("climbableWall-prison", "D09BZ01S01_DECO", "MIDDLEGROUND/Cell 23/AfterPlayer/SideWalls/prision-spritesheet_56 (1)", 2.0f, 0.9375f),
        new("climbableWall-arena", "D19Z01S05_DECO", "MIDDLEGROUND/AfterPlayer/WallClimb/combat-arena-spritesheet_27", 0.5625f, 2.0625f)
    ];

    private const float QuarterTurnDegrees = 90f;
    private const string SyntheticSource = "synthetic.cs";
    private const string TwoVectorArguments =
        "new Vector2 { x = 0.309f, y = 2.467f }, new Vector2 { x = 0.264f, y = -0.928f }, ";
    private static readonly ClimbableWallArtExpectation SyntheticHorizontalWall = new(
        "climbableWall-test-horizontal", "D02Z01S01_DECO", "MIDDLEGROUND/AfterPlayer/WallClimb/snow-mountain-spritesheet_41", 2.25f, 0.6875f);
    private static readonly ClimbableWallArtExpectation SyntheticUprightWall = new(
        "climbableWall-test-upright", "D02Z01S06_DECO", "MIDDLEGROUND/AfterPlayer/WallClimb/cave_spritesheet_51", 0.6875f, 2.0625f);

    // Ids removed from or retired in the creator sources, with the reason each one is gone. Three
    // different cleanups put them here, and the message names which one, because "ticket #165
    // deleted it" would be wrong for the later entries.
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
    // Ticket #219 renamed the mislabelled EV14 registration from enemy-chimeRinger to the truthful
    // enemy-cauldronNun. The object stays in the registry under its corrected id; the retired public
    // type id must not return as a registration or a fixture reference, and no runtime alias may
    // revive it.
    //
    // This list records those three cleanups. It is not a census of the registry: ids added or
    // removed by other specs are out of scope.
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
            "so the product owner dropped it as an art duplicate",
        ["enemy-chimeRinger"] =
            "retired by ticket #219 because it was a misnomer for the EV14 Cauldron Nun " +
            "(now enemy-cauldronNun), with no runtime alias"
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

    /// <summary>
    /// Asserts that every climbable-wall registration installs a wall-climb modifier.
    /// </summary>
    /// <remarks>
    /// This check is deliberately not gated on <c>BFLE_ID_AUDIT</c>: the association is a shipped
    /// contract, so reverting one registration to the pass-through modifier must fail a normal test
    /// run. It reads source text only and adds no assembly reference. Configured modifiers, which
    /// carry their own size and offset, satisfy the check just like parameterless ones.
    /// </remarks>
    [Fact]
    public void EveryClimbableWallRegistrationUsesWallClimbModifier()
    {
        string? root = FindRepositoryRoot(AppContext.BaseDirectory);
        Assert.True(
            root != null,
            "The climbable-wall registration audit could not find the repository root. It walks up " +
            $"from '{AppContext.BaseDirectory}' looking for " +
            $"{ModSourceDirectory}/{MainSourceFile}. The audit only works inside a checkout.");
        if (root == null)
        {
            return;
        }

        string path = Path.Combine(root, ModSourceDirectory, MainSourceFile);
        string[] lines = File.ReadAllLines(path);
        List<string> violations = [];

        foreach (string id in ClimbableWallIds)
        {
            int start = FindLine(lines, $"new LevelObject(\"{id}\"");
            if (start < 0)
            {
                violations.Add(
                    $"{id}: registration: no 'new LevelObject(\"{id}\", ...)' registration in " +
                    $"{ModSourceDirectory}/{MainSourceFile}");
                continue;
            }

            string registration = ReadRegistrationBlock(lines, start);
            if (!WallClimbModifierRegex.IsMatch(registration))
            {
                violations.Add(
                    $"{id}: registration: expected a 'new WallClimbModifier(' argument but none was " +
                    $"found at {ModSourceDirectory}/{MainSourceFile}:{start + 1}");
            }
        }

        Assert.True(violations.Count == 0, string.Join(Environment.NewLine, violations));
    }

    /// <summary>
    /// Asserts that every climbable-wall registration still points at the source tile measured for its
    /// id and turns the art exactly when that tile is authored horizontally: the three horizontal tiles
    /// must pass a 90-degree rotation, and the six upright tiles must pass none.
    /// </summary>
    /// <remarks>
    /// The per-id measurements are the expectation data below. The comparison reads the registration's
    /// source text, so the normal test project needs no game assembly or reference. Like the
    /// registration check, this is deliberately not gated on <c>BFLE_ID_AUDIT</c>.
    /// </remarks>
    [Fact]
    public void OnlyTheHorizontalClimbableWallTilesRotateTheirArt()
    {
        string? root = FindRepositoryRoot(AppContext.BaseDirectory);
        Assert.True(
            root != null,
            "The climbable-wall rotation audit could not find the repository root. It walks up from " +
            $"'{AppContext.BaseDirectory}' looking for {ModSourceDirectory}/{MainSourceFile}.");
        if (root == null)
        {
            return;
        }

        string path = Path.Combine(root, ModSourceDirectory, MainSourceFile);
        string[] lines = File.ReadAllLines(path);
        List<string> violations = CheckClimbableWallArt(
            lines,
            ClimbableWallArtExpectations,
            $"{ModSourceDirectory}/{MainSourceFile}");

        Assert.True(violations.Count == 0, string.Join(Environment.NewLine, violations));
    }

    [Theory]
    [InlineData("90f")]
    [InlineData("90F")]
    [InlineData("90.0f")]
    [InlineData("+90f")]
    public void HorizontalArtRotationAcceptsOnlyTheNumericQuarterTurn(string rotation)
    {
        string[] lines = SyntheticRegistration(
            SyntheticHorizontalWall,
            TwoVectorArguments + rotation);

        List<string> violations = CheckClimbableWallArt(lines, [SyntheticHorizontalWall], SyntheticSource);

        Assert.Empty(violations);
    }

    [Theory]
    [InlineData("0f")]
    [InlineData("-90f")]
    [InlineData("180f")]
    [InlineData("45f")]
    [InlineData("QuarterTurn")]
    [InlineData("45f + 45f")]
    public void HorizontalArtRotationRejectsAnythingButTheQuarterTurnLiteral(string rotation)
    {
        string[] lines = SyntheticRegistration(
            SyntheticHorizontalWall,
            TwoVectorArguments + rotation);

        List<string> violations = CheckClimbableWallArt(lines, [SyntheticHorizontalWall], SyntheticSource);

        Assert.Contains(
            violations,
            violation => violation.Contains(SyntheticHorizontalWall.Id, StringComparison.Ordinal) &&
                         violation.Contains("art rotation", StringComparison.Ordinal));
    }

    [Fact]
    public void HorizontalArtRotationAcceptsAnOptionalArtOffsetAfterTheQuarterTurn()
    {
        string[] lines = SyntheticRegistration(
            SyntheticHorizontalWall,
            "new Vector2 { x = 0.309f, y = 2.467f }, new Vector2 { x = 0.264f, y = -0.928f }, 90f, " +
            "new Vector2 { x = 0.406f, y = -0.928f }");

        List<string> violations = CheckClimbableWallArt(lines, [SyntheticHorizontalWall], SyntheticSource);

        Assert.Empty(violations);
    }

    [Fact]
    public void HorizontalArtRotationRejectsAModifierWithoutARotationArgument()
    {
        string[] lines = SyntheticRegistration(
            SyntheticHorizontalWall,
            "new Vector2 { x = 0.309f, y = 2.467f }, new Vector2 { x = 0.264f, y = -0.928f }");

        List<string> violations = CheckClimbableWallArt(lines, [SyntheticHorizontalWall], SyntheticSource);

        Assert.Contains(
            violations,
            violation => violation.Contains(SyntheticHorizontalWall.Id, StringComparison.Ordinal) &&
                         violation.Contains("no rotation argument", StringComparison.Ordinal));
    }

    [Fact]
    public void UprightArtRotationAcceptsAModifierWithOnlySizeAndOffset()
    {
        string[] lines = SyntheticRegistration(
            SyntheticUprightWall,
            "new Vector2 { x = 0.6875f, y = 2.0625f }, new Vector2 { x = -0.109f, y = 0f }");

        List<string> violations = CheckClimbableWallArt(lines, [SyntheticUprightWall], SyntheticSource);

        Assert.Empty(violations);
    }

    [Theory]
    [InlineData("0f")]
    [InlineData("90f")]
    [InlineData("-90f")]
    [InlineData("QuarterTurn")]
    public void UprightArtRotationRejectsAnyRotationArgument(string rotation)
    {
        string[] lines = SyntheticRegistration(
            SyntheticUprightWall,
            "new Vector2 { x = 0.6875f, y = 2.0625f }, new Vector2 { x = -0.109f, y = 0f }, " + rotation);

        List<string> violations = CheckClimbableWallArt(lines, [SyntheticUprightWall], SyntheticSource);

        Assert.Contains(
            violations,
            violation => violation.Contains(SyntheticUprightWall.Id, StringComparison.Ordinal) &&
                         violation.Contains("art rotation", StringComparison.Ordinal));
    }

    [Fact]
    public void ArtAuditRejectsARegistrationWhoseSceneDiffersFromTheMeasuredTile()
    {
        string[] lines = SyntheticRegistration(
            SyntheticHorizontalWall,
            TwoVectorArguments + "90f",
            scene: "D03Z01S02_DECO");

        List<string> violations = CheckClimbableWallArt(lines, [SyntheticHorizontalWall], SyntheticSource);

        Assert.Contains(
            violations,
            violation => violation.Contains(SyntheticHorizontalWall.Id, StringComparison.Ordinal) &&
                         violation.Contains("source tile", StringComparison.Ordinal));
    }

    [Fact]
    public void ArtAuditRejectsARegistrationWhoseObjectPathDiffersFromTheMeasuredTile()
    {
        string[] lines = SyntheticRegistration(
            SyntheticHorizontalWall,
            TwoVectorArguments + "90f",
            path: "MIDDLEGROUND/AfterPlayer/WallClimb/not-the-measured-tile");

        List<string> violations = CheckClimbableWallArt(lines, [SyntheticHorizontalWall], SyntheticSource);

        Assert.Contains(
            violations,
            violation => violation.Contains(SyntheticHorizontalWall.Id, StringComparison.Ordinal) &&
                         violation.Contains("source tile", StringComparison.Ordinal));
    }

    [Fact]
    public void ArtAuditRejectsAClimbableWallRegistrationWithoutAMeasuredExpectation()
    {
        string[] lines = SyntheticRegistration(
            SyntheticHorizontalWall,
            TwoVectorArguments + "90f");

        List<string> violations = CheckClimbableWallArt(lines, [], SyntheticSource);

        Assert.Contains(
            violations,
            violation => violation.Contains(SyntheticHorizontalWall.Id, StringComparison.Ordinal) &&
                         violation.Contains("no measured renderer expectation", StringComparison.Ordinal));
    }

    [Fact]
    public void ArtAuditRejectsAMeasuredExpectationWithoutARegistration()
    {
        List<string> violations = CheckClimbableWallArt([], [SyntheticHorizontalWall], SyntheticSource);

        Assert.Contains(
            violations,
            violation => violation.Contains(SyntheticHorizontalWall.Id, StringComparison.Ordinal) &&
                         violation.Contains("registration", StringComparison.Ordinal));
    }

    [Fact]
    public void ArtAuditRejectsAClimbableWallRegistrationWithoutAWallClimbModifier()
    {
        string[] lines =
        [
            $"new LevelObject(\"{SyntheticHorizontalWall.Id}\",",
            $"    new SceneLoader(\"{SyntheticHorizontalWall.Scene}\", \"{SyntheticHorizontalWall.Path}\"),",
            "    new NoModifier(\"climbableWall-test-horizontal\"))"
        ];

        List<string> violations = CheckClimbableWallArt(lines, [SyntheticHorizontalWall], SyntheticSource);

        Assert.Contains(
            violations,
            violation => violation.Contains(SyntheticHorizontalWall.Id, StringComparison.Ordinal) &&
                         violation.Contains("WallClimbModifier", StringComparison.Ordinal));
    }

    private static List<string> CheckClimbableWallArt(
        string[] lines,
        IReadOnlyList<ClimbableWallArtExpectation> expectations,
        string source)
    {
        List<string> violations = [];
        HashSet<string> expectationIds = new(StringComparer.Ordinal);

        foreach (ClimbableWallArtExpectation expectation in expectations)
        {
            expectationIds.Add(expectation.Id);
            int start = FindLine(lines, $"new LevelObject(\"{expectation.Id}\"");
            if (start < 0)
            {
                violations.Add(
                    $"{expectation.Id}: registration: no 'new LevelObject(\"{expectation.Id}\", ...)' " +
                    $"registration in {source}; its measured renderer is not covered");
                continue;
            }

            CheckClimbableWallArtRegistration(
                expectation,
                ReadRegistrationBlock(lines, start),
                $"{source}:{start + 1}",
                violations);
        }

        for (int index = 0; index < lines.Length; index++)
        {
            string line = lines[index];
            if (line.TrimStart().StartsWith("//", StringComparison.Ordinal))
            {
                continue;
            }

            Match match = CreatorRegistrationRegex.Match(line);
            if (match.Success &&
                match.Groups[1].Value.StartsWith("climbableWall-", StringComparison.Ordinal) &&
                !expectationIds.Contains(match.Groups[1].Value))
            {
                violations.Add(
                    $"{match.Groups[1].Value}: renderer size: no measured renderer expectation for this " +
                    $"climbable-wall registration ({source}:{index + 1})");
            }
        }

        return violations;
    }

    private static void CheckClimbableWallArtRegistration(
        ClimbableWallArtExpectation expectation,
        string registration,
        string location,
        List<string> violations)
    {
        Match sceneLoader = SceneLoaderRegex.Match(registration);
        if (!sceneLoader.Success)
        {
            violations.Add(
                $"{expectation.Id}: source tile: expected SceneLoader(\"{expectation.Scene}\", " +
                $"\"{expectation.Path}\") but no SceneLoader with two string arguments was found ({location})");
        }
        else
        {
            string scene = sceneLoader.Groups["scene"].Value;
            string path = sceneLoader.Groups["path"].Value;
            if (!string.Equals(scene, expectation.Scene, StringComparison.Ordinal) ||
                !string.Equals(path, expectation.Path, StringComparison.Ordinal))
            {
                violations.Add(
                    $"{expectation.Id}: source tile: expected scene '{expectation.Scene}' at " +
                    $"'{expectation.Path}' but the registration loads scene '{scene}' at '{path}' ({location})");
            }
        }

        Match modifier = WallClimbModifierRegex.Match(registration);
        if (!modifier.Success)
        {
            violations.Add(
                $"{expectation.Id}: art rotation: expected a WallClimbModifier for the source renderer " +
                $"{FormatSize(expectation)} but none was found ({location})");
            return;
        }

        string? argumentsText = ReadParenthesized(registration, modifier.Index + modifier.Length - 1);
        if (argumentsText == null)
        {
            violations.Add(
                $"{expectation.Id}: art rotation: the WallClimbModifier argument list is not closed ({location})");
            return;
        }

        List<string> arguments = SplitTopLevelArguments(argumentsText);
        bool horizontal = expectation.Width > expectation.Height;
        string expectedShape = horizontal
            ? $"horizontal source renderer {FormatSize(expectation)} needs an exact 90-degree art rotation"
            : $"upright source renderer {FormatSize(expectation)} needs no art rotation";

        if (arguments.Count < 2 || arguments.Count > 4)
        {
            violations.Add(
                $"{expectation.Id}: art rotation: {expectedShape} but the WallClimbModifier passes " +
                $"{arguments.Count} argument(s) ({location})");
            return;
        }

        if (!horizontal)
        {
            if (arguments.Count >= 3)
            {
                violations.Add(
                    $"{expectation.Id}: art rotation: {expectedShape} but the modifier passes " +
                    $"'{arguments[2]}' as its third argument ({location})");
            }

            return;
        }

        if (arguments.Count < 3)
        {
            violations.Add(
                $"{expectation.Id}: art rotation: {expectedShape} but the modifier passes no rotation " +
                $"argument ({location})");
            return;
        }

        if (!TryParseFloatLiteral(arguments[2], out float rotation))
        {
            violations.Add(
                $"{expectation.Id}: art rotation: {expectedShape} but the third argument " +
                $"'{arguments[2]}' is not a float literal ({location})");
        }
        else if (rotation != QuarterTurnDegrees)
        {
            violations.Add(
                $"{expectation.Id}: art rotation: {expectedShape} but the modifier passes " +
                $"{arguments[2]} ({location})");
        }
    }

    private static string FormatSize(ClimbableWallArtExpectation expectation)
    {
        return expectation.Width.ToString("0.####", CultureInfo.InvariantCulture) + " x " +
               expectation.Height.ToString("0.####", CultureInfo.InvariantCulture);
    }

    private static bool TryParseFloatLiteral(string text, out float value)
    {
        string literal = text.Trim();
        if (!FloatLiteralRegex.IsMatch(literal))
        {
            value = 0f;
            return false;
        }

        string number = literal.Substring(0, literal.Length - 1);
        return float.TryParse(number, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
    }

    private static string? ReadParenthesized(string text, int openParenthesis)
    {
        if (openParenthesis < 0 || openParenthesis >= text.Length || text[openParenthesis] != '(')
        {
            return null;
        }

        int depth = 0;
        for (int index = openParenthesis; index < text.Length; index++)
        {
            char current = text[index];
            if (current == '"' || current == '\'')
            {
                index = SkipQuoted(text, index);
                continue;
            }

            if (current == '(')
            {
                depth++;
            }
            else if (current == ')')
            {
                depth--;
                if (depth == 0)
                {
                    return text.Substring(openParenthesis + 1, index - openParenthesis - 1);
                }
            }
        }

        return null;
    }

    private static List<string> SplitTopLevelArguments(string argumentsText)
    {
        List<string> arguments = [];
        int depth = 0;
        int start = 0;
        for (int index = 0; index < argumentsText.Length; index++)
        {
            char current = argumentsText[index];
            if (current == '"' || current == '\'')
            {
                index = SkipQuoted(argumentsText, index);
                continue;
            }

            if (current is '(' or '{' or '[')
            {
                depth++;
            }
            else if (current is ')' or '}' or ']')
            {
                depth--;
            }
            else if (current == ',' && depth == 0)
            {
                arguments.Add(argumentsText.Substring(start, index - start).Trim());
                start = index + 1;
            }
        }

        string last = argumentsText.Substring(start).Trim();
        if (last.Length > 0 || arguments.Count > 0)
        {
            arguments.Add(last);
        }

        return arguments;
    }

    private static int SkipQuoted(string text, int quoteIndex)
    {
        char quote = text[quoteIndex];
        for (int index = quoteIndex + 1; index < text.Length; index++)
        {
            if (quote == '"' && text[index] == '\\')
            {
                index++;
                continue;
            }

            if (text[index] == quote)
            {
                return index;
            }
        }

        return text.Length - 1;
    }

    private static string[] SyntheticRegistration(
        ClimbableWallArtExpectation expectation,
        string modifierArguments,
        string? scene = null,
        string? path = null)
    {
        return
        [
            $"new LevelObject(\"{expectation.Id}\",",
            $"    new SceneLoader(\"{scene ?? expectation.Scene}\", \"{path ?? expectation.Path}\"),",
            $"    new WallClimbModifier({modifierArguments})),"
        ];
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
            CreatorRegistrationRegex);
        ReadIdsFromSource(
            registered,
            Path.Combine(root, ModSourceDirectory, EnemySourceFile),
            $"{ModSourceDirectory}/{EnemySourceFile}",
            CreatorRegistrationRegex);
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
        ReadIdsFromLines(registered, lines, source, regex);
    }

    private static void ReadIdsFromLines(
        List<RegisteredId> registered,
        string[] lines,
        string source,
        Regex regex)
    {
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

    [Fact]
    public void RegistrationAuditReadsDirectAndOptInWrappedCreatorIds()
    {
        string[] lines =
        [
            "new LevelObject(\"direct-test-id\",",
            "// new LevelObject(\"commented-test-id\",",
            "LedgeGrabPlatformRegistration.Create(\"wrapped-test-id\","
        ];
        List<RegisteredId> registered = [];

        ReadIdsFromLines(registered, lines, SyntheticSource, CreatorRegistrationRegex);

        Assert.Equal(["direct-test-id", "wrapped-test-id"], registered.Select(entry => entry.Id));
        Assert.Equal([1, 3], registered.Select(entry => entry.Line));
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
        // Read the fixtures from the checkout, not from the test output directory: that output holds
        // copies of the properties and ledge-grab fixtures for consuming tests, but the audit must
        // cover every fixture in the checkout's test tree.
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

            Match idMatch = CreatorRegistrationRegex.Match(line);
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

    private static int FindLine(string[] lines, string marker)
    {
        for (int index = 0; index < lines.Length; index++)
        {
            if (lines[index].Contains(marker, StringComparison.Ordinal))
            {
                return index;
            }
        }

        return -1;
    }

    /// <summary>
    /// Returns a registration's source lines: from its first line up to the next registration.
    /// </summary>
    private static string ReadRegistrationBlock(string[] lines, int start)
    {
        int end = start + 1;
        while (end < lines.Length &&
               !lines[end].TrimStart().StartsWith("new LevelObject(", StringComparison.Ordinal))
        {
            end++;
        }

        return string.Join("\n", lines, start, end - start);
    }

    private readonly record struct ClimbableWallArtExpectation(
        string Id, string Scene, string Path, float Width, float Height);

    private readonly record struct RegisteredId(string Id, string Source, int Line);

    private readonly record struct FixtureType(string Source, string Type);
}
