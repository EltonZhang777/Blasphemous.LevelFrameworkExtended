using Blasphemous.LevelFrameworkExtended.ObjectModifiers;
using Blasphemous.LevelFrameworkExtended.ObjectModifiers.Properties;
using Xunit;

namespace Blasphemous.LevelFrameworkExtended.UpgradePropertiesTests;

/// <summary>
/// Covers the two new property contracts at the parser/binder seam: how <c>location</c> and
/// <c>flag</c> bind, and how a missing <c>flag</c> is derived from the edit id.
/// </summary>
public class UpgradePropertiesTests
{
    [Fact]
    public void LocationBindsAsAnInteger()
    {
        PropertiesBindResult<HealthUpgradeProperties> bound =
            PropertiesBinder.Bind<HealthUpgradeProperties>(new[] { "location=3" });

        Assert.NotNull(bound.Value);
        Assert.Equal(3, bound.Value!.Location);
        Assert.Empty(bound.Diagnostics);
    }

    [Fact]
    public void AnAbsentLocationBindsToNull()
    {
        PropertiesBindResult<HealthUpgradeProperties> bound =
            PropertiesBinder.Bind<HealthUpgradeProperties>(new string[0]);

        Assert.NotNull(bound.Value);
        Assert.Null(bound.Value!.Location);
    }

    [Fact]
    public void ANonNumericLocationIsReportedWithoutLosingTheDocument()
    {
        PropertiesBindResult<HealthUpgradeProperties> bound =
            PropertiesBinder.Bind<HealthUpgradeProperties>(new[] { "location=first" });

        Assert.NotNull(bound.Value);
        Assert.Null(bound.Value!.Location);
        Assert.Contains(bound.Diagnostics, diagnostic =>
            diagnostic.Kind == PropertiesDiagnosticKind.FieldBindFailed
            && diagnostic.Name == "location");
    }

    [Fact]
    public void FlagBindsVerbatim()
    {
        PropertiesBindResult<FervourUpgradeProperties> bound =
            PropertiesBinder.Bind<FervourUpgradeProperties>(new[] { "flag=MY_FERVOUR_FLAG" });

        Assert.NotNull(bound.Value);
        Assert.Equal("MY_FERVOUR_FLAG", bound.Value!.Flag);
        Assert.Empty(bound.Diagnostics);
    }

    [Fact]
    public void AnAbsentFlagFallsBackToTheEditId()
    {
        string flag = FervourUpgradeFlag.Resolve(
            authorFlag: null,
            editId: "shrine-a",
            typeId: "interactable-fervourUpgrade");

        Assert.Equal("lfx-fervour-736872696E652D61", flag);
    }

    [Fact]
    public void AnAuthorFlagWinsOverTheDerivedDefault()
    {
        string flag = FervourUpgradeFlag.Resolve(
            authorFlag: "MY_FLAG",
            editId: "shrine-a",
            typeId: "interactable-fervourUpgrade");

        Assert.Equal("MY_FLAG", flag);
    }

    [Fact]
    public void TwoEditIdsDeriveTwoFlagsSoThePlacementsStaySeparate()
    {
        string first = FervourUpgradeFlag.Resolve(null, "shrine-a", "interactable-fervourUpgrade");
        string second = FervourUpgradeFlag.Resolve(null, "shrine-b", "interactable-fervourUpgrade");

        Assert.NotEqual(first, second);
    }
}
