#nullable enable
using System.Globalization;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers.Flags;

/// <summary>
/// Derives the per-placement persistent identity a placed switch uses instead of the identity of
/// the scene object it was cloned from.
/// </summary>
/// <remarks>
/// <para>
/// The Level Framework clones a source scene object for every placement. A clone keeps the source
/// object's <c>UniqueId</c>, so two placements of one creator would otherwise share a single
/// persisted record. Replacing that value with <see cref="Derive"/> gives each placement its own
/// record.
/// </para>
/// <para>
/// A placement is identified by its type, its authored id and its position on three decimals, all
/// taken from the level edit and formatted with the invariant culture. The id alone is not enough:
/// a level edit is free to repeat an id, and the repository's own edits do, so keying on the id
/// would make two placements share one saved record. The input is authored once and does not vary
/// between loads, so the same placement derives the same identity every time, while a different
/// position derives a different one. The fixed prefix keeps a derived identity from colliding with
/// a vanilla scene object's id.
/// </para>
/// <para>
/// Two placements that repeat both the id and the position cannot be told apart, so they share one
/// identity, one saved record and one flag; the level edit does not carry enough information to do
/// better. A missing or blank placement id has no identity: the caller must leave the clone's
/// original <c>UniqueId</c> alone and write no persisted state for it. This class never throws.
/// </para>
/// </remarks>
public static class SwitchPlacementIdentity
{
    /// <summary>Prefix that scopes a derived identity away from vanilla scene object ids.</summary>
    public const string Prefix = "LFE_SWITCH_";

    /// <summary>Decimal places a coordinate contributes, so float noise cannot split an identity.</summary>
    private const int CoordinateDecimals = 3;

    /// <summary>Derives the persistent identity for one placement.</summary>
    /// <param name="placementType">The type id the placement registers.</param>
    /// <param name="placementId">The placement's <c>ObjectData.id</c>.</param>
    /// <param name="x">The placement's authored X coordinate.</param>
    /// <param name="y">The placement's authored Y coordinate.</param>
    /// <param name="z">The placement's authored Z coordinate.</param>
    /// <returns>
    /// <see cref="Prefix"/> followed by the type, id and coordinates, or <see langword="null"/>
    /// when the placement has no usable id.
    /// </returns>
    public static string? Derive(
        string? placementType,
        string? placementId,
        float x,
        float y,
        float z)
    {
        if (string.IsNullOrEmpty(placementId) || placementId!.Trim().Length == 0)
        {
            return null;
        }

        string type = string.IsNullOrEmpty(placementType) ? "unknown" : placementType!;
        return string.Concat(
            Prefix,
            type,
            "_",
            placementId,
            "_",
            Coordinate(x),
            "_",
            Coordinate(y),
            "_",
            Coordinate(z));
    }

    /// <summary>Formats one coordinate so equal positions always agree and float noise is dropped.</summary>
    /// <param name="value">The coordinate to format.</param>
    /// <returns>The coordinate with a fixed number of decimals and an invariant decimal point.</returns>
    private static string Coordinate(float value)
    {
        double rounded = System.Math.Round(value, CoordinateDecimals, System.MidpointRounding.AwayFromZero);
        if (rounded == 0d)
        {
            // Collapse negative zero so it cannot split one position into two identities.
            rounded = 0d;
        }

        return rounded.ToString("F" + CoordinateDecimals, CultureInfo.InvariantCulture);
    }
}
