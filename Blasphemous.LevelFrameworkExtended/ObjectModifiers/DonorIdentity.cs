#nullable enable
using Framework.Util;
using UnityEngine;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers;

/// <summary>
/// Derives and applies the save identity of a placed donor clone.
/// </summary>
/// <remarks>
/// The game keys a <c>PersistentObject</c> by <see cref="UniqueId.uniqueId"/>, and a donor scene
/// stores a ready-made id on the donor itself. Cloning without replacing it would make two
/// placements in one level share a single save record, so every <see cref="UniqueId"/> on the clone
/// is rewritten from the edit id. The prefix keeps a mod id from ever colliding with a vanilla GUID.
/// </remarks>
internal static class DonorIdentity
{
    private const string Prefix = "lfx-";

    /// <summary>Returns the identity stem for one placement.</summary>
    /// <param name="editId">The edit's <c>id</c>, which is authoritative when it is present.</param>
    /// <param name="typeId">The registered type, used only when the edit id is absent.</param>
    /// <returns>A non-empty stem.</returns>
    internal static string BaseId(string? editId, string? typeId)
    {
        if (!string.IsNullOrEmpty(editId))
        {
            return editId!;
        }

        return typeId ?? string.Empty;
    }

    /// <summary>Returns the identity for the component at <paramref name="index"/> on one clone.</summary>
    /// <remarks>
    /// The first component keeps the plain derived id; later ones take a numeric suffix. One donor
    /// per type carries a single <see cref="UniqueId"/> in the shipped scenes, so the suffix exists
    /// only to keep an unexpected second component from merging two save records into one.
    /// </remarks>
    /// <param name="baseId">Stem produced by <see cref="BaseId"/>.</param>
    /// <param name="index">Zero-based position among the clone's <see cref="UniqueId"/> components.</param>
    /// <returns>A save identity derived from the edit id.</returns>
    internal static string ForPlacement(string baseId, int index)
    {
        return index == 0
            ? Prefix + baseId
            : Prefix + baseId + "-" + index;
    }

    /// <summary>Rewrites every save identity on a clone from the edit id.</summary>
    /// <param name="obj">The instantiated donor clone.</param>
    /// <param name="editId">The edit's <c>id</c>.</param>
    /// <param name="typeId">The registered type, used only when the edit id is absent.</param>
    internal static void Assign(GameObject obj, string? editId, string? typeId)
    {
        UniqueId[] identities = obj.GetComponentsInChildren<UniqueId>(true);
        string baseId = BaseId(editId, typeId);
        for (int index = 0; index < identities.Length; index++)
        {
            identities[index].uniqueId = ForPlacement(baseId, index);
        }
    }
}
