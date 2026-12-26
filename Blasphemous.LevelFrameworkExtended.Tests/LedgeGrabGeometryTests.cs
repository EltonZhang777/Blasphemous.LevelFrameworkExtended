using Blasphemous.LevelFrameworkExtended.ObjectModifiers.LedgeGrab;
using Blasphemous.LevelFrameworkExtended.ObjectModifiers.Properties;
using System;
using System.Globalization;
using System.Linq;
using Xunit;

namespace Blasphemous.LevelFrameworkExtended.LedgeGrabGeometryTests;

/// <summary>
/// Pure configuration tests for per-side grab-detection geometry. Expected anchors are worked
/// examples of the confirmed float formula, not values recomputed from the production plan.
/// </summary>
public class LedgeGrabGeometryTests
{
    private static LedgeGrabDecision Decide(string?[] raw)
    {
        return LedgeGrabConfiguration.Decide(raw, PropertiesParser.Parse(raw));
    }

    private static void AssertSide(
        LedgeGrabSidePlan side,
        LedgeGrabSide expectedSide,
        float sizeX,
        float sizeY,
        float offsetX,
        float offsetY,
        float anchorX,
        float anchorY)
    {
        Assert.Equal(expectedSide, side.Side);
        Assert.Equal(sizeX, side.SizeX);
        Assert.Equal(sizeY, side.SizeY);
        Assert.Equal(offsetX, side.OffsetX);
        Assert.Equal(offsetY, side.OffsetY);
        Assert.Equal(anchorX, side.AnchorX);
        Assert.Equal(anchorY, side.AnchorY);
    }

    private static LedgeGrabDecision AssertSingleSide(
        string?[] raw,
        LedgeGrabSide expectedSide,
        float sizeX,
        float sizeY,
        float offsetX,
        float offsetY,
        float anchorX,
        float anchorY)
    {
        LedgeGrabDecision decision = Decide(raw);

        Assert.Equal(LedgeGrabDecisionStatus.Planned, decision.Status);
        Assert.Empty(decision.Diagnostics);
        Assert.NotNull(decision.Plan);
        LedgeGrabSidePlan side = Assert.Single(decision.Plan!.Sides);
        AssertSide(side, expectedSide, sizeX, sizeY, offsetX, offsetY, anchorX, anchorY);
        return decision;
    }

    private static LedgeGrabDiagnostic AssertSingleRejectedIssue(
        LedgeGrabDecision decision,
        LedgeGrabDiagnosticKind expectedKind,
        int expectedIndex,
        string expectedKey,
        string expectedRawRow)
    {
        Assert.Equal(LedgeGrabDecisionStatus.Rejected, decision.Status);
        Assert.Null(decision.Plan);
        LedgeGrabDiagnostic issue = Assert.Single(decision.Diagnostics);
        Assert.Equal(expectedKind, issue.Kind);
        Assert.Equal(expectedIndex, issue.PropertyIndex);
        Assert.Equal(expectedKey, issue.Key);
        Assert.Equal(expectedRawRow, issue.RawRow);
        Assert.Equal(PropertiesDiagnosticSeverity.Error, issue.Severity);
        return issue;
    }

    [Fact]
    public void LeftSizeAndOffsetOverridesProduceEffectiveBoxAndDerivedAnchors()
    {
        LedgeGrabDecision decision = AssertSingleSide(
            [
                "ledge_grab = left",
                "ledge_grab_left_size_x = 2",
                "ledge_grab_left_size_y = 4",
                "ledge_grab_left_offset_x = 1",
                "ledge_grab_left_offset_y = -2",
            ],
            LedgeGrabSide.Left,
            2f,
            4f,
            1f,
            -2f,
            1.3125f,
            -8.375f);

        Assert.Empty(decision.PlatformProperties.Entries);
    }

    [Fact]
    public void RightSizeAndOffsetOverridesUseTheRightSignAndIndependentValues()
    {
        LedgeGrabDecision decision = AssertSingleSide(
            [
                "ledge_grab = right",
                "ledge_grab_right_size_x = 4",
                "ledge_grab_right_size_y = 2",
                "ledge_grab_right_offset_x = -3",
                "ledge_grab_right_offset_y = 1.5",
            ],
            LedgeGrabSide.Right,
            4f,
            2f,
            -3f,
            1.5f,
            -3.625f,
            -1.6875f);

        Assert.Empty(decision.PlatformProperties.Entries);
        Assert.DoesNotContain(decision.Plan!.Sides, side => side.Side == LedgeGrabSide.Left);
    }

    [Fact]
    public void BothSidesKeepSeparateOverridesAndDefaultsForOmittedComponents()
    {
        LedgeGrabDecision decision = Decide(
            [
                "ledge_grab = both",
                "ledge_grab_left_size_x = 2",
                "ledge_grab_left_offset_y = 1.25",
                "ledge_grab_right_size_y = 4",
                "ledge_grab_right_offset_x = -0.5",
            ]);

        Assert.Equal(LedgeGrabDecisionStatus.Planned, decision.Status);
        Assert.Empty(decision.Diagnostics);
        Assert.NotNull(decision.Plan);
        Assert.Empty(decision.PlatformProperties.Entries);
        Assert.Equal(2, decision.Plan!.Sides.Count);
        LedgeGrabSidePlan left = decision.Plan.Sides[0];
        LedgeGrabSidePlan right = decision.Plan.Sides[1];
        Assert.NotSame(left, right);
        AssertSide(left, LedgeGrabSide.Left, 2f, 1f, 0f, 1.25f, 0.3125f, -0.34375f);
        AssertSide(right, LedgeGrabSide.Right, 1f, 4f, -0.5f, -0.5f, -0.65625f, -6.875f);
    }

    [Fact]
    public void SizeOnlyOverridesChangeTheCorrespondingDeviationAndKeepDefaultOffset()
    {
        AssertSingleSide(
            [
                "ledge_grab = left",
                "ledge_grab_left_size_x = 4",
                "ledge_grab_left_size_y = 2",
            ],
            LedgeGrabSide.Left,
            4f,
            2f,
            0f,
            -0.5f,
            0.625f,
            -3.6875f);
    }

    [Fact]
    public void OffsetOnlyOverridesTranslateTheAnchorWithoutChangingDefaultSize()
    {
        AssertSingleSide(
            [
                "ledge_grab = left",
                "ledge_grab_left_offset_x = 0.5",
                "ledge_grab_left_offset_y = 1.25",
            ],
            LedgeGrabSide.Left,
            1f,
            1f,
            0.5f,
            1.25f,
            0.65625f,
            -0.34375f);
    }

    [Fact]
    public void FiniteOffsetsMayBeNegativeZeroOrPositiveForEitherSide()
    {
        AssertSingleSide(
            ["ledge_grab = left", "ledge_grab_left_offset_x = 0", "ledge_grab_left_offset_y = 0"],
            LedgeGrabSide.Left,
            1f,
            1f,
            0f,
            0f,
            0.15625f,
            -1.59375f);
        AssertSingleSide(
            ["ledge_grab = left", "ledge_grab_left_offset_x = -1", "ledge_grab_left_offset_y = -2"],
            LedgeGrabSide.Left,
            1f,
            1f,
            -1f,
            -2f,
            -0.84375f,
            -3.59375f);
        AssertSingleSide(
            ["ledge_grab = left", "ledge_grab_left_offset_x = 0.5", "ledge_grab_left_offset_y = 2"],
            LedgeGrabSide.Left,
            1f,
            1f,
            0.5f,
            2f,
            0.65625f,
            0.40625f);
        AssertSingleSide(
            ["ledge_grab = right", "ledge_grab_right_offset_x = -1.25", "ledge_grab_right_offset_y = -2.5"],
            LedgeGrabSide.Right,
            1f,
            1f,
            -1.25f,
            -2.5f,
            -1.40625f,
            -4.09375f);
        AssertSingleSide(
            ["ledge_grab = right", "ledge_grab_right_offset_x = 0", "ledge_grab_right_offset_y = 0"],
            LedgeGrabSide.Right,
            1f,
            1f,
            0f,
            0f,
            -0.15625f,
            -1.59375f);
        AssertSingleSide(
            ["ledge_grab = right", "ledge_grab_right_offset_x = 2", "ledge_grab_right_offset_y = 2"],
            LedgeGrabSide.Right,
            1f,
            1f,
            2f,
            2f,
            1.84375f,
            0.40625f);
    }

    [Fact]
    public void PerComponentFallbackKeepsOmittedSiblingsAtTheirIndependentDefaults()
    {
        AssertSingleSide(
            ["ledge_grab = left", "ledge_grab_left_size_x = 2"],
            LedgeGrabSide.Left,
            2f,
            1f,
            0f,
            -0.5f,
            0.3125f,
            -2.09375f);
        AssertSingleSide(
            ["ledge_grab = left", "ledge_grab_left_size_y = 3"],
            LedgeGrabSide.Left,
            1f,
            3f,
            0f,
            -0.5f,
            0.15625f,
            -5.28125f);
        AssertSingleSide(
            ["ledge_grab = left", "ledge_grab_left_offset_x = 0.5"],
            LedgeGrabSide.Left,
            1f,
            1f,
            0.5f,
            -0.5f,
            0.65625f,
            -2.09375f);
        AssertSingleSide(
            ["ledge_grab = left", "ledge_grab_left_offset_y = 1.5"],
            LedgeGrabSide.Left,
            1f,
            1f,
            0f,
            1.5f,
            0.15625f,
            -0.09375f);
        AssertSingleSide(
            ["ledge_grab = left", "ledge_grab_left_size_x = 2", "ledge_grab_left_offset_y = 1.5"],
            LedgeGrabSide.Left,
            2f,
            1f,
            0f,
            1.5f,
            0.3125f,
            -0.09375f);
    }

    [Fact]
    public void GeometryKeysMatchAsciiWithoutRegardToCase()
    {
        AssertSingleSide(
            [
                "  LEDGE_GRAB = LEFT ",
                "LeDgE_gRaB_LeFt_SiZe_X = 2",
                "LEDGE_GRAB_LEFT_OFFSET_Y = 1.5",
            ],
            LedgeGrabSide.Left,
            2f,
            1f,
            0f,
            1.5f,
            0.3125f,
            -0.09375f);
        AssertSingleSide(
            [
                "ledge_grab = RiGhT",
                "LEDGE_GRAB_RIGHT_SIZE_Y = 2",
                "ledge_grab_right_offset_X = -0.5",
            ],
            LedgeGrabSide.Right,
            1f,
            2f,
            -0.5f,
            -0.5f,
            -0.65625f,
            -3.6875f);
    }

    [Fact]
    public void GeometryKeysDoNotFoldNonAsciiLookalikes()
    {
        const string lookalikeKey = "ledge_grab_left_s\u0131ze_x";
        LedgeGrabDecision decision = Decide(
            [
                "ledge_grab = left",
                lookalikeKey + " = 2",
                "x_boundary = outer",
            ]);

        Assert.Equal(LedgeGrabDecisionStatus.Planned, decision.Status);
        Assert.Empty(decision.Diagnostics);
        LedgeGrabSidePlan side = Assert.Single(decision.Plan!.Sides);
        AssertSide(side, LedgeGrabSide.Left, 1f, 1f, 0f, -0.5f, 0.15625f, -2.09375f);
        Assert.Equal(
            new[] { lookalikeKey, "x_boundary" },
            decision.PlatformProperties.Entries.Select(entry => entry.Name));
        Assert.Equal(new[] { "2", "outer" }, decision.PlatformProperties.Entries.Select(entry => entry.Value));
        PropertiesBindResult<FillableProperties> bound =
            PropertiesBinder.Bind<FillableProperties>(decision.PlatformProperties);
        Assert.NotNull(bound.Value);
        Assert.Contains(bound.Diagnostics, diagnostic => diagnostic.Kind == PropertiesDiagnosticKind.UnknownKey
            && diagnostic.Name == lookalikeKey);
    }

    [Fact]
    public void InvariantCultureParsesDecimalExponentAndSignValues()
    {
        CultureInfo previous = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("de-DE");

            AssertSingleSide(
                [
                    "ledge_grab = right",
                    "ledge_grab_right_size_x = 2.5",
                    "ledge_grab_right_offset_x = -1.5e0",
                    "ledge_grab_right_offset_y = +0.25",
                ],
                LedgeGrabSide.Right,
                2.5f,
                1f,
                -1.5f,
                0.25f,
                -1.890625f,
                -1.34375f);
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
        }
    }

    [Theory]
    [InlineData("left", "ledge_grab_left_size_x = 0", "ledge_grab_left_size_x")]
    [InlineData("left", "ledge_grab_left_size_x = -1", "ledge_grab_left_size_x")]
    [InlineData("left", "ledge_grab_left_size_x = -0", "ledge_grab_left_size_x")]
    [InlineData("left", "ledge_grab_left_size_y = 0.0", "ledge_grab_left_size_y")]
    [InlineData("left", "ledge_grab_left_size_y = -0.5", "ledge_grab_left_size_y")]
    [InlineData("right", "ledge_grab_right_size_x = 0", "ledge_grab_right_size_x")]
    [InlineData("right", "ledge_grab_right_size_y = -2", "ledge_grab_right_size_y")]
    [InlineData("both", "ledge_grab_right_size_y = 0", "ledge_grab_right_size_y")]
    public void NonPositiveSizeOnASelectedSideRejectsTheWholeGrabCapability(
        string selection,
        string geometryRow,
        string key)
    {
        string?[] raw =
        [
            $"ledge_grab = {selection}",
            "object_method = single",
            geometryRow,
            "x_boundary = outer",
        ];

        LedgeGrabDecision decision = Decide(raw);
        LedgeGrabDiagnostic issue = AssertSingleRejectedIssue(
            decision,
            LedgeGrabDiagnosticKind.InvalidGeometryValue,
            2,
            key,
            geometryRow);

        Assert.Contains("greater than zero", issue.Message);
        Assert.Contains("no ledge grab was installed", issue.Message);
        Assert.Equal(
            new[] { "object_method", "x_boundary" },
            decision.PlatformProperties.Entries.Select(entry => entry.Name));
        Assert.Equal(new[] { 1, 3 }, decision.PlatformProperties.Entries.Select(entry => entry.Index));
    }

    [Theory]
    [InlineData("left", "ledge_grab_left_size_x = NaN", "ledge_grab_left_size_x")]
    [InlineData("left", "ledge_grab_left_size_x = Infinity", "ledge_grab_left_size_x")]
    [InlineData("left", "ledge_grab_left_size_x = -Infinity", "ledge_grab_left_size_x")]
    [InlineData("left", "ledge_grab_left_size_y = 1e40", "ledge_grab_left_size_y")]
    [InlineData("left", "ledge_grab_left_offset_x = NaN", "ledge_grab_left_offset_x")]
    [InlineData("left", "ledge_grab_left_offset_y = Infinity", "ledge_grab_left_offset_y")]
    [InlineData("right", "ledge_grab_right_offset_y = -Infinity", "ledge_grab_right_offset_y")]
    [InlineData("both", "ledge_grab_right_offset_x = Infinity", "ledge_grab_right_offset_x")]
    public void NonFiniteOrOverflowingGeometryValuesAreRejected(
        string selection,
        string geometryRow,
        string key)
    {
        string?[] raw =
        [
            $"ledge_grab = {selection}",
            geometryRow,
            "object_method = single",
        ];

        LedgeGrabDecision decision = Decide(raw);
        LedgeGrabDiagnostic issue = AssertSingleRejectedIssue(
            decision,
            LedgeGrabDiagnosticKind.InvalidGeometryValue,
            1,
            key,
            geometryRow);

        Assert.Contains("finite", issue.Message);
        Assert.Equal(
            new[] { "object_method" },
            decision.PlatformProperties.Entries.Select(entry => entry.Name));
        Assert.Equal(new[] { 2 }, decision.PlatformProperties.Entries.Select(entry => entry.Index));
    }

    [Theory]
    [InlineData("left", "ledge_grab_left_size_x = abc", "ledge_grab_left_size_x")]
    [InlineData("left", "ledge_grab_left_size_x = 1,5", "ledge_grab_left_size_x")]
    [InlineData("left", "ledge_grab_left_size_y = 2f", "ledge_grab_left_size_y")]
    [InlineData("left", "ledge_grab_left_offset_x = 0x10", "ledge_grab_left_offset_x")]
    [InlineData("left", "ledge_grab_left_offset_y = 1 2", "ledge_grab_left_offset_y")]
    [InlineData("right", "ledge_grab_right_offset_x = .", "ledge_grab_right_offset_x")]
    [InlineData("right", "ledge_grab_right_offset_y = 1e", "ledge_grab_right_offset_y")]
    [InlineData("both", "ledge_grab_left_offset_x = +", "ledge_grab_left_offset_x")]
    public void BadNumericTextForGeometryIsRejectedNotSilentlyIgnored(
        string selection,
        string geometryRow,
        string key)
    {
        string?[] raw =
        [
            $"ledge_grab = {selection}",
            geometryRow,
            "object_method = single",
        ];

        LedgeGrabDecision decision = Decide(raw);
        LedgeGrabDiagnostic issue = AssertSingleRejectedIssue(
            decision,
            LedgeGrabDiagnosticKind.InvalidGeometryValue,
            1,
            key,
            geometryRow);

        Assert.Contains("finite", issue.Message);
        Assert.Equal(
            new[] { "object_method" },
            decision.PlatformProperties.Entries.Select(entry => entry.Name));
    }

    [Fact]
    public void ValidGeometryBesideAnInvalidGeometryStillRejectsEverything()
    {
        string?[] raw =
        [
            "object_method = single",
            "ledge_grab = both",
            "ledge_grab_left_size_x = 2.5",
            "ledge_grab_left_size_y = 0",
            "ledge_grab_right_offset_x = 0.25",
            "ledge_grab_right_offset_y = -1",
            "x_boundary = outer",
        ];

        LedgeGrabDecision decision = Decide(raw);
        LedgeGrabDiagnostic issue = AssertSingleRejectedIssue(
            decision,
            LedgeGrabDiagnosticKind.InvalidGeometryValue,
            3,
            "ledge_grab_left_size_y",
            raw[3]!);

        Assert.Contains("greater than zero", issue.Message);
        Assert.Equal(
            new[] { "object_method", "x_boundary" },
            decision.PlatformProperties.Entries.Select(entry => entry.Name));
        Assert.Equal(new[] { 0, 6 }, decision.PlatformProperties.Entries.Select(entry => entry.Index));
        PropertiesBindResult<FillableProperties> bound =
            PropertiesBinder.Bind<FillableProperties>(decision.PlatformProperties);
        Assert.NotNull(bound.Value);
        Assert.DoesNotContain(
            bound.Diagnostics,
            diagnostic => diagnostic.Name != null
                && diagnostic.Name.StartsWith("ledge_grab", StringComparison.OrdinalIgnoreCase));
    }

    [Theory]
    [InlineData("left", "ledge_grab_left_size_x =", "ledge_grab_left_size_x")]
    [InlineData("right", "  LEDGE_GRAB_RIGHT_OFFSET_Y =   ", "LEDGE_GRAB_RIGHT_OFFSET_Y")]
    [InlineData("both", "ledge_grab_left_offset_x = ", "ledge_grab_left_offset_x")]
    public void EmptyGeometryValueIsRejectedByTheGrabConsumer(
        string selection,
        string geometryRow,
        string key)
    {
        string?[] raw =
        [
            $"ledge_grab = {selection}",
            geometryRow,
            "object_method = single",
        ];

        LedgeGrabDecision decision = Decide(raw);
        LedgeGrabDiagnostic issue = AssertSingleRejectedIssue(
            decision,
            LedgeGrabDiagnosticKind.EmptyGeometryValue,
            1,
            key,
            geometryRow);

        Assert.Contains("empty", issue.Message);
        Assert.Equal(
            new[] { "object_method" },
            decision.PlatformProperties.Entries.Select(entry => entry.Name));
        Assert.Equal(new[] { 2 }, decision.PlatformProperties.Entries.Select(entry => entry.Index));
    }

    [Fact]
    public void DuplicateGeometryKeyIsRejectedOnceByTheGrabConsumer()
    {
        string?[] raw =
        [
            "ledge_grab = left",
            "ledge_grab_left_size_x = 2",
            "object_method = single",
            "LEDGE_GRAB_LEFT_SIZE_X = 3",
            "x_boundary = outer",
        ];

        LedgeGrabDecision decision = Decide(raw);
        LedgeGrabDiagnostic issue = AssertSingleRejectedIssue(
            decision,
            LedgeGrabDiagnosticKind.DuplicateGeometryKey,
            3,
            "LEDGE_GRAB_LEFT_SIZE_X",
            raw[3]!);

        Assert.Contains("more than once", issue.Message);
        Assert.Equal(
            new[] { "object_method", "x_boundary" },
            decision.PlatformProperties.Entries.Select(entry => entry.Name));
        Assert.Equal(new[] { 2, 4 }, decision.PlatformProperties.Entries.Select(entry => entry.Index));
        PropertiesBindResult<FillableProperties> bound =
            PropertiesBinder.Bind<FillableProperties>(decision.PlatformProperties);
        Assert.NotNull(bound.Value);
        Assert.DoesNotContain(
            bound.Diagnostics,
            diagnostic => diagnostic.Name != null
                && diagnostic.Name.StartsWith("ledge_grab", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void InvariantCultureDoesNotAcceptCommaDecimalValues()
    {
        CultureInfo previous = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("de-DE");
            string?[] raw =
            [
                "ledge_grab = right",
                "ledge_grab_right_offset_x = 2,5",
                "object_method = single",
            ];

            LedgeGrabDecision decision = Decide(raw);
            LedgeGrabDiagnostic issue = AssertSingleRejectedIssue(
                decision,
                LedgeGrabDiagnosticKind.InvalidGeometryValue,
                1,
                "ledge_grab_right_offset_x",
                raw[1]!);

            Assert.Contains("finite", issue.Message);
            Assert.Equal(
                new[] { "object_method" },
                decision.PlatformProperties.Entries.Select(entry => entry.Name));
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
        }
    }

    [Theory]
    [InlineData("left", "ledge_grab_right_size_x = 2", "ledge_grab_right_size_x")]
    [InlineData("right", "ledge_grab_left_size_x = 2", "ledge_grab_left_size_x")]
    [InlineData("left", "ledge_grab_right_offset_y = -1", "ledge_grab_right_offset_y")]
    [InlineData("right", "ledge_grab_left_offset_y = 1", "ledge_grab_left_offset_y")]
    [InlineData("LeFt", "LEDGE_GRAB_RIGHT_SIZE_Y = 4", "LEDGE_GRAB_RIGHT_SIZE_Y")]
    [InlineData("RiGhT", "ledge_grab_left_offset_x = 0.5", "ledge_grab_left_offset_x")]
    [InlineData("left", "ledge_grab_right_size_x = -1", "ledge_grab_right_size_x")]
    [InlineData("left", "ledge_grab_right_size_x = NaN", "ledge_grab_right_size_x")]
    [InlineData("right", "ledge_grab_left_size_y = 0", "ledge_grab_left_size_y")]
    public void GeometryForASideNotEnabledByTheSelectorIsRejectedAndNeverApplied(
        string selection,
        string geometryRow,
        string key)
    {
        string?[] raw =
        [
            $"ledge_grab = {selection}",
            geometryRow,
            "object_method = single",
            "x_boundary = outer",
        ];

        LedgeGrabDecision decision = Decide(raw);
        LedgeGrabDiagnostic issue = AssertSingleRejectedIssue(
            decision,
            LedgeGrabDiagnosticKind.GeometryForUnselectedSide,
            1,
            key,
            geometryRow);

        Assert.Contains("does not enable", issue.Message);
        Assert.Equal(
            new[] { "object_method", "x_boundary" },
            decision.PlatformProperties.Entries.Select(entry => entry.Name));
        Assert.Equal(new[] { 2, 3 }, decision.PlatformProperties.Entries.Select(entry => entry.Index));
        PropertiesBindResult<FillableProperties> bound =
            PropertiesBinder.Bind<FillableProperties>(decision.PlatformProperties);
        Assert.NotNull(bound.Value);
        Assert.DoesNotContain(
            bound.Diagnostics,
            diagnostic => diagnostic.Name != null
                && diagnostic.Name.StartsWith("ledge_grab", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void WrongSideGeometryRejectsTheWholePlanEvenWhenTheSelectedSideIsAlsoConfigured()
    {
        string?[] raw =
        [
            "ledge_grab = left",
            "ledge_grab_left_size_x = 2",
            "object_method = single",
            "ledge_grab_right_size_x = 4",
            "x_boundary = outer",
        ];

        LedgeGrabDecision decision = Decide(raw);
        AssertSingleRejectedIssue(
            decision,
            LedgeGrabDiagnosticKind.GeometryForUnselectedSide,
            3,
            "ledge_grab_right_size_x",
            raw[3]!);

        Assert.Equal(
            new[] { "object_method", "x_boundary" },
            decision.PlatformProperties.Entries.Select(entry => entry.Name));
        Assert.Equal(new[] { 2, 4 }, decision.PlatformProperties.Entries.Select(entry => entry.Index));
    }

    [Theory]
    [InlineData("ledge_grab_left_size_x = 2", "ledge_grab_left_size_x")]
    [InlineData("LEDGE_GRAB_RIGHT_OFFSET_Y = -1", "LEDGE_GRAB_RIGHT_OFFSET_Y")]
    [InlineData("ledge_grab_left_size_y = 0", "ledge_grab_left_size_y")]
    [InlineData("  ledge_grab_right_offset_x = abc  ", "ledge_grab_right_offset_x")]
    public void GeometryWithoutSelectorIsRejectedAndPartitionedFromThePlatformBinder(
        string geometryRow,
        string key)
    {
        string?[] raw = [geometryRow, "object_method = single", "x_boundary = outer"];

        LedgeGrabDecision decision = Decide(raw);
        LedgeGrabDiagnostic issue = AssertSingleRejectedIssue(
            decision,
            LedgeGrabDiagnosticKind.GeometryWithoutSelector,
            0,
            key,
            geometryRow);

        Assert.Contains("without a 'ledge_grab' selector", issue.Message);
        Assert.Equal(
            new[] { "object_method", "x_boundary" },
            decision.PlatformProperties.Entries.Select(entry => entry.Name));
        Assert.Equal(new[] { 1, 2 }, decision.PlatformProperties.Entries.Select(entry => entry.Index));
        PropertiesBindResult<FillableProperties> bound =
            PropertiesBinder.Bind<FillableProperties>(decision.PlatformProperties);
        Assert.NotNull(bound.Value);
        Assert.DoesNotContain(
            bound.Diagnostics,
            diagnostic => diagnostic.Name != null
                && diagnostic.Name.StartsWith("ledge_grab", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void RecognizedGeometryWithoutSelectorIsPartitionedWhileUnknownGrabLookingKeysStayWithBinder()
    {
        string?[] raw =
        [
            "ledge_grab_left_size_x = 2",
            "ledge_grab_typo = 3",
            "object_method = single",
        ];

        LedgeGrabDecision decision = Decide(raw);
        LedgeGrabDiagnostic issue = AssertSingleRejectedIssue(
            decision,
            LedgeGrabDiagnosticKind.GeometryWithoutSelector,
            0,
            "ledge_grab_left_size_x",
            raw[0]!);

        Assert.Contains("properties[0]", issue.Message);
        Assert.Equal(
            new[] { "ledge_grab_typo", "object_method" },
            decision.PlatformProperties.Entries.Select(entry => entry.Name));
        Assert.Equal(new[] { 1, 2 }, decision.PlatformProperties.Entries.Select(entry => entry.Index));
        Assert.Equal(
            new[] { "3", "single" },
            decision.PlatformProperties.Entries.Select(entry => entry.Value));
        PropertiesBindResult<FillableProperties> bound =
            PropertiesBinder.Bind<FillableProperties>(decision.PlatformProperties);
        Assert.NotNull(bound.Value);
        Assert.Contains(bound.Diagnostics, diagnostic => diagnostic.Kind == PropertiesDiagnosticKind.UnknownKey
            && diagnostic.Name == "ledge_grab_typo");
        Assert.DoesNotContain(bound.Diagnostics, diagnostic => diagnostic.Name == "ledge_grab_left_size_x");
    }

    [Fact]
    public void EmptyGeometryWithoutSelectorIsRejectedByTheGrabConsumer()
    {
        string?[] raw = ["ledge_grab_left_size_x =", "object_method = single"];

        LedgeGrabDecision decision = Decide(raw);
        LedgeGrabDiagnostic issue = AssertSingleRejectedIssue(
            decision,
            LedgeGrabDiagnosticKind.EmptyGeometryValue,
            0,
            "ledge_grab_left_size_x",
            raw[0]!);

        Assert.Contains("empty", issue.Message);
        Assert.Equal(
            new[] { "object_method" },
            decision.PlatformProperties.Entries.Select(entry => entry.Name));
        Assert.Equal(new[] { 1 }, decision.PlatformProperties.Entries.Select(entry => entry.Index));
    }

    [Fact]
    public void ValidGeometryRowsAreRemovedFromPlatformPropertiesWhileNonGrabRowsKeepOrderAndValues()
    {
        string?[] raw =
        [
            "object_method = Single",
            "  LeDgE_gRaB = LeFt ",
            "x_boundary = outer",
            "LEDGE_GRAB_LEFT_SIZE_X = 2",
            "y_min = 2",
            "ledge_grab_left_offset_y = 1.5",
        ];
        PropertiesParseResult parsed = PropertiesParser.Parse(raw);

        LedgeGrabDecision decision = LedgeGrabConfiguration.Decide(raw, parsed);

        Assert.Equal(LedgeGrabDecisionStatus.Planned, decision.Status);
        Assert.Empty(decision.Diagnostics);
        Assert.NotSame(parsed, decision.PlatformProperties);
        Assert.Equal(
            new[] { "object_method", "x_boundary", "y_min" },
            decision.PlatformProperties.Entries.Select(entry => entry.Name));
        Assert.Equal(
            new[] { "Single", "outer", "2" },
            decision.PlatformProperties.Entries.Select(entry => entry.Value));
        Assert.Equal(new[] { 0, 2, 4 }, decision.PlatformProperties.Entries.Select(entry => entry.Index));
        Assert.Same(parsed.Diagnostics, decision.PlatformProperties.Diagnostics);
        LedgeGrabSidePlan side = Assert.Single(decision.Plan!.Sides);
        AssertSide(side, LedgeGrabSide.Left, 2f, 1f, 0f, 1.5f, 0.3125f, -0.09375f);

        PropertiesBindResult<FillableProperties> bound =
            PropertiesBinder.Bind<FillableProperties>(decision.PlatformProperties);
        Assert.NotNull(bound.Value);
        Assert.DoesNotContain(
            bound.Diagnostics,
            diagnostic => diagnostic.Name != null
                && diagnostic.Name.StartsWith("ledge_grab", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void WellFormedGeometryLookingUnknownKeyStillReachesTheOriginalBinderAsAnUnknownWarning()
    {
        LedgeGrabDecision decision = Decide(
            ["ledge_grab = left", "ledge_grab_left_size_z = 2", "ledge_grab_typo = 3"]);

        Assert.Equal(LedgeGrabDecisionStatus.Planned, decision.Status);
        Assert.Empty(decision.Diagnostics);
        Assert.Equal(
            new[] { "ledge_grab_left_size_z", "ledge_grab_typo" },
            decision.PlatformProperties.Entries.Select(entry => entry.Name));
        PropertiesBindResult<FillableProperties> bound =
            PropertiesBinder.Bind<FillableProperties>(decision.PlatformProperties);
        Assert.NotNull(bound.Value);
        Assert.Contains(bound.Diagnostics, diagnostic => diagnostic.Kind == PropertiesDiagnosticKind.UnknownKey
            && diagnostic.Name == "ledge_grab_left_size_z");
        Assert.Contains(bound.Diagnostics, diagnostic => diagnostic.Kind == PropertiesDiagnosticKind.UnknownKey
            && diagnostic.Name == "ledge_grab_typo");
    }

    [Fact]
    public void ExplicitAnchorKeysAreNotConsumedInThisSliceAndAutoAnchorsStillFollowGeometry()
    {
        LedgeGrabDecision decision = AssertSingleSide(
            [
                "ledge_grab = left",
                "ledge_grab_left_size_x = 2",
                "ledge_grab_left_anchor_x = 99",
                "ledge_grab_left_anchor_y = -99",
            ],
            LedgeGrabSide.Left,
            2f,
            1f,
            0f,
            -0.5f,
            0.3125f,
            -2.09375f);

        Assert.Equal(
            new[] { "ledge_grab_left_anchor_x", "ledge_grab_left_anchor_y" },
            decision.PlatformProperties.Entries.Select(entry => entry.Name));
        PropertiesBindResult<FillableProperties> bound =
            PropertiesBinder.Bind<FillableProperties>(decision.PlatformProperties);
        Assert.Contains(bound.Diagnostics, diagnostic => diagnostic.Kind == PropertiesDiagnosticKind.UnknownKey
            && diagnostic.Name == "ledge_grab_left_anchor_x");
        Assert.Contains(bound.Diagnostics, diagnostic => diagnostic.Kind == PropertiesDiagnosticKind.UnknownKey
            && diagnostic.Name == "ledge_grab_left_anchor_y");
    }

    [Theory]
    [InlineData("left", "ledge_grab_left_size_y = 3e38", "ledge_grab_left_size_y", "y")]
    [InlineData("right", "ledge_grab_right_size_y = 3e38", "ledge_grab_right_size_y", "y")]
    [InlineData(
        "left",
        "ledge_grab_left_offset_x = 3.4e38|ledge_grab_left_size_x = 3e38",
        "ledge_grab_left_size_x",
        "x")]
    [InlineData(
        "right",
        "ledge_grab_right_offset_x = -3.4e38|ledge_grab_right_size_x = 3e38",
        "ledge_grab_right_size_x",
        "x")]
    [InlineData(
        "both",
        "ledge_grab_left_offset_x = 3.4e38|ledge_grab_left_size_x = 3e38|ledge_grab_right_size_x = 2|ledge_grab_right_size_y = 2",
        "ledge_grab_left_size_x",
        "x")]
    [InlineData(
        "both",
        "ledge_grab_left_size_x = 2|ledge_grab_left_size_y = 4|ledge_grab_right_size_x = 1.5|ledge_grab_right_size_y = 3e38",
        "ledge_grab_right_size_y",
        "y")]
    public void NonRepresentableDerivedAnchorsRejectTheWholeSelection(
        string selection,
        string encodedRows,
        string expectedKey,
        string expectedAxis)
    {
        string[] geometryRows = encodedRows.Split('|');
        string[] raw = ["object_method = single", $"ledge_grab = {selection}", .. geometryRows, "x_boundary = outer"];
        int expectedIndex = 2 + Array.FindIndex(
            geometryRows,
            row => row.StartsWith(expectedKey + " =", StringComparison.Ordinal));

        LedgeGrabDecision decision = Decide(raw);
        LedgeGrabDiagnostic issue = AssertSingleRejectedIssue(
            decision,
            LedgeGrabDiagnosticKind.DerivedAnchorOutOfRange,
            expectedIndex,
            expectedKey,
            geometryRows[expectedIndex - 2]);

        Assert.Contains($"on the {(expectedKey.Contains("_left_", StringComparison.Ordinal) ? "left" : "right")} side", issue.Message);
        Assert.Contains($"produces an automatic anchor_{expectedAxis}", issue.Message);
        Assert.Contains("outside the finite float range", issue.Message);
        Assert.Contains("no ledge grab was installed", issue.Message);
        Assert.Equal(
            new[] { "object_method", "x_boundary" },
            decision.PlatformProperties.Entries.Select(entry => entry.Name));
        Assert.Equal(new[] { "single", "outer" }, decision.PlatformProperties.Entries.Select(entry => entry.Value));
        Assert.Equal(new[] { 0, raw.Length - 1 }, decision.PlatformProperties.Entries.Select(entry => entry.Index));
        PropertiesBindResult<FillableProperties> bound =
            PropertiesBinder.Bind<FillableProperties>(decision.PlatformProperties);
        Assert.NotNull(bound.Value);
        Assert.DoesNotContain(
            bound.Diagnostics,
            diagnostic => diagnostic.Name != null
                && diagnostic.Name.StartsWith("ledge_grab", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void BothOverflowingSidesReportOneDerivedAnchorIssuePerSideWithoutAPlan()
    {
        string?[] raw =
        [
            "object_method = single",
            "ledge_grab = both",
            "ledge_grab_left_size_y = 3e38",
            "ledge_grab_right_size_y = 3e38",
            "x_boundary = outer",
        ];

        LedgeGrabDecision decision = Decide(raw);

        Assert.Equal(LedgeGrabDecisionStatus.Rejected, decision.Status);
        Assert.Null(decision.Plan);
        Assert.Equal(2, decision.Diagnostics.Count);
        Assert.Equal(LedgeGrabDiagnosticKind.DerivedAnchorOutOfRange, decision.Diagnostics[0].Kind);
        Assert.Equal(2, decision.Diagnostics[0].PropertyIndex);
        Assert.Equal("ledge_grab_left_size_y", decision.Diagnostics[0].Key);
        Assert.Equal(raw[2], decision.Diagnostics[0].RawRow);
        Assert.Contains("on the left side", decision.Diagnostics[0].Message);
        Assert.Contains("automatic anchor_y", decision.Diagnostics[0].Message);
        Assert.Equal(LedgeGrabDiagnosticKind.DerivedAnchorOutOfRange, decision.Diagnostics[1].Kind);
        Assert.Equal(3, decision.Diagnostics[1].PropertyIndex);
        Assert.Equal("ledge_grab_right_size_y", decision.Diagnostics[1].Key);
        Assert.Equal(raw[3], decision.Diagnostics[1].RawRow);
        Assert.Contains("on the right side", decision.Diagnostics[1].Message);
        Assert.Contains("automatic anchor_y", decision.Diagnostics[1].Message);
        Assert.All(decision.Diagnostics, issue =>
        {
            Assert.Equal(PropertiesDiagnosticSeverity.Error, issue.Severity);
            Assert.Null(issue.Stage);
            Assert.Null(issue.Side);
        });
        Assert.Equal(
            new[] { "object_method", "x_boundary" },
            decision.PlatformProperties.Entries.Select(entry => entry.Name));
        Assert.Equal(new[] { 0, 4 }, decision.PlatformProperties.Entries.Select(entry => entry.Index));
    }

    [Fact]
    public void ExtremeFiniteOffsetsStayAcceptedWhenTheResultingAnchorsAreFiniteFloats()
    {
        AssertSingleSide(
            [
                "ledge_grab = left",
                "ledge_grab_left_offset_x = 3.4e38",
                "ledge_grab_left_offset_y = 3.4e38",
            ],
            LedgeGrabSide.Left,
            1f,
            1f,
            3.4e38f,
            3.4e38f,
            3.4e38f,
            3.4e38f);
        AssertSingleSide(
            [
                "ledge_grab = left",
                "ledge_grab_left_offset_x = -3.4e38",
                "ledge_grab_left_offset_y = -3.4e38",
            ],
            LedgeGrabSide.Left,
            1f,
            1f,
            -3.4e38f,
            -3.4e38f,
            -3.4e38f,
            -3.4e38f);
        AssertSingleSide(
            [
                "ledge_grab = right",
                "ledge_grab_right_offset_x = 3.4e38",
                "ledge_grab_right_offset_y = 3.4e38",
            ],
            LedgeGrabSide.Right,
            1f,
            1f,
            3.4e38f,
            3.4e38f,
            3.4e38f,
            3.4e38f);
        AssertSingleSide(
            [
                "ledge_grab = right",
                "ledge_grab_right_offset_x = -3.4e38",
                "ledge_grab_right_offset_y = -3.4e38",
            ],
            LedgeGrabSide.Right,
            1f,
            1f,
            -3.4e38f,
            -3.4e38f,
            -3.4e38f,
            -3.4e38f);
    }

    [Fact]
    public void LargeSizesAndCancellingOffsetsStayAcceptedWhenTheFinalAnchorFitsFloat()
    {
        AssertSingleSide(
            [
                "ledge_grab = left",
                "ledge_grab_left_size_y = 2e38",
            ],
            LedgeGrabSide.Left,
            1f,
            2e38f,
            0f,
            -0.5f,
            0.15625f,
            -3.1875e38f);
        AssertSingleSide(
            [
                "ledge_grab = left",
                "ledge_grab_left_size_y = 3e38",
                "ledge_grab_left_offset_y = 2e38",
            ],
            LedgeGrabSide.Left,
            1f,
            3e38f,
            0f,
            2e38f,
            0.15625f,
            -2.7812502e38f);
        AssertSingleSide(
            [
                "ledge_grab = right",
                "ledge_grab_right_size_y = 3e38",
                "ledge_grab_right_offset_y = 2e38",
            ],
            LedgeGrabSide.Right,
            1f,
            3e38f,
            0f,
            2e38f,
            -0.15625f,
            -2.7812502e38f);
        AssertSingleSide(
            [
                "ledge_grab = left",
                "ledge_grab_left_size_x = 3e38",
                "ledge_grab_left_offset_x = -3.4e38",
            ],
            LedgeGrabSide.Left,
            3e38f,
            1f,
            -3.4e38f,
            -0.5f,
            -2.93125e38f,
            -2.09375f);
        AssertSingleSide(
            [
                "ledge_grab = right",
                "ledge_grab_right_size_x = 3e38",
                "ledge_grab_right_offset_x = 3.4e38",
            ],
            LedgeGrabSide.Right,
            3e38f,
            1f,
            3.4e38f,
            -0.5f,
            2.93125e38f,
            -2.09375f);
    }

    [Fact]
    public void SidePlanFactoryRefusesToBuildNonFiniteDerivedAnchors()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            LedgeGrabSidePlan.Create(LedgeGrabSide.Left, 1f, 3e38f, 0f, -0.5f));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            LedgeGrabSidePlan.Create(LedgeGrabSide.Right, 3e38f, 1f, -3.4e38f, -0.5f));
    }
}
