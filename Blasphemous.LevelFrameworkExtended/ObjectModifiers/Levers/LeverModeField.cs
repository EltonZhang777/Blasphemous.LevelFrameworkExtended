#nullable enable
using System.Reflection;
using Tools.Level.Interactables;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers.Levers;

/// <summary>Writes the serialized <c>Lever.mode</c> field promised by a lever type id.</summary>
/// <remarks>
/// The shipped game assembly declares <c>mode</c> private, while the GameLibs reference the project
/// compiles against declares it public. A direct assignment therefore compiles and throws
/// <see cref="System.FieldAccessException"/> at run time. Reading the field reflectively works with
/// either declaration and lets the modifier keep going when the field is absent.
/// </remarks>
internal static class LeverModeField
{
    /// <summary>The field name on <see cref="Lever"/>.</summary>
    internal const string Name = "mode";

    private static readonly FieldInfo? Field = Find(typeof(Lever));

    /// <summary>Finds the instance field that holds a lever's mode.</summary>
    /// <param name="type">The type to look the field up on.</param>
    /// <returns>The field, or <see langword="null"/> when the type has no such field.</returns>
    internal static FieldInfo? Find(System.Type type)
    {
        return type.GetField(
            Name,
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
    }

    /// <summary>Assigns <paramref name="mode"/> to <paramref name="lever"/>.</summary>
    /// <param name="lever">The loaded lever.</param>
    /// <param name="mode">The mode the type id promises.</param>
    /// <returns><see langword="true"/> when the field was found and assigned.</returns>
    internal static bool TryApply(Lever lever, LeverMode mode)
    {
        if (Field == null)
            return false;

        Field.SetValue(lever, mode);
        return true;
    }
}
