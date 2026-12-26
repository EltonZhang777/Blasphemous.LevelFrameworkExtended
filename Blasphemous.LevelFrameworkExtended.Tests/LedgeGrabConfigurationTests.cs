using Blasphemous.LevelFrameworkExtended.ObjectModifiers.LedgeGrab;
using Blasphemous.LevelFrameworkExtended.ObjectModifiers.Properties;
using System;
using System.Linq;
using Xunit;

namespace Blasphemous.LevelFrameworkExtended.LedgeGrabConfigurationTests;

/// <summary>
/// Pure configuration, validation and partitioning for the ledge-grab selector and its default
/// side plans. These tests do not touch Unity components or the in-game log.
/// </summary>
public class LedgeGrabConfigurationTests
{
    private static LedgeGrabDecision Decide(string?[]? raw, out PropertiesParseResult parsed)
    {
        parsed = PropertiesParser.Parse(raw);
        return LedgeGrabConfiguration.Decide(raw, parsed);
    }

    private static void AssertDefaultGeometry(
        LedgeGrabSidePlan side,
        LedgeGrabSide expectedSide,
        float expectedAnchorX)
    {
        Assert.Equal(expectedSide, side.Side);
        Assert.Equal(1f, side.SizeX);
        Assert.Equal(1f, side.SizeY);
        Assert.Equal(0f, side.OffsetX);
        Assert.Equal(-0.5f, side.OffsetY);
        Assert.Equal(expectedAnchorX, side.AnchorX);
        Assert.Equal(-2.09375f, side.AnchorY);
    }

    private static LedgeGrabDiagnostic AssertSingleFillDiagnostic(
        LedgeGrabDecision decision,
        int expectedIndex,
        string expectedKey,
        string expectedRawRow,
        string expectedValue)
    {
        Assert.Equal(LedgeGrabDecisionStatus.Rejected, decision.Status);
        Assert.Null(decision.Plan);
        LedgeGrabDiagnostic diagnostic = Assert.Single(decision.Diagnostics);
        Assert.Equal(LedgeGrabDiagnosticKind.UnsupportedFillCombination, diagnostic.Kind);
        Assert.Equal(PropertiesDiagnosticSeverity.Error, diagnostic.Severity);
        Assert.Equal(expectedIndex, diagnostic.PropertyIndex);
        Assert.Equal(expectedKey, diagnostic.Key);
        Assert.Equal(expectedRawRow, diagnostic.RawRow);
        Assert.Contains($"properties[{expectedIndex}]", diagnostic.Message, StringComparison.Ordinal);
        Assert.Contains("object_method=fill", diagnostic.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("ledge-grab", diagnostic.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Contains(expectedKey, diagnostic.Message, StringComparison.Ordinal);
        Assert.Contains(expectedValue, diagnostic.Message, StringComparison.Ordinal);
        Assert.Null(diagnostic.Stage);
        Assert.Null(diagnostic.Side);
        Assert.Null(diagnostic.Exception);
        return diagnostic;
    }

    [Fact]
    public void NoSelectorKeepsTheOriginalParsedResultDisabled()
    {
        foreach (string?[]? raw in new[]
        {
            null,
            Array.Empty<string?>(),
            new string?[] { "object_method = single", "x_boundary = outer" },
            new string?[] { "ledge_grab_typo = 2", "ledge_grab_left_size_x = 3" },
        })
        {
            LedgeGrabDecision decision = Decide(raw, out PropertiesParseResult parsed);

            Assert.Equal(LedgeGrabDecisionStatus.Disabled, decision.Status);
            Assert.Null(decision.Plan);
            Assert.Same(parsed, decision.PlatformProperties);
            Assert.Empty(decision.Diagnostics);
        }
    }

    [Theory]
    [InlineData("ledge_grab = left")]
    [InlineData("LEDGE_GRAB = LEFT")]
    [InlineData("  LeDgE_gRaB = LeFt  ")]
    public void AsciiCaseInsensitiveLeftPlansOneDefaultLeftSide(string rawRow)
    {
        LedgeGrabDecision decision = Decide(new string?[] { rawRow }, out PropertiesParseResult parsed);

        Assert.Equal(LedgeGrabDecisionStatus.Planned, decision.Status);
        Assert.Empty(decision.Diagnostics);
        Assert.NotNull(decision.Plan);
        LedgeGrabPlan plan = Assert.IsType<LedgeGrabPlan>(decision.Plan);
        LedgeGrabSidePlan side = Assert.Single(plan.Sides);
        Assert.Equal(LedgeGrabSide.Left, side.Side);
        Assert.Equal(1f, side.SizeX);
        Assert.Equal(1f, side.SizeY);
        Assert.Equal(0f, side.OffsetX);
        Assert.Equal(-0.5f, side.OffsetY);
        Assert.Equal(0.15625f, side.AnchorX);
        Assert.Equal(-2.09375f, side.AnchorY);
        Assert.Empty(decision.PlatformProperties.Entries);
        Assert.Same(parsed.Diagnostics, decision.PlatformProperties.Diagnostics);
    }

    [Theory]
    [InlineData("ledge_grab = right")]
    [InlineData("LEDGE_GRAB = RIGHT")]
    [InlineData("  LeDgE_gRaB = RiGhT  ")]
    public void AsciiCaseInsensitiveRightPlansOneDefaultRightSide(string rawRow)
    {
        LedgeGrabDecision decision = Decide(new string?[] { rawRow }, out PropertiesParseResult parsed);

        Assert.Equal(LedgeGrabDecisionStatus.Planned, decision.Status);
        Assert.Empty(decision.Diagnostics);
        Assert.NotNull(decision.Plan);
        LedgeGrabPlan plan = Assert.IsType<LedgeGrabPlan>(decision.Plan);
        LedgeGrabSidePlan side = Assert.Single(plan.Sides);
        AssertDefaultGeometry(side, LedgeGrabSide.Right, -0.15625f);
        Assert.Empty(decision.PlatformProperties.Entries);
        Assert.Same(parsed.Diagnostics, decision.PlatformProperties.Diagnostics);
    }

    [Theory]
    [InlineData("ledge_grab = both")]
    [InlineData("LEDGE_GRAB = BOTH")]
    [InlineData("  LeDgE_gRaB = BoTh  ")]
    public void AsciiCaseInsensitiveBothPlansTwoIndependentDefaultSides(string rawRow)
    {
        LedgeGrabDecision decision = Decide(new string?[] { rawRow }, out PropertiesParseResult parsed);

        Assert.Equal(LedgeGrabDecisionStatus.Planned, decision.Status);
        Assert.Empty(decision.Diagnostics);
        Assert.NotNull(decision.Plan);
        LedgeGrabPlan plan = Assert.IsType<LedgeGrabPlan>(decision.Plan);
        Assert.Equal(2, plan.Sides.Count);
        LedgeGrabSidePlan left = plan.Sides[0];
        LedgeGrabSidePlan right = plan.Sides[1];
        AssertDefaultGeometry(left, LedgeGrabSide.Left, 0.15625f);
        AssertDefaultGeometry(right, LedgeGrabSide.Right, -0.15625f);
        Assert.NotSame(left, right);
        Assert.Empty(decision.PlatformProperties.Entries);
        Assert.Same(parsed.Diagnostics, decision.PlatformProperties.Diagnostics);
    }

    [Fact]
    public void SeparateDecisionsForTheSameSelectorOwnIndependentSideInstances()
    {
        LedgeGrabDecision first = Decide(new string?[] { "ledge_grab = both" }, out _);
        LedgeGrabDecision second = Decide(new string?[] { "ledge_grab = both" }, out _);

        Assert.NotNull(first.Plan);
        Assert.NotNull(second.Plan);
        LedgeGrabPlan firstPlan = first.Plan!;
        LedgeGrabPlan secondPlan = second.Plan!;
        Assert.NotSame(firstPlan, secondPlan);
        Assert.Equal(2, firstPlan.Sides.Count);
        Assert.Equal(2, secondPlan.Sides.Count);
        Assert.NotSame(firstPlan.Sides[0], firstPlan.Sides[1]);
        Assert.NotSame(secondPlan.Sides[0], secondPlan.Sides[1]);
        Assert.NotSame(firstPlan.Sides[0], secondPlan.Sides[0]);
        Assert.NotSame(firstPlan.Sides[1], secondPlan.Sides[1]);
    }

    [Theory]
    [InlineData("off")]
    [InlineData("none")]
    [InlineData("false")]
    [InlineData("true")]
    [InlineData("invalid")]
    [InlineData("right_")]
    [InlineData("both sides")]
    [InlineData("both,left")]
    [InlineData("left right")]
    [InlineData("left,right")]
    [InlineData("left_")]
    [InlineData("le\u017Ft")]
    [InlineData("\u006Ceftish")]
    public void UnsupportedNonEmptySelectorIsRejectedAtomically(string value)
    {
        string rawRow = "  LEDGE_GRAB = " + value + "  ";

        LedgeGrabDecision decision = Decide(new string?[] { rawRow }, out _);

        Assert.Equal(LedgeGrabDecisionStatus.Rejected, decision.Status);
        Assert.Null(decision.Plan);
        Assert.Empty(decision.PlatformProperties.Entries);
        LedgeGrabDiagnostic diagnostic = Assert.Single(decision.Diagnostics);
        Assert.Equal(LedgeGrabDiagnosticKind.UnsupportedSelector, diagnostic.Kind);
        Assert.Equal(0, diagnostic.PropertyIndex);
        Assert.Equal("LEDGE_GRAB", diagnostic.Key);
        Assert.Equal(rawRow, diagnostic.RawRow);
        Assert.Contains("properties[0]", diagnostic.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("ledge_grab=")]
    [InlineData("LEDGE_GRAB =   ")]
    public void EmptySelectorValueIsRejectedRatherThanDisabled(string rawRow)
    {
        LedgeGrabDecision decision = Decide(new string?[] { rawRow }, out _);

        Assert.Equal(LedgeGrabDecisionStatus.Rejected, decision.Status);
        Assert.Null(decision.Plan);
        Assert.Empty(decision.PlatformProperties.Entries);
        LedgeGrabDiagnostic diagnostic = Assert.Single(decision.Diagnostics);
        Assert.Equal(LedgeGrabDiagnosticKind.EmptySelector, diagnostic.Kind);
        Assert.Equal(0, diagnostic.PropertyIndex);
        Assert.Equal("ledge_grab", diagnostic.Key, ignoreCase: true);
        Assert.Equal(rawRow, diagnostic.RawRow);
        Assert.Contains("properties[0]", diagnostic.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("ledge_grab = left", "LEDGE_GRAB = left")]
    [InlineData("ledge_grab = left", "ledge_grab = right")]
    [InlineData("ledge_grab = right", "ledge_grab = left")]
    [InlineData("ledge_grab = right", "ledge_grab = both")]
    [InlineData("ledge_grab = both", "ledge_grab = right")]
    [InlineData("ledge_grab = both", "LEDGE_GRAB = BOTH")]
    [InlineData("ledge_grab =", "ledge_grab = left")]
    public void DuplicateOrConflictingSelectorsNeverLeaveAHalfEnabledSide(string first, string second)
    {
        string?[] raw = [first, second];
        LedgeGrabDecision decision = Decide(raw, out PropertiesParseResult parsed);

        Assert.Equal(LedgeGrabDecisionStatus.Rejected, decision.Status);
        Assert.Null(decision.Plan);
        Assert.Empty(decision.Diagnostics.Where(d => d.Kind == LedgeGrabDiagnosticKind.InstallFailed));
        Assert.DoesNotContain(decision.PlatformProperties.Entries, e =>
            LedgeGrabConfiguration.IsSelectorName(e.Name));
        if (parsed.Diagnostics.Any(d => d.Kind == PropertiesDiagnosticKind.DuplicateName
            && LedgeGrabConfiguration.IsSelectorName(d.Name)))
        {
            Assert.Contains(decision.Diagnostics, d => d.Kind == LedgeGrabDiagnosticKind.DuplicateSelector
                && d.PropertyIndex == 1
                && d.RawRow == second
                && d.Key != null
                && LedgeGrabConfiguration.IsSelectorName(d.Key)
                && d.Message.Contains("properties[1]", StringComparison.Ordinal));
        }
        if (parsed.Diagnostics.Any(d => d.Kind == PropertiesDiagnosticKind.EmptyValue
            && LedgeGrabConfiguration.IsSelectorName(d.Name)))
        {
            Assert.Contains(decision.Diagnostics, d => d.Kind == LedgeGrabDiagnosticKind.EmptySelector
                && d.PropertyIndex == 0
                && d.RawRow == first);
        }
        Assert.NotNull(decision.Diagnostics);
        Assert.NotEmpty(decision.Diagnostics);
    }

    [Fact]
    public void ValidLeftIsRemovedFromPlatformPropertiesWhileNonGrabRowsKeepOrderAndValues()
    {
        string?[] raw =
        [
            "object_method = Single",
            "  LeDgE_gRaB = LeFt ",
            "x_boundary = outer",
            "y_min = 2",
        ];

        LedgeGrabDecision decision = Decide(raw, out PropertiesParseResult parsed);

        Assert.Equal(LedgeGrabDecisionStatus.Planned, decision.Status);
        Assert.NotNull(decision.Plan);
        Assert.NotSame(parsed, decision.PlatformProperties);
        Assert.Equal(
            new[] { "object_method", "x_boundary", "y_min" },
            decision.PlatformProperties.Entries.Select(e => e.Name));
        Assert.Equal(
            new[] { "Single", "outer", "2" },
            decision.PlatformProperties.Entries.Select(e => e.Value));
        Assert.Equal(new[] { 0, 2, 3 }, decision.PlatformProperties.Entries.Select(e => e.Index));
        Assert.Same(parsed.Diagnostics, decision.PlatformProperties.Diagnostics);
        Assert.Empty(decision.Diagnostics);
    }

    [Theory]
    [InlineData("left", "object_method", "fill")]
    [InlineData("LEFT", "OBJECT_METHOD", "FILL")]
    [InlineData("  LeFt  ", "oBjEcT_mEtHoD", " Fill ")]
    [InlineData("right", "object_method", "fill")]
    [InlineData("RIGHT", "OBJECT_METHOD", "FILL")]
    [InlineData("  RiGhT  ", "oBjEcT_mEtHoD", " Fill ")]
    [InlineData("both", "object_method", "fill")]
    [InlineData("BOTH", "OBJECT_METHOD", "FILL")]
    [InlineData("  BoTh  ", "oBjEcT_mEtHoD", " Fill ")]
    [InlineData("left", "OBJECT_METHOD", "1")]
    [InlineData("RIGHT", "object_method", "1")]
    [InlineData("both", "oBjEcT_mEtHoD", "1")]
    public void ValidSelectorWithEffectiveFillIsRejectedAndLeavesPlatformRowsIntact(
        string selectorValue,
        string methodKey,
        string methodValue)
    {
        string selectorRow = $"  LEDGE_GRAB = {selectorValue}  ";
        string methodRow = $"  {methodKey} = {methodValue}  ";
        string?[] raw = [selectorRow, "x_boundary = outer", methodRow, "top = 12.5"];

        LedgeGrabDecision decision = Decide(raw, out PropertiesParseResult parsed);

        Assert.NotSame(parsed, decision.PlatformProperties);
        Assert.Equal(
            new[] { "x_boundary", methodKey, "top" },
            decision.PlatformProperties.Entries.Select(e => e.Name));
        Assert.Equal(
            new[] { "outer", methodValue.Trim(), "12.5" },
            decision.PlatformProperties.Entries.Select(e => e.Value));
        Assert.Equal(new[] { 1, 2, 3 }, decision.PlatformProperties.Entries.Select(e => e.Index));
        Assert.Same(parsed.Diagnostics, decision.PlatformProperties.Diagnostics);
        Assert.Empty(parsed.Diagnostics);
        AssertSingleFillDiagnostic(decision, 2, methodKey, methodRow, methodValue.Trim());
    }

    [Theory]
    [InlineData("object_method = single", "object_method")]
    [InlineData("OBJECT_METHOD = SINGLE", "OBJECT_METHOD")]
    [InlineData("  object_method = Single  ", "object_method")]
    [InlineData("object_method = 0", "object_method")]
    [InlineData("object_method = flip", "object_method")]
    [InlineData("object_method = 42", "object_method")]
    [InlineData("object_method = -1", "object_method")]
    [InlineData("object_method =", "object_method")]
    public void SelectorWithNonFillEffectiveMethodStaysPlannedWithoutGrabDiagnostics(
        string methodRow,
        string expectedKey)
    {
        string?[] raw = ["ledge_grab = both", methodRow];

        LedgeGrabDecision decision = Decide(raw, out PropertiesParseResult parsed);

        Assert.Equal(LedgeGrabDecisionStatus.Planned, decision.Status);
        Assert.NotNull(decision.Plan);
        LedgeGrabPlan plan = Assert.IsType<LedgeGrabPlan>(decision.Plan);
        Assert.Equal(2, plan.Sides.Count);
        Assert.Empty(decision.Diagnostics);
        Assert.DoesNotContain(
            decision.PlatformProperties.Entries,
            entry => LedgeGrabConfiguration.IsSelectorName(entry.Name));
        if (methodRow.TrimEnd().EndsWith("=", StringComparison.Ordinal))
        {
            Assert.Empty(decision.PlatformProperties.Entries);
            Assert.Contains(
                decision.PlatformProperties.Diagnostics,
                diagnostic => diagnostic.Kind == PropertiesDiagnosticKind.EmptyValue
                    && diagnostic.Name == expectedKey
                    && diagnostic.Index == 1);
        }
        else
        {
            PropertiesEntry surviving = Assert.Single(decision.PlatformProperties.Entries);
            Assert.Equal(expectedKey, surviving.Name);
            Assert.Equal(1, surviving.Index);
        }
        Assert.Same(parsed.Diagnostics, decision.PlatformProperties.Diagnostics);
    }

    [Fact]
    public void FillWithoutSelectorStaysDisabledWithNoGrabDiagnostics()
    {
        string?[] raw = ["object_method = fill", "x_boundary = outer"];

        LedgeGrabDecision decision = Decide(raw, out PropertiesParseResult parsed);

        Assert.Equal(LedgeGrabDecisionStatus.Disabled, decision.Status);
        Assert.Null(decision.Plan);
        Assert.Empty(decision.Diagnostics);
        Assert.Same(parsed, decision.PlatformProperties);
    }

    [Theory]
    [InlineData("ledge_grab = off", (int)LedgeGrabDiagnosticKind.UnsupportedSelector)]
    [InlineData("ledge_grab = none", (int)LedgeGrabDiagnosticKind.UnsupportedSelector)]
    [InlineData("ledge_grab =", (int)LedgeGrabDiagnosticKind.EmptySelector)]
    public void FillWithDisabledSelectorReportsOnlySelectorRejection(
        string selectorRow,
        int expectedKind)
    {
        string?[] raw = ["object_method = fill", selectorRow];

        LedgeGrabDecision decision = Decide(raw, out _);

        Assert.Equal(LedgeGrabDecisionStatus.Rejected, decision.Status);
        Assert.Null(decision.Plan);
        LedgeGrabDiagnostic diagnostic = Assert.Single(decision.Diagnostics);
        Assert.Equal((LedgeGrabDiagnosticKind)expectedKind, diagnostic.Kind);
        Assert.DoesNotContain(
            decision.Diagnostics,
            candidate => candidate.Kind == LedgeGrabDiagnosticKind.UnsupportedFillCombination);
        Assert.DoesNotContain(
            decision.PlatformProperties.Entries,
            entry => LedgeGrabConfiguration.IsSelectorName(entry.Name));
        PropertiesEntry method = Assert.Single(decision.PlatformProperties.Entries);
        Assert.Equal("object_method", method.Name);
        Assert.Equal("fill", method.Value);
    }

    [Theory]
    [InlineData("object_method = single", "object_method = fill", true)]
    [InlineData("object_method = fill", "OBJECT_METHOD = FILL", true)]
    [InlineData("object_method = bogus", "object_method = fill", true)]
    [InlineData("object_method = fill", "object_method = single", false)]
    [InlineData("object_method = fill", "object_method = bogus", false)]
    [InlineData("object_method = fill", "object_method = 42", false)]
    public void DuplicateObjectMethodUsesTheSurvivingLastDeclarationLikeTheBinder(
        string firstMethod,
        string secondMethod,
        bool expectFillRejection)
    {
        string?[] raw = [firstMethod, "ledge_grab = both", secondMethod];

        LedgeGrabDecision decision = Decide(raw, out PropertiesParseResult parsed);

        Assert.Contains(
            parsed.Diagnostics,
            diagnostic => diagnostic.Kind == PropertiesDiagnosticKind.DuplicateName
                && diagnostic.Index == 2
                && string.Equals(diagnostic.Name, "object_method", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(
            decision.PlatformProperties.Entries,
            entry => LedgeGrabConfiguration.IsSelectorName(entry.Name));
        PropertiesEntry surviving = Assert.Single(decision.PlatformProperties.Entries);
        Assert.Equal(2, surviving.Index);
        Assert.Equal(secondMethod.Split('=')[1].Trim(), surviving.Value);
        Assert.Same(parsed.Diagnostics, decision.PlatformProperties.Diagnostics);
        if (expectFillRejection)
        {
            AssertSingleFillDiagnostic(decision, 2, surviving.Name, secondMethod, surviving.Value);
        }
        else
        {
            Assert.Equal(LedgeGrabDecisionStatus.Planned, decision.Status);
            Assert.NotNull(decision.Plan);
            Assert.Empty(decision.Diagnostics);
        }
    }

    [Fact]
    public void WellFormedUnknownGrabLookingKeysStillReachTheOriginalBinderAsUnknownWarnings()
    {
        string?[] raw = ["LeDgE_gRaB = LEFT", "ledge_grab_typo = 2"];
        LedgeGrabDecision enabled = Decide(raw, out _);

        Assert.Equal(LedgeGrabDecisionStatus.Planned, enabled.Status);
        Assert.Empty(enabled.Diagnostics);
        Assert.Equal(new[] { "ledge_grab_typo" }, enabled.PlatformProperties.Entries.Select(e => e.Name));
        Assert.Equal(new[] { "2" }, enabled.PlatformProperties.Entries.Select(e => e.Value));

        PropertiesBindResult<FillableProperties> bound =
            PropertiesBinder.Bind<FillableProperties>(enabled.PlatformProperties);
        Assert.NotNull(bound.Value);
        Assert.Contains(bound.Diagnostics, d => d.Kind == PropertiesDiagnosticKind.UnknownKey
            && d.Name == "ledge_grab_typo");
        Assert.DoesNotContain(bound.Diagnostics, d => d.Name != null && d.Name.Trim().Length == 0);

        LedgeGrabDecision disabled = Decide(["ledge_grab_typo = 2"], out PropertiesParseResult plainParsed);
        Assert.Equal(LedgeGrabDecisionStatus.Disabled, disabled.Status);
        Assert.Same(plainParsed, disabled.PlatformProperties);
        PropertiesBindResult<FillableProperties> plainBound =
            PropertiesBinder.Bind<FillableProperties>(disabled.PlatformProperties);
        Assert.Contains(plainBound.Diagnostics, d => d.Kind == PropertiesDiagnosticKind.UnknownKey
            && d.Name == "ledge_grab_typo");
    }

    [Theory]
    [InlineData("ledge_grab_left_size_x 2", "ledge_grab_left_size_x")]
    [InlineData("  LEDGE_GRAB_EXTRA 3 ", "LEDGE_GRAB_EXTRA")]
    [InlineData("ledge_grab 2", "ledge_grab")]
    [InlineData("\tLeDgE_gRaB_ 1", "LeDgE_gRaB_")]
    public void AttributedMalformedRowsWithAnOtherwiseValidEnablingSelectorRejectThePlan(
        string malformedRow,
        string expectedToken)
    {
        string?[] raw = ["object_method = single", malformedRow, "ledge_grab = left"];

        LedgeGrabDecision decision = Decide(raw, out _);

        Assert.Equal(LedgeGrabDecisionStatus.Rejected, decision.Status);
        Assert.Null(decision.Plan);
        Assert.Equal(new[] { "object_method" }, decision.PlatformProperties.Entries.Select(e => e.Name));
        LedgeGrabDiagnostic diagnostic = Assert.Single(decision.Diagnostics);
        Assert.Equal(LedgeGrabDiagnosticKind.MalformedGrabRow, diagnostic.Kind);
        Assert.Equal(1, diagnostic.PropertyIndex);
        Assert.Equal(expectedToken, diagnostic.Key);
        Assert.Equal(malformedRow, diagnostic.RawRow);
        Assert.Contains("properties[1]", diagnostic.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("ledge_grab = right")]
    [InlineData("ledge_grab = both")]
    public void AttributedMalformedRowsWithValidRightOrBothSelectorRejectThePlan(string selectorRow)
    {
        const string malformedRow = "  LEDGE_GRAB_EXTRA 3 ";
        string?[] raw = ["object_method = single", malformedRow, selectorRow];

        LedgeGrabDecision decision = Decide(raw, out _);

        Assert.Equal(LedgeGrabDecisionStatus.Rejected, decision.Status);
        Assert.Null(decision.Plan);
        Assert.Equal(new[] { "object_method" }, decision.PlatformProperties.Entries.Select(e => e.Name));
        LedgeGrabDiagnostic diagnostic = Assert.Single(decision.Diagnostics);
        Assert.Equal(LedgeGrabDiagnosticKind.MalformedGrabRow, diagnostic.Kind);
        Assert.Equal(1, diagnostic.PropertyIndex);
        Assert.Equal("LEDGE_GRAB_EXTRA", diagnostic.Key);
        Assert.Equal(malformedRow, diagnostic.RawRow);
        Assert.Contains("properties[1]", diagnostic.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void UnrelatedMalformedRowsOrOtherPropertyWarningsDoNotBlockAValidLeftPlan()
    {
        string?[] raw =
        [
            "not a property",
            "garbage without equals",
            " = orphan value",
            "empty_name =",
            null!,
            "object_method = single",
            "ledge_grab = left",
        ];

        LedgeGrabDecision decision = Decide(raw, out PropertiesParseResult parsed);

        Assert.Equal(LedgeGrabDecisionStatus.Planned, decision.Status);
        Assert.NotNull(decision.Plan);
        Assert.Empty(decision.Diagnostics);
        Assert.Equal(new[] { "object_method" }, decision.PlatformProperties.Entries.Select(e => e.Name));
        Assert.Same(parsed.Diagnostics, decision.PlatformProperties.Diagnostics);
        Assert.Contains(parsed.Diagnostics, d => d.Kind == PropertiesDiagnosticKind.MissingSeparator);
        Assert.Contains(parsed.Diagnostics, d => d.Kind == PropertiesDiagnosticKind.EmptyValue && d.Name == "empty_name");
        Assert.Contains(parsed.Diagnostics, d => d.Kind == PropertiesDiagnosticKind.NullElement);
    }

    [Fact]
    public void MalformedReservedRowAloneDoesNotEnableOrCreateAGrabDiagnostic()
    {
        LedgeGrabDecision decision = Decide(["ledge_grab_left_size_x 2"], out PropertiesParseResult parsed);

        Assert.Equal(LedgeGrabDecisionStatus.Disabled, decision.Status);
        Assert.Null(decision.Plan);
        Assert.Empty(decision.Diagnostics);
        Assert.Same(parsed, decision.PlatformProperties);
        Assert.Contains(parsed.Diagnostics, d => d.Kind == PropertiesDiagnosticKind.MissingSeparator && d.Index == 0);
    }

    [Fact]
    public void AsciiFoldingDoesNotTreatNonAsciiLookalikeKeysAsTheSelector()
    {
        const string lookalike = "ledge_gr\u0430b = left";
        LedgeGrabDecision decision = Decide([lookalike], out PropertiesParseResult parsed);

        Assert.Equal(LedgeGrabDecisionStatus.Disabled, decision.Status);
        Assert.Null(decision.Plan);
        Assert.Same(parsed, decision.PlatformProperties);
        Assert.Equal(new[] { "ledge_gr\u0430b" }, decision.PlatformProperties.Entries.Select(e => e.Name));
        Assert.DoesNotContain(decision.Diagnostics, d => d.Kind != LedgeGrabDiagnosticKind.InstallFailed);
    }
}
