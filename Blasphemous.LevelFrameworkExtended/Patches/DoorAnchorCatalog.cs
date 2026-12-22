using Blasphemous.Framework.Levels;
using Blasphemous.LevelFrameworkExtended.ObjectModifiers;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

namespace Blasphemous.LevelFrameworkExtended.Patches;

/// <summary>
/// Records the anchor placements of every mod's loaded level edits, per scene.
/// </summary>
/// <remarks>
/// The framework merges all loaded mods' level edits at startup, so the edit documents loaded by
/// <see cref="LevelEditLoaderPatch"/> are the only complete record of the anchor placements a scene
/// will add. The framework's edit document type is internal, so its additions array is read by
/// reflection.
/// </remarks>
internal static class DoorAnchorCatalog
{
    private static readonly Dictionary<string, HashSet<string>> Placements =
        new Dictionary<string, HashSet<string>>(StringComparer.Ordinal);

    private static readonly FieldInfo AdditionsField = typeof(LevelFramework).Assembly
        .GetType(LevelEditLoader.LevelEditTypeName)
        ?.GetField("additions", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

    /// <summary>Adds the anchor placements of one loaded edit dictionary.</summary>
    /// <param name="edits">Scene key to framework edit document.</param>
    public static void AddEdits(IDictionary edits)
    {
        if (edits == null || AdditionsField == null)
        {
            return;
        }

        foreach (DictionaryEntry entry in edits)
        {
            string scene = entry.Key as string;
            if (scene == null || entry.Value == null)
            {
                continue;
            }

            if (!(AdditionsField.GetValue(entry.Value) is IEnumerable additions))
            {
                continue;
            }

            foreach (object addition in additions)
            {
                ObjectData data = addition as ObjectData;
                if (data == null
                    || string.IsNullOrEmpty(data.id)
                    || !string.Equals(data.type, DoorTeleportAnchorModifier.TypeId, StringComparison.Ordinal))
                {
                    continue;
                }

                if (!Placements.TryGetValue(scene, out HashSet<string> ids))
                {
                    ids = new HashSet<string>(StringComparer.Ordinal);
                    Placements.Add(scene, ids);
                }

                ids.Add(data.id);
            }
        }
    }

    /// <summary>Returns the anchor placement ids recorded for one scene.</summary>
    /// <param name="scene">The section-less level name used as the edit's key.</param>
    /// <returns>The recorded placement ids, or an empty sequence when the scene has none.</returns>
    public static IEnumerable<string> PlacementsIn(string scene)
    {
        if (scene == null || !Placements.TryGetValue(scene, out HashSet<string> ids))
        {
            return new string[0];
        }

        return ids;
    }
}
