using Blasphemous.Framework.Levels;
using Blasphemous.Framework.Levels.Modifiers;
using Framework.Util;
using Gameplay.GameControllers.Environment.MovingPlatforms;
using UnityEngine;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers;

/// <summary>
/// Modifier for straight moving platforms cloned from a temporary scene
/// </summary>
internal sealed class MovingPlatformModifier : IModifier
{
    /// <summary>
    /// Restores the destination that may have disabled itself before cloning
    /// </summary>
    public void Apply(GameObject obj, ObjectData data)
    {
        obj.name = data.type;
        obj.GetComponent<UniqueId>().uniqueId = "PLATFORM-" + data.id;

        foreach (MovingPlatformDestination destination in
            obj.GetComponentsInChildren<MovingPlatformDestination>(true))
        {
            destination.gameObject.SetActive(true);
        }

        // The source scene starts this platform from an external lever.
        obj.GetComponent<StraightMovingPlatform>()?.Use();
    }
}
