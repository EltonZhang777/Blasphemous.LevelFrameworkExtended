using Blasphemous.LevelFrameworkExtended.ObjectModifiers.Levers;
using Blasphemous.ModdingAPI;
using HarmonyLib;
using System;
using Tools.Level.Interactables;

namespace Blasphemous.LevelFrameworkExtended.Patches;

/// <summary>Observes the consumed-state flip a lever performs when one interaction ends.</summary>
/// <remarks>
/// <para>
/// <c>Lever.InteractionEnd</c> is the only path a gameplay pull takes that changes
/// <c>Interactable.Consumed</c>. Save loading enters through
/// <c>SetCurrentPersistentState</c> and the instant setters instead, so it never reaches this
/// patch and never writes a flag; the lever's own event launches are not observed either.
/// </para>
/// <para>
/// The patch is deliberately thin: it locates <see cref="LeverFlagBehaviour"/> and hands it the
/// before and after state. A vanilla lever has no such component, so this returns silently. Any
/// failure is caught and logged, because the flag mirror must never break the interaction itself.
/// </para>
/// </remarks>
[HarmonyPatch(typeof(Lever), "InteractionEnd")]
internal static class Lever_InteractionEnd_Patch
{
    /// <summary>Captures the consumed state before the lever flips it.</summary>
    /// <param name="__instance">The lever whose interaction is ending.</param>
    /// <param name="__state">The consumed state before the flip.</param>
    [HarmonyPrefix]
    private static void Prefix(Lever __instance, out bool __state)
    {
        __state = __instance != null && __instance.Consumed;
    }

    /// <summary>Forwards the transition to the placement's flag component, if it has one.</summary>
    /// <param name="__instance">The lever whose interaction ended.</param>
    /// <param name="__state">The consumed state captured before the flip.</param>
    [HarmonyPostfix]
    private static void Postfix(Lever __instance, bool __state)
    {
        if (__instance == null)
            return;

        try
        {
            LeverFlagBehaviour behaviour = __instance.GetComponent<LeverFlagBehaviour>();
            if (behaviour != null)
                behaviour.Observe(__state, __instance.Consumed);
        }
        catch (Exception exception)
        {
            ModLog.Error(
                $"{nameof(Lever_InteractionEnd_Patch)}: could not mirror lever flag: {exception.Message}");
        }
    }
}
