using Blasphemous.LevelFrameworkExtended.ObjectModifiers.LedgeGrab;
using Blasphemous.LevelFrameworkExtended.ObjectModifiers.Properties;
using System;
using System.Collections.Generic;
using Xunit;

namespace Blasphemous.LevelFrameworkExtended.LedgeGrabRejectionTests;

internal enum GrabTuningComponent
{
    SizeX,
    SizeY,
    OffsetX,
    OffsetY,
    AnchorX,
    AnchorY,
}

internal readonly record struct GrabTuningKey(
    string Name,
    LedgeGrabSide Side,
    GrabTuningComponent Component)
{
    public bool IsAnchor => Component is GrabTuningComponent.AnchorX or GrabTuningComponent.AnchorY;

    public bool IsSize => Component is GrabTuningComponent.SizeX or GrabTuningComponent.SizeY;

    public string SideName => Side == LedgeGrabSide.Left ? "left" : "right";

    public string OppositeSideName => Side == LedgeGrabSide.Left ? "right" : "left";

    public LedgeGrabDiagnosticKind EmptyIssueKind => IsAnchor
        ? LedgeGrabDiagnosticKind.EmptyAnchorValue
        : LedgeGrabDiagnosticKind.EmptyGeometryValue;

    public LedgeGrabDiagnosticKind DuplicateIssueKind => IsAnchor
        ? LedgeGrabDiagnosticKind.DuplicateAnchorKey
        : LedgeGrabDiagnosticKind.DuplicateGeometryKey;

    public LedgeGrabDiagnosticKind InvalidValueIssueKind => IsAnchor
        ? LedgeGrabDiagnosticKind.InvalidAnchorValue
        : LedgeGrabDiagnosticKind.InvalidGeometryValue;

    public LedgeGrabDiagnosticKind UnselectedSideIssueKind => IsAnchor
        ? LedgeGrabDiagnosticKind.AnchorForUnselectedSide
        : LedgeGrabDiagnosticKind.GeometryForUnselectedSide;

    public LedgeGrabDiagnosticKind WithoutSelectorIssueKind => IsAnchor
        ? LedgeGrabDiagnosticKind.AnchorWithoutSelector
        : LedgeGrabDiagnosticKind.GeometryWithoutSelector;
}

internal readonly record struct GrabDiagnosticExpectation(
    LedgeGrabDiagnosticKind Kind,
    int PropertyIndex,
    string Key,
    string RawRow);

/// <summary>
/// Single source of truth for the ledge-grab rejection matrix, pure expectations and their field-level assertions.
/// Both the pure configuration tests and the decorator integration tests consume these definitions.
/// </summary>
public static class GrabRejectionMatrix
{
    private static readonly GrabTuningKey[] LeftKeyMetadata =
    [
        new("ledge_grab_left_size_x", LedgeGrabSide.Left, GrabTuningComponent.SizeX),
        new("ledge_grab_left_size_y", LedgeGrabSide.Left, GrabTuningComponent.SizeY),
        new("ledge_grab_left_offset_x", LedgeGrabSide.Left, GrabTuningComponent.OffsetX),
        new("ledge_grab_left_offset_y", LedgeGrabSide.Left, GrabTuningComponent.OffsetY),
        new("ledge_grab_left_anchor_x", LedgeGrabSide.Left, GrabTuningComponent.AnchorX),
        new("ledge_grab_left_anchor_y", LedgeGrabSide.Left, GrabTuningComponent.AnchorY),
    ];

    private static readonly GrabTuningKey[] RightKeyMetadata =
    [
        new("ledge_grab_right_size_x", LedgeGrabSide.Right, GrabTuningComponent.SizeX),
        new("ledge_grab_right_size_y", LedgeGrabSide.Right, GrabTuningComponent.SizeY),
        new("ledge_grab_right_offset_x", LedgeGrabSide.Right, GrabTuningComponent.OffsetX),
        new("ledge_grab_right_offset_y", LedgeGrabSide.Right, GrabTuningComponent.OffsetY),
        new("ledge_grab_right_anchor_x", LedgeGrabSide.Right, GrabTuningComponent.AnchorX),
        new("ledge_grab_right_anchor_y", LedgeGrabSide.Right, GrabTuningComponent.AnchorY),
    ];

    private static readonly GrabTuningKey[] AllKeyMetadata =
    [
        .. LeftKeyMetadata,
        .. RightKeyMetadata,
    ];

    private static readonly Dictionary<string, GrabTuningKey> KeyMetadataByName = CreateKeyMetadataByName();

    internal static readonly string[] AllTuningKeys = Array.ConvertAll(AllKeyMetadata, key => key.Name);
    internal static readonly string[] SupportedSelectors = ["left", "right", "both"];
    internal static readonly string[] InvalidSelectorValues =
    [
        "off",
        "none",
        "false",
        "true",
        "invalid",
        "left_",
        "both sides",
        "left right",
        "left,right",
        "le\u017Ft",
    ];

    internal static GrabTuningKey Key(string key)
    {
        if (!KeyMetadataByName.TryGetValue(key, out GrabTuningKey metadata))
        {
            throw new ArgumentOutOfRangeException(nameof(key), key, "Unknown ledge-grab tuning key in test matrix.");
        }

        return metadata;
    }

    internal static bool IsAnchorKey(string key)
    {
        return Key(key).IsAnchor;
    }

    internal static bool IsSizeKey(string key)
    {
        return Key(key).IsSize;
    }

    internal static LedgeGrabSide SideOfKey(string key)
    {
        return Key(key).Side;
    }

    internal static string SideNameOfKey(string key)
    {
        return Key(key).SideName;
    }

    internal static string OppositeSideNameOfKey(string key)
    {
        return Key(key).OppositeSideName;
    }

    internal static LedgeGrabDiagnosticKind EmptyKindOfKey(string key)
    {
        return Key(key).EmptyIssueKind;
    }

    internal static LedgeGrabDiagnosticKind DuplicateKindOfKey(string key)
    {
        return Key(key).DuplicateIssueKind;
    }

    internal static LedgeGrabDiagnosticKind InvalidKindOfKey(string key)
    {
        return Key(key).InvalidValueIssueKind;
    }

    internal static LedgeGrabDiagnosticKind WithoutSelectorKindOfKey(string key)
    {
        return Key(key).WithoutSelectorIssueKind;
    }

    internal static LedgeGrabDiagnosticKind UnselectedKindOfKey(string key)
    {
        return Key(key).UnselectedSideIssueKind;
    }

    internal static string ValidValueText(string key)
    {
        GrabTuningKey metadata = Key(key);
        return metadata.IsSize ? "2" : metadata.IsAnchor ? "-1.5" : "0.5";
    }

    internal static string InvalidValueText(string key)
    {
        GrabTuningKey metadata = Key(key);
        return metadata.IsAnchor ? "NaN" : metadata.IsSize ? "0" : "not-a-number";
    }

    internal static string TuningRow(string key, string value)
    {
        return $"  {key} = {value}  ";
    }

    internal static GrabDiagnosticExpectation Expect(
        LedgeGrabDiagnosticKind kind,
        int propertyIndex,
        string key,
        string rawRow)
    {
        return new GrabDiagnosticExpectation(kind, propertyIndex, key, rawRow);
    }

    internal static void AssertDiagnostic(LedgeGrabDiagnostic diagnostic, GrabDiagnosticExpectation expected)
    {
        Assert.Equal(expected.Kind, diagnostic.Kind);
        Assert.Equal(PropertiesDiagnosticSeverity.Error, diagnostic.Severity);
        Assert.Equal(expected.PropertyIndex, diagnostic.PropertyIndex);
        Assert.Equal(expected.Key, diagnostic.Key);
        Assert.Equal(expected.RawRow, diagnostic.RawRow);
        Assert.Contains($"properties[{expected.PropertyIndex}]", diagnostic.Message, StringComparison.Ordinal);
        Assert.Contains(expected.Key, diagnostic.Message, StringComparison.Ordinal);
        Assert.Null(diagnostic.Stage);
        Assert.Null(diagnostic.Side);
        Assert.Null(diagnostic.Exception);
    }

    internal static void AssertDiagnostic(
        LedgeGrabDiagnostic diagnostic,
        LedgeGrabDiagnosticKind expectedKind,
        int expectedIndex,
        string expectedKey,
        string expectedRawRow)
    {
        AssertDiagnostic(diagnostic, Expect(expectedKind, expectedIndex, expectedKey, expectedRawRow));
    }

    internal static LedgeGrabDiagnostic AssertSingleError(
        LedgeGrabDecision decision,
        LedgeGrabDiagnosticKind expectedKind,
        int expectedIndex,
        string expectedKey,
        string expectedRawRow)
    {
        Assert.Equal(LedgeGrabDecisionStatus.Rejected, decision.Status);
        Assert.Null(decision.Plan);
        LedgeGrabDiagnostic diagnostic = Assert.Single(decision.Diagnostics);
        AssertDiagnostic(diagnostic, expectedKind, expectedIndex, expectedKey, expectedRawRow);
        return diagnostic;
    }

    internal static void AssertAllErrorsLocated(LedgeGrabDecision decision, string?[] raw)
    {
        Assert.Equal(LedgeGrabDecisionStatus.Rejected, decision.Status);
        Assert.Null(decision.Plan);
        Assert.NotEmpty(decision.Diagnostics);
        foreach (LedgeGrabDiagnostic diagnostic in decision.Diagnostics)
        {
            Assert.Equal(PropertiesDiagnosticSeverity.Error, diagnostic.Severity);
            Assert.InRange(diagnostic.PropertyIndex, 0, raw.Length - 1);
            Assert.False(string.IsNullOrEmpty(diagnostic.Key));
            Assert.Equal(raw[diagnostic.PropertyIndex] ?? string.Empty, diagnostic.RawRow);
            Assert.Contains($"properties[{diagnostic.PropertyIndex}]", diagnostic.Message, StringComparison.Ordinal);
            Assert.Contains(diagnostic.Key!, diagnostic.Message, StringComparison.Ordinal);
            Assert.Null(diagnostic.Stage);
            Assert.Null(diagnostic.Side);
            Assert.Null(diagnostic.Exception);
        }
    }

    internal static void AssertTuningApplied(LedgeGrabSidePlan side, string key, float value)
    {
        GrabTuningKey metadata = Key(key);
        float defaultAnchorX = side.Side == LedgeGrabSide.Left ? 0.15625f : -0.15625f;
        switch (metadata.Component)
        {
            case GrabTuningComponent.SizeX:
                Assert.Equal(value, side.SizeX);
                Assert.Equal(1f, side.SizeY);
                break;
            case GrabTuningComponent.SizeY:
                Assert.Equal(1f, side.SizeX);
                Assert.Equal(value, side.SizeY);
                break;
            case GrabTuningComponent.OffsetX:
                Assert.Equal(value, side.OffsetX);
                Assert.Equal(-0.5f, side.OffsetY);
                break;
            case GrabTuningComponent.OffsetY:
                Assert.Equal(0f, side.OffsetX);
                Assert.Equal(value, side.OffsetY);
                break;
            case GrabTuningComponent.AnchorX:
                Assert.Equal(value, side.AnchorX);
                Assert.Equal(-2.09375f, side.AnchorY);
                break;
            case GrabTuningComponent.AnchorY:
                Assert.Equal(defaultAnchorX, side.AnchorX);
                Assert.Equal(value, side.AnchorY);
                break;
            default:
                throw new InvalidOperationException("Unexpected ledge-grab tuning component: " + metadata.Component);
        }
    }

    internal static void AssertMentionsValue(LedgeGrabDiagnostic diagnostic, string value)
    {
        Assert.Contains(value, diagnostic.Message, StringComparison.Ordinal);
    }

    internal static void AssertMentionsValue(PropertiesDiagnostic diagnostic, string value)
    {
        Assert.Contains(value, diagnostic.Message, StringComparison.Ordinal);
    }

    internal static void AssertMentionsUnselectedSide(LedgeGrabDiagnostic diagnostic)
    {
        Assert.Contains("does not enable", diagnostic.Message, StringComparison.Ordinal);
    }

    internal static void AssertMentionsMissingSelector(LedgeGrabDiagnostic diagnostic)
    {
        Assert.Contains("without a 'ledge_grab' selector", diagnostic.Message, StringComparison.Ordinal);
    }

    public static IEnumerable<object[]> AllTuningKeyCases()
    {
        foreach (GrabTuningKey key in AllKeyMetadata)
        {
            yield return new object[] { key.Name };
        }
    }

    public static IEnumerable<object[]> EmptyTuningKeyCases()
    {
        foreach (GrabTuningKey key in AllKeyMetadata)
        {
            foreach (string selector in SupportedSelectors)
            {
                yield return new object[] { key.Name, selector };
            }
        }
    }

    public static IEnumerable<object[]> SelectedInvalidNumberCases()
    {
        foreach (GrabTuningKey key in AllKeyMetadata)
        {
            string[] selectors = [key.SideName, "both"];
            string[] badValues = key.IsAnchor
                ? ["abc", "NaN", "Infinity", "1e40"]
                : key.IsSize
                    ? ["abc", "0", "-1", "NaN", "Infinity"]
                    : ["abc", "NaN", "-Infinity", "1e40"];
            foreach (string selector in selectors)
            {
                foreach (string badValue in badValues)
                {
                    yield return new object[] { key.Name, selector, badValue };
                }
            }
        }
    }

    public static IEnumerable<object[]> SelectedValidTuningCases()
    {
        foreach (GrabTuningKey key in AllKeyMetadata)
        {
            foreach (string selector in new[] { key.SideName, "both" })
            {
                yield return new object[] { key.Name, selector };
            }
        }
    }

    public static IEnumerable<object[]> RepresentativeInvalidNumberCases()
    {
        foreach (GrabTuningKey key in AllKeyMetadata)
        {
            yield return new object[] { key.Name, key.SideName };
            yield return new object[] { key.Name, "both" };
        }
    }

    public static IEnumerable<object[]> WrongSideTuningKeyCases()
    {
        foreach (GrabTuningKey key in AllKeyMetadata)
        {
            yield return new object[] { key.Name, key.OppositeSideName, "2" };
            yield return new object[] { key.Name, key.OppositeSideName, "abc" };
        }
    }

    public static IEnumerable<object[]> TuningKeysWithoutSelectorCases()
    {
        foreach (GrabTuningKey key in AllKeyMetadata)
        {
            yield return new object[] { key.Name, "2" };
            yield return new object[] { key.Name, "abc" };
        }
    }

    public static IEnumerable<object[]> InvalidSelectorWithTuningKeyCases()
    {
        foreach (string value in InvalidSelectorValues)
        {
            foreach (GrabTuningKey key in AllKeyMetadata)
            {
                yield return new object[] { value, key.Name };
            }
        }
    }

    public static IEnumerable<object[]> DuplicateSelectedTuningKeyCases()
    {
        foreach (GrabTuningKey key in AllKeyMetadata)
        {
            foreach (string selector in new[] { key.SideName, "both" })
            {
                yield return new object[] { key.Name, selector };
            }
        }
    }

    public static IEnumerable<object[]> ReservedMalformedRowCases()
    {
        (string Row, string Token)[] rows =
        [
            ("ledge_grab", "ledge_grab"),
            ("ledge_grab 2", "ledge_grab"),
            ("LEDGE_GRAB 2", "LEDGE_GRAB"),
            ("ledge_grab_", "ledge_grab_"),
            ("ledge_grab_extra", "ledge_grab_extra"),
            ("ledge_grab_extra 3", "ledge_grab_extra"),
            ("  LeDgE_gRaB_Extra 123  ", "LeDgE_gRaB_Extra"),
            ("\tledge_grab\tleft", "ledge_grab"),
            ("ledge_grab_typo 2", "ledge_grab_typo"),
            ("ledge_grab_left_size_x 2", "ledge_grab_left_size_x"),
            ("LEDGE_GRAB_RIGHT_ANCHOR_Y -1", "LEDGE_GRAB_RIGHT_ANCHOR_Y"),
        ];
        foreach ((string row, string token) in rows)
        {
            foreach (string selector in SupportedSelectors)
            {
                yield return new object[] { selector, row, token };
            }
        }
    }

    public static IEnumerable<object[]> UnrelatedMalformedRowCases()
    {
        (string? Row, PropertiesDiagnosticKind Kind, PropertiesDiagnosticSeverity Severity)[] rows =
        [
            ("not a property", PropertiesDiagnosticKind.MissingSeparator, PropertiesDiagnosticSeverity.Error),
            ("garbage without equals", PropertiesDiagnosticKind.MissingSeparator, PropertiesDiagnosticSeverity.Error),
            ("ledge_grabfoo 2", PropertiesDiagnosticKind.MissingSeparator, PropertiesDiagnosticSeverity.Error),
            ("ledge_grab-extra 2", PropertiesDiagnosticKind.MissingSeparator, PropertiesDiagnosticSeverity.Error),
            ("ledge_grab.extra 2", PropertiesDiagnosticKind.MissingSeparator, PropertiesDiagnosticSeverity.Error),
            ("ledge_gr\u0430b 2", PropertiesDiagnosticKind.MissingSeparator, PropertiesDiagnosticSeverity.Error),
            ("ledge_gr\u0430b_extra 2", PropertiesDiagnosticKind.MissingSeparator, PropertiesDiagnosticSeverity.Error),
            (" = orphan value", PropertiesDiagnosticKind.EmptyName, PropertiesDiagnosticSeverity.Error),
            ("   = orphan value", PropertiesDiagnosticKind.EmptyName, PropertiesDiagnosticSeverity.Error),
            ("empty_name =", PropertiesDiagnosticKind.EmptyValue, PropertiesDiagnosticSeverity.Warning),
            ("LEDGE_GRAB_TYPO =", PropertiesDiagnosticKind.EmptyValue, PropertiesDiagnosticSeverity.Warning),
            (null, PropertiesDiagnosticKind.NullElement, PropertiesDiagnosticSeverity.Error),
        ];
        foreach ((string? row, PropertiesDiagnosticKind kind, PropertiesDiagnosticSeverity severity) in rows)
        {
            foreach (string selector in SupportedSelectors)
            {
                yield return new object[] { selector, row!, kind, severity };
            }
        }
    }

    public static IEnumerable<object[]> UnknownGrabLookingRowCases()
    {
        (string Row, string Name, string Value)[] rows =
        [
            ("ledge_grab_typo = 2", "ledge_grab_typo", "2"),
            ("ledge_grab_extra = 2", "ledge_grab_extra", "2"),
            ("ledge_grab_ = 2", "ledge_grab_", "2"),
            ("ledge_grab_left_siz_x = 2", "ledge_grab_left_siz_x", "2"),
            ("ledge_grab_left_size_x_extra = 2", "ledge_grab_left_size_x_extra", "2"),
            ("ledge_grab_left_size = 2", "ledge_grab_left_size", "2"),
            ("ledge_grab_right_ = 2", "ledge_grab_right_", "2"),
            ("ledge_grab_both_size_x = 2", "ledge_grab_both_size_x", "2"),
            ("ledge_grba = left", "ledge_grba", "left"),
            ("ledge_gr\u0430b = right", "ledge_gr\u0430b", "right"),
            ("ledge_grab_typo = abc", "ledge_grab_typo", "abc"),
            ("ledge_grab_left_anchor_x_extra = -1", "ledge_grab_left_anchor_x_extra", "-1"),
        ];
        foreach ((string row, string name, string value) in rows)
        {
            foreach (string selector in SupportedSelectors)
            {
                yield return new object[] { selector, row, name, value };
            }
        }
    }

    public static IEnumerable<object[]> UnknownEmptyGrabLookingRowCases()
    {
        (string Row, string Name)[] rows =
        [
            ("  ledge_grab_typo =   ", "ledge_grab_typo"),
            ("LEDGE_GRAB_LEFT_SIZE_X_EXTRA =   ", "LEDGE_GRAB_LEFT_SIZE_X_EXTRA"),
        ];
        foreach ((string row, string name) in rows)
        {
            foreach (string selector in SupportedSelectors)
            {
                yield return new object[] { selector, row, name };
            }
        }
    }

    private static Dictionary<string, GrabTuningKey> CreateKeyMetadataByName()
    {
        Dictionary<string, GrabTuningKey> result = new(StringComparer.Ordinal);
        foreach (GrabTuningKey key in AllKeyMetadata)
        {
            result.Add(key.Name, key);
        }

        return result;
    }
}
