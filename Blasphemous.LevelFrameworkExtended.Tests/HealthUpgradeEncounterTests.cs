using Blasphemous.LevelFrameworkExtended.ObjectModifiers;
using System.Collections.Generic;
using Xunit;

namespace Blasphemous.LevelFrameworkExtended.HealthUpgradeEncounterTests;

/// <summary>
/// Covers the six vanilla life-upgrade encounters the health upgrade chooses from: the flag each
/// location writes, the explicit-choice rule, the first-unused rule and the spent-pool rule.
/// </summary>
public class HealthUpgradeEncounterTests
{
    [Fact]
    public void EachLocationMapsToItsVanillaFlag()
    {
        Assert.Equal("DAGGER_ENCOUNTER_1_DONE", HealthUpgradeEncounters.FlagFor(0));
        Assert.Equal("DAGGER_ENCOUNTER_3_DONE", HealthUpgradeEncounters.FlagFor(2));
        Assert.Equal("DAGGER_ENCOUNTER_6_DONE", HealthUpgradeEncounters.FlagFor(5));
    }

    [Fact]
    public void AnExplicitLocationIsKept()
    {
        HealthUpgradeLocation choice = HealthUpgradeEncounters.Resolve(3, _ => false);

        Assert.Equal(HealthUpgradeLocationStatus.Resolved, choice.Status);
        Assert.Equal(3, choice.Location);
    }

    [Fact]
    public void AnExplicitSpentLocationIsRefused()
    {
        HealthUpgradeLocation choice = HealthUpgradeEncounters.Resolve(3, _ => true);

        Assert.Equal(HealthUpgradeLocationStatus.LocationSpent, choice.Status);
        Assert.Contains("3", choice.Message);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(6)]
    [InlineData(int.MaxValue)]
    public void ALocationOutsideZeroToFiveIsRefused(int requested)
    {
        HealthUpgradeLocation choice = HealthUpgradeEncounters.Resolve(requested, _ => false);

        Assert.Equal(HealthUpgradeLocationStatus.OutOfRange, choice.Status);
        Assert.Contains("0", choice.Message);
        Assert.Contains("5", choice.Message);
    }

    [Fact]
    public void AnAbsentLocationTakesTheFirstUnusedEncounter()
    {
        HealthUpgradeLocation choice = HealthUpgradeEncounters.Resolve(null, location => location < 2);

        Assert.Equal(HealthUpgradeLocationStatus.Resolved, choice.Status);
        Assert.Equal(2, choice.Location);
    }

    [Fact]
    public void AnAbsentLocationSkipsANonContiguousSpentSet()
    {
        HashSet<int> spent = new() { 1, 3 };

        HealthUpgradeLocation choice = HealthUpgradeEncounters.Resolve(null, spent.Contains);

        Assert.Equal(HealthUpgradeLocationStatus.Resolved, choice.Status);
        Assert.Equal(0, choice.Location);
    }

    [Fact]
    public void ASpentPoolIsRefusedWithOneDiagnostic()
    {
        HealthUpgradeLocation choice = HealthUpgradeEncounters.Resolve(null, _ => true);

        Assert.Equal(HealthUpgradeLocationStatus.Exhausted, choice.Status);
        Assert.Contains("six", choice.Message);
    }

    [Fact]
    public void AFallbackEncounterUsesAPlacementOwnedFlag()
    {
        string flag = HealthUpgradeEncounters.PlacementFlag(
            "health-a",
            "interactable-healthUpgrade");

        Assert.Equal("lfx-health-health-a", flag);
        for (int location = 0; location < HealthUpgradeEncounters.Count; location++)
        {
            Assert.NotEqual(HealthUpgradeEncounters.FlagFor(location), flag);
        }
    }

    [Fact]
    public void TwoEditIdsDeriveTwoFallbackFlagsSoExtraUpgradesStaySeparate()
    {
        string first = HealthUpgradeEncounters.PlacementFlag(
            "health-a",
            "interactable-healthUpgrade");
        string second = HealthUpgradeEncounters.PlacementFlag(
            "health-b",
            "interactable-healthUpgrade");

        Assert.NotEqual(first, second);
    }

    [Fact]
    public void OnlyTheSixVanillaEncounterFlagsAreRebound()
    {
        for (int location = 0; location < HealthUpgradeEncounters.Count; location++)
        {
            Assert.True(HealthUpgradeEncounters.IsEncounterFlag(
                HealthUpgradeEncounters.FlagFor(location)));
        }

        Assert.False(HealthUpgradeEncounters.IsEncounterFlag("DAGGER_ENCOUNTER_7_DONE"));
        Assert.False(HealthUpgradeEncounters.IsEncounterFlag("ST05_DAGGER_TALK"));
        Assert.False(HealthUpgradeEncounters.IsEncounterFlag("lfx-health-health-a"));
        Assert.False(HealthUpgradeEncounters.IsEncounterFlag(null));
    }
}
