#nullable enable
using HutongGames.PlayMaker;
using UnityEngine;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers;

/// <summary>
/// Sets a named variable on a named PlayMaker FSM of a placed donor clone.
/// </summary>
/// <remarks>
/// The donor's behaviour is driven by its FSM, and both upgrades select their save flag/location
/// through an FSM variable rather than a component field. Editing the variable is therefore the
/// supported seam; a missing FSM or variable means the donor no longer matches what this mod was
/// written for, and callers discard the placement instead of letting it fall back to the donor's
/// own identity.
/// </remarks>
internal static class DonorPlayMaker
{
    /// <summary>Sets an integer variable, returning whether the FSM and variable were found.</summary>
    /// <param name="obj">The donor clone.</param>
    /// <param name="fsmName">FSM name as stored by the donor.</param>
    /// <param name="variableName">Integer variable to set.</param>
    /// <param name="value">Value to write.</param>
    /// <returns>Whether the value was written.</returns>
    internal static bool TrySetInt(GameObject obj, string fsmName, string variableName, int value)
    {
        foreach (PlayMakerFSM component in obj.GetComponentsInChildren<PlayMakerFSM>(true))
        {
            if (component.FsmName != fsmName)
            {
                continue;
            }

            foreach (FsmInt variable in component.FsmVariables.IntVariables)
            {
                if (variable.Name == variableName)
                {
                    variable.Value = value;
                    return true;
                }
            }

            return false;
        }

        return false;
    }

    /// <summary>Sets a string variable, returning whether the FSM and variable were found.</summary>
    /// <param name="obj">The donor clone.</param>
    /// <param name="fsmName">FSM name as stored by the donor.</param>
    /// <param name="variableName">String variable to set.</param>
    /// <param name="value">Value to write.</param>
    /// <returns>Whether the value was written.</returns>
    internal static bool TrySetString(GameObject obj, string fsmName, string variableName, string value)
    {
        foreach (PlayMakerFSM component in obj.GetComponentsInChildren<PlayMakerFSM>(true))
        {
            if (component.FsmName != fsmName)
            {
                continue;
            }

            foreach (FsmString variable in component.FsmVariables.StringVariables)
            {
                if (variable.Name == variableName)
                {
                    variable.Value = value;
                    return true;
                }
            }

            return false;
        }

        return false;
    }
}
