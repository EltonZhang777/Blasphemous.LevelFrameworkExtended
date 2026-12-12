using Blasphemous.Framework.Levels;
using Blasphemous.Framework.Levels.Modifiers;
using Blasphemous.ModdingAPI;
using Tools.Level.Interactables;
using UnityEngine;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers.Levers;

/// <summary>Loads a lever variant and forces the mode its type id promises.</summary>
/// <param name="name">The type id to assign to the object.</param>
/// <param name="mode">The <see cref="Lever.mode"/> to apply to the loaded lever.</param>
internal sealed class LeverModifier(string name, LeverMode mode) : IModifier
{
    /// <summary>Renames the lever and forces its interaction mode.</summary>
    /// <param name="obj">The loaded object to modify.</param>
    /// <param name="data">The LevelEdit data for the object.</param>
    public void Apply(GameObject obj, ObjectData data)
    {
        Lever lever = obj.GetComponent<Lever>();
        if (lever == null)
        {
            ModLog.Warn($"{name}: loaded object has no {nameof(Lever)}; leaving it unchanged");
            return;
        }

        obj.name = name;
        lever.mode = mode;
    }
}
