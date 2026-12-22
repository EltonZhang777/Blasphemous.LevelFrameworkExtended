using Blasphemous.LevelFrameworkExtended.ObjectModifiers.Flags;
using Blasphemous.LevelFrameworkExtended.ObjectModifiers.Properties;
using Newtonsoft.Json;
using System;
using System.Linq;
using System.Reflection;
using Xunit;

namespace Blasphemous.LevelFrameworkExtended.SwitchFlagBindingTests;

/// <summary>
/// Covers the offline half of ticket #147: the single declared key, the typed binding, and the
/// stage-two diagnostics for a value the game normalises and for an unknown key.
/// </summary>
public class SwitchFlagBindingTests
{
    [Fact]
    public void PropertiesTypeDeclaresExactlyOneDocumentedKey()
    {
        PropertyInfo[] declared = typeof(SwitchFlagProperties)
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(property => property.GetCustomAttribute<JsonPropertyAttribute>() != null)
            .ToArray();

        PropertyInfo only = Assert.Single(declared);
        Assert.Equal("flag_changed_on_trigger", only.GetCustomAttribute<JsonPropertyAttribute>()!.PropertyName);
        Assert.Equal(typeof(string), only.PropertyType);
    }

    [Fact]
    public void AbsentKeyBindsNoFlagAndReportsNothing()
    {
        SwitchFlagBindResult result = SwitchFlagBinding.Bind(Array.Empty<string>());

        Assert.Null(result.FlagId);
        Assert.Empty(result.Diagnostics);
    }

    [Fact]
    public void NullPropertiesArrayBindsNoFlagAndReportsNothing()
    {
        SwitchFlagBindResult result = SwitchFlagBinding.Bind((string?[]?)null);

        Assert.Null(result.FlagId);
        Assert.Empty(result.Diagnostics);
    }

    [Fact]
    public void PresentValueAlreadyInGameSpellingBindsWithoutWarnings()
    {
        SwitchFlagBindResult result = SwitchFlagBinding.Bind(new[] { "flag_changed_on_trigger = MY_FLAG" });

        Assert.Equal("MY_FLAG", result.FlagId);
        Assert.Empty(result.Diagnostics);
    }

    [Fact]
    public void EmptyValueReportsOneWarningAndWritesNothing()
    {
        SwitchFlagBindResult result = SwitchFlagBinding.Bind(new[] { "flag_changed_on_trigger =   " });

        Assert.Null(result.FlagId);
        PropertiesDiagnostic diagnostic = Assert.Single(result.Diagnostics);
        Assert.Equal(PropertiesDiagnosticKind.EmptyValue, diagnostic.Kind);
        Assert.Equal(PropertiesDiagnosticSeverity.Warning, diagnostic.Severity);
        Assert.Equal("flag_changed_on_trigger", diagnostic.Name);
        Assert.Contains("empty", diagnostic.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void EmptyValueBesideADuplicateStaysExactlyOneStageOneWarning()
    {
        string[][] declarations =
        {
            new[] { "flag_changed_on_trigger =", "flag_changed_on_trigger = MY_FLAG" },
            new[] { "flag_changed_on_trigger = MY_FLAG", "flag_changed_on_trigger =" }
        };

        foreach (string[] raw in declarations)
        {
            SwitchFlagBindResult result = SwitchFlagBinding.Bind(raw);

            Assert.Equal("MY_FLAG", result.FlagId);
            PropertiesDiagnostic diagnostic = Assert.Single(result.Diagnostics);
            Assert.Equal(PropertiesDiagnosticKind.EmptyValue, diagnostic.Kind);
            Assert.Equal(PropertiesDiagnosticSeverity.Warning, diagnostic.Severity);
        }
    }

    [Fact]
    public void ValueTheGameNormalisesReportsOneWarningNamingTheNormalisedForm()
    {
        SwitchFlagBindResult result = SwitchFlagBinding.Bind(new[] { "flag_changed_on_trigger = my flag" });

        Assert.Equal("MY_FLAG", result.FlagId);
        PropertiesDiagnostic diagnostic = Assert.Single(result.Diagnostics);
        Assert.Equal(PropertiesDiagnosticKind.NormalisedValue, diagnostic.Kind);
        Assert.Equal(PropertiesDiagnosticSeverity.Warning, diagnostic.Severity);
        Assert.Equal("flag_changed_on_trigger", diagnostic.Name);
        Assert.Contains("MY_FLAG", diagnostic.Message);
        Assert.Contains("my flag", diagnostic.Message);
    }

    [Fact]
    public void UnknownKeyKeepsTheExistingBinderWarningAndNeverThrows()
    {
        SwitchFlagBindResult result = SwitchFlagBinding.Bind(new[]
        {
            "flag_changed_on_trigger = MY_FLAG",
            "flagChangedOnTrigger = OTHER_FLAG"
        });

        Assert.Equal("MY_FLAG", result.FlagId);
        PropertiesDiagnostic diagnostic = Assert.Single(result.Diagnostics);
        Assert.Equal(PropertiesDiagnosticKind.UnknownKey, diagnostic.Kind);
        Assert.Equal(PropertiesDiagnosticSeverity.Warning, diagnostic.Severity);
        Assert.Equal("flagChangedOnTrigger", diagnostic.Name);
    }

    [Fact]
    public void CamelCaseKeyAloneIsOnlyAnUnknownKeyWarning()
    {
        // ADR 0005 fixes the key as snake_case, so the old spelling must stay an unknown name
        // rather than becoming a second key.
        SwitchFlagBindResult result = SwitchFlagBinding.Bind(new[] { "flagChangedOnTrigger = MY_FLAG" });

        Assert.Null(result.FlagId);
        PropertiesDiagnostic diagnostic = Assert.Single(result.Diagnostics);
        Assert.Equal(PropertiesDiagnosticKind.UnknownKey, diagnostic.Kind);
        Assert.Equal("flagChangedOnTrigger", diagnostic.Name);
    }

    [Fact]
    public void MissingParsedResultIsReportedInsteadOfThrowing()
    {
        SwitchFlagBindResult result = SwitchFlagBinding.Bind((PropertiesParseResult?)null);

        Assert.Null(result.FlagId);
        PropertiesDiagnostic diagnostic = Assert.Single(result.Diagnostics);
        Assert.Equal(PropertiesDiagnosticKind.DocumentBindFailed, diagnostic.Kind);
        Assert.Equal(PropertiesDiagnosticSeverity.Error, diagnostic.Severity);
    }

    [Fact]
    public void ParsedOverloadReportsOnlyItsOwnStageTwoDiagnostics()
    {
        PropertiesParseResult parsed = PropertiesParser.Parse(new[]
        {
            "this row has no separator",
            "flag_changed_on_trigger =",
            "flag_changed_on_trigger = my flag"
        });
        Assert.Equal(2, parsed.Diagnostics.Count);

        SwitchFlagBindResult result = SwitchFlagBinding.Bind(parsed);

        Assert.Equal("MY_FLAG", result.FlagId);
        PropertiesDiagnostic diagnostic = Assert.Single(result.Diagnostics);
        Assert.Equal(PropertiesDiagnosticKind.NormalisedValue, diagnostic.Kind);
        Assert.DoesNotContain(
            result.Diagnostics,
            candidate => candidate.Kind == PropertiesDiagnosticKind.MissingSeparator
                || candidate.Kind == PropertiesDiagnosticKind.EmptyValue);
    }

    [Fact]
    public void KeyIsMatchedIgnoringCase()
    {
        SwitchFlagBindResult result = SwitchFlagBinding.Bind(new[] { "FLAG_CHANGED_ON_TRIGGER = MY_FLAG" });

        Assert.Equal("MY_FLAG", result.FlagId);
        Assert.Empty(result.Diagnostics);
    }

    [Fact]
    public void NormalisationMatchesTheGamesOwnFormatting()
    {
        // EventManager.GetFormattedId is 'id.Replace(' ', '_').ToUpper()'. A value that is already
        // in that spelling must never be flagged; only a value the game would change may warn.
        Assert.Equal("MY_FLAG", SwitchFlagBinding.Normalize("my flag"));
        Assert.Equal("MY_FLAG", SwitchFlagBinding.Normalize("MY_FLAG"));
        Assert.Equal("_MY_FLAG_", SwitchFlagBinding.Normalize(" my flag "));
    }
}
