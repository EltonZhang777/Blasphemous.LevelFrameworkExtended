using Blasphemous.Framework.Levels;
using Blasphemous.ModdingAPI;
using HarmonyLib;
using System;
using System.Collections;
using System.Collections.Generic;

namespace Blasphemous.LevelFrameworkExtended.Patches;

/// <summary>
/// Intercepts the level framework's edit loading so that .jsonc files are supported.
/// Registered automatically by PatchAll when the mod is constructed.
/// </summary>
[HarmonyPatch(typeof(LevelFramework), "LoadModEdits")]
internal static class LevelEditLoaderPatch
{
    private static bool Prefix(string folder, ref object __result)
    {
        try
        {
            IDictionary edits = LevelEditLoader.LoadLevelEdits(folder, ModLog.Error, ModLog.Warn);
            __result = edits;
            try
            {
                DoorAnchorCatalog.AddEdits(edits);
            }
            catch (Exception catalogException)
            {
                ModLog.Error($"Failed to record the door teleport anchors from '{folder}': {catalogException}");
            }
        }
        catch (Exception e)
        {
            ModLog.Error($"Failed to load level edits from '{folder}': {e}");

            Type levelEditType = typeof(LevelFramework).Assembly.GetType(LevelEditLoader.LevelEditTypeName);
            __result = Activator.CreateInstance(typeof(Dictionary<,>).MakeGenericType(typeof(string), levelEditType));
        }
        return false;
    }
}
