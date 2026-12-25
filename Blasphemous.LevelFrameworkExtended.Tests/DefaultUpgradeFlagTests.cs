using Blasphemous.LevelFrameworkExtended.ObjectModifiers;
using Xunit;

namespace Blasphemous.LevelFrameworkExtended.DefaultUpgradeFlagTests;

/// <summary>
/// Pins the automatic upgrade-flag format and the collision rule after the game normalizes flags.
/// </summary>
public class DefaultUpgradeFlagTests
{
    [Fact]
    public void DefaultFervourFlagsEncodeThePlacementIdentityAsUtf8Hex()
    {
        Assert.Equal(
            "lfx-fervour-736872696E652D61",
            FervourUpgradeFlag.Resolve(null, "shrine-a", "interactable-fervourUpgrade"));
        Assert.Equal(
            "lfx-fervour-666F6E74",
            FervourUpgradeFlag.Resolve(null, null, "font"));
        Assert.Equal(
            "lfx-fervour-E7A59EE9BE9B2D61",
            FervourUpgradeFlag.Resolve(null, "神龛-a", "interactable-fervourUpgrade"));
    }

    [Theory]
    [InlineData("shrine-a", "Shrine-A")]
    [InlineData("shrine a", "shrine_a")]
    [InlineData("Shrine A", "shrine_a")]
    [InlineData("shrine a!", "shrine_a!")]
    [InlineData("shrine-a!", "shrine-a?")]
    [InlineData("神龛-a", "神龛-b")]
    public void DefaultFervourFlagsStayDistinctAfterGameNormalization(string firstId, string secondId)
    {
        string first = FervourUpgradeFlag.Resolve(null, firstId, "interactable-fervourUpgrade");
        string second = FervourUpgradeFlag.Resolve(null, secondId, "interactable-fervourUpgrade");

        Assert.NotEqual(first, second);
        Assert.NotEqual(Normalize(first), Normalize(second));
    }

    [Theory]
    [InlineData("shrine-a", "Shrine-A")]
    [InlineData("shrine a", "shrine_a")]
    [InlineData("Shrine A", "shrine_a")]
    [InlineData("shrine a!", "shrine_a!")]
    [InlineData("shrine-a!", "shrine-a?")]
    [InlineData("神龛-a", "神龛-b")]
    public void DefaultHealthFallbackFlagsStayDistinctAfterGameNormalization(string firstId, string secondId)
    {
        string first = HealthUpgradeEncounters.PlacementFlag(firstId, "interactable-healthUpgrade");
        string second = HealthUpgradeEncounters.PlacementFlag(secondId, "interactable-healthUpgrade");

        Assert.NotEqual(first, second);
        Assert.NotEqual(Normalize(first), Normalize(second));
    }

    [Fact]
    public void BothUpgradeFamiliesUseTheSameEncodedPlacementIdentity()
    {
        const string editId = "shrine-a";
        string fervour = FervourUpgradeFlag.Resolve(null, editId, "ignored");
        string health = HealthUpgradeEncounters.PlacementFlag(editId, "ignored");

        Assert.Equal("lfx-health-" + fervour.Substring("lfx-fervour-".Length), health);
    }

    [Fact]
    public void AnAutomaticFlagNeedsNoRawIdentityCharacters()
    {
        string flag = FervourUpgradeFlag.Resolve(null, "神龛 a/b:c", "interactable-fervourUpgrade");

        Assert.StartsWith("lfx-fervour-", flag);
        Assert.All(flag.Substring("lfx-fervour-".Length), character =>
            Assert.True((character >= '0' && character <= '9') || (character >= 'A' && character <= 'F')));
    }

    [Fact]
    public void AnExplicitFlagIsReturnedVerbatimEvenWhenTheGameWillNormalizeIt()
    {
        Assert.Equal(
            "mixed Case flag!",
            FervourUpgradeFlag.Resolve("mixed Case flag!", "shrine-a", "interactable-fervourUpgrade"));
    }

    private static string Normalize(string flag)
    {
        return flag.Replace(" ", "_").ToUpperInvariant();
    }
}
