using Blasphemous.Framework.Levels;
using Blasphemous.Framework.Levels.Modifiers;
using Blasphemous.NewbieEltonLibs.Extensions.GameLibs;
using UnityEngine;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers;

/// <summary>
/// Gives a loaded wall a climbable trigger hitbox on the <c>Wall</c> layer.
/// </summary>
/// <remarks>
/// The default geometry is the one measured from the game's own navigation wall. Climbable wall art
/// differs from that wall, so a registration whose art is narrower, wider, or drawn off-centre passes
/// its own <see cref="Size"/> and <see cref="Offset"/> to the constructor, the same way
/// <c>ColliderModifier</c> takes its box. Those values are in the placed object's local space, so they
/// apply to every placement of that registration.
/// The defaults are written through an object initializer rather than the
/// <c>Vector2(float, float)</c> constructor. The reference-assembly stubs the test project compiles
/// against throw from that constructor, so this keeps the documented defaults assertable in the
/// normal test run.
/// </remarks>
public class WallClimbModifier : IModifier
{
    /// <summary>Height of the climb hitbox, in the placed object's local space.</summary>
    internal const float DefaultHeight = 1.96875f;

    private readonly Vector2 _size;
    private readonly Vector2 _offset;

    /// <summary>
    /// Size of the climb hitbox in the placed object's local space
    /// </summary>
    internal Vector2 Size => _size;

    /// <summary>
    /// Offset of the climb hitbox in the placed object's local space
    /// </summary>
    internal Vector2 Offset => _offset;

    /// <summary>
    /// Creates a modifier with the hitbox measured from the game's navigation wall.
    /// </summary>
    public WallClimbModifier()
        : this(
            new Vector2 { x = 1f, y = DefaultHeight },
            new Vector2 { x = 0.5f, y = -0.984375f })
    {
    }

    /// <summary>
    /// Creates a modifier with a hitbox size and offset in the placed object's local space.
    /// </summary>
    public WallClimbModifier(Vector2 size, Vector2 offset)
    {
        _size = size;
        _offset = offset;
    }

    /// <inheritdoc/>
    public void Apply(GameObject obj, ObjectData data)
    {
        obj.name = data.id;
        obj.layer = LayerMask.NameToLayer("Wall");

        BoxCollider2D collider = obj.GetOrElseAddComponent<BoxCollider2D>();
        collider.isTrigger = true;
        collider.size = _size;
        collider.offset = _offset;
    }
}
