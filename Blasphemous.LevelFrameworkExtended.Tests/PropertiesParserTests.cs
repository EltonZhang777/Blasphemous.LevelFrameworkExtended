using Blasphemous.LevelFrameworkExtended.ObjectModifiers.Properties;
using System.Globalization;
using System.Linq;
using Xunit;

namespace Blasphemous.LevelFrameworkExtended.PropertiesParserTests;

public class PropertiesParserTests
{
    [Fact]
    public void ParseSinglePair()
    {
        PropertiesParseResult result = PropertiesParser.Parse(new[] { "top = 10" });

        PropertiesEntry entry = Assert.Single(result.Entries);
        Assert.Equal("top", entry.Name);
        Assert.Equal("10", entry.Value);
        Assert.Empty(result.Diagnostics);
    }

    [Fact]
    public void TrimWhitespaceButPreserveAuthorText()
    {
        PropertiesParseResult result = PropertiesParser.Parse(new[] { "   Object_Method   =   Inner   " });

        PropertiesEntry entry = Assert.Single(result.Entries);
        Assert.Equal("Object_Method", entry.Name);
        Assert.Equal("Inner", entry.Value);
        Assert.Empty(result.Diagnostics);
    }

    [Fact]
    public void SplitAtFirstSeparatorOnly()
    {
        PropertiesParseResult result = PropertiesParser.Parse(new[] { "top = 10 = 20" });

        PropertiesEntry entry = Assert.Single(result.Entries);
        Assert.Equal("top", entry.Name);
        Assert.Equal("10 = 20", entry.Value);
        Assert.Empty(result.Diagnostics);
    }

    [Fact]
    public void MissingSeparatorIsSkippedWithIndexedDiagnostic()
    {
        PropertiesParseResult result = PropertiesParser.Parse(new[] { "top", "bottom = 5" });

        PropertiesEntry entry = Assert.Single(result.Entries);
        Assert.Equal("bottom", entry.Name);

        PropertiesDiagnostic diagnostic = Assert.Single(result.Diagnostics);
        Assert.Equal(0, diagnostic.Index);
        Assert.Equal(PropertiesDiagnosticKind.MissingSeparator, diagnostic.Kind);
        Assert.Equal(PropertiesDiagnosticSeverity.Error, diagnostic.Severity);
    }

    [Theory]
    [InlineData(" = 10")]
    [InlineData("   = 10")]
    [InlineData("= 10")]
    public void EmptyNameIsSkippedWithIndexedDiagnostic(string element)
    {
        PropertiesParseResult result = PropertiesParser.Parse(new[] { element });

        Assert.Empty(result.Entries);

        PropertiesDiagnostic diagnostic = Assert.Single(result.Diagnostics);
        Assert.Equal(0, diagnostic.Index);
        Assert.Equal(PropertiesDiagnosticKind.EmptyName, diagnostic.Kind);
        Assert.Equal(PropertiesDiagnosticSeverity.Error, diagnostic.Severity);
    }

    [Theory]
    [InlineData("top =")]
    [InlineData("top =   ")]
    [InlineData("top = ")]
    public void EmptyValueIsSkippedWithIndexedDiagnostic(string element)
    {
        PropertiesParseResult result = PropertiesParser.Parse(new[] { element });

        Assert.Empty(result.Entries);

        PropertiesDiagnostic diagnostic = Assert.Single(result.Diagnostics);
        Assert.Equal(0, diagnostic.Index);
        Assert.Equal(PropertiesDiagnosticKind.EmptyValue, diagnostic.Kind);
        Assert.Equal(PropertiesDiagnosticSeverity.Warning, diagnostic.Severity);
    }

    [Fact]
    public void NullElementIsSkippedWithIndexedDiagnostic()
    {
        PropertiesParseResult result = PropertiesParser.Parse(
            new string?[] { "top = 10", null, "bottom = 5" });

        Assert.Equal(new[] { "top", "bottom" }, result.Entries.Select(entry => entry.Name));

        PropertiesDiagnostic diagnostic = Assert.Single(result.Diagnostics);
        Assert.Equal(1, diagnostic.Index);
        Assert.Equal(PropertiesDiagnosticKind.NullElement, diagnostic.Kind);
        Assert.Equal(PropertiesDiagnosticSeverity.Error, diagnostic.Severity);
    }

    [Fact]
    public void NullArrayYieldsNothing()
    {
        PropertiesParseResult result = PropertiesParser.Parse(null);

        Assert.Empty(result.Entries);
        Assert.Empty(result.Diagnostics);
    }

    [Fact]
    public void EmptyArrayYieldsNothing()
    {
        PropertiesParseResult result = PropertiesParser.Parse(new string[0]);

        Assert.Empty(result.Entries);
        Assert.Empty(result.Diagnostics);
    }

    [Fact]
    public void DuplicateNameKeepsLastValue()
    {
        PropertiesParseResult result = PropertiesParser.Parse(new[] { "top = 10", "top = 20" });

        PropertiesEntry entry = Assert.Single(result.Entries);
        Assert.Equal("top", entry.Name);
        Assert.Equal("20", entry.Value);

        PropertiesDiagnostic diagnostic = Assert.Single(result.Diagnostics);
        Assert.Equal(1, diagnostic.Index);
        Assert.Equal("top", diagnostic.Name);
        Assert.Equal(PropertiesDiagnosticKind.DuplicateName, diagnostic.Kind);
        Assert.Equal(PropertiesDiagnosticSeverity.Error, diagnostic.Severity);
    }

    [Theory]
    [InlineData("TOP")]
    [InlineData("Top")]
    [InlineData("tOp")]
    public void DuplicateNameIgnoresCase(string laterName)
    {
        PropertiesParseResult result = PropertiesParser.Parse(new[] { "top = 10", laterName + " = 20" });

        PropertiesEntry entry = Assert.Single(result.Entries);
        Assert.Equal("20", entry.Value);

        PropertiesDiagnostic diagnostic = Assert.Single(result.Diagnostics);
        Assert.Equal(1, diagnostic.Index);
        Assert.Equal(laterName, diagnostic.Name);
        Assert.Equal(PropertiesDiagnosticKind.DuplicateName, diagnostic.Kind);
    }

    [Fact]
    public void DistinctNamesAreNotDuplicates()
    {
        PropertiesParseResult result = PropertiesParser.Parse(new[] { "top = 10", "bottom = 20" });

        Assert.Equal(new[] { "top", "bottom" }, result.Entries.Select(entry => entry.Name));
        Assert.Empty(result.Diagnostics);
    }

    [Fact]
    public void DuplicateKeepsFirstOccurrencePosition()
    {
        PropertiesParseResult result = PropertiesParser.Parse(
            new[] { "top = 1", "bottom = 2", "TOP = 3" });

        // The later declaration wins wholesale, but the pair keeps its original position
        // so consumers see a stable declaration order.
        Assert.Equal(new[] { "TOP", "bottom" }, result.Entries.Select(entry => entry.Name));
        Assert.Equal(new[] { "3", "2" }, result.Entries.Select(entry => entry.Value));
    }

    [Fact]
    public void RepeatedDuplicateReportsEachLaterOccurrence()
    {
        PropertiesParseResult result = PropertiesParser.Parse(
            new[] { "top = 1", "TOP = 2", "Top = 3" });

        PropertiesEntry entry = Assert.Single(result.Entries);
        Assert.Equal("3", entry.Value);

        Assert.Equal(new[] { 1, 2 }, result.Diagnostics.Select(diagnostic => diagnostic.Index));
    }

    [Fact]
    public void DuplicateDetectionComparesRawNameWithoutFolding()
    {
        // A name whose folded form would collide must still be treated as distinct here; only the
        // ordinal identity rule decides, so 'ID' and 'ıd' are different names.
        PropertiesParseResult result = PropertiesParser.Parse(new[] { "ID = 10", "ıd = 20" });

        Assert.Equal(2, result.Entries.Count);
        Assert.Empty(result.Diagnostics);
    }

    [Fact]
    public void ValueCaseIsNeverConvertedUnderTurkishCulture()
    {
        CultureInfo original = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

            PropertiesParseResult result = PropertiesParser.Parse(
                new[] { "y_boundary = Inner", "Label = MiXeD_CaSe" });

            Assert.Equal(new[] { "Inner", "MiXeD_CaSe" }, result.Entries.Select(entry => entry.Value));
            Assert.Empty(result.Diagnostics);
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }

    [Fact]
    public void DuplicateIdentityStaysOrdinalUnderTurkishCulture()
    {
        CultureInfo original = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

            // Under tr-TR a culture-sensitive comparison would fold 'I' to 'ı' and miss this
            // duplicate; the ordinal identity rule must still find it.
            PropertiesParseResult result = PropertiesParser.Parse(new[] { "ID = 10", "id = 20" });

            Assert.Equal("20", Assert.Single(result.Entries).Value);

            PropertiesDiagnostic diagnostic = Assert.Single(result.Diagnostics);
            Assert.Equal(PropertiesDiagnosticKind.DuplicateName, diagnostic.Kind);
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }

    [Fact]
    public void MixedInputKeepsEntriesAndReportsEveryProblemInOrder()
    {
        PropertiesParseResult result = PropertiesParser.Parse(
            new string?[]
            {
                "top = 10",
                "no separator here",
                " = 5",
                null,
                "bottom =",
                "TOP = 20",
                "left = -3"
            });

        Assert.Equal(new[] { "TOP", "left" }, result.Entries.Select(entry => entry.Name));
        Assert.Equal(new[] { "20", "-3" }, result.Entries.Select(entry => entry.Value));

        Assert.Equal(
            new[]
            {
                PropertiesDiagnosticKind.MissingSeparator,
                PropertiesDiagnosticKind.EmptyName,
                PropertiesDiagnosticKind.NullElement,
                PropertiesDiagnosticKind.EmptyValue,
                PropertiesDiagnosticKind.DuplicateName
            },
            result.Diagnostics.Select(diagnostic => diagnostic.Kind));
        Assert.Equal(new[] { 1, 2, 3, 4, 5 }, result.Diagnostics.Select(diagnostic => diagnostic.Index));
        Assert.Equal(
            new[]
            {
                PropertiesDiagnosticSeverity.Error,
                PropertiesDiagnosticSeverity.Error,
                PropertiesDiagnosticSeverity.Error,
                PropertiesDiagnosticSeverity.Warning,
                PropertiesDiagnosticSeverity.Error
            },
            result.Diagnostics.Select(diagnostic => diagnostic.Severity));
    }

    [Fact]
    public void EveryDiagnosticCarriesANonEmptyMessage()
    {
        PropertiesParseResult result = PropertiesParser.Parse(
            new string?[] { "no separator", "= 5", "bottom =", null });

        Assert.Equal(4, result.Diagnostics.Count);
        Assert.All(result.Diagnostics, diagnostic => Assert.False(string.IsNullOrEmpty(diagnostic.Message)));
        Assert.All(result.Diagnostics, diagnostic => Assert.Contains("properties[", diagnostic.Message));
    }

    [Fact]
    public void EntryRemembersItsSourceElementIndex()
    {
        PropertiesParseResult result = PropertiesParser.Parse(
            new[] { "top = 10", "bottom = 20", "left = 30" });

        Assert.Equal(new[] { 0, 1, 2 }, result.Entries.Select(entry => entry.Index));
    }

    [Fact]
    public void EntryKeepsIndexOfTheElementThatSuppliedItsValue()
    {
        PropertiesParseResult result = PropertiesParser.Parse(
            new[] { "top = 1", "bottom = 2", "TOP = 3" });

        PropertiesEntry top = result.Entries.First(entry => entry.Name == "TOP");
        Assert.Equal(2, top.Index);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t")]
    public void BlankElementIsReportedAsMissingSeparator(string element)
    {
        PropertiesParseResult result = PropertiesParser.Parse(new[] { element });

        Assert.Empty(result.Entries);

        PropertiesDiagnostic diagnostic = Assert.Single(result.Diagnostics);
        Assert.Equal(PropertiesDiagnosticKind.MissingSeparator, diagnostic.Kind);
        Assert.Equal(0, diagnostic.Index);
    }

    [Fact]
    public void ElementThatIsOnlySeparatorReportsEmptyNameNotEmptyValue()
    {
        // '=' has both an empty name and an empty value; the name is checked first so the
        // reported category is deterministic.
        PropertiesParseResult result = PropertiesParser.Parse(new[] { "=" });

        Assert.Empty(result.Entries);

        PropertiesDiagnostic diagnostic = Assert.Single(result.Diagnostics);
        Assert.Equal(PropertiesDiagnosticKind.EmptyName, diagnostic.Kind);
    }

    [Fact]
    public void ValueMayLegitimatelyBeSeparators()
    {
        PropertiesParseResult result = PropertiesParser.Parse(new[] { "expression = a=b" });

        PropertiesEntry entry = Assert.Single(result.Entries);
        Assert.Equal("expression", entry.Name);
        Assert.Equal("a=b", entry.Value);
        Assert.Empty(result.Diagnostics);
    }

    [Fact]
    public void UnparsedElementDoesNotShadowDuplicateDetection()
    {
        // A skipped element never registers a name, so a later valid pair is not a duplicate.
        PropertiesParseResult result = PropertiesParser.Parse(new[] { "top", "top = 10" });

        PropertiesEntry entry = Assert.Single(result.Entries);
        Assert.Equal("top", entry.Name);
        Assert.Equal("10", entry.Value);

        PropertiesDiagnostic diagnostic = Assert.Single(result.Diagnostics);
        Assert.Equal(PropertiesDiagnosticKind.MissingSeparator, diagnostic.Kind);
    }

    [Fact]
    public void ParserNeverThrowsOnAdversarialInput()
    {
        string?[] hostile =
        {
            null,
            "",
            " ",
            "=",
            "==",
            " == ",
            "a=b=c=d",
            "  leading",
            "trailing  ",
            "\u0000=\u0000",
            ",",
            "top = 10 = 20"
        };

        PropertiesParseResult result = PropertiesParser.Parse(hostile);

        Assert.All(result.Diagnostics, diagnostic => Assert.InRange(diagnostic.Index, 0, hostile.Length - 1));
        Assert.All(result.Entries, entry => Assert.False(string.IsNullOrEmpty(entry.Name)));
        Assert.All(result.Entries, entry => Assert.False(string.IsNullOrEmpty(entry.Value)));
    }
}
