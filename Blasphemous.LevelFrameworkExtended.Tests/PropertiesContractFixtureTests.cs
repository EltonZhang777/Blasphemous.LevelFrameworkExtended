using Blasphemous.LevelFrameworkExtended.ObjectModifiers.Properties;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Xunit;

namespace Blasphemous.LevelFrameworkExtended.PropertiesContractFixtureTests;

/// <summary>
/// Pins the offline half of the in-game verification recorded for issue #64: the fixture is
/// <c>test/properties-contract-d08z01s01/D08Z01S01.json</c>.
/// </summary>
/// <remarks>
/// The project file copies that fixture next to the test assembly, so these tests read the exact
/// bytes that the same run deploys into the game profile. Every assertion below is the counterpart
/// of one observation in <c>docs/verification/properties-contract.md</c>: a failure here means the
/// recorded in-game expectation is wrong and no launch should be spent on it.
///
/// The marker, the decorator and both property consumers necessarily touch <c>GameObject</c> and
/// <c>ObjectData</c>, and the Level Framework reference assemblies throw outside the game
/// (ADR 0003), so none of them can be linked here. What this file proves is everything that does
/// not need Unity: that this fixture's own property text produces exactly the diagnostics and typed
/// values the in-game run is expected to log and act on.
/// </remarks>
public class PropertiesContractFixtureTests
{
    private const string FixtureFile = "fixtures/D08Z01S01.json";

    /// <summary>Registered segment length of <c>ladder-jondo</c>.</summary>
    private const float LadderJondoSegmentLength = 0.8f;

    /// <summary>Registered segment length of <c>ladder-brotherhood</c>.</summary>
    private const float LadderBrotherhoodSegmentLength = 1.6f;

    /// <summary>Registered collider width of <c>platform-solid-brotherhood-1</c>.</summary>
    private const float PlatformBrotherhood1SegmentSize = 2f;

    /// <summary>Registered collider width of <c>platform-droppable-brotherhood-2</c>.</summary>
    private const float PlatformBrotherhood2SegmentSize = 2f;

    [Fact]
    public void FixtureDeclaresTheSixAdditionsTheRecordNames()
    {
        string[] ids = Additions().Select(addition => (string?)addition["id"] ?? string.Empty).ToArray();

        Assert.Equal(
            [
                "contract-ladder-fill",
                "contract-platform-fill",
                "contract-ladder-malformed",
                "contract-platform-unknown",
                "contract-unmarked-spike",
                "contract-unmarked-platform"
            ],
            ids);
    }

    [Fact]
    public void LadderFillBindsToTheConfiguredSpanAndYieldsSevenSegments()
    {
        PropertiesParseResult parsed = PropertiesParser.Parse(PropertiesOf("contract-ladder-fill"));
        Assert.Empty(parsed.Diagnostics);

        PropertiesBindResult<LadderProperties> bound = PropertiesBinder.Bind<LadderProperties>(parsed);
        Assert.Empty(bound.Diagnostics);
        LadderProperties props = Assert.IsType<LadderProperties>(bound.Value);

        Assert.Equal(LadderProperties.ObjectMethod.Fill, props.Method);
        Assert.Equal(LadderProperties.BoundaryType.Inner, props.YBoundary);
        Assert.Equal(FillableProperties.YAdjustDirection.Top, props.YAdjust);
        Assert.Equal(16f, props.Top!.Value);
        Assert.Equal(10f, props.Bottom!.Value);

        // 6 units of span over 0.8-unit segments, rounded inward. In game this is a ladder at
        // x = -100 spanning y 10..16 that the player can climb from one end to the other.
        Assert.Equal(
            7,
            SegmentCount(Rounding.Inner, props.Bottom!.Value, props.Top!.Value, LadderJondoSegmentLength));
    }

    [Fact]
    public void PlatformFillBindsToTheConfiguredSpanAndYieldsThreeSegments()
    {
        PropertiesParseResult parsed = PropertiesParser.Parse(PropertiesOf("contract-platform-fill"));
        Assert.Empty(parsed.Diagnostics);

        PropertiesBindResult<FillableProperties> bound = PropertiesBinder.Bind<FillableProperties>(parsed);
        Assert.Empty(bound.Diagnostics);
        FillableProperties props = Assert.IsType<FillableProperties>(bound.Value);

        Assert.Equal(FillableProperties.ObjectMethod.Fill, props.Method);
        Assert.Equal(FillableProperties.BoundaryType.Inner, props.XBoundary);
        Assert.Equal(FillableProperties.BoundaryType.None, props.YBoundary);
        Assert.Equal(FillableProperties.XAdjustDirection.Left, props.XAdjust);
        Assert.Equal(-63f, props.Left!.Value);
        Assert.Equal(-57f, props.Right!.Value);
        Assert.Null(props.Top);
        Assert.Null(props.Bottom);

        // 6 units of span over 2-unit colliders, rounded inward. In game this is a row of three
        // solid platforms at y = 13 centred on x = -60.
        Assert.Equal(
            3,
            SegmentCount(Rounding.Inner, props.Left!.Value, props.Right!.Value, PlatformBrotherhood1SegmentSize));
    }

    [Fact]
    public void MalformedLadderReportsOneErrorAndStillBindsThreeSegments()
    {
        string?[] row = PropertiesOf("contract-ladder-malformed");

        PropertiesParseResult parsed = PropertiesParser.Parse(row);

        PropertiesDiagnostic diagnostic = Assert.Single(parsed.Diagnostics);
        Assert.Equal(PropertiesDiagnosticKind.MissingSeparator, diagnostic.Kind);
        Assert.Equal(PropertiesDiagnosticSeverity.Error, diagnostic.Severity);
        Assert.Equal(5, diagnostic.Index);
        Assert.DoesNotContain('=', row[5] ?? string.Empty);

        // The malformed element is skipped rather than aborting the row, so the other five survive.
        Assert.Equal(5, parsed.Entries.Count);

        PropertiesBindResult<LadderProperties> bound = PropertiesBinder.Bind<LadderProperties>(parsed);
        Assert.Empty(bound.Diagnostics);
        LadderProperties props = Assert.IsType<LadderProperties>(bound.Value);

        Assert.Equal(LadderProperties.ObjectMethod.Fill, props.Method);
        Assert.Equal(16f, props.Top!.Value);
        Assert.Equal(10f, props.Bottom!.Value);

        // In game this ladder must still appear while one error line is logged for this id.
        Assert.Equal(
            3,
            SegmentCount(Rounding.Inner, props.Bottom!.Value, props.Top!.Value, LadderBrotherhoodSegmentLength));
    }

    [Fact]
    public void UnknownKeyReportsOneWarningAndStillBindsThreeSegments()
    {
        PropertiesParseResult parsed = PropertiesParser.Parse(PropertiesOf("contract-platform-unknown"));
        Assert.Empty(parsed.Diagnostics);
        Assert.Equal(7, parsed.Entries.Count);

        PropertiesBindResult<FillableProperties> bound = PropertiesBinder.Bind<FillableProperties>(parsed);

        PropertiesDiagnostic diagnostic = Assert.Single(bound.Diagnostics);
        Assert.Equal(PropertiesDiagnosticKind.UnknownKey, diagnostic.Kind);
        Assert.Equal(PropertiesDiagnosticSeverity.Warning, diagnostic.Severity);
        Assert.Equal("no_such_property", diagnostic.Name);

        FillableProperties props = Assert.IsType<FillableProperties>(bound.Value);
        Assert.Equal(-62f, props.Left!.Value);
        Assert.Equal(-56f, props.Right!.Value);

        // In game this row must still appear while one warning line is logged for this id.
        Assert.Equal(
            3,
            SegmentCount(Rounding.Inner, props.Left!.Value, props.Right!.Value, PlatformBrotherhood2SegmentSize));
    }

    [Fact]
    public void UnmarkedSpikeCarriesInputThatWouldBeReportedIfAConsumerReadIt()
    {
        // The unmarked creator never enters the contract, so the in-game run must log nothing for
        // this id. This test only proves the input is genuinely broken: if the marker plumbing
        // leaked, the same text would produce one error and one warning.
        PropertiesParseResult parsed = PropertiesParser.Parse(PropertiesOf("contract-unmarked-spike"));

        Assert.Equal(2, parsed.Diagnostics.Count);
        Assert.Equal(PropertiesDiagnosticKind.MissingSeparator, parsed.Diagnostics[0].Kind);
        Assert.Equal(PropertiesDiagnosticSeverity.Error, parsed.Diagnostics[0].Severity);
        Assert.Equal(PropertiesDiagnosticKind.EmptyValue, parsed.Diagnostics[1].Kind);
        Assert.Equal(PropertiesDiagnosticSeverity.Warning, parsed.Diagnostics[1].Severity);
        Assert.Empty(parsed.Entries);
    }

    [Fact]
    public void UnmarkedPlatformDeclaresNoPropertiesAtAll()
    {
        Assert.Empty(PropertiesOf("contract-unmarked-platform"));
    }

    /// <summary>How a fill boundary rounds the segment count.</summary>
    private enum Rounding
    {
        Inner,
        Outer,
        Exact
    }

    /// <summary>
    /// Mirrors the segment-count arithmetic in
    /// <c>FillableObjectModifier.ApplyFillObjectsOnAxis</c> so the expected in-game counts are
    /// derived here instead of guessed there.
    /// </summary>
    private static int SegmentCount(Rounding rounding, float from, float to, float segmentSize)
    {
        float range = to - from;
        return rounding switch
        {
            Rounding.Inner => (int)Math.Floor(range / segmentSize),
            Rounding.Outer => (int)Math.Ceiling(range / segmentSize),
            Rounding.Exact => (int)Math.Round(range / segmentSize),
            _ => throw new ArgumentOutOfRangeException(nameof(rounding))
        };
    }

    private static IEnumerable<JObject> Additions()
    {
        string path = Path.Combine(AppContext.BaseDirectory, FixtureFile);
        Assert.True(File.Exists(path), $"fixture not found at '{path}'");
        JObject document = JObject.Parse(File.ReadAllText(path));
        return document["additions"]!.Children<JObject>();
    }

    private static JObject Addition(string id)
    {
        JObject[] matches = [.. Additions().Where(addition => (string?)addition["id"] == id)];
        Assert.Single(matches);
        return matches[0];
    }

    private static string?[] PropertiesOf(string id)
    {
        JToken? properties = Addition(id)["properties"];
        if (properties == null)
        {
            return [];
        }

        return properties.ToObject<string?[]>() ?? [];
    }
}
