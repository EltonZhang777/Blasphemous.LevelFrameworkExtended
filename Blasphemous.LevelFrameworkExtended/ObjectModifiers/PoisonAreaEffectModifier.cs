using Blasphemous.Framework.Levels;
using Blasphemous.Framework.Levels.Modifiers;
using Blasphemous.ModdingAPI;
using Blasphemous.NewbieEltonLibs.Extensions.GameLibs;
using Gameplay.GameControllers.Environment.AreaEffects;
using UnityEngine;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers;

/// <summary>
/// Gives the cloned poison-mist fog sprite the vanilla poison area effect: a trigger collider
/// sized to the sprite and a <see cref="PoisonAreaEffect"/> configured with the vanilla values.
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
    /// Sizes the trigger to the bounds of the assigned sprite, converted from sprite space into
    /// the object's local space. The sprite's own geometry is used instead of
    /// <see cref="Renderer.bounds"/> because the renderer's cached bounds can still describe the
    /// whole animation frame while the frame's assigned sprite is the trimmed fog rectangle.
    /// </summary>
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
        Bounds spriteBounds = sprite.sprite.bounds;
        Vector3 localMin = new Vector3(float.PositiveInfinity, float.PositiveInfinity, float.PositiveInfinity);
        Vector3 localMax = new Vector3(float.NegativeInfinity, float.NegativeInfinity, float.NegativeInfinity);
        for (int x = -1; x <= 1; x += 2)
        {
            for (int y = -1; y <= 1; y += 2)
            {
                Vector3 corner = spriteBounds.center
                    + Vector3.Scale(spriteBounds.extents, new Vector3(x, y, 0f));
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
