using Blasphemous.LevelFrameworkExtended.ObjectModifiers;
using Blasphemous.LevelFrameworkExtended.ObjectModifiers.Properties;
using System.Collections.Generic;
using Xunit;

namespace Blasphemous.LevelFrameworkExtended.HealthUpgradeModifierTests;

/// <summary>
/// Drives the production modifier core through valid property binding and a recording placement,
/// covering the finalize-or-discard boundary after a completed-save encounter rebind.
/// </summary>
public class HealthUpgradeModifierTests
{
    [Fact]
    public void FailedEncounterRebindDeactivatesAndDestroysAutomaticPlacementWithoutFinalizingIt()
    {
        HealthUpgradeProperties properties = BindProperties();
        RecordingPlacement placement = new()
        {
            LocationWriteSucceeds = true,
            EncounterRebindSucceeds = false,
        };
        HashSet<int> spent = new() { 0, 1, 2, 3, 4, 5 };

        HealthUpgradeOutcome outcome = HealthUpgradeModifierCore.Apply(
            properties,
            spent.Contains,
            "health-a",
            "interactable-healthUpgrade",
            placement);

        Assert.False(outcome.Granted);
        Assert.Contains("no longer checks or writes", outcome.Message);
        Assert.Equal(1, placement.LocationWriteCount);
        Assert.Equal(0, placement.WrittenLocation);
        Assert.Equal(1, placement.RebindCount);
        Assert.Equal("lfx-health-6865616C74682D61", placement.RebindFlag);
        Assert.Equal(1, placement.DeactivateCount);
        Assert.Equal(1, placement.DestroyCount);
        Assert.Equal(0, placement.SetNameCount);
        Assert.Equal(0, placement.AssignIdentityCount);
        Assert.Equal(
            new[] { "write-location", "rebind", "deactivate", "destroy", "error" },
            placement.Events);
        Assert.Equal("health-a: " + outcome.Message, Assert.Single(placement.Errors));
    }

    [Fact]
    public void SuccessfulAutomaticEncounterFinalizesPlacementOnlyAfterRebindAndCompletion()
    {
        HealthUpgradeProperties properties = BindProperties();
        RecordingPlacement placement = new()
        {
            LocationWriteSucceeds = true,
            EncounterRebindSucceeds = true,
        };
        HashSet<int> spent = new() { 0, 1, 2, 3, 4, 5 };

        HealthUpgradeOutcome outcome = HealthUpgradeModifierCore.Apply(
            properties,
            spent.Contains,
            "health-a",
            "interactable-healthUpgrade",
            placement);

        Assert.True(outcome.Granted);
        Assert.Empty(outcome.Message);
        Assert.Equal(
            new[]
            {
                "write-location",
                "rebind",
                "name:interactable-healthUpgrade",
                "assign-identity:health-a:interactable-healthUpgrade",
            },
            placement.Events);
        Assert.Equal(0, placement.DeactivateCount);
        Assert.Equal(0, placement.DestroyCount);
        Assert.Empty(placement.Errors);
    }

    [Fact]
    public void RefusedExplicitEncounterIsDiscardedBeforeWritingTheDonor()
    {
        HealthUpgradeProperties properties = BindProperties("location=3");
        RecordingPlacement placement = new();
        HashSet<int> spent = new() { 0, 1, 2, 3, 4, 5 };

        HealthUpgradeOutcome outcome = HealthUpgradeModifierCore.Apply(
            properties,
            spent.Contains,
            "health-a",
            "interactable-healthUpgrade",
            placement);

        Assert.False(outcome.Granted);
        Assert.Contains("3", outcome.Message);
        Assert.Equal(0, placement.LocationWriteCount);
        Assert.Equal(0, placement.RebindCount);
        Assert.Equal(0, placement.SetNameCount);
        Assert.Equal(0, placement.AssignIdentityCount);
        Assert.Equal(1, placement.DeactivateCount);
        Assert.Equal(1, placement.DestroyCount);
        Assert.Equal(new[] { "deactivate", "destroy", "error" }, placement.Events);
        Assert.Equal("health-a: " + outcome.Message, Assert.Single(placement.Errors));
    }

    private static HealthUpgradeProperties BindProperties(params string?[] rawProperties)
    {
        PropertiesParseResult parsed = PropertiesParser.Parse(rawProperties);
        Assert.Empty(parsed.Diagnostics);
        PropertiesBindResult<HealthUpgradeProperties> bound =
            PropertiesBinder.Bind<HealthUpgradeProperties>(parsed);
        Assert.Empty(bound.Diagnostics);
        HealthUpgradeProperties properties = Assert.IsType<HealthUpgradeProperties>(bound.Value);
        if (rawProperties.Length == 0)
        {
            Assert.Null(properties.Location);
        }

        return properties;
    }

    private sealed class RecordingPlacement : IHealthUpgradePlacement
    {
        public bool LocationWriteSucceeds { get; set; }

        public bool EncounterRebindSucceeds { get; set; }

        public List<string> Events { get; } = new();

        public List<string> Errors { get; } = new();

        public int LocationWriteCount { get; private set; }

        public int WrittenLocation { get; private set; }

        public int RebindCount { get; private set; }

        public string RebindFlag { get; private set; } = string.Empty;

        public int DeactivateCount { get; private set; }

        public int DestroyCount { get; private set; }

        public int SetNameCount { get; private set; }

        public int AssignIdentityCount { get; private set; }

        public bool TrySetLocation(int location)
        {
            LocationWriteCount++;
            WrittenLocation = location;
            Events.Add("write-location");
            return LocationWriteSucceeds;
        }

        public bool TryRebindEncounterFlags(string flag)
        {
            RebindCount++;
            RebindFlag = flag;
            Events.Add("rebind");
            return EncounterRebindSucceeds;
        }

        public void Deactivate()
        {
            DeactivateCount++;
            Events.Add("deactivate");
        }

        public void Destroy()
        {
            DestroyCount++;
            Events.Add("destroy");
        }

        public void SetName(string typeId)
        {
            SetNameCount++;
            Events.Add("name:" + typeId);
        }

        public void AssignIdentity(string? editId, string typeId)
        {
            AssignIdentityCount++;
            Events.Add("assign-identity:" + editId + ":" + typeId);
        }

        public void LogError(string message)
        {
            Errors.Add(message);
            Events.Add("error");
        }
    }
}
