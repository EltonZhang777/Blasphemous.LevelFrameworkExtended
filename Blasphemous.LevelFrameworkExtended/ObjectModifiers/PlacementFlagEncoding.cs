#nullable enable
using System.Text;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers;

/// <summary>
/// Derives collision-free save flags for objects placed by a level edit.
/// </summary>
/// <remarks>
/// The game uppercases flag names and replaces spaces with underscores before storing them.
/// Encoding the placement identity as uppercase UTF-8 hexadecimal keeps that transformation
/// injective: distinct identities can no longer collapse onto the same save flag, and the derived
/// text already contains only letters, digits and separators the game leaves alone.
/// </remarks>
internal static class PlacementFlagEncoding
{
    private const string HexDigits = "0123456789ABCDEF";

    /// <summary>Returns a family prefix followed by the encoded placement identity.</summary>
    /// <param name="prefix">The family prefix, ending in a hyphen.</param>
    /// <param name="editId">The level edit id, when present.</param>
    /// <param name="typeId">The registered object type, used when the edit id is absent.</param>
    internal static string Derive(string prefix, string? editId, string? typeId)
    {
        byte[] identity = Encoding.UTF8.GetBytes(DonorIdentity.BaseId(editId, typeId));
        StringBuilder builder = new(prefix, prefix.Length + (identity.Length * 2));
        for (int index = 0; index < identity.Length; index++)
        {
            byte value = identity[index];
            builder.Append(HexDigits[value >> 4]);
            builder.Append(HexDigits[value & 0x0F]);
        }

        return builder.ToString();
    }
}
