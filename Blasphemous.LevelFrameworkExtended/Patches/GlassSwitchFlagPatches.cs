#nullable enable
using Blasphemous.LevelFrameworkExtended.Components;
using Blasphemous.LevelFrameworkExtended.ObjectModifiers.Flags;
using HarmonyLib;
using Tools.Level.Actionables;

namespace Blasphemous.LevelFrameworkExtended.Patches;

/// <summary>
/// Writes the configured flag when a placed glass-cover receiver becomes used.
/// </summary>
/// <remarks>
/// <c>Use</c> guards itself with the private <c>alreadyUsed</c> field, so the prefix records the
/// state before the call and the postfix forwards the completed transition. A receiver without
/// <see cref="SwitchFlagWriter"/> returns immediately, which leaves every vanilla receiver
/// untouched.
/// </remarks>
[HarmonyPatch(typeof(TriggerReceiver), "Use")]
internal static class TriggerReceiver_UseFlag_Patch
{
    /// <summary>Captures the consumed state before the receiver's own guard runs.</summary>
    [HarmonyPrefix]
    private static void Prefix(bool ___alreadyUsed, out bool __state)
    {
        __state = ___alreadyUsed;
    }

    /// <summary>Forwards the completed transition when this receiver carries a flag component.</summary>
    [HarmonyPostfix]
    private static void Postfix(TriggerReceiver __instance, bool __state, bool ___alreadyUsed)
    {
        SwitchFlagWriter? writer = __instance.GetComponent<SwitchFlagWriter>();
        if (writer == null)
        {
            return;
        }

        writer.ApplyTransition(new SwitchFlagTransition(__state, ___alreadyUsed));
    }
}

/// <summary>
/// Repairs the configured flag when a save restores an already-used glass-cover receiver.
/// </summary>
/// <remarks>
/// The game restores persisted scene objects through this method both when a save slot is loaded
/// and when a level is restored, and the persisted <c>used</c> value has been assigned by the time
/// the postfix runs. The repair is asked of <see cref="SwitchFlagPolicy.DecideLoadRepair"/>, so it
/// can only raise a flag. A receiver without <see cref="SwitchFlagWriter"/> returns immediately,
/// leaving every vanilla receiver untouched.
/// </remarks>
[HarmonyPatch(typeof(TriggerReceiver), "SetCurrentPersistentState")]
internal static class TriggerReceiver_LoadFlagRepair_Patch
{
    /// <summary>Repairs the flag of a receiver whose persisted state says it is already used.</summary>
    [HarmonyPostfix]
    private static void Postfix(TriggerReceiver __instance, bool ___alreadyUsed)
    {
        // Both restore paths reach this method, and the level-load path carries the persisted
        // `used` value of a scene object. Gating on `isloading` would skip that path.
        SwitchFlagWriter? writer = __instance.GetComponent<SwitchFlagWriter>();
        if (writer == null)
        {
            return;
        }

        writer.RepairAfterLoad(___alreadyUsed);
    }
}
