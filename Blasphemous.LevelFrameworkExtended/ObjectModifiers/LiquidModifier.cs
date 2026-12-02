using Blasphemous.Framework.Levels;
using Blasphemous.Framework.Levels.Modifiers;
using UnityEngine;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers;

/// <summary>
/// Sizes the liquid contact collider on the loaded area effect.
/// </summary>
public class LiquidModifier : IModifier
{
    private static readonly Vector2 _size = new(2f, 0.7f);

    /// <inheritdoc/>
    public void Apply(GameObject obj, ObjectData data)
    {
        obj.name = data.id;

        BoxCollider2D collider = obj.GetComponent<BoxCollider2D>();
        if (collider == null)
            collider = obj.AddComponent<BoxCollider2D>();

        collider.isTrigger = false;
        collider.size = _size;

        BoxCollider2D trigger = obj.AddComponent<BoxCollider2D>();
        trigger.isTrigger = true;
        trigger.size = _size;
    }
}
