using Blasphemous.Framework.Levels;
using Blasphemous.Framework.Levels.Modifiers;
using UnityEngine;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers;

/// <summary>
/// Preserves the target object while allowing the base transform modification to run.
/// </summary>
internal sealed class EmptyModifier : IModifier
{
    /// <inheritdoc/>
    public void Apply(GameObject gameObject, ObjectData data) { }
}
