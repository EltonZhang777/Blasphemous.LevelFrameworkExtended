#nullable enable
using Blasphemous.LevelFrameworkExtended.ObjectModifiers.Properties;
using System.Collections.Generic;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers.Flags;

/// <summary>
/// Which switch family a transition belongs to. The family decides whether a return transition
/// may lower the flag.
/// </summary>
public enum SwitchFlagKind
{
    /// <summary>A lever that accepts one pull and then stays down. It never writes false in normal play.</summary>
    OneShotLever,
    /// <summary>A lever that returns to its resting position and can be pulled again. It writes both values.</summary>
    MultipleActivationLever,
    /// <summary>An elevator lever that returns to rest as part of its ride. It never writes false in normal play.</summary>
    ElevatorLever,
    /// <summary>A one-shot glass-cover switch. It writes true when first used and never writes false.</summary>
    OneShotGlassCover
}

/// <summary>One observed change of an interactable's public persisted consumed state.</summary>
public readonly struct SwitchFlagTransition
{
    /// <summary>Creates a transition from the state before the interaction to the state after it.</summary>
    /// <param name="wasConsumed">The persisted consumed state before the transition.</param>
    /// <param name="isConsumed">The persisted consumed state after the transition.</param>
    public SwitchFlagTransition(bool wasConsumed, bool isConsumed)
    {
        WasConsumed = wasConsumed;
        IsConsumed = isConsumed;
    }

    /// <summary>The persisted consumed state before the transition.</summary>
    public bool WasConsumed { get; }
    /// <summary>The persisted consumed state after the transition.</summary>
    public bool IsConsumed { get; }
    /// <summary>Whether the state changed at all.</summary>
    public bool Changed => WasConsumed != IsConsumed;
    /// <summary>Whether the transition raised the state to consumed.</summary>
    public bool BecomesConsumed => !WasConsumed && IsConsumed;
}

/// <summary>The flag write a decision asks an adapter to perform.</summary>
public enum SwitchFlagWrite
{
    /// <summary>Write nothing.</summary>
    None,
    /// <summary>Write the flag true.</summary>
    True,
    /// <summary>Write the flag false.</summary>
    False
}

/// <summary>What an adapter should do after one transition: write nothing, write true, or write false.</summary>
public readonly struct SwitchFlagDecision
{
    /// <summary>Write nothing.</summary>
    public static SwitchFlagDecision None { get; } = new(SwitchFlagWrite.None);
    /// <summary>Write the flag true.</summary>
    public static SwitchFlagDecision WriteTrue { get; } = new(SwitchFlagWrite.True);
    /// <summary>Write the flag false.</summary>
    public static SwitchFlagDecision WriteFalse { get; } = new(SwitchFlagWrite.False);

    /// <summary>The write the adapter should perform.</summary>
    public SwitchFlagWrite Write { get; }
    /// <summary>Whether any write should happen.</summary>
    public bool ShouldWrite => Write != SwitchFlagWrite.None;
    /// <summary>The value to write; only meaningful when <see cref="ShouldWrite"/> is true.</summary>
    public bool Value => Write == SwitchFlagWrite.True;

    private SwitchFlagDecision(SwitchFlagWrite write)
    {
        Write = write;
    }
}

/// <summary>
/// Turns a switch transition into a flag-write decision without referencing Unity, logging or the
/// game's flag API.
/// </summary>
/// <remarks>
/// <para>
/// The policy only decides. A Harmony adapter locates the component, reads its public persisted
/// consumed state, asks this object what to do, and then writes <see cref="FlagId"/> and reports
/// <see cref="Diagnostics"/>. Keeping those steps apart is what lets every rule here be tested
/// without loading the game.
/// </para>
/// <para>
/// A policy with no usable <see cref="FlagId"/> writes nothing for every state and every family.
/// The load-time repair is separate from <see cref="Decide"/> because it is the only write that
/// happens outside a gameplay transition, and because it may only raise a flag.
/// </para>
/// </remarks>
public sealed class SwitchFlagPolicy
{
    private readonly string? _flagId;

    /// <summary>Creates a policy for a known flag id, usually the result of a binding.</summary>
    /// <param name="flagId">
    /// The game-normalised flag id to write. <see langword="null"/>, empty or whitespace-only means
    /// no flag may be written.
    /// </param>
    public SwitchFlagPolicy(string? flagId)
        : this(flagId, [])
    {
    }

    /// <summary>Creates a policy from a binding result, keeping its diagnostics with it.</summary>
    /// <param name="binding">Binding result to read; <see langword="null"/> means no flag and no diagnostics.</param>
    public SwitchFlagPolicy(SwitchFlagBindResult? binding)
        : this(binding?.FlagId, binding?.Diagnostics ?? [])
    {
    }

    private SwitchFlagPolicy(string? flagId, List<PropertiesDiagnostic> diagnostics)
    {
        _flagId = string.IsNullOrEmpty(flagId) || flagId!.Trim().Length == 0 ? null : flagId;
        Diagnostics = diagnostics;
    }

    /// <summary>The flag id to write, or <see langword="null"/> when nothing may be written.</summary>
    public string? FlagId => _flagId;

    /// <summary>Whether a usable flag was declared.</summary>
    public bool CanWrite => _flagId != null;

    /// <summary>Binding diagnostics the adapter should report once, before any transition.</summary>
    public List<PropertiesDiagnostic> Diagnostics { get; }

    /// <summary>Decides the write for one gameplay transition.</summary>
    /// <param name="kind">Switch family the transition belongs to.</param>
    /// <param name="transition">Observed consumed-state change.</param>
    /// <returns>The write to perform.</returns>
    public SwitchFlagDecision Decide(SwitchFlagKind kind, SwitchFlagTransition transition)
    {
        if (!CanWrite || !transition.Changed)
        {
            return SwitchFlagDecision.None;
        }

        if (transition.BecomesConsumed)
        {
            return SwitchFlagDecision.WriteTrue;
        }

        // Only a multiple-activation lever lowers a flag on return.
        return kind == SwitchFlagKind.MultipleActivationLever
            ? SwitchFlagDecision.WriteFalse
            : SwitchFlagDecision.None;
    }

    /// <summary>
    /// Decides the only load-time write in the feature: repairing an already-used receiver whose
    /// flag still reads false.
    /// </summary>
    /// <param name="receiverAlreadyUsed">Whether the restored receiver's persisted use state is true.</param>
    /// <param name="flagCurrentlyTrue">Whether the configured flag reads true at load time.</param>
    /// <returns>
    /// A write of true when the receiver is used and the flag is false; otherwise no write. This
    /// call can never ask for a false write.
    /// </returns>
    public SwitchFlagDecision DecideLoadRepair(bool receiverAlreadyUsed, bool flagCurrentlyTrue)
    {
        if (CanWrite && receiverAlreadyUsed && !flagCurrentlyTrue)
        {
            return SwitchFlagDecision.WriteTrue;
        }

        return SwitchFlagDecision.None;
    }
}
