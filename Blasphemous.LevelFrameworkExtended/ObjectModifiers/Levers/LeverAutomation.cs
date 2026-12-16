#nullable enable
using System;
using System.Reflection;
using Tools.Level.Interactables;
using UnityEngine;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers.Levers;

/// <summary>
/// Detaches a cloned lever from the scene it was loaded from: from that scene's PlayMaker
/// automation and from its persistence suppression.
/// </summary>
/// <remarks>
/// <para>
/// A vanilla lever is not always a plain object. The two levers of <c>D01Z05S25_LOGIC</c> carry
/// two PlayMaker FSMs each ("Lever availability depending on elevator position" and "Lever
/// autocontrol") that read that room's elevator flags and call <c>SetLeverDownInstantly</c> or
/// <c>SetLeverUpInstantly</c> on the lever. They also serialise <c>IgnorePersistence = true</c>, so
/// the game never saves or restores their state. A clone that keeps that wiring is held down by a
/// room that is not loaded: it cannot be pulled and never writes a flag. Clearing the suppression
/// and destroying the inherited FSMs leaves the lever, its animators and its sound to the creator.
/// </para>
/// <para>
/// Both pieces are reached without a compile-time reference: the suppression field is protected
/// on the real <c>PersistentObject</c>, and PlayMaker is not referenced by this project. A missing
/// member or component is not an error; the methods report what they could do so the caller can
/// warn once. The shipped <c>PlayMaker.dll</c> declares <c>PlayMakerFSM</c> in the global namespace,
/// so the full-name comparison uses <c>PlayMakerFSM</c> without a namespace prefix.
/// </para>
/// </remarks>
internal static class LeverAutomation
{
    /// <summary>Full name of the PlayMaker component a cloned lever must not keep.</summary>
    internal const string PlayMakerFsmTypeName = "PlayMakerFSM";

    /// <summary>Name of the <c>PersistentObject</c> field that suppresses persistence.</summary>
    internal const string PersistenceSuppressionField = "IgnorePersistence";

    private static readonly FieldInfo? SuppressionField =
        FindField(typeof(Lever), PersistenceSuppressionField);

    /// <summary>Whether a component type is a PlayMaker FSM inherited from a lever source.</summary>
    /// <param name="typeFullName">Full type name of a component.</param>
    internal static bool IsInheritedAutomation(string? typeFullName)
    {
        return typeFullName == PlayMakerFsmTypeName;
    }

    /// <summary>Finds a field on a type or on one of its base types.</summary>
    /// <param name="type">Type to start the search at.</param>
    /// <param name="name">Field name.</param>
    /// <returns>The declaring field, or <see langword="null"/> when no base type declares it.</returns>
    internal static FieldInfo? FindField(Type? type, string name)
    {
        for (Type? current = type; current != null; current = current.BaseType)
        {
            FieldInfo? field = current.GetField(
                name,
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly);
            if (field != null)
                return field;
        }

        return null;
    }

    /// <summary>
    /// Clears the inherited persistence suppression so the placement's own saved state is kept.
    /// </summary>
    /// <param name="lever">The cloned lever.</param>
    /// <returns><see langword="false"/> when the field could not be found or assigned.</returns>
    internal static bool TryAllowPersistence(Lever lever)
    {
        if (SuppressionField == null)
            return false;

        try
        {
            SuppressionField.SetValue(lever, false);
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    /// <summary>Destroys the PlayMaker FSMs a cloned lever inherited from its source scene.</summary>
    /// <param name="obj">The clone, including its children.</param>
    /// <returns>The number of components destroyed.</returns>
    internal static int RemoveInheritedAutomation(GameObject obj)
    {
        int removed = 0;
        foreach (MonoBehaviour behaviour in obj.GetComponentsInChildren<MonoBehaviour>(true))
        {
            if (behaviour == null || !IsInheritedAutomation(behaviour.GetType().FullName))
                continue;

            behaviour.enabled = false;
            UnityEngine.Object.Destroy(behaviour);
            removed++;
        }

        return removed;
    }
}
