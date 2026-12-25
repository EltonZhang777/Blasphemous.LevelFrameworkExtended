using Blasphemous.LevelFrameworkExtended.ObjectModifiers.Properties;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using Xunit;

namespace Blasphemous.LevelFrameworkExtended.PropertiesBinderTests;

/// <summary>
/// Type that exists only in this test file. It is never mentioned by the binder, never registered
/// anywhere and has no hand-written schema: the only declaration of its keys is the
/// <see cref="JsonPropertyAttribute"/> on each property below. If the binder can bind it, the known
/// names must have come from reflecting the target type itself.
/// </summary>
public sealed class BinderProbeProperties
{
    [JsonProperty("count")]
    public int Count { get; set; }

    [JsonProperty("enabled")]
    public bool Enabled { get; set; }

    [JsonProperty("label")]
    public string? Label { get; set; }

    [JsonProperty("ratio")]
    public double Ratio { get; set; }

    [JsonProperty("probe_mode")]
    [JsonConverter(typeof(StringEnumConverter))]
    public BinderProbeMode Mode { get; set; } = BinderProbeMode.Alpha;

    /// <summary>Deliberately undeclared, so the binder must warn about it.</summary>
    public string NotAJsonProperty { get; set; } = string.Empty;
}

/// <summary>Enum used only by <see cref="BinderProbeProperties"/>.</summary>
public enum BinderProbeMode
{
    Alpha,
    Beta
}

public class PropertiesBinderTests
{
    // Every properties group that a properties consumer actually parses: the five shipped in
    // resources/levels/Level Framework Extended/D17Z01S01.json and the two in
    // test/sample-d08z01s01/D08Z01S01.json, copied verbatim. Expected values in the assertions
    // below are the literals from those files, never values read back from the binder.
    //
    // Three further in-repo files hold properties that are deliberately outside this corpus:
    // test/empty-object-creator-d01z01s01/D01Z01S01.json and
    // test/empty-object-creator-d01z04s19/D01Z04S19.json declare 'opaque = ...' placeholders for
    // the 'empty' type, whose EmptyModifier never reads ObjectData at all, and
    // test/blood-platform-graph-d20z02s01/D20Z02S01.json uses the BloodPlatformGraph grammar
    // (semicolon-separated fields, bracketed vectors) that ADR 0004 keeps out of this contract.
    // Binding any of them to FillableProperties or LadderProperties would report UnknownKey
    // warnings, so a corpus that asserts clean valid input cannot include them.
    private static readonly string[] DroppableFillRow =
    [
        "object_method = fill",
        "x_boundary = inner",
        "x_adjust = left",
        "y_boundary = none",
        "left = -989",
        "right = -977"
    ];

    private static readonly string[] DroppableBoundRow =
    [
        "object_method = fill",
        "x_boundary = none",
        "y_boundary = inner",
        "y_adjust = top",
        "top = 42",
        "bottom = 26"
    ];

    private static readonly string[] Ladder20Row =
    [
        "object_method = fill",
        "y_boundary = inner",
        "top = 42.3",
        "bottom = 20",
        "y_adjust = top"
    ];

    private static readonly string[] Ladder30Row =
    [
        "object_method = fill",
        "y_boundary = inner",
        "top = 42.3",
        "bottom = 30",
        "y_adjust = top"
    ];

    private static readonly string[] Ladder17Row =
    [
        "object_method = fill",
        "y_boundary = inner",
        "top = 42.3",
        "bottom = 17",
        "y_adjust = top"
    ];

    private static readonly string[] LadderJondoRow =
    [
        "object_method = fill",
        "y_boundary = inner",
        "y_adjust = top",
        "top = 18",
        "bottom = 10"
    ];

    private static readonly string[] PlatformSolidBrotherhood1Row =
    [
        "object_method = fill",
        "x_boundary = inner",
        "x_adjust = left",
        "y_boundary = none",
        "left = -24",
        "right = -16"
    ];

    [Fact]
    public void BindsDroppableFillRowFromFixture()
    {
        PropertiesBindResult<FillableProperties> result = PropertiesBinder.Bind<FillableProperties>(DroppableFillRow);

        Assert.Empty(result.Diagnostics);
        FillableProperties props = Assert.IsType<FillableProperties>(result.Value);
        Assert.Equal(FillableProperties.ObjectMethod.Fill, props.Method);
        Assert.Equal(FillableProperties.BoundaryType.Inner, props.XBoundary);
        Assert.Equal(FillableProperties.XAdjustDirection.Left, props.XAdjust);
        Assert.Equal(FillableProperties.BoundaryType.None, props.YBoundary);
        Assert.Equal(-989f, props.Left!.Value);
        Assert.Equal(-977f, props.Right!.Value);
        Assert.Null(props.Top);
        Assert.Null(props.Bottom);
    }

    [Fact]
    public void BindsDroppableBoundRowFromFixture()
    {
        PropertiesBindResult<FillableProperties> result = PropertiesBinder.Bind<FillableProperties>(DroppableBoundRow);

        Assert.Empty(result.Diagnostics);
        FillableProperties props = Assert.IsType<FillableProperties>(result.Value);
        Assert.Equal(FillableProperties.ObjectMethod.Fill, props.Method);
        Assert.Equal(FillableProperties.BoundaryType.None, props.XBoundary);
        Assert.Equal(FillableProperties.BoundaryType.Inner, props.YBoundary);
        Assert.Equal(FillableProperties.YAdjustDirection.Top, props.YAdjust);
        Assert.Equal(42f, props.Top!.Value);
        Assert.Equal(26f, props.Bottom!.Value);
        Assert.Null(props.Left);
        Assert.Null(props.Right);
    }

    [Fact]
    public void BindsLadderRowWithBottom20FromFixture()
    {
        PropertiesBindResult<LadderProperties> result = PropertiesBinder.Bind<LadderProperties>(Ladder20Row);

        Assert.Empty(result.Diagnostics);
        LadderProperties props = Assert.IsType<LadderProperties>(result.Value);
        Assert.Equal(LadderProperties.ObjectMethod.Fill, props.Method);
        Assert.Equal(LadderProperties.BoundaryType.Inner, props.YBoundary);
        Assert.Equal(42.3f, props.Top!.Value);
        Assert.Equal(20f, props.Bottom!.Value);
        Assert.Equal(FillableProperties.YAdjustDirection.Top, props.YAdjust);
    }

    [Fact]
    public void BindsLadderRowWithBottom30FromFixture()
    {
        PropertiesBindResult<LadderProperties> result = PropertiesBinder.Bind<LadderProperties>(Ladder30Row);

        Assert.Empty(result.Diagnostics);
        LadderProperties props = Assert.IsType<LadderProperties>(result.Value);
        Assert.Equal(42.3f, props.Top!.Value);
        Assert.Equal(30f, props.Bottom!.Value);
    }

    [Fact]
    public void BindsLadderRowWithBottom17FromFixture()
    {
        PropertiesBindResult<LadderProperties> result = PropertiesBinder.Bind<LadderProperties>(Ladder17Row);

        Assert.Empty(result.Diagnostics);
        LadderProperties props = Assert.IsType<LadderProperties>(result.Value);
        Assert.Equal(42.3f, props.Top!.Value);
        Assert.Equal(17f, props.Bottom!.Value);
    }

    [Fact]
    public void BindsLadderJondoRowFromSampleFixture()
    {
        // test/sample-d08z01s01/D08Z01S01.json:101-107, the 'ladder-jondo' group.
        PropertiesBindResult<LadderProperties> result = PropertiesBinder.Bind<LadderProperties>(LadderJondoRow);

        Assert.Empty(result.Diagnostics);
        LadderProperties props = Assert.IsType<LadderProperties>(result.Value);
        Assert.Equal(LadderProperties.ObjectMethod.Fill, props.Method);
        // YBoundary and YAdjust equal their declared defaults here, so these two lines cannot tell
        // "applied" from "untouched"; the empty diagnostic list above is what proves the keys were
        // recognised. Value application is proven separately by KnownNamesComeFromEachTypeSeparately
        // and BadEnumValueOnlyAffectsThatProperty.
        Assert.Equal(LadderProperties.BoundaryType.Inner, props.YBoundary);
        Assert.Equal(FillableProperties.YAdjustDirection.Top, props.YAdjust);
        Assert.Equal(18f, props.Top!.Value);
        Assert.Equal(10f, props.Bottom!.Value);
    }

    [Fact]
    public void BindsPlatformSolidBrotherhood1RowFromSampleFixture()
    {
        // test/sample-d08z01s01/D08Z01S01.json:144-151, the 'platform-solid-brotherhood-1' group.
        PropertiesBindResult<FillableProperties> result = PropertiesBinder.Bind<FillableProperties>(PlatformSolidBrotherhood1Row);

        Assert.Empty(result.Diagnostics);
        FillableProperties props = Assert.IsType<FillableProperties>(result.Value);
        Assert.Equal(FillableProperties.ObjectMethod.Fill, props.Method);
        Assert.Equal(FillableProperties.BoundaryType.Inner, props.XBoundary);
        // XAdjust and YBoundary equal their declared defaults here, so these two lines cannot tell
        // "applied" from "untouched"; the empty diagnostic list above is what proves the keys were
        // recognised. Value application is proven separately by KnownNamesComeFromEachTypeSeparately
        // and BadEnumValueOnlyAffectsThatProperty.
        Assert.Equal(FillableProperties.XAdjustDirection.Left, props.XAdjust);
        Assert.Equal(FillableProperties.BoundaryType.None, props.YBoundary);
        Assert.Equal(-24f, props.Left!.Value);
        Assert.Equal(-16f, props.Right!.Value);
    }

    [Fact]
    public void EveryFixtureGroupBindsWithoutAnyDiagnostic()
    {
        // The five shipped groups (two fillable, plus three ladder rows that differ only in
        // 'bottom') and the two sample-fixture groups must all stay clean now that enumeration
        // values are validated, which is what proves valid input is unaffected.
        Assert.Empty(PropertiesBinder.Bind<FillableProperties>(DroppableFillRow).Diagnostics);
        Assert.Empty(PropertiesBinder.Bind<FillableProperties>(DroppableBoundRow).Diagnostics);
        Assert.Empty(PropertiesBinder.Bind<LadderProperties>(Ladder20Row).Diagnostics);
        Assert.Empty(PropertiesBinder.Bind<LadderProperties>(Ladder30Row).Diagnostics);
        Assert.Empty(PropertiesBinder.Bind<LadderProperties>(Ladder17Row).Diagnostics);
        Assert.Empty(PropertiesBinder.Bind<LadderProperties>(LadderJondoRow).Diagnostics);
        Assert.Empty(PropertiesBinder.Bind<FillableProperties>(PlatformSolidBrotherhood1Row).Diagnostics);
    }

    [Fact]
    public void KnownNamesAreDerivedFromTheTargetTypeAlone()
    {
        // AC3 direct evidence. BinderProbeProperties is declared only in this file, and the binder
        // has no mapping table or registration call for it. It binds because the schema is
        // reflected from [JsonProperty] on the type.
        PropertiesBindResult<BinderProbeProperties> result = PropertiesBinder.Bind<BinderProbeProperties>(new[]
        {
            "count = 7",
            "enabled = true",
            "label = hello",
            "ratio = 2.5",
            "probe_mode = Beta"
        });

        Assert.Empty(result.Diagnostics);
        BinderProbeProperties props = Assert.IsType<BinderProbeProperties>(result.Value);
        Assert.Equal(7, props.Count);
        Assert.True(props.Enabled);
        Assert.Equal("hello", props.Label);
        Assert.Equal(2.5, props.Ratio);
        Assert.Equal(BinderProbeMode.Beta, props.Mode);
    }

    [Fact]
    public void UndeclaredNameOnProbeTypeIsWarnedThenIgnored()
    {
        // 'NotAJsonProperty' is a real public property of the probe type - it simply carries no
        // [JsonProperty]. Binding is driven by the attribute, not by the CLR shape of the type, so
        // it must still be reported as unknown even though the member exists.
        PropertiesBindResult<BinderProbeProperties> result = PropertiesBinder.Bind<BinderProbeProperties>(new[]
        {
            "NotAJsonProperty = 1",
            "count = 3"
        });

        PropertiesDiagnostic diagnostic = Assert.Single(result.Diagnostics);
        Assert.Equal(PropertiesDiagnosticKind.UnknownKey, diagnostic.Kind);
        Assert.Equal(PropertiesDiagnosticSeverity.Warning, diagnostic.Severity);
        Assert.Equal("NotAJsonProperty", diagnostic.Name);
        Assert.Equal(3, result.Value!.Count);
        Assert.Equal(string.Empty, result.Value!.NotAJsonProperty);
    }

    [Fact]
    public void ProbeTypeDeclaresOneKeyThatPlainPropertiesDoNot()
    {
        // Same value, two types: only the probe type declares 'probe_mode', and only
        // FillableProperties declares 'object_method'. Neither schema can be a hard-coded list.
        PropertiesBindResult<BinderProbeProperties> probe = PropertiesBinder.Bind<BinderProbeProperties>(new[] { "object_method = fill" });
        PropertiesBindResult<FillableProperties> fillable = PropertiesBinder.Bind<FillableProperties>(new[] { "probe_mode = Alpha" });

        Assert.Single(probe.Diagnostics, diagnostic => diagnostic.Kind == PropertiesDiagnosticKind.UnknownKey);
        Assert.Single(fillable.Diagnostics, diagnostic => diagnostic.Kind == PropertiesDiagnosticKind.UnknownKey);
    }

    [Fact]
    public void EveryNameTheTypeDeclaresIsKnownToTheSchema()
    {
        // Derived from typeof(T) itself, so a newly added [JsonProperty] is covered automatically
        // and this test never needs hand maintenance.
        List<string> declared = DeclaredNames(typeof(FillableProperties)).ToList();
        Assert.NotEmpty(declared);

        foreach (string name in declared)
        {
            PropertiesBindResult<FillableProperties> result = PropertiesBinder.Bind<FillableProperties>(new[] { name + " = 1" });

            Assert.DoesNotContain(
                result.Diagnostics,
                diagnostic => diagnostic.Kind == PropertiesDiagnosticKind.UnknownKey);
        }
    }

    [Fact]
    public void EveryNumericPropertyBindsItsValue()
    {
        List<PropertyInfo> numeric = typeof(FillableProperties)
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(property => property.PropertyType == typeof(float?))
            .ToList();
        Assert.NotEmpty(numeric);

        foreach (PropertyInfo property in numeric)
        {
            string name = DeclaredName(property);
            PropertiesBindResult<FillableProperties> result = PropertiesBinder.Bind<FillableProperties>(new[] { name + " = 12.5" });

            Assert.Empty(result.Diagnostics);
            Assert.Equal(12.5f, (float?)property.GetValue(result.Value!)!);
        }
    }

    [Fact]
    public void EveryEnumPropertyRejectsAnUndeclaredNumericValue()
    {
        List<PropertyInfo> enums = typeof(FillableProperties)
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(property => property.PropertyType.IsEnum)
            .ToList();
        Assert.NotEmpty(enums);

        foreach (PropertyInfo property in enums)
        {
            string name = DeclaredName(property);
            PropertiesBindResult<FillableProperties> result = PropertiesBinder.Bind<FillableProperties>(new[] { name + " = 42" });

            PropertiesDiagnostic diagnostic = Assert.Single(result.Diagnostics);
            Assert.Equal(PropertiesDiagnosticKind.FieldBindFailed, diagnostic.Kind);
            Assert.Equal(name, diagnostic.Name);
        }
    }

    [Fact]
    public void SplitsAndBindsInOneCall()
    {
        PropertiesBindResult<FillableProperties> result = PropertiesBinder.Bind<FillableProperties>(
            new[] { "   object_method   =   fill   ", "left = -989" });

        Assert.Empty(result.Diagnostics);
        FillableProperties props = Assert.IsType<FillableProperties>(result.Value);
        Assert.Equal(FillableProperties.ObjectMethod.Fill, props.Method);
        Assert.Equal(-989f, props.Left!.Value);
    }

    [Fact]
    public void NullArrayYieldsDeclaredDefaults()
    {
        PropertiesBindResult<FillableProperties> result = PropertiesBinder.Bind<FillableProperties>((string?[]?)null);

        Assert.Empty(result.Diagnostics);
        FillableProperties props = Assert.IsType<FillableProperties>(result.Value);
        Assert.Equal(FillableProperties.ObjectMethod.Single, props.Method);
        Assert.Equal(FillableProperties.BoundaryType.None, props.XBoundary);
        Assert.Null(props.Top);
    }

    [Fact]
    public void EmptyArrayYieldsDeclaredDefaults()
    {
        PropertiesBindResult<LadderProperties> result = PropertiesBinder.Bind<LadderProperties>(new string[0]);

        Assert.Empty(result.Diagnostics);
        LadderProperties props = Assert.IsType<LadderProperties>(result.Value);
        Assert.Equal(LadderProperties.ObjectMethod.Single, props.Method);
        Assert.Equal(LadderProperties.BoundaryType.Inner, props.YBoundary);
    }

    [Fact]
    public void EnumValueIsNotCaseConverted()
    {
        // The old splitter applied ToLower() to every value. The binder must accept the author's
        // own casing instead, so both spellings of a member have to bind.
        PropertiesBindResult<FillableProperties> lower = PropertiesBinder.Bind<FillableProperties>(new[] { "object_method = fill" });
        PropertiesBindResult<FillableProperties> upper = PropertiesBinder.Bind<FillableProperties>(new[] { "object_method = FILL" });
        PropertiesBindResult<FillableProperties> mixed = PropertiesBinder.Bind<FillableProperties>(new[] { "object_method = Fill" });

        Assert.Empty(lower.Diagnostics);
        Assert.Empty(upper.Diagnostics);
        Assert.Empty(mixed.Diagnostics);
        Assert.Equal(FillableProperties.ObjectMethod.Fill, lower.Value!.Method);
        Assert.Equal(FillableProperties.ObjectMethod.Fill, upper.Value!.Method);
        Assert.Equal(FillableProperties.ObjectMethod.Fill, mixed.Value!.Method);
    }

    [Fact]
    public void TurkishCultureDoesNotBreakBinding()
    {
        // ADR 0004 defect 3: with CurrentCulture set to tr-TR, ToLower() folded 'Inner' to 'ınner'
        // and the enum conversion threw. Binding must be independent of the current culture.
        CultureInfo original = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

            PropertiesBindResult<FillableProperties> result = PropertiesBinder.Bind<FillableProperties>(
                new[] { "y_boundary = Inner", "object_method = Single" });

            Assert.Empty(result.Diagnostics);
            Assert.Equal(FillableProperties.BoundaryType.Inner, result.Value!.YBoundary);
            Assert.Equal(FillableProperties.ObjectMethod.Single, result.Value!.Method);
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }

    [Fact]
    public void KeyIsMatchedIgnoringCase()
    {
        PropertiesBindResult<FillableProperties> result = PropertiesBinder.Bind<FillableProperties>(
            new[] { "OBJECT_METHOD = fill", "Left = -989" });

        Assert.Empty(result.Diagnostics);
        FillableProperties props = Assert.IsType<FillableProperties>(result.Value);
        Assert.Equal(FillableProperties.ObjectMethod.Fill, props.Method);
        Assert.Equal(-989f, props.Left!.Value);
    }

    [Fact]
    public void UnknownKeyIsWarnedThenIgnored()
    {
        PropertiesBindResult<FillableProperties> result = PropertiesBinder.Bind<FillableProperties>(
            new[] { "object_method = fill", "not_a_real_key = 5" });

        PropertiesDiagnostic diagnostic = Assert.Single(result.Diagnostics);
        Assert.Equal(PropertiesDiagnosticKind.UnknownKey, diagnostic.Kind);
        Assert.Equal(PropertiesDiagnosticSeverity.Warning, diagnostic.Severity);
        Assert.Equal("not_a_real_key", diagnostic.Name);
        Assert.Equal(1, diagnostic.Index);
        Assert.Contains("not_a_real_key", diagnostic.Message);
        Assert.Equal(FillableProperties.ObjectMethod.Fill, result.Value!.Method);
    }

    [Fact]
    public void UnknownKeyDoesNotPreventKnownKeysFromBinding()
    {
        PropertiesBindResult<FillableProperties> result = PropertiesBinder.Bind<FillableProperties>(
            new[] { "bogus = 1", "object_method = fill", "other = 2", "left = -989" });

        Assert.Equal(2, result.Diagnostics.Count);
        Assert.All(result.Diagnostics, diagnostic => Assert.Equal(PropertiesDiagnosticSeverity.Warning, diagnostic.Severity));
        Assert.Equal(FillableProperties.ObjectMethod.Fill, result.Value!.Method);
        Assert.Equal(-989f, result.Value!.Left!.Value);
    }

    [Fact]
    public void KnownNamesComeFromEachTypeSeparately()
    {
        // LadderProperties declares fewer names than FillableProperties, so a row that binds
        // cleanly onto one type must warn when bound onto the other.
        PropertiesBindResult<FillableProperties> fillable = PropertiesBinder.Bind<FillableProperties>(DroppableFillRow);
        PropertiesBindResult<LadderProperties> ladder = PropertiesBinder.Bind<LadderProperties>(DroppableFillRow);

        Assert.Empty(fillable.Diagnostics);
        // LadderProperties does not declare x_boundary, x_adjust, left or right, so those warn.
        Assert.Equal(4, ladder.Diagnostics.Count(diagnostic => diagnostic.Kind == PropertiesDiagnosticKind.UnknownKey));
        // It also has no BoundaryType.None member, so 'y_boundary = none' fails to bind.
        PropertiesDiagnostic failing = Assert.Single(ladder.Diagnostics, diagnostic => diagnostic.Kind == PropertiesDiagnosticKind.FieldBindFailed);
        Assert.Equal("y_boundary", failing.Name);
        Assert.Equal(LadderProperties.ObjectMethod.Fill, ladder.Value!.Method);
    }

    [Fact]
    public void BadEnumValueOnlyAffectsThatProperty()
    {
        PropertiesBindResult<FillableProperties> result = PropertiesBinder.Bind<FillableProperties>(
            new[] { "object_method = bogus", "left = -989" });

        PropertiesDiagnostic diagnostic = Assert.Single(result.Diagnostics);
        Assert.Equal(PropertiesDiagnosticKind.FieldBindFailed, diagnostic.Kind);
        Assert.Equal(PropertiesDiagnosticSeverity.Error, diagnostic.Severity);
        Assert.Equal("object_method", diagnostic.Name);
        Assert.Contains("object_method", diagnostic.Message);
        Assert.NotNull(result.Value);
        Assert.Equal(FillableProperties.ObjectMethod.Single, result.Value!.Method);
        Assert.Equal(-989f, result.Value!.Left!.Value);
    }

    [Fact]
    public void BadNumberOnlyAffectsThatProperty()
    {
        // An unparsable number throws JsonReaderException, which is a sibling of
        // JsonSerializationException; catching only the latter would let it escape.
        PropertiesBindResult<FillableProperties> result = PropertiesBinder.Bind<FillableProperties>(
            new[] { "top = abc", "bottom = 10" });

        PropertiesDiagnostic diagnostic = Assert.Single(result.Diagnostics);
        Assert.Equal(PropertiesDiagnosticKind.FieldBindFailed, diagnostic.Kind);
        Assert.Equal("top", diagnostic.Name);
        Assert.NotNull(result.Value);
        Assert.Null(result.Value!.Top);
        Assert.Equal(10f, result.Value!.Bottom!.Value);
    }

    [Fact]
    public void EveryUnbindablePropertyIsReportedSeparately()
    {
        PropertiesBindResult<FillableProperties> result = PropertiesBinder.Bind<FillableProperties>(
            new[] { "object_method = bogus", "top = abc", "bottom = 10" });

        Assert.Equal(2, result.Diagnostics.Count);
        Assert.All(result.Diagnostics, diagnostic => Assert.Equal(PropertiesDiagnosticKind.FieldBindFailed, diagnostic.Kind));
        Assert.Equal("object_method", result.Diagnostics[0].Name);
        Assert.Equal("top", result.Diagnostics[1].Name);
        Assert.NotNull(result.Value);
        Assert.Equal(10f, result.Value!.Bottom!.Value);
    }

    [Fact]
    public void BindNeverThrowsForMalformedValues()
    {
        PropertiesBindResult<FillableProperties> result = PropertiesBinder.Bind<FillableProperties>(new[]
        {
            "object_method = not-a-member",
            "x_boundary = also-not-a-member",
            "top = not-a-number",
            "bottom =",
            "y_adjust = 42"
        });

        Assert.NotNull(result.Value);
        Assert.NotEmpty(result.Diagnostics);
        // 'bottom =' has an empty value, which stage one catches before stage two ever runs, so the
        // forwarded diagnostics legitimately mix splitter and binder findings.
        Assert.All(result.Diagnostics, diagnostic => Assert.Contains(
            diagnostic.Kind,
            new[]
            {
                PropertiesDiagnosticKind.FieldBindFailed,
                PropertiesDiagnosticKind.DocumentBindFailed,
                PropertiesDiagnosticKind.EmptyValue
            }));
        // 'y_adjust = 42' is now rejected too: the enum validation undoes it rather than letting it
        // bind to an undeclared member.
        Assert.Equal(4, result.Diagnostics.Count(diagnostic => diagnostic.Kind == PropertiesDiagnosticKind.FieldBindFailed));
        Assert.Single(result.Diagnostics, diagnostic => diagnostic.Kind == PropertiesDiagnosticKind.EmptyValue);
        Assert.Equal(FillableProperties.YAdjustDirection.Top, result.Value!.YAdjust);
    }

    [Fact]
    public void StageOneDiagnosticsAreForwardedBeforeStageTwo()
    {
        PropertiesBindResult<FillableProperties> result = PropertiesBinder.Bind<FillableProperties>(new[]
        {
            "this row has no separator",
            "object_method = fill"
        });

        PropertiesDiagnostic diagnostic = Assert.Single(result.Diagnostics);
        Assert.Equal(PropertiesDiagnosticKind.MissingSeparator, diagnostic.Kind);
        Assert.Equal(PropertiesDiagnosticSeverity.Error, diagnostic.Severity);
        Assert.Equal(0, diagnostic.Index);
        Assert.Equal(FillableProperties.ObjectMethod.Fill, result.Value!.Method);
    }

    [Fact]
    public void BothStagesReportThroughOneList()
    {
        PropertiesBindResult<FillableProperties> result = PropertiesBinder.Bind<FillableProperties>(new[]
        {
            "no separator here",
            "top = abc",
            "mystery = 1"
        });

        Assert.Equal(3, result.Diagnostics.Count);
        Assert.Equal(PropertiesDiagnosticKind.MissingSeparator, result.Diagnostics[0].Kind);
        Assert.Equal(PropertiesDiagnosticKind.UnknownKey, result.Diagnostics[1].Kind);
        Assert.Equal(PropertiesDiagnosticKind.FieldBindFailed, result.Diagnostics[2].Kind);
        Assert.Equal(PropertiesDiagnosticSeverity.Error, result.Diagnostics[0].Severity);
        Assert.Equal(PropertiesDiagnosticSeverity.Warning, result.Diagnostics[1].Severity);
        Assert.Equal(PropertiesDiagnosticSeverity.Error, result.Diagnostics[2].Severity);
    }

    [Fact]
    public void DuplicateDeclarationLetsTheLastValueWin()
    {
        PropertiesBindResult<FillableProperties> result = PropertiesBinder.Bind<FillableProperties>(new[]
        {
            "object_method = single",
            "object_method = fill"
        });

        Assert.Equal(FillableProperties.ObjectMethod.Fill, result.Value!.Method);
        PropertiesDiagnostic diagnostic = Assert.Single(result.Diagnostics);
        Assert.Equal(PropertiesDiagnosticKind.DuplicateName, diagnostic.Kind);
    }

    [Fact]
    public void MissingParsedResultReportsDocumentFailure()
    {
        PropertiesBindResult<FillableProperties> result = PropertiesBinder.Bind<FillableProperties>((PropertiesParseResult)null!);

        Assert.Null(result.Value);
        PropertiesDiagnostic diagnostic = Assert.Single(result.Diagnostics);
        Assert.Equal(PropertiesDiagnosticKind.DocumentBindFailed, diagnostic.Kind);
        Assert.Equal(PropertiesDiagnosticSeverity.Error, diagnostic.Severity);
        Assert.Null(diagnostic.Name);
    }

    [Fact]
    public void BadStageOneResultObjectIsReportedNotThrown()
    {
        // A row that only parses into an unknown key still leaves a bindable, default instance.
        PropertiesParseResult parsed = PropertiesParser.Parse(new[] { "not_declared = 1" });
        PropertiesBindResult<FillableProperties> result = PropertiesBinder.Bind<FillableProperties>(parsed);

        Assert.NotNull(result.Value);
        Assert.Equal(FillableProperties.ObjectMethod.Single, result.Value!.Method);
        PropertiesDiagnostic diagnostic = Assert.Single(result.Diagnostics);
        Assert.Equal(PropertiesDiagnosticKind.UnknownKey, diagnostic.Kind);
    }

    [Fact]
    public void DiagnosticsPointAtTheSourceElementIndex()
    {
        PropertiesBindResult<FillableProperties> result = PropertiesBinder.Bind<FillableProperties>(new[]
        {
            "object_method = fill",
            "top = abc",
            "unheard_of = 3"
        });

        Assert.Equal(2, result.Diagnostics.Count);
        Assert.Equal(1, result.Diagnostics.Single(d => d.Kind == PropertiesDiagnosticKind.FieldBindFailed).Index);
        Assert.Equal(2, result.Diagnostics.Single(d => d.Kind == PropertiesDiagnosticKind.UnknownKey).Index);
    }

    [Fact]
    public void NumericTextWithSurroundingWhitespaceStillBinds()
    {
        PropertiesBindResult<FillableProperties> result = PropertiesBinder.Bind<FillableProperties>(new[] { "top =   42.5   " });

        Assert.Empty(result.Diagnostics);
        Assert.Equal(42.5f, result.Value!.Top!.Value);
    }

    [Fact]
    public void RepeatedBindingIsUnaffectedByOtherTypes()
    {
        // The reflected schema is cached per type; binding another type in between must not change
        // what a later call sees, and repeated calls must agree with each other.
        PropertiesBindResult<FillableProperties> first = PropertiesBinder.Bind<FillableProperties>(DroppableFillRow);
        PropertiesBinder.Bind<LadderProperties>(Ladder20Row);
        PropertiesBinder.Bind<BinderProbeProperties>(new[] { "count = 7" });
        PropertiesBindResult<FillableProperties> again = PropertiesBinder.Bind<FillableProperties>(DroppableFillRow);

        Assert.Empty(first.Diagnostics);
        Assert.Empty(again.Diagnostics);
        Assert.Equal(first.Value!.Method, again.Value!.Method);
        Assert.Equal(first.Value!.XBoundary, again.Value!.XBoundary);
        Assert.Equal(first.Value!.Left, again.Value!.Left);
        Assert.Equal(first.Value!.Right, again.Value!.Right);
    }

    [Fact]
    public void ValueContainingSeparatorFailsToBind()
    {
        // #60, Implementation Decisions -> The shape contract: everything after the first '=' belongs
        // to the value, so 'top = 10 = 20' has the value '10 = 20', which fails to bind. The splitter
        // is already proved to keep '10 = 20' intact; this proves the binder then rejects it.
        //
        // Actual failure path, confirmed by probing the binding library directly: the value reaches
        // Newtonsoft as the JSON string "10 = 20", which it cannot convert to double (the library
        // parses every number as double and then narrows to float?), so it throws
        // Newtonsoft.Json.JsonReaderException - a sibling of JsonSerializationException, which is
        // why the binder catches the JsonException base type. On the binder's own path
        // (JObject.ToObject<T>) the message is "Could not convert string to double: 10 = 20.
        // Path 'top'." and the reported path is 'top', so exactly that one property is isolated,
        // removed and retried.
        PropertiesBindResult<FillableProperties> result = PropertiesBinder.Bind<FillableProperties>(new[] { "top = 10 = 20" });

        PropertiesDiagnostic diagnostic = Assert.Single(result.Diagnostics);
        Assert.Equal(PropertiesDiagnosticKind.FieldBindFailed, diagnostic.Kind);
        Assert.Equal(PropertiesDiagnosticSeverity.Error, diagnostic.Severity);
        Assert.Equal("top", diagnostic.Name);
        Assert.NotNull(result.Value);
        Assert.Null(result.Value!.Top);
    }

    [Fact]
    public void ValueContainingSeparatorDoesNotStopSiblingsFromBinding()
    {
        // Same rejection with a second property in the array: the failure stays local to 'top'.
        PropertiesBindResult<FillableProperties> result = PropertiesBinder.Bind<FillableProperties>(new[]
        {
            "top = 10 = 20",
            "bottom = 26"
        });

        PropertiesDiagnostic diagnostic = Assert.Single(result.Diagnostics);
        Assert.Equal("top", diagnostic.Name);
        Assert.Null(result.Value!.Top);
        Assert.Equal(26f, result.Value!.Bottom!.Value);
    }

    [Fact]
    public void ValueContainingSeparatorStillBindsWhenTheTargetCanHoldIt()
    {
        // The positive half of the same contract rule: everything after the first '=' is the value,
        // so 'label = a = b' carries 'a = b' - which a string target can hold intact. This guards
        // the parsed pair on its way through the binder against a regression to last-'=' splitting.
        PropertiesBindResult<BinderProbeProperties> result = PropertiesBinder.Bind<BinderProbeProperties>(
            new[] { "label = a = b" });

        Assert.Empty(result.Diagnostics);
        BinderProbeProperties props = Assert.IsType<BinderProbeProperties>(result.Value);
        Assert.Equal("a = b", props.Label);
    }

    [Theory]
    [InlineData("left = -989", true)]
    [InlineData("left = -989.5", true)]
    [InlineData("left = abc", false)]
    [InlineData("left = 0", true)]
    [InlineData("left = 1e3", true)]
    [InlineData("left = 1.5.5", false)]
    [InlineData("left = --1", false)]
    public void NumberBindingIsReportedPerValue(string row, bool shouldBind)
    {
        PropertiesBindResult<FillableProperties> result = PropertiesBinder.Bind<FillableProperties>(new[] { row });

        if (shouldBind)
        {
            Assert.Empty(result.Diagnostics);
            Assert.NotNull(result.Value!.Left);
        }
        else
        {
            PropertiesDiagnostic diagnostic = Assert.Single(result.Diagnostics);
            Assert.Equal(PropertiesDiagnosticKind.FieldBindFailed, diagnostic.Kind);
            Assert.Null(result.Value!.Left);
        }
    }

    [Theory]
    [InlineData("object_method = single", true)]
    [InlineData("object_method = fill", true)]
    [InlineData("object_method = Fill", true)]
    [InlineData("object_method = FILL", true)]
    [InlineData("object_method = flip", false)]
    [InlineData("object_method = single ", true)]
    public void EnumBindingIsReportedPerValue(string row, bool shouldBind)
    {
        PropertiesBindResult<FillableProperties> result = PropertiesBinder.Bind<FillableProperties>(new[] { row });

        if (shouldBind)
        {
            Assert.Empty(result.Diagnostics);
        }
        else
        {
            PropertiesDiagnostic diagnostic = Assert.Single(result.Diagnostics);
            Assert.Equal(PropertiesDiagnosticKind.FieldBindFailed, diagnostic.Kind);
            Assert.Equal(FillableProperties.ObjectMethod.Single, result.Value!.Method);
        }
    }

    [Theory]
    [InlineData("object_method = 42")]
    [InlineData("object_method = -1")]
    [InlineData("object_method = 99")]
    [InlineData("x_boundary = 7")]
    [InlineData("y_adjust = 2")]
    public void NumericEnumTextIsRejectedAsAnUndeclaredMember(string row)
    {
        // Deliberate contract tightening, required by AC5. StringEnumConverter accepts numeric text
        // and assigns it straight to the enum's underlying value without checking that a member
        // exists, so '42' would bind to (ObjectMethod)42 even though the enum only declares Single
        // and Fill. Such a value is not a legal enumeration name, so rejecting it does not change
        // behaviour on valid input - and all seven corpus groups still bind cleanly, which
        // EveryFixtureGroupBindsWithoutAnyDiagnostic proves.
        PropertiesBindResult<FillableProperties> result = PropertiesBinder.Bind<FillableProperties>(new[] { row });

        PropertiesDiagnostic diagnostic = Assert.Single(result.Diagnostics);
        Assert.Equal(PropertiesDiagnosticKind.FieldBindFailed, diagnostic.Kind);
        Assert.Equal(PropertiesDiagnosticSeverity.Error, diagnostic.Severity);
        Assert.Contains("not a declared member", diagnostic.Message);
        Assert.NotNull(result.Value);
    }

    [Fact]
    public void RejectedNumericEnumValueKeepsTheDeclaredDefault()
    {
        PropertiesBindResult<FillableProperties> result = PropertiesBinder.Bind<FillableProperties>(new[] { "object_method = 42" });

        // The exact default is what matters; (ObjectMethod)42 would print as '42' rather than
        // 'Single', so this single comparison already rules out the undefined member.
        Assert.Equal(FillableProperties.ObjectMethod.Single, result.Value!.Method);

        // Separately: the value must be reported, not silently dropped. Only the diagnostic proves
        // the key was recognised and rejected rather than never seen.
        PropertiesDiagnostic diagnostic = Assert.Single(result.Diagnostics);
        Assert.Equal(PropertiesDiagnosticKind.FieldBindFailed, diagnostic.Kind);
    }

    [Fact]
    public void NumericEnumRejectionDoesNotStopSiblingsFromBinding()
    {
        PropertiesBindResult<FillableProperties> result = PropertiesBinder.Bind<FillableProperties>(new[]
        {
            "object_method = 42",
            "top = 42.3",
            "bottom = 26"
        });

        PropertiesDiagnostic diagnostic = Assert.Single(result.Diagnostics);
        Assert.Equal("object_method", diagnostic.Name);
        Assert.Equal(FillableProperties.ObjectMethod.Single, result.Value!.Method);
        Assert.Equal(42.3f, result.Value!.Top!.Value);
        Assert.Equal(26f, result.Value!.Bottom!.Value);
    }

    [Fact]
    public void EnumValueAfterTrimIsStillMatched()
    {
        // The splitter trims but does not case-convert; the converter then matches the member
        // ignoring case, so author spacing is harmless.
        PropertiesBindResult<FillableProperties> result = PropertiesBinder.Bind<FillableProperties>(new[] { "   object_method   =   Fill   " });

        Assert.Empty(result.Diagnostics);
        Assert.Equal(FillableProperties.ObjectMethod.Fill, result.Value!.Method);
    }

    private static string DeclaredName(PropertyInfo property)
    {
        JsonPropertyAttribute? declared = property.GetCustomAttribute<JsonPropertyAttribute>();
        Assert.NotNull(declared);
        Assert.NotNull(declared!.PropertyName);
        return declared.PropertyName!;
    }

    private static IEnumerable<string> DeclaredNames(Type type)
    {
        foreach (PropertyInfo property in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            JsonPropertyAttribute? declared = property.GetCustomAttribute<JsonPropertyAttribute>();
            if (declared?.PropertyName is { Length: > 0 } name)
            {
                yield return name;
            }
        }
    }
}
