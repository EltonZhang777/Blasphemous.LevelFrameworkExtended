using Blasphemous.LevelFrameworkExtended.Patches;
using System.Collections.Generic;
using Xunit;

namespace Blasphemous.LevelFrameworkExtended.Tests;

/// <summary>
/// Covers the Unity-free destination rule: a known target scene plus a destination door that
/// actually exists in it.
/// </summary>
public class DoorDestinationRuleTests
{
    private static readonly string[] KnownScenes = ["D08Z01S01", "D08Z01S02", "D01Z03S06"];
    private static readonly string[] LoadedDoorIdentities = ["verify-door-teleport", "verify-door-return"];
    private static readonly string[] AnchorPlacements = ["anchor-a", "anchor-b"];

    [Fact]
    public void SameLevelTargetWithLoadedDoorResolves()
    {
        Assert.True(DoorDestinationRule.Resolves(
            "D08Z01S01", "verify-door-return", "D08Z01S01",
            KnownScenes, LoadedDoorIdentities, []));
    }

    [Fact]
    public void SameLevelTargetWithoutLoadedDoorDoesNotResolve()
    {
        Assert.False(DoorDestinationRule.Resolves(
            "D08Z01S01", "verify-door-missing", "D08Z01S01",
            KnownScenes, LoadedDoorIdentities, []));
    }

    [Fact]
    public void SameLevelTargetIsNotResolvedByAnotherScenesEdits()
    {
        Assert.False(DoorDestinationRule.Resolves(
            "D08Z01S01", "anchor-a", "D08Z01S01",
            KnownScenes, LoadedDoorIdentities, AnchorPlacements));
    }

    [Fact]
    public void OtherLevelTargetWithAnchorPlacementResolves()
    {
        Assert.True(DoorDestinationRule.Resolves(
            "D01Z03S06", "anchor-a", "D08Z01S01",
            KnownScenes, LoadedDoorIdentities, AnchorPlacements));
    }

    [Fact]
    public void OtherLevelTargetWithoutAnchorPlacementDoesNotResolve()
    {
        Assert.False(DoorDestinationRule.Resolves(
            "D01Z03S06", "anchor-missing", "D08Z01S01",
            KnownScenes, LoadedDoorIdentities, AnchorPlacements));
    }

    [Fact]
    public void OtherLevelTargetIsNotResolvedByLoadedDoors()
    {
        Assert.False(DoorDestinationRule.Resolves(
            "D01Z03S06", "verify-door-return", "D08Z01S01",
            KnownScenes, LoadedDoorIdentities, []));
    }

    [Theory]
    [InlineData("D99Z99S99")]
    [InlineData("d08z01s01")]
    [InlineData("D08Z01S01_LOGIC")]
    public void UnknownOrDifferentlyCasedTargetSceneDoesNotResolve(string targetScene)
    {
        Assert.False(DoorDestinationRule.Resolves(
            targetScene, "verify-door-return", "D08Z01S01",
            KnownScenes, LoadedDoorIdentities, AnchorPlacements));
    }

    [Theory]
    [InlineData("Verify-door-return")]
    [InlineData("VERIFY-DOOR-RETURN")]
    public void TargetDoorIsComparedOrdinally(string targetDoor)
    {
        Assert.False(DoorDestinationRule.Resolves(
            "D08Z01S01", targetDoor, "D08Z01S01",
            KnownScenes, LoadedDoorIdentities, []));
    }

    [Theory]
    [InlineData("anchor-A")]
    [InlineData("ANCHOR-A")]
    public void OtherLevelTargetDoorIsComparedOrdinally(string targetDoor)
    {
        Assert.False(DoorDestinationRule.Resolves(
            "D01Z03S06", targetDoor, "D08Z01S01",
            KnownScenes, LoadedDoorIdentities, AnchorPlacements));
    }

    [Theory]
    [InlineData(null, "verify-door-return")]
    [InlineData("", "verify-door-return")]
    [InlineData("D08Z01S01", null)]
    [InlineData("D08Z01S01", "")]
    [InlineData(null, null)]
    public void RejectsEmptyTargets(string targetScene, string targetDoor)
    {
        Assert.False(DoorDestinationRule.Resolves(
            targetScene, targetDoor, "D08Z01S01",
            KnownScenes, LoadedDoorIdentities, AnchorPlacements));
    }

    [Fact]
    public void AcceptsMissingCollectionsAsUnresolved()
    {
        Assert.False(DoorDestinationRule.Resolves(
            "D08Z01S01", "verify-door-return", "D08Z01S01",
            (IEnumerable<string>)null!, (IEnumerable<string>)null!, (IEnumerable<string>)null!));
        Assert.False(DoorDestinationRule.Resolves(
            "D01Z03S06", "anchor-a", "D08Z01S01",
            KnownScenes, [], (IEnumerable<string>)null!));
    }

    [Fact]
    public void RejectsMissingCurrentLevel()
    {
        Assert.False(DoorDestinationRule.Resolves(
            "D01Z03S06", "anchor-a", "",
            KnownScenes, LoadedDoorIdentities, AnchorPlacements));
        Assert.False(DoorDestinationRule.Resolves(
            "D08Z01S01", "verify-door-return", (string)null!,
            KnownScenes, LoadedDoorIdentities, AnchorPlacements));
    }

    [Theory]
    [InlineData("D08Z01S01", true)]
    [InlineData("d08z01s01", false)]
    [InlineData("D99Z99S99", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void KnownSceneIsExactAndNonEmpty(string scene, bool expected)
    {
        Assert.Equal(expected, DoorDestinationRule.IsKnownScene(scene, KnownScenes));
    }
}
