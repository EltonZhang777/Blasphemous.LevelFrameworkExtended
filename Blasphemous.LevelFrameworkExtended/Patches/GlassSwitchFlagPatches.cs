#nullable enable
using Blasphemous.LevelFrameworkExtended.Components;
using Blasphemous.LevelFrameworkExtended.ObjectModifiers.Flags;
using Framework.Managers;
using HarmonyLib;
using System.Reflection;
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
/// Repairs the configured flag of an already-used glass-cover receiver once a load has finished.
/// </summary>
/// <remarks>
/// <para>
/// The repair cannot hang off <c>TriggerReceiver.SetCurrentPersistentState</c>. The game restores the
/// scene objects first and then replays the snapshot's common elements, where
/// <c>EventManager.SetCurrentPersistentState</c> clears every flag and reapplies the saved values.
/// A flag raised from the receiver's restore method is overwritten in the same load. A postfix on
/// <c>PersistentManager.LoadSnapShot</c> runs after both steps, for a save-slot load and for a level
/// restored by <c>ResetCurrent</c> alike.
/// </para>
/// <para>
/// The first step of a save-slot load passes an empty scene name because the level does not exist
/// yet; there is nothing to inspect then. The scan only looks at active receivers that carry
/// <see cref="SwitchFlagWriter"/>. The repair is asked of
/// <see cref="SwitchFlagPolicy.DecideLoadRepair"/>, so it can only raise a flag.
/// </para>
/// </remarks>
[HarmonyPatch(typeof(PersistentManager), "LoadSnapShot")]
internal static class PersistentManager_LoadFlagRepair_Patch
{
    private static readonly FieldInfo? UsedField = typeof(TriggerReceiver).GetField(
        "alreadyUsed",
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

    /// <summary>Reads the consumed state the receiver's restore method assigned.</summary>
    /// <param name="receiver">A receiver instance.</param>
    /// <returns>True when the receiver is already used.</returns>
    internal static bool IsAlreadyUsed(TriggerReceiver receiver)
    {
        return UsedField != null && UsedField.GetValue(receiver) is bool used && used;
    }

    /// <summary>Repairs the flag of each restored receiver whose persisted state says it is used.</summary>
    /// <param name="scene">Level whose scene elements were restored; empty before the level exists.</param>
    [HarmonyPostfix]
    private static void Postfix(string scene)
    {
        if (string.IsNullOrEmpty(scene))
        {
            return;
        }

        TriggerReceiver[] receivers = UnityEngine.Object.FindObjectsOfType<TriggerReceiver>();
        foreach (TriggerReceiver receiver in receivers)
        {
            SwitchFlagWriter? writer = receiver.GetComponent<SwitchFlagWriter>();
            if (writer == null)
            {
                continue;
            }

            writer.RepairAfterLoad(IsAlreadyUsed(receiver));
        }
    }
}
