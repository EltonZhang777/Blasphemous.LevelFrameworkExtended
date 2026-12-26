using Blasphemous.LevelFrameworkExtended.LedgeGrabRejectionTests;
using Blasphemous.LevelFrameworkExtended.ObjectModifiers.LedgeGrab;
using Blasphemous.LevelFrameworkExtended.ObjectModifiers.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;
using static Blasphemous.LevelFrameworkExtended.LedgeGrabRejectionTests.GrabRejectionMatrix;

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
            new string?[] { "ledge_grab_typo = 2", "x_boundary = outer" },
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

    [Theory]
    [MemberData(nameof(GrabRejectionMatrix.EmptyTuningKeyCases), MemberType = typeof(GrabRejectionMatrix))]
    public void EmptyTuningValueIsARejectedGrabErrorForEveryKeyAndSupportedSelector(string key, string selector)
    {
        string tuningRow = $"  {key} =   ";
        string?[] raw = ["object_method = single", $"ledge_grab = {selector}", tuningRow];

        LedgeGrabDecision decision = Decide(raw, out PropertiesParseResult parsed);

        PropertiesDiagnostic parsedDiagnostic = Assert.Single(parsed.Diagnostics);
        Assert.Equal(PropertiesDiagnosticKind.EmptyValue, parsedDiagnostic.Kind);
        Assert.Equal(PropertiesDiagnosticSeverity.Warning, parsedDiagnostic.Severity);
        Assert.Equal(2, parsedDiagnostic.Index);
        Assert.Equal(key, parsedDiagnostic.Name);
        Assert.True(LedgeGrabConfiguration.Claims(parsedDiagnostic, parsed, raw));
        AssertSingleError(decision, EmptyKindOfKey(key), 2, key, tuningRow);
        Assert.Equal(new[] { "object_method" }, decision.PlatformProperties.Entries.Select(e => e.Name));
        Assert.Same(parsed.Diagnostics, decision.PlatformProperties.Diagnostics);
    }

    [Theory]
    [MemberData(nameof(GrabRejectionMatrix.AllTuningKeyCases), MemberType = typeof(GrabRejectionMatrix))]
    public void EmptyTuningValueWithoutSelectorIsStillRejectedByTheGrabConsumer(string key)
    {
        string tuningRow = $"  {key} =   ";
        string?[] raw = ["object_method = single", tuningRow];

        LedgeGrabDecision decision = Decide(raw, out PropertiesParseResult parsed);

        PropertiesDiagnostic parsedDiagnostic = Assert.Single(parsed.Diagnostics);
        Assert.Equal(PropertiesDiagnosticSeverity.Warning, parsedDiagnostic.Severity);
        Assert.Equal(1, parsedDiagnostic.Index);
        Assert.True(LedgeGrabConfiguration.Claims(parsedDiagnostic, parsed, raw));
        AssertSingleError(decision, EmptyKindOfKey(key), 1, key, tuningRow);
        Assert.Same(parsed, decision.PlatformProperties);
        Assert.Equal(new[] { "object_method" }, decision.PlatformProperties.Entries.Select(e => e.Name));
    }

    [Theory]
    [MemberData(nameof(GrabRejectionMatrix.AllTuningKeyCases), MemberType = typeof(GrabRejectionMatrix))]
    public void EmptyTuningValueBesideInvalidSelectorReportsBothErrorsWithTheirLocators(string key)
    {
        const string selectorRow = "ledge_grab = off";
        string tuningRow = $"  {key} =   ";
        string?[] raw = ["object_method = single", selectorRow, tuningRow];

        LedgeGrabDecision decision = Decide(raw, out PropertiesParseResult parsed);

        PropertiesDiagnostic parsedDiagnostic = Assert.Single(parsed.Diagnostics);
        Assert.Equal(PropertiesDiagnosticKind.EmptyValue, parsedDiagnostic.Kind);
        Assert.Equal(PropertiesDiagnosticSeverity.Warning, parsedDiagnostic.Severity);
        Assert.True(LedgeGrabConfiguration.Claims(parsedDiagnostic, parsed, raw));
        AssertAllErrorsLocated(decision, raw);
        Assert.Equal(2, decision.Diagnostics.Count);
        AssertDiagnostic(decision.Diagnostics[0], EmptyKindOfKey(key), 2, key, tuningRow);
        AssertDiagnostic(decision.Diagnostics[1], LedgeGrabDiagnosticKind.UnsupportedSelector, 1, "ledge_grab", selectorRow);
        Assert.Equal(new[] { "object_method" }, decision.PlatformProperties.Entries.Select(e => e.Name));
    }

    [Theory]
    [MemberData(nameof(GrabRejectionMatrix.AllTuningKeyCases), MemberType = typeof(GrabRejectionMatrix))]
    public void EmptyTuningValueBesideEmptySelectorReportsEmptySelectorAndEmptyTuningKey(string key)
    {
        const string selectorRow = "ledge_grab =   ";
        string tuningRow = $"  {key} =   ";
        string?[] raw = ["object_method = single", selectorRow, tuningRow];

        LedgeGrabDecision decision = Decide(raw, out PropertiesParseResult parsed);

        Assert.Equal(2, parsed.Diagnostics.Count);
        Assert.All(parsed.Diagnostics, diagnostic =>
        {
            Assert.Equal(PropertiesDiagnosticKind.EmptyValue, diagnostic.Kind);
            Assert.Equal(PropertiesDiagnosticSeverity.Warning, diagnostic.Severity);
            Assert.True(LedgeGrabConfiguration.Claims(diagnostic, parsed, raw));
        });
        AssertAllErrorsLocated(decision, raw);
        Assert.Equal(2, decision.Diagnostics.Count);
        AssertDiagnostic(decision.Diagnostics[0], LedgeGrabDiagnosticKind.EmptySelector, 1, "ledge_grab", selectorRow);
        AssertDiagnostic(decision.Diagnostics[1], EmptyKindOfKey(key), 2, key, tuningRow);
        Assert.Equal(new[] { "object_method" }, decision.PlatformProperties.Entries.Select(e => e.Name));
    }

    [Theory]
    [MemberData(nameof(GrabRejectionMatrix.AllTuningKeyCases), MemberType = typeof(GrabRejectionMatrix))]
    public void TuningKeyBesideEmptySelectorReportsEmptySelectorAndKeyWithoutSelector(string key)
    {
        const string selectorRow = "ledge_grab =   ";
        string tuningRow = $"  {key} = 2  ";
        string?[] raw = ["object_method = single", selectorRow, tuningRow];

        LedgeGrabDecision decision = Decide(raw, out PropertiesParseResult parsed);

        PropertiesDiagnostic parsedDiagnostic = Assert.Single(parsed.Diagnostics);
        Assert.Equal(PropertiesDiagnosticKind.EmptyValue, parsedDiagnostic.Kind);
        Assert.Equal(PropertiesDiagnosticSeverity.Warning, parsedDiagnostic.Severity);
        Assert.Equal(1, parsedDiagnostic.Index);
        Assert.True(LedgeGrabConfiguration.Claims(parsedDiagnostic, parsed, raw));
        AssertAllErrorsLocated(decision, raw);
        Assert.Equal(2, decision.Diagnostics.Count);
        AssertDiagnostic(decision.Diagnostics[0], LedgeGrabDiagnosticKind.EmptySelector, 1, "ledge_grab", selectorRow);
        AssertDiagnostic(decision.Diagnostics[1], WithoutSelectorKindOfKey(key), 2, key, tuningRow);
        Assert.Equal(new[] { "object_method" }, decision.PlatformProperties.Entries.Select(e => e.Name));
    }

    [Theory]
    [MemberData(nameof(GrabRejectionMatrix.SelectedInvalidNumberCases), MemberType = typeof(GrabRejectionMatrix))]
    public void InvalidNumberForEverySelectedTuningKeyIsRejectedWithKeyRowAndValue(
        string key,
        string selector,
        string badValue)
    {
        string tuningRow = $"  {key} = {badValue}  ";
        string?[] raw = ["object_method = single", $"ledge_grab = {selector}", tuningRow];

        LedgeGrabDecision decision = Decide(raw, out PropertiesParseResult parsed);

        LedgeGrabDiagnostic diagnostic = AssertSingleError(decision, InvalidKindOfKey(key), 2, key, tuningRow);
        AssertMentionsValue(diagnostic, badValue);
        Assert.Empty(parsed.Diagnostics);
        Assert.Equal(new[] { "object_method" }, decision.PlatformProperties.Entries.Select(e => e.Name));
        Assert.Same(parsed.Diagnostics, decision.PlatformProperties.Diagnostics);
    }

    [Theory]
    [MemberData(nameof(GrabRejectionMatrix.SelectedValidTuningCases), MemberType = typeof(GrabRejectionMatrix))]
    public void ValidTuningValueForEveryKeyOnEveryEnablingSelectorIsConsumedAndDefaultForOtherComponents(
        string key,
        string selector)
    {
        string valueText = IsSizeKey(key) ? "2" : IsAnchorKey(key) ? "-1.5" : "0.5";
        float expectedValue = IsSizeKey(key) ? 2f : IsAnchorKey(key) ? -1.5f : 0.5f;
        string?[] raw =
        [
            "object_method = single",
            $"ledge_grab = {selector}",
            $"  {key} = {valueText}  ",
        ];

        LedgeGrabDecision decision = Decide(raw, out PropertiesParseResult parsed);

        Assert.Equal(LedgeGrabDecisionStatus.Planned, decision.Status);
        Assert.Empty(decision.Diagnostics);
        Assert.NotNull(decision.Plan);
        Assert.Equal(selector == "both" ? 2 : 1, decision.Plan!.Sides.Count);
        LedgeGrabSidePlan side = Assert.Single(decision.Plan.Sides, candidate => candidate.Side == SideOfKey(key));
        AssertTuningApplied(side, key, expectedValue);
        Assert.Equal(new[] { "object_method" }, decision.PlatformProperties.Entries.Select(e => e.Name));
        Assert.Same(parsed.Diagnostics, decision.PlatformProperties.Diagnostics);
        PropertiesBindResult<FillableProperties> bound =
            PropertiesBinder.Bind<FillableProperties>(decision.PlatformProperties);
        Assert.NotNull(bound.Value);
        Assert.Empty(bound.Diagnostics);
    }

    [Theory]
    [MemberData(nameof(GrabRejectionMatrix.WrongSideTuningKeyCases), MemberType = typeof(GrabRejectionMatrix))]
    public void TuningKeyForAnUnselectedSideIsRejectedEvenWhenItsValueIsInvalid(
        string key,
        string selector,
        string valueText)
    {
        string tuningRow = $"  {key} = {valueText}  ";
        string?[] raw = ["object_method = single", $"ledge_grab = {selector}", tuningRow];

        LedgeGrabDecision decision = Decide(raw, out PropertiesParseResult parsed);

        LedgeGrabDiagnostic diagnostic = AssertSingleError(decision, UnselectedKindOfKey(key), 2, key, tuningRow);
        AssertMentionsUnselectedSide(diagnostic);
        Assert.Empty(parsed.Diagnostics);
        Assert.Equal(new[] { "object_method" }, decision.PlatformProperties.Entries.Select(e => e.Name));
        Assert.Same(parsed.Diagnostics, decision.PlatformProperties.Diagnostics);
    }

    [Theory]
    [MemberData(nameof(GrabRejectionMatrix.TuningKeysWithoutSelectorCases), MemberType = typeof(GrabRejectionMatrix))]
    public void EveryTuningKeyWithoutSelectorIsRejectedAndPartitionedWhateverItsValue(
        string key,
        string valueText)
    {
        string tuningRow = $"  {key} = {valueText}  ";
        string?[] raw = ["object_method = single", tuningRow];

        LedgeGrabDecision decision = Decide(raw, out PropertiesParseResult parsed);

        LedgeGrabDiagnostic diagnostic = AssertSingleError(decision, WithoutSelectorKindOfKey(key), 1, key, tuningRow);
        AssertMentionsMissingSelector(diagnostic);
        Assert.Empty(parsed.Diagnostics);
        Assert.Equal(new[] { "object_method" }, decision.PlatformProperties.Entries.Select(e => e.Name));
        Assert.Same(parsed.Diagnostics, decision.PlatformProperties.Diagnostics);
    }

    [Fact]
    public void EveryTuningKeyWithoutSelectorIsReportedInRowOrderAndNoneReachThePlatformBinder()
    {
        string?[] raw =
        [
            "object_method = single",
            .. AllTuningKeys.Select(key => $"  {key} = 2  "),
            "x_boundary = outer",
        ];

        LedgeGrabDecision decision = Decide(raw, out PropertiesParseResult parsed);

        AssertAllErrorsLocated(decision, raw);
        Assert.Equal(AllTuningKeys.Length, decision.Diagnostics.Count);
        for (int i = 0; i < AllTuningKeys.Length; i++)
        {
            string key = AllTuningKeys[i];
            string row = raw[i + 1]!;
            AssertDiagnostic(decision.Diagnostics[i], WithoutSelectorKindOfKey(key), i + 1, key, row);
        }
        Assert.Empty(parsed.Diagnostics);
        Assert.Equal(
            new[] { "object_method", "x_boundary" },
            decision.PlatformProperties.Entries.Select(e => e.Name));
        Assert.Equal(new[] { 0, AllTuningKeys.Length + 1 }, decision.PlatformProperties.Entries.Select(e => e.Index));
    }

    [Theory]
    [MemberData(nameof(GrabRejectionMatrix.InvalidSelectorWithTuningKeyCases), MemberType = typeof(GrabRejectionMatrix))]
    public void InvalidSelectorBesideEveryTuningKeyReportsUnsupportedSelectorAndUnselectedKey(
        string selectorValue,
        string key)
    {
        string selectorRow = $"  LEDGE_GRAB = {selectorValue}  ";
        string tuningRow = $"  {key} = 2  ";
        string?[] raw = ["object_method = single", selectorRow, tuningRow];

        LedgeGrabDecision decision = Decide(raw, out PropertiesParseResult parsed);

        Assert.Empty(parsed.Diagnostics);
        AssertAllErrorsLocated(decision, raw);
        Assert.Equal(2, decision.Diagnostics.Count);
        AssertDiagnostic(decision.Diagnostics[0], LedgeGrabDiagnosticKind.UnsupportedSelector, 1, "LEDGE_GRAB", selectorRow);
        AssertDiagnostic(decision.Diagnostics[1], UnselectedKindOfKey(key), 2, key, tuningRow);
        AssertMentionsValue(decision.Diagnostics[0], selectorValue.Trim());
        Assert.Equal(new[] { "object_method" }, decision.PlatformProperties.Entries.Select(e => e.Name));
        Assert.Same(parsed.Diagnostics, decision.PlatformProperties.Diagnostics);
    }

    [Theory]
    [MemberData(nameof(GrabRejectionMatrix.DuplicateSelectedTuningKeyCases), MemberType = typeof(GrabRejectionMatrix))]
    public void DuplicateTuningKeyOnEveryEnabledSelectorRejectsOnceAtTheLaterDeclaration(string key, string selector)
    {
        string firstRow = $"  {key} = 2  ";
        string secondSpelling = key.ToUpperInvariant();
        string secondRow = $"  {secondSpelling} = 3  ";
        string?[] raw = ["object_method = single", $"ledge_grab = {selector}", firstRow, secondRow];

        LedgeGrabDecision decision = Decide(raw, out PropertiesParseResult parsed);

        PropertiesDiagnostic parsedDiagnostic = Assert.Single(parsed.Diagnostics);
        Assert.Equal(PropertiesDiagnosticKind.DuplicateName, parsedDiagnostic.Kind);
        Assert.Equal(PropertiesDiagnosticSeverity.Error, parsedDiagnostic.Severity);
        Assert.Equal(3, parsedDiagnostic.Index);
        Assert.Equal(secondSpelling, parsedDiagnostic.Name);
        Assert.True(LedgeGrabConfiguration.Claims(parsedDiagnostic, parsed, raw));
        AssertSingleError(decision, DuplicateKindOfKey(key), 3, secondSpelling, secondRow);
        Assert.Equal(new[] { "object_method" }, decision.PlatformProperties.Entries.Select(e => e.Name));
        Assert.Same(parsed.Diagnostics, decision.PlatformProperties.Diagnostics);
    }

    [Theory]
    [MemberData(nameof(GrabRejectionMatrix.AllTuningKeyCases), MemberType = typeof(GrabRejectionMatrix))]
    public void DuplicateTuningKeyOnAnUnselectedSideReportsDuplicateAndWrongSideAtTheSurvivingRow(string key)
    {
        string selector = OppositeSideNameOfKey(key);
        string firstRow = $"  {key} = 2  ";
        string secondSpelling = key.ToUpperInvariant();
        string secondRow = $"  {secondSpelling} = 3  ";
        string?[] raw = ["object_method = single", $"ledge_grab = {selector}", firstRow, secondRow];

        LedgeGrabDecision decision = Decide(raw, out PropertiesParseResult parsed);

        PropertiesDiagnostic parsedDiagnostic = Assert.Single(parsed.Diagnostics);
        Assert.Equal(PropertiesDiagnosticKind.DuplicateName, parsedDiagnostic.Kind);
        Assert.Equal(PropertiesDiagnosticSeverity.Error, parsedDiagnostic.Severity);
        Assert.True(LedgeGrabConfiguration.Claims(parsedDiagnostic, parsed, raw));
        AssertAllErrorsLocated(decision, raw);
        Assert.Equal(2, decision.Diagnostics.Count);
        AssertDiagnostic(decision.Diagnostics[0], DuplicateKindOfKey(key), 3, secondSpelling, secondRow);
        AssertDiagnostic(decision.Diagnostics[1], UnselectedKindOfKey(key), 3, secondSpelling, secondRow);
        Assert.Equal(new[] { "object_method" }, decision.PlatformProperties.Entries.Select(e => e.Name));
    }

    [Theory]
    [MemberData(nameof(GrabRejectionMatrix.AllTuningKeyCases), MemberType = typeof(GrabRejectionMatrix))]
    public void DuplicateTuningKeyWithoutSelectorReportsDuplicateAndMissingSelectorAtTheSurvivingRow(string key)
    {
        string firstRow = $"  {key} = 2  ";
        string secondSpelling = key.ToUpperInvariant();
        string secondRow = $"  {secondSpelling} = 3  ";
        string?[] raw = ["object_method = single", firstRow, secondRow];

        LedgeGrabDecision decision = Decide(raw, out PropertiesParseResult parsed);

        PropertiesDiagnostic parsedDiagnostic = Assert.Single(parsed.Diagnostics);
        Assert.Equal(PropertiesDiagnosticKind.DuplicateName, parsedDiagnostic.Kind);
        Assert.Equal(PropertiesDiagnosticSeverity.Error, parsedDiagnostic.Severity);
        Assert.True(LedgeGrabConfiguration.Claims(parsedDiagnostic, parsed, raw));
        AssertAllErrorsLocated(decision, raw);
        Assert.Equal(2, decision.Diagnostics.Count);
        AssertDiagnostic(decision.Diagnostics[0], DuplicateKindOfKey(key), 2, secondSpelling, secondRow);
        AssertDiagnostic(decision.Diagnostics[1], WithoutSelectorKindOfKey(key), 2, secondSpelling, secondRow);
        Assert.Equal(new[] { "object_method" }, decision.PlatformProperties.Entries.Select(e => e.Name));
    }

    [Theory]
    [MemberData(nameof(GrabRejectionMatrix.AllTuningKeyCases), MemberType = typeof(GrabRejectionMatrix))]
    public void DuplicateTuningKeyBesideInvalidSelectorReportsEveryOffenceAtItsLocator(string key)
    {
        const string selectorRow = "ledge_grab = off";
        string firstRow = $"  {key} = 2  ";
        string secondSpelling = key.ToUpperInvariant();
        string secondRow = $"  {secondSpelling} = 3  ";
        string?[] raw = ["object_method = single", selectorRow, firstRow, secondRow];

        LedgeGrabDecision decision = Decide(raw, out PropertiesParseResult parsed);

        PropertiesDiagnostic parsedDiagnostic = Assert.Single(parsed.Diagnostics);
        Assert.Equal(PropertiesDiagnosticKind.DuplicateName, parsedDiagnostic.Kind);
        Assert.Equal(PropertiesDiagnosticSeverity.Error, parsedDiagnostic.Severity);
        Assert.True(LedgeGrabConfiguration.Claims(parsedDiagnostic, parsed, raw));
        AssertAllErrorsLocated(decision, raw);
        Assert.Equal(3, decision.Diagnostics.Count);
        AssertDiagnostic(decision.Diagnostics[0], DuplicateKindOfKey(key), 3, secondSpelling, secondRow);
        AssertDiagnostic(decision.Diagnostics[1], LedgeGrabDiagnosticKind.UnsupportedSelector, 1, "ledge_grab", selectorRow);
        AssertDiagnostic(decision.Diagnostics[2], UnselectedKindOfKey(key), 3, secondSpelling, secondRow);
        Assert.Equal(new[] { "object_method" }, decision.PlatformProperties.Entries.Select(e => e.Name));
    }

    [Theory]
    [MemberData(nameof(GrabRejectionMatrix.AllTuningKeyCases), MemberType = typeof(GrabRejectionMatrix))]
    public void EmptyThenLaterDeclarationIsRejectedAtTheEmptyRowAsAnEmptyValue(string key)
    {
        string selector = SideNameOfKey(key);
        string emptyRow = $"  {key} =   ";
        string?[] raw = ["object_method = single", $"ledge_grab = {selector}", emptyRow, $"  {key} = 2  "];

        LedgeGrabDecision decision = Decide(raw, out PropertiesParseResult parsed);

        PropertiesDiagnostic parsedDiagnostic = Assert.Single(parsed.Diagnostics);
        Assert.Equal(PropertiesDiagnosticKind.EmptyValue, parsedDiagnostic.Kind);
        Assert.Equal(PropertiesDiagnosticSeverity.Warning, parsedDiagnostic.Severity);
        Assert.Equal(2, parsedDiagnostic.Index);
        Assert.True(LedgeGrabConfiguration.Claims(parsedDiagnostic, parsed, raw));
        AssertSingleError(decision, EmptyKindOfKey(key), 2, key, emptyRow);
        Assert.Equal(new[] { "object_method" }, decision.PlatformProperties.Entries.Select(e => e.Name));
    }

    [Theory]
    [MemberData(nameof(GrabRejectionMatrix.AllTuningKeyCases), MemberType = typeof(GrabRejectionMatrix))]
    public void ValidThenEmptyLaterDeclarationIsStillRejectedAtTheEmptyRow(string key)
    {
        string selector = SideNameOfKey(key);
        string emptyRow = $"  {key} =   ";
        string?[] raw = ["object_method = single", $"ledge_grab = {selector}", $"  {key} = 2  ", emptyRow];

        LedgeGrabDecision decision = Decide(raw, out PropertiesParseResult parsed);

        PropertiesDiagnostic parsedDiagnostic = Assert.Single(parsed.Diagnostics);
        Assert.Equal(PropertiesDiagnosticKind.EmptyValue, parsedDiagnostic.Kind);
        Assert.Equal(PropertiesDiagnosticSeverity.Warning, parsedDiagnostic.Severity);
        Assert.Equal(3, parsedDiagnostic.Index);
        Assert.True(LedgeGrabConfiguration.Claims(parsedDiagnostic, parsed, raw));
        AssertSingleError(decision, EmptyKindOfKey(key), 3, key, emptyRow);
        Assert.Equal(new[] { "object_method" }, decision.PlatformProperties.Entries.Select(e => e.Name));
    }

    [Fact]
    public void ValidSelectorFollowedByAnEmptyDeclarationIsRejectedAtTheEmptyRow()
    {
        string?[] raw = ["object_method = single", "ledge_grab = left", "  LEDGE_GRAB =   "];

        LedgeGrabDecision decision = Decide(raw, out PropertiesParseResult parsed);

        PropertiesDiagnostic parsedDiagnostic = Assert.Single(parsed.Diagnostics);
        Assert.Equal(PropertiesDiagnosticKind.EmptyValue, parsedDiagnostic.Kind);
        Assert.Equal(PropertiesDiagnosticSeverity.Warning, parsedDiagnostic.Severity);
        Assert.Equal(2, parsedDiagnostic.Index);
        Assert.Equal("LEDGE_GRAB", parsedDiagnostic.Name);
        Assert.True(LedgeGrabConfiguration.Claims(parsedDiagnostic, parsed, raw));
        AssertSingleError(decision, LedgeGrabDiagnosticKind.EmptySelector, 2, "LEDGE_GRAB", raw[2]!);
        Assert.Equal(new[] { "object_method" }, decision.PlatformProperties.Entries.Select(e => e.Name));
    }

    [Fact]
    public void ValidSelectorOverriddenByInvalidDuplicateReportsBothAtTheSurvivingRow()
    {
        string?[] raw = ["object_method = single", "ledge_grab = left", "ledge_grab = off"];

        LedgeGrabDecision decision = Decide(raw, out PropertiesParseResult parsed);

        PropertiesDiagnostic parsedDiagnostic = Assert.Single(parsed.Diagnostics);
        Assert.Equal(PropertiesDiagnosticKind.DuplicateName, parsedDiagnostic.Kind);
        Assert.Equal(PropertiesDiagnosticSeverity.Error, parsedDiagnostic.Severity);
        Assert.Equal(2, parsedDiagnostic.Index);
        Assert.True(LedgeGrabConfiguration.Claims(parsedDiagnostic, parsed, raw));
        AssertAllErrorsLocated(decision, raw);
        Assert.Equal(2, decision.Diagnostics.Count);
        AssertDiagnostic(decision.Diagnostics[0], LedgeGrabDiagnosticKind.DuplicateSelector, 2, "ledge_grab", raw[2]!);
        AssertDiagnostic(decision.Diagnostics[1], LedgeGrabDiagnosticKind.UnsupportedSelector, 2, "ledge_grab", raw[2]!);
        Assert.Equal(new[] { "object_method" }, decision.PlatformProperties.Entries.Select(e => e.Name));
    }

    [Fact]
    public void InvalidDuplicateSelectorBesideATuningKeyReportsEveryOffenceOnce()
    {
        string?[] raw =
        [
            "object_method = single",
            "ledge_grab = left",
            "LEDGE_GRAB = off",
            "  ledge_grab_left_anchor_x = -1.5  ",
        ];

        LedgeGrabDecision decision = Decide(raw, out PropertiesParseResult parsed);

        PropertiesDiagnostic parsedDiagnostic = Assert.Single(parsed.Diagnostics);
        Assert.Equal(PropertiesDiagnosticKind.DuplicateName, parsedDiagnostic.Kind);
        Assert.True(LedgeGrabConfiguration.Claims(parsedDiagnostic, parsed, raw));
        AssertAllErrorsLocated(decision, raw);
        Assert.Equal(3, decision.Diagnostics.Count);
        AssertDiagnostic(decision.Diagnostics[0], LedgeGrabDiagnosticKind.DuplicateSelector, 2, "LEDGE_GRAB", raw[2]!);
        AssertDiagnostic(decision.Diagnostics[1], LedgeGrabDiagnosticKind.UnsupportedSelector, 2, "LEDGE_GRAB", raw[2]!);
        AssertDiagnostic(decision.Diagnostics[2], LedgeGrabDiagnosticKind.AnchorForUnselectedSide, 3, "ledge_grab_left_anchor_x", raw[3]!);
        Assert.Equal(new[] { "object_method" }, decision.PlatformProperties.Entries.Select(e => e.Name));
    }

    [Theory]
    [MemberData(nameof(GrabRejectionMatrix.ReservedMalformedRowCases), MemberType = typeof(GrabRejectionMatrix))]
    public void ReservedMalformedRowIsAttributedOnlyBesideAValidSelectorForEverySupportedSelector(
        string selector,
        string malformedRow,
        string expectedToken)
    {
        string?[] raw = ["object_method = single", $"ledge_grab = {selector}", malformedRow];

        LedgeGrabDecision decision = Decide(raw, out PropertiesParseResult parsed);

        PropertiesDiagnostic parsedDiagnostic = Assert.Single(parsed.Diagnostics);
        Assert.Equal(PropertiesDiagnosticKind.MissingSeparator, parsedDiagnostic.Kind);
        Assert.Equal(PropertiesDiagnosticSeverity.Error, parsedDiagnostic.Severity);
        Assert.Equal(2, parsedDiagnostic.Index);
        Assert.Null(parsedDiagnostic.Name);
        Assert.True(LedgeGrabConfiguration.Claims(parsedDiagnostic, parsed, raw));
        AssertSingleError(decision, LedgeGrabDiagnosticKind.MalformedGrabRow, 2, expectedToken, malformedRow);
        Assert.Equal(new[] { "object_method" }, decision.PlatformProperties.Entries.Select(e => e.Name));
        Assert.Same(parsed.Diagnostics, decision.PlatformProperties.Diagnostics);
    }

    [Theory]
    [MemberData(nameof(GrabRejectionMatrix.UnrelatedMalformedRowCases), MemberType = typeof(GrabRejectionMatrix))]
    public void UnrelatedMalformedEmptyOrNullRowsKeepSharedDiagnosticsAndDoNotBlockEverySelector(
        string selector,
        string? unrelatedRow,
        PropertiesDiagnosticKind expectedKind,
        PropertiesDiagnosticSeverity expectedSeverity)
    {
        string?[] raw = ["object_method = single", unrelatedRow, $"ledge_grab = {selector}"];

        LedgeGrabDecision decision = Decide(raw, out PropertiesParseResult parsed);

        PropertiesDiagnostic parsedDiagnostic = Assert.Single(parsed.Diagnostics);
        Assert.Equal(expectedKind, parsedDiagnostic.Kind);
        Assert.Equal(expectedSeverity, parsedDiagnostic.Severity);
        Assert.Equal(1, parsedDiagnostic.Index);
        Assert.False(LedgeGrabConfiguration.Claims(parsedDiagnostic, parsed, raw));
        Assert.Equal(LedgeGrabDecisionStatus.Planned, decision.Status);
        Assert.Empty(decision.Diagnostics);
        Assert.NotNull(decision.Plan);
        Assert.Equal(
            selector == "both" ? 2 : 1,
            decision.Plan!.Sides.Count);
        Assert.Equal(new[] { "object_method" }, decision.PlatformProperties.Entries.Select(e => e.Name));
        Assert.Same(parsed.Diagnostics, decision.PlatformProperties.Diagnostics);
    }

    [Theory]
    [InlineData("ledge_grab = off", (int)LedgeGrabDiagnosticKind.UnsupportedSelector, 1)]
    [InlineData("ledge_grab =   ", (int)LedgeGrabDiagnosticKind.EmptySelector, 1)]
    public void MalformedReservedRowStaysSharedWithoutAValidEnablingSelector(
        string selectorRow,
        int expectedKind,
        int expectedIndex)
    {
        string?[] raw = ["object_method = single", selectorRow, "ledge_grab_extra 3"];

        LedgeGrabDecision decision = Decide(raw, out PropertiesParseResult parsed);

        AssertAllErrorsLocated(decision, raw);
        AssertSingleError(decision, (LedgeGrabDiagnosticKind)expectedKind, expectedIndex, "ledge_grab", selectorRow);
        Assert.DoesNotContain(decision.Diagnostics, diagnostic => diagnostic.Kind == LedgeGrabDiagnosticKind.MalformedGrabRow);
        PropertiesDiagnostic missingSeparator = Assert.Single(
            parsed.Diagnostics,
            diagnostic => diagnostic.Kind == PropertiesDiagnosticKind.MissingSeparator);
        Assert.Equal(2, missingSeparator.Index);
        Assert.Equal(PropertiesDiagnosticSeverity.Error, missingSeparator.Severity);
        Assert.False(LedgeGrabConfiguration.Claims(missingSeparator, parsed, raw));
        Assert.Equal(new[] { "object_method" }, decision.PlatformProperties.Entries.Select(e => e.Name));
        Assert.Same(parsed.Diagnostics, decision.PlatformProperties.Diagnostics);
    }

    [Fact]
    public void MalformedReservedRowWithValidSelectorIsClaimedWhileUnrelatedDiagnosticsStayShared()
    {
        string?[] raw =
        [
            "object_method = single",
            "not a property",
            "ledge_grab = left",
            "ledge_grab_extra 3",
            "empty_name =",
            null,
        ];

        LedgeGrabDecision decision = Decide(raw, out PropertiesParseResult parsed);

        Assert.Equal(4, parsed.Diagnostics.Count);
        bool[] expectedClaims = [false, true, false, false];
        Assert.Equal(
            expectedClaims,
            parsed.Diagnostics.Select(diagnostic => LedgeGrabConfiguration.Claims(diagnostic, parsed, raw)));
        AssertAllErrorsLocated(decision, raw);
        Assert.Equal(1, decision.Diagnostics.Count);
        AssertDiagnostic(decision.Diagnostics[0], LedgeGrabDiagnosticKind.MalformedGrabRow, 3, "ledge_grab_extra", raw[3]!);
        Assert.Equal(
            new[] { 3 },
            parsed.Diagnostics
                .Where(diagnostic => LedgeGrabConfiguration.Claims(diagnostic, parsed, raw))
                .Select(diagnostic => diagnostic.Index));
        Assert.Equal(
            new[] { 1, 4, 5 },
            parsed.Diagnostics
                .Where(diagnostic => !LedgeGrabConfiguration.Claims(diagnostic, parsed, raw))
                .Select(diagnostic => diagnostic.Index));
        Assert.Equal(new[] { "object_method" }, decision.PlatformProperties.Entries.Select(e => e.Name));
        Assert.Same(parsed.Diagnostics, decision.PlatformProperties.Diagnostics);
    }

    [Theory]
    [MemberData(nameof(GrabRejectionMatrix.UnknownGrabLookingRowCases), MemberType = typeof(GrabRejectionMatrix))]
    public void WellFormedUnknownGrabLookingKeyStaysWithBinderAsWarningForEverySupportedSelector(
        string selector,
        string unknownRow,
        string unknownName,
        string unknownValue)
    {
        string?[] raw = ["object_method = single", unknownRow, $"ledge_grab = {selector}"];

        LedgeGrabDecision decision = Decide(raw, out PropertiesParseResult parsed);

        Assert.Empty(parsed.Diagnostics);
        Assert.Equal(LedgeGrabDecisionStatus.Planned, decision.Status);
        Assert.Empty(decision.Diagnostics);
        Assert.NotNull(decision.Plan);
        LedgeGrabSide[] expectedSides = selector == "both"
            ? [LedgeGrabSide.Left, LedgeGrabSide.Right]
            : [selector == "left" ? LedgeGrabSide.Left : LedgeGrabSide.Right];
        Assert.Equal(expectedSides, decision.Plan!.Sides.Select(side => side.Side));
        foreach (LedgeGrabSidePlan side in decision.Plan.Sides)
        {
            AssertDefaultGeometry(side, side.Side, side.Side == LedgeGrabSide.Left ? 0.15625f : -0.15625f);
        }
        Assert.Equal(
            new[] { "object_method", unknownName },
            decision.PlatformProperties.Entries.Select(e => e.Name));
        Assert.Equal(new[] { "single", unknownValue }, decision.PlatformProperties.Entries.Select(e => e.Value));
        Assert.Equal(new[] { 0, 1 }, decision.PlatformProperties.Entries.Select(e => e.Index));
        Assert.Same(parsed.Diagnostics, decision.PlatformProperties.Diagnostics);
        PropertiesBindResult<FillableProperties> bound =
            PropertiesBinder.Bind<FillableProperties>(decision.PlatformProperties);
        Assert.NotNull(bound.Value);
        PropertiesDiagnostic warning = Assert.Single(bound.Diagnostics);
        Assert.Equal(PropertiesDiagnosticKind.UnknownKey, warning.Kind);
        Assert.Equal(PropertiesDiagnosticSeverity.Warning, warning.Severity);
        Assert.Equal(unknownName, warning.Name);
        Assert.Equal(1, warning.Index);
        AssertMentionsValue(warning, unknownName);
    }

    [Theory]
    [MemberData(nameof(GrabRejectionMatrix.UnknownEmptyGrabLookingRowCases), MemberType = typeof(GrabRejectionMatrix))]
    public void UnknownGrabLookingKeyWithEmptyValueKeepsSharedWarningAndGainsNoGrabMeaning(
        string selector,
        string unknownRow,
        string unknownName)
    {
        string?[] raw = ["object_method = single", unknownRow, $"ledge_grab = {selector}"];

        LedgeGrabDecision decision = Decide(raw, out PropertiesParseResult parsed);

        PropertiesDiagnostic parsedDiagnostic = Assert.Single(parsed.Diagnostics);
        Assert.Equal(PropertiesDiagnosticKind.EmptyValue, parsedDiagnostic.Kind);
        Assert.Equal(PropertiesDiagnosticSeverity.Warning, parsedDiagnostic.Severity);
        Assert.Equal(1, parsedDiagnostic.Index);
        Assert.Equal(unknownName, parsedDiagnostic.Name);
        Assert.False(LedgeGrabConfiguration.Claims(parsedDiagnostic, parsed, raw));
        Assert.Equal(LedgeGrabDecisionStatus.Planned, decision.Status);
        Assert.Empty(decision.Diagnostics);
        Assert.NotNull(decision.Plan);
        Assert.Equal(selector == "both" ? 2 : 1, decision.Plan!.Sides.Count);
        Assert.Equal(new[] { "object_method" }, decision.PlatformProperties.Entries.Select(e => e.Name));
        Assert.Same(parsed.Diagnostics, decision.PlatformProperties.Diagnostics);
        PropertiesBindResult<FillableProperties> bound =
            PropertiesBinder.Bind<FillableProperties>(decision.PlatformProperties);
        Assert.NotNull(bound.Value);
        Assert.Empty(bound.Diagnostics);
    }

    [Theory]
    [InlineData("left")]
    [InlineData("right")]
    [InlineData("both")]
    public void DuplicateUnknownGrabLookingKeyKeepsSharedDuplicateToleranceAndGainsNoGrabMeaning(string selector)
    {
        string?[] raw =
        [
            "object_method = single",
            "ledge_grab_typo = 2",
            "LEDGE_GRAB_TYPO = 3",
            $"ledge_grab = {selector}",
        ];

        LedgeGrabDecision decision = Decide(raw, out PropertiesParseResult parsed);

        PropertiesDiagnostic parsedDiagnostic = Assert.Single(parsed.Diagnostics);
        Assert.Equal(PropertiesDiagnosticKind.DuplicateName, parsedDiagnostic.Kind);
        Assert.Equal(PropertiesDiagnosticSeverity.Error, parsedDiagnostic.Severity);
        Assert.Equal(2, parsedDiagnostic.Index);
        Assert.Equal("LEDGE_GRAB_TYPO", parsedDiagnostic.Name);
        Assert.False(LedgeGrabConfiguration.Claims(parsedDiagnostic, parsed, raw));
        Assert.Equal(LedgeGrabDecisionStatus.Planned, decision.Status);
        Assert.Empty(decision.Diagnostics);
        Assert.NotNull(decision.Plan);
        Assert.Equal(selector == "both" ? 2 : 1, decision.Plan!.Sides.Count);
        Assert.Equal(
            new[] { "object_method", "LEDGE_GRAB_TYPO" },
            decision.PlatformProperties.Entries.Select(e => e.Name));
        Assert.Equal(new[] { "single", "3" }, decision.PlatformProperties.Entries.Select(e => e.Value));
        Assert.Equal(new[] { 0, 2 }, decision.PlatformProperties.Entries.Select(e => e.Index));
        Assert.Same(parsed.Diagnostics, decision.PlatformProperties.Diagnostics);
        PropertiesBindResult<FillableProperties> bound =
            PropertiesBinder.Bind<FillableProperties>(decision.PlatformProperties);
        Assert.NotNull(bound.Value);
        PropertiesDiagnostic warning = Assert.Single(bound.Diagnostics);
        Assert.Equal(PropertiesDiagnosticKind.UnknownKey, warning.Kind);
        Assert.Equal(PropertiesDiagnosticSeverity.Warning, warning.Severity);
        Assert.Equal("LEDGE_GRAB_TYPO", warning.Name);
        Assert.Equal(2, warning.Index);
    }

    [Fact]
    public void UnknownGrabLookingKeysNeverOverrideRecognizedTuningOrAlterThePlan()
    {
        string?[] raw =
        [
            "object_method = single",
            "ledge_grab = both",
            "ledge_grab_left_size_x = 3",
            "ledge_grab_left_size_x_extra = 90",
            "ledge_grab_typo = 7",
            "ledge_grab_right_anchor_y = -4",
            "ledge_grab_right_anchor_y_extra = 20",
        ];

        LedgeGrabDecision decision = Decide(raw, out PropertiesParseResult parsed);

        Assert.Empty(parsed.Diagnostics);
        Assert.Equal(LedgeGrabDecisionStatus.Planned, decision.Status);
        Assert.Empty(decision.Diagnostics);
        Assert.NotNull(decision.Plan);
        LedgeGrabSidePlan left = decision.Plan!.Sides[0];
        LedgeGrabSidePlan right = decision.Plan.Sides[1];
        Assert.Equal(3f, left.SizeX);
        Assert.Equal(1f, left.SizeY);
        Assert.Equal(1f, right.SizeX);
        Assert.Equal(-4f, right.AnchorY);
        Assert.Equal(
            new[]
            {
                "object_method",
                "ledge_grab_left_size_x_extra",
                "ledge_grab_typo",
                "ledge_grab_right_anchor_y_extra",
            },
            decision.PlatformProperties.Entries.Select(e => e.Name));
        Assert.Same(parsed.Diagnostics, decision.PlatformProperties.Diagnostics);
        PropertiesBindResult<FillableProperties> bound =
            PropertiesBinder.Bind<FillableProperties>(decision.PlatformProperties);
        Assert.NotNull(bound.Value);
        Assert.Equal(3, bound.Diagnostics.Count);
        Assert.All(bound.Diagnostics, diagnostic =>
        {
            Assert.Equal(PropertiesDiagnosticKind.UnknownKey, diagnostic.Kind);
            Assert.Equal(PropertiesDiagnosticSeverity.Warning, diagnostic.Severity);
        });
        Assert.Equal(
            new[] { "ledge_grab_left_size_x_extra", "ledge_grab_typo", "ledge_grab_right_anchor_y_extra" },
            bound.Diagnostics.Select(diagnostic => diagnostic.Name));
    }

    [Fact]
    public void ClaimsSeparatesRecognizedEmptyGrabKeysFromUnrelatedAndUnattributedDiagnostics()
    {
        string?[] raw =
        [
            "ledge_grab =",
            "ledge_grab_left_size_x =",
            "ledge_grab_right_anchor_y =",
            "object_method =",
            "empty_name =",
            "ledge_grab_typo =",
            null,
            "garbage",
            "ledge_grab_extra 2",
        ];

        LedgeGrabDecision decision = Decide(raw, out PropertiesParseResult parsed);

        Assert.Equal(9, parsed.Diagnostics.Count);
        bool[] expectedClaims =
        [
            true, true, true, false, false, false, false, false, false,
        ];
        Assert.Equal(
            expectedClaims,
            parsed.Diagnostics.Select(diagnostic => LedgeGrabConfiguration.Claims(diagnostic, parsed, raw)));
        AssertAllErrorsLocated(decision, raw);
        Assert.Equal(3, decision.Diagnostics.Count);
        AssertDiagnostic(decision.Diagnostics[0], LedgeGrabDiagnosticKind.EmptySelector, 0, "ledge_grab", raw[0]!);
        AssertDiagnostic(decision.Diagnostics[1], LedgeGrabDiagnosticKind.EmptyGeometryValue, 1, "ledge_grab_left_size_x", raw[1]!);
        AssertDiagnostic(decision.Diagnostics[2], LedgeGrabDiagnosticKind.EmptyAnchorValue, 2, "ledge_grab_right_anchor_y", raw[2]!);
        Assert.Same(parsed, decision.PlatformProperties);
        Assert.Equal(new[] { 0, 1, 2 }, decision.Diagnostics.Select(diagnostic => diagnostic.PropertyIndex));
        Assert.Equal(
            Enumerable.Range(0, parsed.Diagnostics.Count)
                .Where(index => LedgeGrabConfiguration.Claims(parsed.Diagnostics[index], parsed, raw)),
            decision.Diagnostics.Select(diagnostic => diagnostic.PropertyIndex));
    }

    [Fact]
    public void ClaimsTakesReservedMissingSeparatorRowsOnlyWithAValidEnablingSelector()
    {
        string?[] raw =
        [
            "object_method = single",
            "ledge_grab = left",
            "ledge_grab_extra 2",
            "  LEDGE_GRAB 3",
            "ledge_grab_left_size_x 1",
            "ledge_grabfoo 2",
            "garbage 2",
            "ledge_gr\u0430b_extra 2",
            " = x",
            null,
            "empty_name =",
            "ledge_grab_left_size_x =",
            "ledge_grab = ",
        ];

        LedgeGrabDecision decision = Decide(raw, out PropertiesParseResult parsed);

        Assert.Equal(11, parsed.Diagnostics.Count);
        bool[] expectedClaims =
        [
            true, true, true, false, false, false, false, false, false, true, true,
        ];
        bool[] actualClaims = parsed.Diagnostics
            .Select(diagnostic => LedgeGrabConfiguration.Claims(diagnostic, parsed, raw))
            .ToArray();
        Assert.Equal(expectedClaims, actualClaims);
        Assert.Equal(
            new[] { 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12 },
            parsed.Diagnostics.Select(diagnostic => diagnostic.Index));
        AssertAllErrorsLocated(decision, raw);
        Assert.Equal(5, decision.Diagnostics.Count);
        AssertDiagnostic(decision.Diagnostics[0], LedgeGrabDiagnosticKind.MalformedGrabRow, 2, "ledge_grab_extra", raw[2]!);
        AssertDiagnostic(decision.Diagnostics[1], LedgeGrabDiagnosticKind.MalformedGrabRow, 3, "LEDGE_GRAB", raw[3]!);
        AssertDiagnostic(decision.Diagnostics[2], LedgeGrabDiagnosticKind.MalformedGrabRow, 4, "ledge_grab_left_size_x", raw[4]!);
        AssertDiagnostic(decision.Diagnostics[3], LedgeGrabDiagnosticKind.EmptyGeometryValue, 11, "ledge_grab_left_size_x", raw[11]!);
        AssertDiagnostic(decision.Diagnostics[4], LedgeGrabDiagnosticKind.EmptySelector, 12, "ledge_grab", raw[12]!);
        Assert.Equal(
            parsed.Diagnostics
                .Where(diagnostic => LedgeGrabConfiguration.Claims(diagnostic, parsed, raw))
                .Select(diagnostic => diagnostic.Index),
            decision.Diagnostics.Select(diagnostic => diagnostic.PropertyIndex));
        Assert.Equal(new[] { "object_method" }, decision.PlatformProperties.Entries.Select(e => e.Name));
        Assert.Same(parsed.Diagnostics, decision.PlatformProperties.Diagnostics);
    }

    [Fact]
    public void ClaimsIgnoresUnknownGrabLookingDiagnosticsAndMatchesEveryOwnedDuplicate()
    {
        string?[] raw =
        [
            "ledge_grab = both",
            "ledge_grab_typo = 2",
            "LEDGE_GRAB_TYPO = 3",
            "ledge_grab_typo =",
            "ledge_grab_left_size_x = 2",
            "ledge_grab_left_size_x = 3",
            "ledge_grab_right_anchor_x = -1",
            "ledGE_GRAB_right_anchor_X = -2",
            "ledge_grab =",
            "ledge_grab_extra 2",
            "not a property",
            null,
        ];

        LedgeGrabDecision decision = Decide(raw, out PropertiesParseResult parsed);

        Assert.Equal(8, parsed.Diagnostics.Count);
        bool[] expectedClaims =
        [
            false, false, true, true, true, true, false, false,
        ];
        bool[] actualClaims = parsed.Diagnostics
            .Select(diagnostic => LedgeGrabConfiguration.Claims(diagnostic, parsed, raw))
            .ToArray();
        Assert.Equal(expectedClaims, actualClaims);
        Assert.Equal(
            new[] { 2, 3, 5, 7, 8, 9, 10, 11 },
            parsed.Diagnostics.Select(diagnostic => diagnostic.Index));
        AssertAllErrorsLocated(decision, raw);
        Assert.Equal(4, decision.Diagnostics.Count);
        AssertDiagnostic(decision.Diagnostics[0], LedgeGrabDiagnosticKind.DuplicateGeometryKey, 5, "ledge_grab_left_size_x", raw[5]!);
        AssertDiagnostic(decision.Diagnostics[1], LedgeGrabDiagnosticKind.DuplicateAnchorKey, 7, "ledGE_GRAB_right_anchor_X", raw[7]!);
        AssertDiagnostic(decision.Diagnostics[2], LedgeGrabDiagnosticKind.EmptySelector, 8, "ledge_grab", raw[8]!);
        AssertDiagnostic(decision.Diagnostics[3], LedgeGrabDiagnosticKind.MalformedGrabRow, 9, "ledge_grab_extra", raw[9]!);
        int[] claimedIndices = parsed.Diagnostics
            .Where(diagnostic => LedgeGrabConfiguration.Claims(diagnostic, parsed, raw))
            .Select(diagnostic => diagnostic.Index)
            .ToArray();
        Assert.Equal(new[] { 5, 7, 8, 9 }, claimedIndices);
        Assert.Equal(claimedIndices, decision.Diagnostics.Select(diagnostic => diagnostic.PropertyIndex));
        PropertiesEntry survivingUnknown = Assert.Single(decision.PlatformProperties.Entries);
        Assert.Equal("LEDGE_GRAB_TYPO", survivingUnknown.Name);
        Assert.Equal("3", survivingUnknown.Value);
        Assert.Equal(2, survivingUnknown.Index);
        Assert.Same(parsed.Diagnostics, decision.PlatformProperties.Diagnostics);
    }
}
