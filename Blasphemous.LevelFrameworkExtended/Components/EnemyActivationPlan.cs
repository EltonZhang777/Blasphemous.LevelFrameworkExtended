using System;

namespace Blasphemous.LevelFrameworkExtended.Components;

/// <summary>What the shared enemy activator should do with a prepared placement.</summary>
internal enum EnemyActivationDecision
{
    /// <summary>Enable the prepared enemy and wake its late-spawn behaviours.</summary>
    Activate,

    /// <summary>Do not enable or wake the clone; its owner has discarded it.</summary>
    TerminalSkip,
}

/// <summary>
/// Opt-in result of the existing pre-activation boundary. A creator that does not prepare a
/// plan keeps the default activation path. A terminal plan carries an idempotent generic cleanup
/// handshake so repeated wake or re-enable passes cannot revive a discarded placement.
/// </summary>
internal sealed class EnemyActivationPlan
{
    private readonly Action _ensureCleanedUp;

    private EnemyActivationPlan(EnemyActivationDecision decision, Action ensureCleanedUp)
    {
        Decision = decision;
        _ensureCleanedUp = ensureCleanedUp;
    }

    /// <summary>Gets the shared default: enable the enemy without an opt-in cleanup.</summary>
    internal static EnemyActivationPlan Activate { get; } =
        new EnemyActivationPlan(EnemyActivationDecision.Activate, () => { });

    /// <summary>Gets whether the generic activator may enable and wake the clone.</summary>
    internal EnemyActivationDecision Decision { get; }

    /// <summary>Creates a terminal plan whose owner has already prepared the idempotent cleanup.</summary>
    /// <param name="ensureCleanedUp">Rollback and discard work that is safe to request repeatedly.</param>
    internal static EnemyActivationPlan TerminalSkip(Action ensureCleanedUp)
    {
        if (ensureCleanedUp == null)
            throw new ArgumentNullException(nameof(ensureCleanedUp));

        return new EnemyActivationPlan(EnemyActivationDecision.TerminalSkip, ensureCleanedUp);
    }

    /// <summary>
    /// Requests terminal cleanup. This is a no-op for an activating plan and for every call after
    /// the terminal owner's first cleanup.
    /// </summary>
    internal void EnsureCleanedUp()
    {
        if (Decision == EnemyActivationDecision.TerminalSkip)
            _ensureCleanedUp();
    }
}
