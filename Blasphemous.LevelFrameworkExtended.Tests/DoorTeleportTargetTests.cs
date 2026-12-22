using Blasphemous.LevelFrameworkExtended.Patches;
using Xunit;

namespace Blasphemous.LevelFrameworkExtended.Tests;

/// <summary>
/// Covers the Unity-free half of the same-level door arrival: the scene comparison that decides
/// whether a door target needs the extra arrival cleanup after the base game's fade-out.
/// </summary>
/// <remarks>
/// The cleanup itself touches the live penitent, the fade widget and scene doors, so it remains an
/// in-game check. The comparison is the only decision the patch makes on its own.
/// </remarks>
public class DoorTeleportTargetTests
{
    [Theory]
    [InlineData("D08Z01S01", "D08Z01S01", true)]
    [InlineData("D08Z01S01", "D08Z01S02", false)]
    [InlineData("d08z01s01", "D08Z01S01", false)]
    [InlineData("D08Z01S01", "D08Z01S01_LOGIC", false)]
    public void ComparesLevelNamesOrdinally(string targetScene, string currentLevel, bool expected)
    {
        Assert.Equal(expected, DoorTeleportTarget.IsCurrentLevel(targetScene, currentLevel));
    }

    [Theory]
    [InlineData(null, "D08Z01S01")]
    [InlineData("", "D08Z01S01")]
    [InlineData("D08Z01S01", null)]
    [InlineData("D08Z01S01", "")]
    [InlineData(null, null)]
    public void RejectsMissingNames(string targetScene, string currentLevel)
    {
        Assert.False(DoorTeleportTarget.IsCurrentLevel(targetScene, currentLevel));
    }
}
