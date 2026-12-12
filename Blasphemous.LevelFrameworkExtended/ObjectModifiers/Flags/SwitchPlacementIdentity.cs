#nullable enable
namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers.Flags;

/// <summary>
/// Derives the per-placement persistent identity a placed switch uses instead of the identity of
/// the scene object it was cloned from.
/// </summary>
/// <remarks>
/// <para>
/// The Level Framework clones a source scene object for every placement. A clone keeps the source
/// object's <c>UniqueId</c>, so two placements of one creator currently share a single persisted
/// record. Replacing that value with <see cref="Derive"/> gives each placement its own record.
/// </para>
/// <para>
/// The input is the placement's <c>ObjectData.id</c>, which the level author writes once and which
/// does not change between loads of the same level edit. The same input therefore produces the
/// same identity on every load, while two different placement ids produce two different
/// identities. The fixed prefix keeps a derived identity from colliding with a vanilla scene
/// object's id.
/// </para>
/// <para>
/// A missing or blank placement id has no identity: the caller must leave the clone's original
/// <c>UniqueId</c> alone and write no persisted state for it. This class never throws.
/// </para>
/// </remarks>
public static class SwitchPlacementIdentity
{
    /// <summary>Prefix that scopes a derived identity away from vanilla scene object ids.</summary>
    public const string Prefix = "LFE_SWITCH_";

    /// <summary>Derives the persistent identity for one placement.</summary>
    /// <param name="placementId">The placement's <c>ObjectData.id</c>.</param>
    /// <returns>
    /// <see cref="Prefix"/> followed by <paramref name="placementId"/>, or <see langword="null"/>
    /// when the placement has no usable id.
    /// </returns>
    public static string? Derive(string? placementId)
    {
        if (string.IsNullOrEmpty(placementId) || placementId!.Trim().Length == 0)
        {
            return null;
        }

        return Prefix + placementId;
    }
}
