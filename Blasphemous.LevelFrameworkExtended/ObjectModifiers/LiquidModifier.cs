using Blasphemous.Framework.Levels;
using Blasphemous.Framework.Levels.Modifiers;
using UnityEngine;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers;

/// <summary>
/// Sizes and offsets the liquid contact collider on the loaded area effect.
/// </summary>
public class LiquidModifier : IModifier
{
    private readonly Vector2 _size;
    private readonly Vector2 _offset;

    /// <summary>
    /// Size of the liquid contact collider
    /// </summary>
    internal Vector2 Size => _size;

    /// <summary>
    /// Offset of the liquid contact collider
    /// </summary>
    internal Vector2 Offset => _offset;

    /// <summary>
    /// Sizes the liquid contact collider with a zero offset
    /// </summary>
    public LiquidModifier(Vector2 size)
        : this(size, default(Vector2))
    {
    }

    /// <summary>
    /// Sizes the liquid contact collider with a given offset
    /// </summary>
    public LiquidModifier(Vector2 size, Vector2 offset)
    {
        _size = size;
        _offset = offset;
    }

    /// <inheritdoc/>
    public void Apply(GameObject obj, ObjectData data)
    {
        obj.name = data.id;

        BoxCollider2D collider = obj.GetComponent<BoxCollider2D>();
        if (collider == null)
            collider = obj.AddComponent<BoxCollider2D>();

        collider.isTrigger = false;
        collider.size = _size;
        collider.offset = _offset;
    }
}
