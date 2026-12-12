#nullable enable

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers;

/// <summary>
/// Resolves the save flag one fervour-upgrade placement uses.
/// </summary>
/// <remarks>
/// The donor's PlayMaker FSM keeps the flag in a string variable named <c>Flag Name</c> and both
/// reads it (FlagExists) and writes it (FlagModification). One flag per placement is therefore what
/// makes two fonts grant two separate upgrades; sharing the donor's own flag would make the second
/// placement see the first as used.
/// </remarks>
internal static class FervourUpgradeFlag
{
    private const string Prefix = "lfx-fervour-";

    /// <summary>Returns the author's flag, or one derived from the edit id.</summary>
    /// <param name="authorFlag">The edit's <c>flag</c> property, when present.</param>
    /// <param name="editId">The edit's <c>id</c>.</param>
    /// <param name="typeId">The registered type, used only when the edit id is absent.</param>
    /// <returns>A non-empty flag name.</returns>
    internal static string Resolve(string? authorFlag, string? editId, string? typeId)
    {
        if (!string.IsNullOrEmpty(authorFlag))
        {
            return authorFlag!;
        }

        return Prefix + DonorIdentity.BaseId(editId, typeId);
    }
}
