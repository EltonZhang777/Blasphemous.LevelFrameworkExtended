#nullable enable
using Blasphemous.LevelFrameworkExtended.ObjectModifiers.Flags;
using Framework.Managers;
using System;
using UnityEngine;

namespace Blasphemous.LevelFrameworkExtended.Components;

/// <summary>
/// Carries one placed switch's flag policy and performs the writes that policy asks for.
/// </summary>
/// <remarks>
/// <para>
/// The component exists so the Harmony adapters stay thin: each adapter only reports a state
/// transition, while this component reads the flag, asks <see cref="SwitchFlagPolicy"/> what to do
/// and performs the write. The switch family is supplied by the placement-time modifier, so the
/// same component serves every family.
/// </para>
/// <para>
/// Every game call is guarded. A missing flag manager, a flag id that cannot be read and any
/// exception from the game's flag API all degrade to writing nothing, so load and gameplay never
/// see a new exception from this feature.
/// </para>
/// </remarks>
internal sealed class SwitchFlagWriter : MonoBehaviour
{
    private SwitchFlagKind _kind;
    private SwitchFlagPolicy? _policy;

    /// <summary>Binds this placement to a switch family and its flag policy.</summary>
    /// <param name="kind">Switch family whose transitions this placement reports.</param>
    /// <param name="policy">The policy built from the placement's bound properties.</param>
    internal void Configure(SwitchFlagKind kind, SwitchFlagPolicy policy)
    {
        _kind = kind;
        _policy = policy;
    }

    /// <summary>Applies one observed consumed-state transition to the configured flag.</summary>
    /// <param name="transition">The state before and after the interaction.</param>
    internal void ApplyTransition(SwitchFlagTransition transition)
    {
        if (_policy == null)
        {
            return;
        }

        Write(_policy.FlagId, _policy.Decide(_kind, transition));
    }

    /// <summary>
    /// Repairs the flag of an already-used receiver that a save restored with the flag still false.
    /// </summary>
    /// <param name="receiverAlreadyUsed">Whether the restored receiver is already used.</param>
    internal void RepairAfterLoad(bool receiverAlreadyUsed)
    {
        if (_policy == null || !TryGetFlag(_policy.FlagId, out bool flagCurrentlyTrue))
        {
            return;
        }

        Write(_policy.FlagId, _policy.DecideLoadRepair(receiverAlreadyUsed, flagCurrentlyTrue));
    }

    /// <summary>Reads one flag, reporting failure instead of throwing.</summary>
    private static bool TryGetFlag(string? flagId, out bool value)
    {
        value = false;
        if (flagId == null)
        {
            return false;
        }

        try
        {
            EventManager? events = Core.Events;
            if (events == null)
            {
                return false;
            }

            value = events.GetFlag(flagId);
            return true;
        }
        catch (Exception)
        {
            // A failed read must write nothing, not guess a value.
            return false;
        }
    }

    /// <summary>Performs the write a decision asks for, reporting failure instead of throwing.</summary>
    private static void Write(string? flagId, SwitchFlagDecision decision)
    {
        if (flagId == null || !decision.ShouldWrite)
        {
            return;
        }

        try
        {
            Core.Events?.SetFlag(flagId, decision.Value);
        }
        catch (Exception)
        {
            // A failed write must not interrupt the level load or the interaction.
        }
    }
}
