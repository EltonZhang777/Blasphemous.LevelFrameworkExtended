using System;
using System.Reflection;
using UnityEngine;

namespace Blasphemous.LevelFrameworkExtended;

/// <summary>
/// Builds Unity value types without executing their constructors or property accessors.
/// </summary>
/// <remarks>
/// The <c>Blasphemous.GameLibs</c> UnityEngine assemblies are reference stubs whose member
/// bodies throw. The creator list is built by the type initializer, and the test host reads
/// that list, so every <see cref="UnityEngine.Vector2"/> and <see cref="UnityEngine.Rect"/> created while the list is
/// built must be assembled from the struct's own data: field assignment runs no stub code.
/// </remarks>
internal static class UnityStructs
{
    // Rect's coordinates are properties backed by private fields in the runtime Unity
    // assembly. Calling the properties throws in the test host, and naming the private fields
    // directly would be a cross-assembly field access the game's runtime does not allow.
    // Reflection writes the backing fields in both hosts without calling either.
    private static readonly FieldInfo RectXMin = RectBackingField("m_XMin");
    private static readonly FieldInfo RectYMin = RectBackingField("m_YMin");
    private static readonly FieldInfo RectWidth = RectBackingField("m_Width");
    private static readonly FieldInfo RectHeight = RectBackingField("m_Height");

    /// <summary>Creates a <see cref="UnityEngine.Vector2"/> with the given components.</summary>
    internal static Vector2 Vector2(float x, float y)
    {
        UnityEngine.Vector2 value = default(UnityEngine.Vector2);
        value.x = x;
        value.y = y;
        return value;
    }

    /// <summary>Creates a <see cref="UnityEngine.Rect"/> with the given position and size.</summary>
    internal static Rect Rect(float x, float y, float width, float height)
    {
        object value = default(UnityEngine.Rect);
        RectXMin.SetValue(value, x);
        RectYMin.SetValue(value, y);
        RectWidth.SetValue(value, width);
        RectHeight.SetValue(value, height);
        return (UnityEngine.Rect)value;
    }

    private static FieldInfo RectBackingField(string name)
    {
        FieldInfo field = typeof(UnityEngine.Rect).GetField(
            name,
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        if (field == null)
        {
            throw new MissingFieldException(typeof(UnityEngine.Rect).FullName, name);
        }

        return field;
    }
}
