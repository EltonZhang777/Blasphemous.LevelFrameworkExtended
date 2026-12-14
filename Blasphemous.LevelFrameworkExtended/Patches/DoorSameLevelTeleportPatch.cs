using Blasphemous.ModdingAPI;
using Framework.Managers;
using Gameplay.UI.Widgets;
using HarmonyLib;
using System;
using Tools.Level.Interactables;
using UnityEngine;

namespace Blasphemous.LevelFrameworkExtended.Patches;

/// <summary>
/// Completes the arrival of a door whose configured target is the level that is already active.
/// </summary>
/// <remarks>
/// The base game's door flow fades to black in <c>Door.EnterDoor</c> and fades back in from
/// <c>LevelManager.LoadAndActivateLevel</c>. A same-level target never loads a level, so the
/// black fade, the <c>DOOR</c> input blocker, the hidden player sprite and the disabled damage
/// collider would stay forever. The postfix runs after <c>Door.OnDoorActivated</c> has already
/// moved the penitent to the destination door's spawn point and performs the part of the
/// arrival sequence that only a level load would otherwise perform.
/// </remarks>
[HarmonyPatch(typeof(Door), "OnDoorActivated")]
internal static class DoorSameLevelTeleportPatch
{
    private const string DoorBlocker = "DOOR";
    private const float FadeInSeconds = 0.6f;

    /// <summary>Performs the arrival cleanup for a same-level door target.</summary>
    /// <param name="__instance">The door that finished its fade-out.</param>
    [HarmonyPostfix]
    private static void Postfix(Door __instance)
    {
        if (__instance == null || string.IsNullOrEmpty(__instance.targetScene))
        {
            return;
        }

        LevelManager levels = Core.LevelManager;
        if (levels == null || levels.currentLevel == null)
        {
            return;
        }

        string currentLevel = levels.currentLevel.LevelName;
        if (!DoorTeleportTarget.IsCurrentLevel(__instance.targetScene, currentLevel))
        {
            return;
        }

        try
        {
            CompleteArrival(__instance);
        }
        catch (Exception exception)
        {
            ModLog.Error(
                $"interactable-doorTeleportAnchor '{__instance.identificativeName}': "
                + $"same-level arrival failed: {exception}");
        }
    }

    /// <summary>Opens the destination door and restores the penitent after the move.</summary>
    /// <param name="source">The door whose activation moved the penitent.</param>
    private static void CompleteArrival(Door source)
    {
        Door destination = FindDestination(source.targetDoor);
        if (destination != null)
        {
            destination.ExitFromThisDoor();
            ModLog.Info(
                $"interactable-doorTeleportAnchor '{source.identificativeName}': "
                + $"arrived at door '{source.targetDoor}' in the current level.");
        }
        else
        {
            ModLog.Warn(
                $"interactable-doorTeleportAnchor '{source.identificativeName}': "
                + $"no door named '{source.targetDoor}' exists in the current level, "
                + "so the penitent was placed by the spawn fallback.");
        }

        if (Core.Logic == null || Core.Logic.Penitent == null)
        {
            return;
        }

        Core.Logic.Penitent.SpriteRenderer.enabled = true;
        Core.Logic.Penitent.DamageArea.enabled = true;
        Core.Logic.Penitent.DamageArea.DamageAreaCollider.enabled = true;
        Core.Logic.Penitent.Physics.EnableColliders();
        Core.Logic.Penitent.Physics.EnablePhysics();
        Core.Logic.Penitent.Status.CastShadow = true;
        Core.Input.SetBlocker(DoorBlocker, false);

        if (FadeWidget.instance != null)
        {
            FadeWidget.instance.StartEasyFade(
                Color.black,
                new Color(0f, 0f, 0f, 0f),
                FadeInSeconds,
                toBlack: false);
        }
    }

    /// <summary>Finds the destination door by its identity, matching ordinally.</summary>
    /// <param name="targetDoor">The identity written in the source door's properties.</param>
    /// <returns>The matching door, or <see langword="null"/> when no door has that identity.</returns>
    private static Door FindDestination(string targetDoor)
    {
        if (string.IsNullOrEmpty(targetDoor))
        {
            return null;
        }

        Door[] doors = UnityEngine.Object.FindObjectsOfType<Door>();
        foreach (Door door in doors)
        {
            if (door != null
                && string.Equals(door.identificativeName, targetDoor, StringComparison.Ordinal))
            {
                return door;
            }
        }

        return null;
    }
}

/// <summary>
/// Decides whether a configured target scene is the level that is already loaded.
/// </summary>
public static class DoorTeleportTarget
{
    /// <summary>
    /// Compares a configured target scene with the active level without case folding.
    /// </summary>
    /// <param name="targetScene">The <c>target_scene</c> property, a section-less level name.</param>
    /// <param name="currentLevel">The active level's name.</param>
    /// <returns><see langword="true"/> only when both names are non-empty and ordinal-equal.</returns>
    public static bool IsCurrentLevel(string targetScene, string currentLevel)
    {
        if (string.IsNullOrEmpty(targetScene) || string.IsNullOrEmpty(currentLevel))
        {
            return false;
        }

        return string.Equals(targetScene, currentLevel, StringComparison.Ordinal);
    }
}
