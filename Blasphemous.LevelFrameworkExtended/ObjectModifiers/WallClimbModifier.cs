using Blasphemous.Framework.Levels;
using Blasphemous.Framework.Levels.Modifiers;
using Blasphemous.NewbieEltonLibs.Extensions.GameLibs;
using UnityEngine;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers;

/// <summary>
/// Gives a loaded wall a climbable trigger hitbox on the <c>Wall</c> layer, and can turn the wall art
/// upright when the source tile is authored horizontally.
/// </summary>
/// <remarks>
/// The default geometry is the one measured from the game's own navigation wall. Climbable wall art
/// differs from that wall, so a registration whose art is narrower, wider, or drawn off-centre passes
/// its own <see cref="Size"/> and <see cref="Offset"/> to the constructor, the same way
/// <c>ColliderModifier</c> takes its box. Those values are in the placed object's local space, so they
/// apply to every placement of that registration.
/// A registration whose source tile is authored horizontally passes an <see cref="ArtRotation"/> so
/// the art is turned upright around its forward axis; the collider is not rotated, and the art is
/// moved so its centre sits on the hitbox, or on <see cref="ArtOffset"/> when the registration gives
/// one because the visible face is not centred in the sprite. The rotation is applied to the transform
/// that carries the sprite, never to the object root that carries the collider, the layer, and the
/// <c>UniqueId</c>; when the sprite is on the root itself, it is moved to a child that mirrors its
/// renderer first.
/// The defaults are written through an object initializer rather than the
/// <c>Vector2(float, float)</c> constructor. The reference-assembly stubs the test project compiles
/// against throw from that constructor, so this keeps the documented defaults assertable in the
/// normal test run.
/// </remarks>
public class WallClimbModifier : IModifier
{
    /// <summary>Height of the climb hitbox, in the placed object's local space.</summary>
    internal const float DefaultHeight = 1.96875f;

    private const float DefaultWidth = 1f;
    private const float DefaultOffsetX = 0.5f;
    private const float DefaultOffsetY = -0.984375f;

    private readonly Vector2 _size;
    private readonly Vector2 _offset;
    private readonly float _artRotation;
    private readonly bool _hasArtOffset;
    private readonly Vector2 _artOffset;

    /// <summary>
    /// Size of the climb hitbox in the placed object's local space
    /// </summary>
    internal Vector2 Size => _size;

    /// <summary>
    /// Offset of the climb hitbox in the placed object's local space
    /// </summary>
    internal Vector2 Offset => _offset;

    /// <summary>
    /// Rotation applied to the wall art, in degrees around its forward axis
    /// </summary>
    internal float ArtRotation => _artRotation;

    /// <summary>
    /// Whether the registration places the wall art itself instead of centring it on the hitbox
    /// </summary>
    internal bool HasArtOffset => _hasArtOffset;

    /// <summary>
    /// Offset of the wall art's centre in the placed object's local space, valid when
    /// <see cref="HasArtOffset"/> is set
    /// </summary>
    internal Vector2 ArtOffset => _artOffset;

    /// <summary>
    /// Creates a modifier with the hitbox measured from the game's navigation wall.
    /// </summary>
    public WallClimbModifier()
        : this(
            new Vector2 { x = DefaultWidth, y = DefaultHeight },
            new Vector2 { x = DefaultOffsetX, y = DefaultOffsetY },
            0f)
    {
    }

    /// <summary>
    /// Creates a modifier with the default hitbox that turns the wall art by
    /// <paramref name="artRotation"/> degrees around its forward axis.
    /// </summary>
    public WallClimbModifier(float artRotation)
        : this(
            new Vector2 { x = DefaultWidth, y = DefaultHeight },
            new Vector2 { x = DefaultOffsetX, y = DefaultOffsetY },
            artRotation)
    {
    }

    /// <summary>
    /// Creates a modifier with a hitbox size and offset in the placed object's local space.
    /// </summary>
    public WallClimbModifier(Vector2 size, Vector2 offset)
        : this(size, offset, 0f)
    {
    }

    /// <summary>
    /// Creates a modifier with a hitbox size and offset in the placed object's local space, turning
    /// the wall art by <paramref name="artRotation"/> degrees around its forward axis.
    /// </summary>
    public WallClimbModifier(Vector2 size, Vector2 offset, float artRotation)
        : this(size, offset, artRotation, default, false)
    {
    }

    /// <summary>
    /// Creates a modifier whose wall art is centred on <paramref name="artOffset"/> instead of on the
    /// hitbox, for a sprite whose visible face is not centred in its bounds.
    /// </summary>
    public WallClimbModifier(Vector2 size, Vector2 offset, float artRotation, Vector2 artOffset)
        : this(size, offset, artRotation, artOffset, true)
    {
    }

    private WallClimbModifier(Vector2 size, Vector2 offset, float artRotation, Vector2 artOffset, bool hasArtOffset)
    {
        _size = size;
        _offset = offset;
        _artRotation = artRotation;
        _artOffset = artOffset;
        _hasArtOffset = hasArtOffset;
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

        if (_artRotation != 0f)
        {
            RotateArt(obj, collider);
        }
    }

    private void RotateArt(GameObject obj, BoxCollider2D collider)
    {
        SpriteRenderer art = FindSpriteRenderer(obj);
        if (art == null)
        {
            return;
        }

        if (art.transform == obj.transform)
        {
            art = MoveArtToChild(obj, art);
        }

        art.transform.localRotation =
            art.transform.localRotation * Quaternion.AngleAxis(_artRotation, Vector3.forward);

        // Turning the art about its own origin keeps the sprite centred on the object. Move it so the
        // visible bounds are centred on the hitbox the player climbs, or on the art offset the
        // registration gives when the face the player climbs is not centred in the sprite.
        Vector3 target = _hasArtOffset
            ? new Vector3(_artOffset.x, _artOffset.y, 0f)
            : new Vector3(collider.offset.x, collider.offset.y, 0f);
        Vector3 current = obj.transform.InverseTransformPoint(art.bounds.center);
        art.transform.localPosition += target - current;
    }

    private static SpriteRenderer FindSpriteRenderer(GameObject obj)
    {
        foreach (Renderer renderer in obj.GetComponentsInChildren<Renderer>(true))
        {
            if (renderer is SpriteRenderer spriteRenderer)
            {
                return spriteRenderer;
            }
        }

        return null;
    }

    private static SpriteRenderer MoveArtToChild(GameObject obj, SpriteRenderer original)
    {
        GameObject art = new GameObject("ClimbArt");
        art.layer = original.gameObject.layer;
        art.transform.SetParent(obj.transform, false);

        SpriteRenderer copy = art.AddComponent<SpriteRenderer>();
        copy.sprite = original.sprite;
        copy.color = original.color;
        copy.flipX = original.flipX;
        copy.flipY = original.flipY;
        copy.sortingLayerID = original.sortingLayerID;
        copy.sortingOrder = original.sortingOrder;
        copy.sharedMaterial = original.sharedMaterial;

        original.enabled = false;
        return copy;
    }
}
