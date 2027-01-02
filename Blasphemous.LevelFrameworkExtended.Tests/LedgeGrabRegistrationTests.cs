using Blasphemous.Framework.Levels.Modifiers;
using Blasphemous.LevelFrameworkExtended.Components;
using Blasphemous.LevelFrameworkExtended.ObjectLoaders;
using Blasphemous.LevelFrameworkExtended.ObjectModifiers;
using Blasphemous.LevelFrameworkExtended.ObjectModifiers.LedgeGrab;
using Blasphemous.LevelFrameworkExtended.ObjectModifiers.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace Blasphemous.LevelFrameworkExtended.LedgeGrabRegistrationTests;

/// <summary>
/// Pins the frozen, explicitly enumerated platform registrations that participate in the
/// configurable ledge grab. Reading the live creator table uses only the offline stub types;
/// Unity component behaviour is outside these tests.
/// </summary>
public class LedgeGrabRegistrationTests
{
    private static readonly string[] ExpectedAllowlist =
    [
        "platform-amanecidas-1",
        "platform-amanecidas-2",
        "platform-amanecidas-3",
        "platform-amanecidas-4",
        "platform-arena",
        "platform-arena-1",
        "platform-boss-ending-2",
        "platform-boss-sisterBridge",
        "platform-canvases",
        "platform-canvases-2",
        "platform-cathedral",
        "platform-cathedral-knotOfThreeWords",
        "platform-cathedral-melquiades",
        "platform-cathedral-miscFloor",
        "platform-convent",
        "platform-convent-wooden-1",
        "platform-convent-wooden-2",
        "platform-dawning",
        "platform-dawning-1",
        "platform-dreamsea",
        "platform-droppable-albero-woodenFloor",
        "platform-droppable-brotherhood",
        "platform-droppable-brotherhood-2",
        "platform-droppable-cistern-1",
        "platform-droppable-cistern-2",
        "platform-droppable-holyLine-4",
        "platform-droppable-invisible",
        "platform-droppable-library",
        "platform-droppable-mercyDreams-boss",
        "platform-droppable-mercyDreams-stairs-2",
        "platform-droppable-oliveWither-wooden-1",
        "platform-droppable-oliveWither-wooden-2",
        "platform-droppable-patio-2",
        "platform-droppable-wasteland-floor-4",
        "platform-droppable-wasteland-floor-inside-house",
        "platform-droppable-wasteland-floor-inside-house-1",
        "platform-duskMountains",
        "platform-duskMountains-1",
        "platform-duskMountains-2",
        "platform-duskMountains-3",
        "platform-ending-boss",
        "platform-ferrousTree-1",
        "platform-ferrousTree-2",
        "platform-ferrousTree-3",
        "platform-gnarledTongue-horizontal",
        "platform-gnarledTongue-vertical",
        "platform-grievanceAscends",
        "platform-grievanceAscends-1",
        "platform-library-stone",
        "platform-library-wooden-1",
        "platform-library-wooden-2",
        "platform-miriam",
        "platform-miriam-1",
        "platform-mourningHavoc-1",
        "platform-mourningHavoc-2",
        "platform-mourningHavoc-3",
        "platform-mourningHavoc-4",
        "platform-mourningHavoc-5",
        "platform-mourningHavoc-ship-2",
        "platform-mourningHavoc-wooden",
        "platform-mourningHavoc-wooden-1",
        "platform-mourningHavoc-wooden-2",
        "platform-moveable-duskMountains",
        "platform-oliveWither-ashMount",
        "platform-oliveWither-iceCave",
        "platform-oliveWither-underground",
        "platform-oliveWither-underground-2",
        "platform-patio",
        "platform-patio-1",
        "platform-patio-2",
        "platform-peaks",
        "platform-peaks-2",
        "platform-peaks-3",
        "platform-peaks-elevator",
        "platform-peaks-elevator-1",
        "platform-peaks-elevator-2",
        "platform-peaks-wooden",
        "platform-prison-1",
        "platform-prison-2",
        "platform-prison-3",
        "platform-prison-4",
        "platform-prison-5",
        "platform-prison-5-1",
        "platform-prison-5-2",
        "platform-prison-boss",
        "platform-rooftops-1",
        "platform-rooftops-2",
        "platform-rooftops-3",
        "platform-rooftops-4",
        "platform-rooftops-4-up",
        "platform-rooftops-elevator",
        "platform-saltEchoes-1",
        "platform-saltEchoes-2",
        "platform-saltEchoes-3",
        "platform-solid-albero",
        "platform-solid-albero-1",
        "platform-solid-albero-caveStone",
        "platform-solid-albero-withCarpet-3",
        "platform-solid-boss-ossuary",
        "platform-solid-brotherhood-1",
        "platform-solid-brotherhood-3",
        "platform-solid-brotherhood-4",
        "platform-solid-brotherhood-5",
        "platform-solid-brotherhood-6",
        "platform-solid-brotherhood-slope",
        "platform-solid-cistern-2",
        "platform-solid-cistern-elevatorShaft",
        "platform-solid-cistern-nacimiento",
        "platform-solid-floor-in-teleport",
        "platform-solid-holyLine",
        "platform-solid-holyLine-2",
        "platform-solid-holyLine-3",
        "platform-solid-holyLine-jibraelsCave",
        "platform-solid-invisible",
        "platform-solid-mercyDreams-stairs",
        "platform-solid-mercyDreams-stairs-1",
        "platform-solid-oliveWither-1",
        "platform-solid-ossuary",
        "platform-solid-santos",
        "platform-solid-santos-1",
        "platform-solid-sewerPuzzleReward",
        "platform-solid-sheng-rong",
        "platform-solid-wasteland-floor",
        "platform-solid-wasteland-floor-1",
        "platform-solid-wasteland-floor-2",
        "platform-solid-wasteland-floor-3",
        "platform-solid-wasteland-trunkFloor",
        "platform-solid-wasteland-wall",
    ];

    [Fact]
    public void AllowlistIsTheFrozenExplicitPlatformSet()
    {
        Assert.Equal(128, ExpectedAllowlist.Length);
        Assert.Equal(ExpectedAllowlist.Length, ExpectedAllowlist.Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(ExpectedAllowlist, LedgeGrabPlatformAllowlist.Ids.OrderBy(id => id, StringComparer.Ordinal));
        foreach (string id in ExpectedAllowlist)
        {
            Assert.True(LedgeGrabPlatformAllowlist.IsAllowed(id), id);
            Assert.False(LedgeGrabPlatformAllowlist.IsAllowed(id.ToUpperInvariant()), id);
            Assert.False(LedgeGrabPlatformAllowlist.IsAllowed(" " + id), id);
        }
    }

    [Fact]
    public void OnlyAllowedPlatformCreatorsCarryTheOptInComposition()
    {
        IList<LevelObject> creators = LevelFrameworkExtended.Creators;
        LevelObject[] wrapped = creators.Where(c => c.modifier is LedgeGrabPlatformModifier).ToArray();

        Assert.Equal(ExpectedAllowlist, wrapped.Select(c => c.id).OrderBy(id => id, StringComparer.Ordinal));
        Assert.Equal(128, wrapped.Length);
        foreach (LevelObject creator in wrapped)
        {
            LedgeGrabPlatformModifier composition = Assert.IsType<LedgeGrabPlatformModifier>(creator.modifier);
            Assert.IsAssignableFrom<IPropertiesContract>(composition);
            Assert.IsAssignableFrom<IModifier>(composition);
            Assert.IsType<ColliderModifer>(composition.Platform);
            Assert.IsType<UnityLedgeGrabPlanInstaller>(composition.Installer);
            Assert.NotSame(composition.Platform, composition);
        }
    }

    [Fact]
    public void UnlistedAndNonPropertyPlatformRegistrationsKeepTheirOriginalModifier()
    {
        IList<LevelObject> creators = LevelFrameworkExtended.Creators;
        string[] platformIds = creators.Where(c => c.id.StartsWith("platform-", StringComparison.Ordinal))
            .Select(c => c.id).ToArray();
        Dictionary<string, string> excluded = new(StringComparer.Ordinal)
        {
            ["platform-droppable-peaks"] = "NoModifier",
            ["platform-droppable-duskMountains"] = "NoModifier",
            ["platform-droppable-duskMountains-2"] = "MovingPlatformModifier",
            ["platform-droppable-patio"] = "NoModifier",
            ["platform-droppable-patio-1"] = "NoModifier",
            ["platform-blood-groupRegister"] = "BloodPlatformGraphModifier",
        };

        Assert.Equal(134, platformIds.Length);
        Assert.Equal(128, platformIds.Count(ExpectedAllowlist.Contains));
        foreach (KeyValuePair<string, string> pair in excluded)
        {
            LevelObject creator = Assert.Single(creators, c => c.id == pair.Key);
            Assert.Equal(pair.Value, creator.modifier.GetType().Name);
            Assert.False(LedgeGrabPlatformAllowlist.IsAllowed(pair.Key), pair.Key);
            Assert.IsNotType<LedgeGrabPlatformModifier>(creator.modifier);
        }
        foreach (LevelObject creator in creators.Where(c => !ExpectedAllowlist.Contains(c.id)))
        {
            Assert.IsNotType<LedgeGrabPlatformModifier>(creator.modifier);
        }

        string[] climbableWalls = creators.Where(c => c.id.StartsWith("climbableWall-", StringComparison.Ordinal))
            .Select(c => c.id).ToArray();
        Assert.NotEmpty(climbableWalls);
        Assert.All(climbableWalls, id => Assert.False(LedgeGrabPlatformAllowlist.IsAllowed(id)));
        Assert.All(creators.Where(c => climbableWalls.Contains(c.id)),
            c => Assert.Equal("WallClimbModifier", c.modifier.GetType().Name));
    }

    [Fact]
    public void CompositionHelperRefusesAnIdOutsideTheFrozenAllowlist()
    {
        ColliderModifer platform = new("Floor", UnityStructs.Vector2(1f, 1f), UnityStructs.Vector2(0f, 0f));

        InvalidOperationException error = Assert.Throws<InvalidOperationException>(
            () => LedgeGrabPlatformRegistration.Create("platform-not-frozen", new EmptyGameObjectLoader(), platform));
        Assert.Contains("platform-not-frozen", error.Message, StringComparison.Ordinal);
        Assert.False(LedgeGrabPlatformAllowlist.IsAllowed("platform-not-frozen"));
        Assert.False(LedgeGrabPlatformAllowlist.IsAllowed("climbableWall-not-frozen"));
    }
}
