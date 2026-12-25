using Blasphemous.LevelFrameworkExtended.ObjectModifiers;
using System.Collections.Generic;
using Xunit;

namespace Blasphemous.LevelFrameworkExtended.HealthUpgradeEncounterTests;

/// <summary>
/// Covers the six vanilla life-upgrade encounters: the flag each location writes, the explicit
/// choice and refusal rules, the first-unused rule and the completed-save fallback plan.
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
        HealthUpgradePlan plan = HealthUpgradeEncounters.Plan(
            3,
            _ => false,
            "health-a",
            "interactable-healthUpgrade");

        Assert.Equal(HealthUpgradePlanStatus.VanillaEncounter, plan.Status);
        Assert.Equal(3, plan.Location);
        Assert.Empty(plan.Flag);
        Assert.Empty(plan.Message);
        Assert.False(plan.IsRefused);
        Assert.False(plan.RequiresPlacementFlag);
    }

    [Fact]
    public void AnExplicitSpentLocationIsRefused()
    {
        HealthUpgradePlan plan = HealthUpgradeEncounters.Plan(
            3,
            _ => true,
            "health-a",
            "interactable-healthUpgrade");

        Assert.Equal(HealthUpgradePlanStatus.Refused, plan.Status);
        Assert.True(plan.IsRefused);
        Assert.Contains("3", plan.Message);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(6)]
    [InlineData(int.MaxValue)]
    public void ALocationOutsideZeroToFiveIsRefused(int requested)
    {
        HealthUpgradePlan plan = HealthUpgradeEncounters.Plan(
            requested,
            _ => false,
            "health-a",
            "interactable-healthUpgrade");

        Assert.Equal(HealthUpgradePlanStatus.Refused, plan.Status);
        Assert.Contains("0", plan.Message);
        Assert.Contains("5", plan.Message);
    }

    [Fact]
    public void AnAbsentLocationTakesTheFirstUnusedEncounter()
    {
        HealthUpgradePlan plan = HealthUpgradeEncounters.Plan(
            null,
            location => location < 2,
            "health-a",
            "interactable-healthUpgrade");

        Assert.Equal(HealthUpgradePlanStatus.VanillaEncounter, plan.Status);
        Assert.Equal(2, plan.Location);
        Assert.Empty(plan.Flag);
    }

    [Fact]
    public void AnAbsentLocationSkipsANonContiguousSpentSet()
    {
        HashSet<int> spent = new() { 1, 3 };

        HealthUpgradePlan plan = HealthUpgradeEncounters.Plan(
            null,
            spent.Contains,
            "health-a",
            "interactable-healthUpgrade");

        Assert.Equal(HealthUpgradePlanStatus.VanillaEncounter, plan.Status);
        Assert.Equal(0, plan.Location);
    }

    [Fact]
    public void AnAbsentLocationOnACompletedSavePlansItsOwnEncounter()
    {
        HealthUpgradePlan plan = HealthUpgradeEncounters.Plan(
            null,
            _ => true,
            "health-a",
            "interactable-healthUpgrade");

        Assert.Equal(HealthUpgradePlanStatus.PlacementEncounter, plan.Status);
        Assert.Equal(0, plan.Location);
        Assert.Equal("lfx-health-6865616C74682D61", plan.Flag);
        Assert.Empty(plan.Message);
        Assert.False(plan.IsRefused);
        Assert.True(plan.RequiresPlacementFlag);
    }

    [Fact]
    public void CompletedSaveCompletionGrantsOnlyWhenLocationAndRebindSucceed()
    {
        HealthUpgradePlan plan = HealthUpgradeEncounters.Plan(
            null,
            _ => true,
            "health-a",
            "interactable-healthUpgrade");

        Assert.True(HealthUpgradeEncounters.Complete(plan, locationWritten: true, encounterFlagsRebound: true).Granted);

        HealthUpgradeOutcome missingLocation =
            HealthUpgradeEncounters.Complete(plan, locationWritten: false, encounterFlagsRebound: true);
        Assert.False(missingLocation.Granted);
        Assert.Contains("Location", missingLocation.Message);
        Assert.Contains("no", missingLocation.Message);

        HealthUpgradeOutcome missingRebind =
            HealthUpgradeEncounters.Complete(plan, locationWritten: true, encounterFlagsRebound: false);
        Assert.False(missingRebind.Granted);
        Assert.Contains("no longer checks or writes", missingRebind.Message);
    }

    [Fact]
    public void RepeatedVisitsToACompletedSavePlanTheSamePlacementOwnedFlag()
    {
        HealthUpgradePlan firstVisit = HealthUpgradeEncounters.Plan(
            null,
            _ => true,
            "health-a",
            "interactable-healthUpgrade");
        HealthUpgradePlan secondVisit = HealthUpgradeEncounters.Plan(
            null,
            _ => true,
            "health-a",
            "interactable-healthUpgrade");

        Assert.Equal(HealthUpgradePlanStatus.PlacementEncounter, secondVisit.Status);
        Assert.Equal(0, secondVisit.Location);
        Assert.Equal(firstVisit.Flag, secondVisit.Flag);
        Assert.Equal("lfx-health-6865616C74682D61", secondVisit.Flag);
    }

    [Fact]
    public void AVanillaPlanDoesNotNeedAnEncounterRebind()
    {
        HealthUpgradePlan plan = HealthUpgradeEncounters.Plan(
            2,
            _ => false,
            "health-a",
            "interactable-healthUpgrade");

        HealthUpgradeOutcome outcome =
            HealthUpgradeEncounters.Complete(plan, locationWritten: true, encounterFlagsRebound: false);

        Assert.True(outcome.Granted);
        Assert.Empty(outcome.Message);
    }

    [Fact]
    public void AVanillaPlanStillRequiresTheLocationVariable()
    {
        HealthUpgradePlan plan = HealthUpgradeEncounters.Plan(
            null,
            _ => false,
            "health-a",
            "interactable-healthUpgrade");

        HealthUpgradeOutcome outcome =
            HealthUpgradeEncounters.Complete(plan, locationWritten: false, encounterFlagsRebound: true);

        Assert.False(outcome.Granted);
        Assert.Contains("the donor FSM 'Interaction with NPC' has no 'Location' integer variable", outcome.Message);
    }

    [Fact]
    public void ARufusedPlanCannotBeCompletedBySuccessfulWrites()
    {
        HealthUpgradePlan plan = HealthUpgradeEncounters.Plan(
            3,
            _ => true,
            "health-a",
            "interactable-healthUpgrade");

        HealthUpgradeOutcome outcome =
            HealthUpgradeEncounters.Complete(plan, locationWritten: true, encounterFlagsRebound: true);

        Assert.False(outcome.Granted);
        Assert.Equal(plan.Message, outcome.Message);
    }

    [Fact]
    public void AFallbackEncounterUsesAnEncodedPlacementOwnedFlag()
    {
        string flag = HealthUpgradeEncounters.PlacementFlag(
            "health-a",
            "interactable-healthUpgrade");

        Assert.Equal("lfx-health-6865616C74682D61", flag);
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
        Assert.False(HealthUpgradeEncounters.IsEncounterFlag("lfx-health-6865616C74682D61"));
        Assert.False(HealthUpgradeEncounters.IsEncounterFlag(null));
    }
}
