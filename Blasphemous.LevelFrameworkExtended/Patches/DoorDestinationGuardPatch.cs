using Blasphemous.LevelFrameworkExtended.ObjectModifiers;
using Blasphemous.ModdingAPI;
using Framework.Managers;
using HarmonyLib;
using System;
using System.Collections.Generic;
using Tools.Level.Interactables;
using UnityEngine;

namespace Blasphemous.LevelFrameworkExtended.Patches;

/// <summary>
/// Keeps a door teleport anchor inert when its configured destination does not resolve.
/// </summary>
/// <remarks>
/// The base game's <c>Door.EnterDoor</c> starts the fade and the travel before
/// <c>OnDoorActivated</c> runs. The check therefore runs ahead of <c>EnterDoor</c>: an unknown
/// target scene or a target door that does not exist makes the door inert with an error diagnostic
/// and skips the base game's travel entirely. Only doors configured by
/// <see cref="DoorTeleportAnchorModifier"/> are checked; every other door keeps the base game's
/// path.
/// </remarks>
[HarmonyPatch(typeof(Door), "EnterDoor")]
internal static class DoorDestinationGuardPatch
{
    /// <summary>Stops the base game's travel when the anchor's destination does not resolve.</summary>
    /// <param name="__instance">The door that is about to be entered.</param>
    /// <returns><see langword="true"/> to let the base game continue, otherwise <see langword="false"/>.</returns>
    [HarmonyPrefix]
    private static bool Prefix(Door __instance)
    {
        if (__instance == null || !DoorTeleportAnchorRegistry.IsRegistered(__instance))
        {
            return true;
        }

        try
        {
            string problem = FindProblem(__instance);
            if (problem == null)
            {
                return true;
            }

            ModLog.Error(
                $"{DoorTeleportAnchorModifier.TypeId} '{__instance.identificativeName}': {problem} "
                + "The door teleport anchor was left in place and made inert.");
            DoorTeleportAnchorModifier.MakeInert(__instance.gameObject, __instance);
            return false;
        }
        catch (Exception exception)
        {
            ModLog.Error(
                $"{DoorTeleportAnchorModifier.TypeId} '{__instance.identificativeName}': "
                + $"the destination could not be checked: {exception}");
            try
            {
                DoorTeleportAnchorModifier.MakeInert(__instance.gameObject, __instance);
            }
            catch (Exception inertException)
            {
                ModLog.Error(
                    $"{DoorTeleportAnchorModifier.TypeId} '{__instance.identificativeName}': "
                    + $"the door could not be made inert: {inertException}");
            }

            return false;
        }
    }

    /// <summary>Describes why the anchor's destination does not resolve, or nothing when it does.</summary>
    /// <param name="door">The registered anchor door that is about to be entered.</param>
    /// <returns>A diagnostic detail, or <see langword="null"/> when the destination resolves.</returns>
    private static string FindProblem(Door door)
    {
        LevelManager levels = Core.LevelManager;
        if (levels == null || levels.currentLevel == null || string.IsNullOrEmpty(levels.currentLevel.LevelName))
        {
            return $"target_scene '{door.targetScene}' cannot be resolved because the active level is unknown.";
        }

        string currentLevel = levels.currentLevel.LevelName;
        List<string> knownScenes = levels.DEBUG_GetAllLevelsName();
        if (!DoorDestinationRule.IsKnownScene(door.targetScene, knownScenes))
        {
            return $"target_scene '{door.targetScene}' is not a level the game knows.";
        }

        bool sameLevel = DoorTeleportTarget.IsCurrentLevel(door.targetScene, currentLevel);
        if (DoorDestinationRule.Resolves(
                door.targetScene,
                door.targetDoor,
                currentLevel,
                knownScenes,
                LoadedDoorIdentities(),
                DoorAnchorCatalog.PlacementsIn(door.targetScene)))
        {
            return null;
        }

        return sameLevel
            ? $"target_door '{door.targetDoor}' names no loaded door in the active level '{currentLevel}'."
            : $"target_door '{door.targetDoor}' names no {DoorTeleportAnchorModifier.TypeId} placement "
                + $"in the level edits for '{door.targetScene}'.";
    }

    /// <summary>Collects the identities of the doors loaded in the active level.</summary>
    /// <returns>Every non-empty door identity, matched ordinally by the rule.</returns>
    private static List<string> LoadedDoorIdentities()
    {
        List<string> identities = new List<string>();
        Door[] doors = UnityEngine.Object.FindObjectsOfType<Door>();
        foreach (Door door in doors)
        {
            if (door != null && !string.IsNullOrEmpty(door.identificativeName))
            {
                identities.Add(door.identificativeName);
            }
        }

        return identities;
    }
}
