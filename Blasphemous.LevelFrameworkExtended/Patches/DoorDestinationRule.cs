using System;
using System.Collections.Generic;

namespace Blasphemous.LevelFrameworkExtended.Patches;

/// <summary>
/// Decides whether a door teleport anchor's configured destination names a door that exists.
/// </summary>
/// <remarks>
/// This is the Unity-free seam of the use-time destination check. The caller supplies the level
/// names the game knows, the identities of the loaded doors of the active level, and the anchor
/// placements of the target scene's loaded level edits when the target is another level.
/// </remarks>
public static class DoorDestinationRule
{
    /// <summary>Checks whether a target scene is one of the levels the game knows.</summary>
    /// <param name="targetScene">The configured <c>target_scene</c>, a section-less level name.</param>
    /// <param name="knownScenes">Every level name the game knows.</param>
    /// <returns><see langword="true"/> when the scene name is non-empty and ordinal-equal to a known level.</returns>
    public static bool IsKnownScene(string targetScene, IEnumerable<string> knownScenes)
    {
        if (string.IsNullOrEmpty(targetScene))
        {
            return false;
        }

        return ContainsOrdinal(knownScenes, targetScene);
    }

    /// <summary>Checks a target scene and target door against the data the destination actually offers.</summary>
    /// <param name="targetScene">The configured <c>target_scene</c>, a section-less level name.</param>
    /// <param name="targetDoor">The configured <c>target_door</c>, the destination anchor's placement id.</param>
    /// <param name="currentLevel">The active level's name.</param>
    /// <param name="knownScenes">Every level name the game knows.</param>
    /// <param name="loadedDoorIdentities">Identities of the loaded doors of the active level.</param>
    /// <param name="anchorPlacementsInTargetScene">Placement ids of the anchors in the target scene's loaded level edits.</param>
    /// <returns><see langword="true"/> when the target scene is known and the target door exists in it.</returns>
    public static bool Resolves(
        string targetScene,
        string targetDoor,
        string currentLevel,
        IEnumerable<string> knownScenes,
        IEnumerable<string> loadedDoorIdentities,
        IEnumerable<string> anchorPlacementsInTargetScene)
    {
        if (string.IsNullOrEmpty(currentLevel)
            || !IsKnownScene(targetScene, knownScenes)
            || string.IsNullOrEmpty(targetDoor))
        {
            return false;
        }

        if (DoorTeleportTarget.IsCurrentLevel(targetScene, currentLevel))
        {
            return ContainsOrdinal(loadedDoorIdentities, targetDoor);
        }

        return ContainsOrdinal(anchorPlacementsInTargetScene, targetDoor);
    }

    /// <summary>Looks for an exact, case-sensitive match in a sequence of names.</summary>
    /// <param name="values">The names to search, or <see langword="null"/> when none are available.</param>
    /// <param name="wanted">The name to find.</param>
    /// <returns><see langword="true"/> when one value equals the wanted name ordinally.</returns>
    private static bool ContainsOrdinal(IEnumerable<string> values, string wanted)
    {
        if (values == null)
        {
            return false;
        }

        foreach (string value in values)
        {
            if (string.Equals(value, wanted, StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }
}
