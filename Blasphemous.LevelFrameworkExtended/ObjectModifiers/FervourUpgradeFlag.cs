#nullable enable
namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers;

/// <summary>
/// Resolves the save flag used by a placed fervour upgrade.
/// </summary>
internal static class FervourUpgradeFlag
{
    private const string Prefix = "lfx-fervour-";

    /// <summary>Returns the author's flag, or a collision-free flag derived from the placement identity.</summary>
    /// <remarks>
    /// An explicit <c>flag</c> is returned verbatim, including its case and punctuation. When it is
    /// absent, the default is the family prefix plus uppercase UTF-8 hexadecimal of the edit id
    /// (or of the registered type id when the edit id is absent). The game's uppercase and
    /// space-to-underscore normalization then leaves distinct automatic flags distinct.
    /// </remarks>
    /// <param name="authorFlag">The explicit flag property, when the level author supplied one.</param>
    /// <param name="editId">The level edit id.</param>
    /// <param name="typeId">The registered object type, used when the edit id is absent.</param>
    internal static string Resolve(string? authorFlag, string? editId, string? typeId)
    {
        return !string.IsNullOrEmpty(authorFlag)
            ? authorFlag!
            : PlacementFlagEncoding.Derive(Prefix, editId, typeId);
    }
}
