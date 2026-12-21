using Blasphemous.Framework.Levels;
using Blasphemous.Framework.Levels.Modifiers;
using Blasphemous.ModdingAPI;
using Blasphemous.NewbieEltonLibs.Extensions.GameLibs;
using Gameplay.GameControllers.Environment.AreaEffects;
using UnityEngine;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers;

/// <summary>
/// Gives the cloned poison-mist fog sprite the vanilla poison area effect: a trigger collider
/// sized to the reviewed fog contact area and a <see cref="PoisonAreaEffect"/> configured with the
/// vanilla values.
/// </summary>
/// <remarks>
/// <para>
/// The source object is only the fog sprite child of <c>TRAPS/PoisonAreaEffect</c>, so the
/// component set and its serialized values have to be rebuilt here. The values below were read
/// from <c>D01Z05S08_LOGIC</c>, <c>TRAPS/PoisonAreaEffect</c> in the Unity export: the
/// <c>BoxCollider2D</c> is a trigger, the effect's <c>AffectedEntities</c> mask has only bit 18
/// (Penitent) set, <c>EffectLapse</c> is 1, <c>DamageAmount</c> is 28, the audio event is
/// <c>event:/SFX/Penitent/Damage/PenitentMagicDamage</c>, and the blink material is
/// <c>AcidDamage.mat</c>.
/// </para>
/// <para>
/// <c>PoisonAreaEffect.OnAwake</c> creates its <c>Hit</c> with the <c>Toxic</c> damage
/// element, <c>Simple</c> damage type and an unavoidable flag; those three are set by the game
/// and are not written here. <c>PoisonEntity</c> re-reads
/// <see cref="PoisonAreaEffect.DamageAmount"/> before every tick, so assigning it after
/// <c>AddComponent</c> still produces the full 28 damage.
/// </para>
/// <para>
/// The blink material is a project asset that the mod does not ship, so it is located among the
/// materials already loaded by the running game. When no <c>AcidDamage</c> material is loaded the
/// blink is skipped with a warning; the damage tick does not depend on it.
/// </para>
/// <para>
/// A second live review drew the wanted judgement area inside the trimmed fog rectangle: the
/// fog's faint outer alpha is visibly larger than the area the reviewer wants the hazard to
/// cover. The mesh bounds are therefore shrunk by the measured <c>ContactInset*</c> margins
/// before they are written to the collider.
/// </para>
/// </remarks>
public class PoisonAreaEffectModifier : IModifier
{
    /// <summary>Damage per effect lapse, as serialized on the vanilla poison area effect.</summary>
    internal const float DamageAmount = 28f;

    /// <summary>Seconds between damage ticks, as serialized on the vanilla area effect base.</summary>
    internal const float EffectLapse = 1f;

    /// <summary>Layer the vanilla <c>AffectedEntities</c> mask targets: Penitent layer 18.</summary>
    internal const int AffectedLayer = 18;

    /// <summary>Bit mask stored on the vanilla area effect: only <see cref="AffectedLayer"/> is set.</summary>
    internal const int AffectedLayerMask = 1 << AffectedLayer;

    /// <summary>FMOD event played on every poison tick.</summary>
    internal const string DamageAudioEffect = "event:/SFX/Penitent/Damage/PenitentMagicDamage";

    /// <summary>Name of the material the vanilla effect blinks the entity with.</summary>
    internal const string DamageEffectMaterialName = "AcidDamage";

    /// <summary>Whether the poison contact collider is a trigger.</summary>
    internal const bool ColliderIsTrigger = true;

    /// <summary>Inset from the tight mesh's left edge to the reviewed contact area, in sprite units.</summary>
    internal const float ContactInsetLeft = 0.422f;

    /// <summary>Inset from the tight mesh's right edge to the reviewed contact area, in sprite units.</summary>
    internal const float ContactInsetRight = 0.771f;

    /// <summary>Inset from the tight mesh's bottom edge to the reviewed contact area, in sprite units.</summary>
    internal const float ContactInsetBottom = 0.219f;

    /// <summary>Inset from the tight mesh's top edge to the reviewed contact area, in sprite units.</summary>
    internal const float ContactInsetTop = 0.208f;

    /// <summary>Material cached after the first successful lookup, if any.</summary>
    private static Material _acidDamageMaterial;

    /// <inheritdoc/>
    public void Apply(GameObject obj, ObjectData data)
    {
        obj.name = data.id;

        // The collider has to exist before the effect is added: AreaEffect.Awake caches
        // GetComponent<Collider2D>() immediately.
        BoxCollider2D collider = obj.GetOrElseAddComponent<BoxCollider2D>();
        collider.isTrigger = ColliderIsTrigger;
        SizeColliderToSprite(obj, data.id, collider);

        PoisonAreaEffect effect = obj.GetOrElseAddComponent<PoisonAreaEffect>();
        effect.AffectedEntities = AffectedLayerMask;
        effect.EffectLapse = EffectLapse;
        effect.IsDisabled = false;
        effect.DamageAmount = DamageAmount;
        effect.DamageAudioEffect = DamageAudioEffect;
        effect.DamageEffectMaterial = FindAcidDamageMaterial();
    }

    /// <summary>
    /// Sizes the trigger to the reviewed contact area inside the mesh of the assigned sprite,
    /// converted from sprite space into the object's local space.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Neither <see cref="Renderer.bounds"/> nor <see cref="Sprite.bounds"/> describes the visible
    /// fog: both cover the untrimmed frame, which for the imported <c>PoisonFog</c> sprites is the
    /// 150 x 150 px sheet cell (4.6875 x 4.6875 units) rather than the 145.92 x 65.86 px trimmed
    /// rectangle. A live hitbox view of the first build confirmed that untrimmed box drawn around
    /// the fog. <see cref="Sprite.vertices"/> returns the actual tight-mesh vertices in sprite-local
    /// units relative to the pivot, so their minimum and maximum are the visible fog strip. For
    /// <c>PoisonFog_0.asset</c> they span (-2.25, -0.90625) to (2.3125, 1.15625): 4.5625 x 2.0625
    /// units, centre (0.03125, 0.125).
    /// </para>
    /// <para>
    /// That tight mesh still outlines the complete faded fog. A second live hitbox view measured
    /// 96 px per world unit with the sprite pivot at pixel (333.5, 196.5) of a 572 x 347 screenshot
    /// and drew the wanted area in red: the stroke centre lines map to sprite-local x -1.828..1.542
    /// and y -0.688..0.948 (3.37 x 1.64 units). Relative to the <c>PoisonFog_0</c> mesh bounds above
    /// that is the inset pair used by <see cref="TryGetContactRect"/>: 0.422 from the left edge,
    /// 0.771 from the right edge, 0.219 from the bottom edge and 0.208 from the top edge.
    /// </para>
    /// </remarks>
    /// <param name="obj">The loaded object.</param>
    /// <param name="id">Identifier of the placed object, used for diagnostics.</param>
    /// <param name="collider">The trigger collider to size.</param>
    private static void SizeColliderToSprite(GameObject obj, string id, BoxCollider2D collider)
    {
        SpriteRenderer sprite = obj.GetComponent<SpriteRenderer>();
        if (sprite == null || sprite.sprite == null)
        {
            ModLog.Warn(id + ": the poison mist clone has no SpriteRenderer with a sprite; the trigger keeps its default size.");
            return;
        }

        Transform root = obj.transform;
        Transform renderer = sprite.transform;
        Sprite assigned = sprite.sprite;
        Bounds untrimmed = assigned.bounds;
        float minX = untrimmed.min.x;
        float minY = untrimmed.min.y;
        float maxX = untrimmed.max.x;
        float maxY = untrimmed.max.y;
        Vector2[] vertices = assigned.vertices;
        if (vertices != null && vertices.Length > 0)
        {
            float[] coordinates = new float[vertices.Length * 2];
            for (int index = 0; index < vertices.Length; index++)
            {
                coordinates[index * 2] = vertices[index].x;
                coordinates[index * 2 + 1] = vertices[index].y;
            }

            if (TryGetMeshBounds(coordinates, out float meshMinX, out float meshMinY,
                    out float meshMaxX, out float meshMaxY))
            {
                minX = meshMinX;
                minY = meshMinY;
                maxX = meshMaxX;
                maxY = meshMaxY;
            }
            else
            {
                ModLog.Warn(id + ": the poison mist sprite '" + assigned.name
                    + "' has no usable mesh vertices; the trigger keeps the untrimmed sprite bounds.");
            }
        }
        else
        {
            ModLog.Warn(id + ": the poison mist sprite '" + assigned.name
                + "' has no readable mesh vertices; the trigger keeps the untrimmed sprite bounds.");
        }

        if (TryGetContactRect(minX, minY, maxX, maxY, out float contactMinX, out float contactMinY,
                out float contactMaxX, out float contactMaxY))
        {
            minX = contactMinX;
            minY = contactMinY;
            maxX = contactMaxX;
            maxY = contactMaxY;
        }
        else
        {
            ModLog.Warn(id + ": the poison mist sprite '" + assigned.name
                + "' is smaller than the reviewed contact insets; the trigger keeps the mesh bounds.");
        }

        Vector3 localMin = new Vector3(float.PositiveInfinity, float.PositiveInfinity, float.PositiveInfinity);
        Vector3 localMax = new Vector3(float.NegativeInfinity, float.NegativeInfinity, float.NegativeInfinity);
        for (int x = -1; x <= 1; x += 2)
        {
            for (int y = -1; y <= 1; y += 2)
            {
                Vector3 corner = new Vector3(x < 0 ? minX : maxX, y < 0 ? minY : maxY, 0f);
                Vector3 local = root.InverseTransformPoint(renderer.TransformPoint(corner));
                localMin = Vector3.Min(localMin, local);
                localMax = Vector3.Max(localMax, local);
            }
        }

        Vector3 localSize = localMax - localMin;
        collider.size = new Vector2(localSize.x, localSize.y);
        Vector3 localCenter = (localMin + localMax) * 0.5f;
        collider.offset = new Vector2(localCenter.x, localCenter.y);
    }

    /// <summary>
    /// Computes the axis-aligned rectangle of a sprite mesh from its vertex coordinates. Kept free
    /// of Unity types so it can be tested.
    /// </summary>
    /// <param name="coordinates">Interleaved x and y vertex coordinates in sprite-local units.</param>
    /// <param name="minX">Left edge of the mesh, in sprite units.</param>
    /// <param name="minY">Bottom edge of the mesh, in sprite units.</param>
    /// <param name="maxX">Right edge of the mesh, in sprite units.</param>
    /// <param name="maxY">Top edge of the mesh, in sprite units.</param>
    /// <returns><see langword="true"/> when the mesh yielded a usable rectangle.</returns>
    internal static bool TryGetMeshBounds(
        float[] coordinates,
        out float minX, out float minY, out float maxX, out float maxY)
    {
        minX = float.PositiveInfinity;
        minY = float.PositiveInfinity;
        maxX = float.NegativeInfinity;
        maxY = float.NegativeInfinity;
        if (coordinates == null || coordinates.Length < 2 || coordinates.Length % 2 != 0)
        {
            return false;
        }

        for (int index = 0; index < coordinates.Length; index += 2)
        {
            float x = coordinates[index];
            float y = coordinates[index + 1];
            if (float.IsNaN(x) || float.IsNaN(y))
            {
                continue;
            }

            if (x < minX) minX = x;
            if (x > maxX) maxX = x;
            if (y < minY) minY = y;
            if (y > maxY) maxY = y;
        }

        return !float.IsInfinity(minX) && !float.IsInfinity(minY)
            && maxX > minX && maxY > minY;
    }

    /// <summary>
    /// Shrinks a sprite mesh's bounds by the reviewed contact insets, keeping the asymmetry the
    /// screenshot shows. Kept free of Unity types so it can be tested.
    /// </summary>
    /// <param name="meshMinX">Left edge of the tight sprite mesh, in sprite units.</param>
    /// <param name="meshMinY">Bottom edge of the tight sprite mesh, in sprite units.</param>
    /// <param name="meshMaxX">Right edge of the tight sprite mesh, in sprite units.</param>
    /// <param name="meshMaxY">Top edge of the tight sprite mesh, in sprite units.</param>
    /// <param name="minX">Left edge of the contact area, in sprite units.</param>
    /// <param name="minY">Bottom edge of the contact area, in sprite units.</param>
    /// <param name="maxX">Right edge of the contact area, in sprite units.</param>
    /// <param name="maxY">Top edge of the contact area, in sprite units.</param>
    /// <returns><see langword="true"/> when the remaining rectangle has a positive area.</returns>
    internal static bool TryGetContactRect(
        float meshMinX, float meshMinY, float meshMaxX, float meshMaxY,
        out float minX, out float minY, out float maxX, out float maxY)
    {
        minX = meshMinX + ContactInsetLeft;
        minY = meshMinY + ContactInsetBottom;
        maxX = meshMaxX - ContactInsetRight;
        maxY = meshMaxY - ContactInsetTop;
        return maxX > minX && maxY > minY;
    }

    /// <summary>Finds the vanilla acid blink material among the materials the game has loaded.</summary>
    /// <returns>The material, or <see langword="null"/> when it is not loaded.</returns>
    private static Material FindAcidDamageMaterial()
    {
        if (_acidDamageMaterial != null)
            return _acidDamageMaterial;

        foreach (Material material in Resources.FindObjectsOfTypeAll<Material>())
        {
            if (material != null && material.name == DamageEffectMaterialName)
            {
                _acidDamageMaterial = material;
                return material;
            }
        }

        ModLog.Warn("The poison mist could not find the " + DamageEffectMaterialName
            + " material; damage still ticks but the blink is skipped.");
        return null;
    }
}
