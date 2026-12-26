#nullable enable
using Blasphemous.LevelFrameworkExtended.Components;
using System;
using System.Collections.Generic;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers;

/// <summary>Coarse observed readiness of the trap provider, used for diagnostic transitions.</summary>
internal enum TrapProviderState
{
    Ready,
    Missing,
    Disabled,
    Inactive,
    WrongScene,
    Uninitialized,
    Unknown,
}

/// <summary>The linkage capability that fails the event-time predicate.</summary>
internal enum TrapLinkageCategory
{
    None,
    OwnerUnavailable,
    MissingTriggerer,
    MissingManager,
    ProviderDisabled,
    ProviderInactive,
    WrongSceneScope,
    UninitializedProvider,
    TrapTargetUnavailable,
    TrapFacilitiesUnavailable,
    ObservationUnavailable,
}

/// <summary>Severity of a Chime-owned diagnostic, kept separate from Unity's own messages.</summary>
internal enum ChimeDiagnosticSeverity
{
    Warning,
    Error,
}

/// <summary>The Chime policy mode named by a diagnostic.</summary>
internal enum ChimeDiagnosticMode
{
    TrapDispatchSkipped,
    TerminalSkip,
}

/// <summary>Semantic cause of a Chime diagnostic; the game adapter owns message formatting.</summary>
internal enum ChimeDiagnosticCategory
{
    MissingTriggerer,
    MissingManager,
    ProviderDisabled,
    ProviderInactive,
    WrongSceneScope,
    UninitializedProvider,
    TrapTargetUnavailable,
    TrapFacilitiesUnavailable,
    ObservationUnavailable,
    OwnerUnavailable,
    PlacementUnavailable,
    UnexpectedPlacement,
    PlacementAlreadyActive,
    PlacementProbeFailed,
    GuardInstallFailed,
    GuardVerificationFailed,
}

/// <summary>Structured diagnostic emitted by the Chime core for the adapter to log.</summary>
internal sealed class ChimeDiagnostic
{
    internal ChimeDiagnostic(
        ChimeDiagnosticSeverity severity,
        ChimeDiagnosticMode mode,
        ChimeDiagnosticCategory category,
        TrapProviderState providerState,
        string identity,
        string typeId,
        string activeScene,
        int count,
        bool isRepeatSummary)
    {
        Severity = severity;
        Mode = mode;
        Category = category;
        ProviderState = providerState;
        Identity = identity;
        TypeId = typeId;
        ActiveScene = activeScene;
        Count = count;
        IsRepeatSummary = isRepeatSummary;
    }

    internal ChimeDiagnosticSeverity Severity { get; }
    internal ChimeDiagnosticMode Mode { get; }
    internal ChimeDiagnosticCategory Category { get; }
    internal TrapProviderState ProviderState { get; }
    internal string Identity { get; }
    internal string TypeId { get; }
    internal string ActiveScene { get; }
    internal int Count { get; }
    internal bool IsRepeatSummary { get; }
}

/// <summary>Facts read once before activation. No operation here invokes a game callback.</summary>
internal sealed class ChimeStartupObservation
{
    /// <summary>Gets or sets whether the clone reference is live.</summary>
    internal bool IsAlive { get; set; }

    /// <summary>Gets or sets whether the clone is the authentic Chime type owned by this creator.</summary>
    internal bool IsOwnedChime { get; set; }

    /// <summary>Gets or sets whether the clone is still explicitly inactive.</summary>
    internal bool IsInactive { get; set; }

    /// <summary>Gets or sets whether the Chime's own live triggerer component is present.</summary>
    internal bool HasLiveTriggerer { get; set; }

    /// <summary>Gets or sets whether that triggerer currently references a live trap manager.</summary>
    internal bool HasLiveManager { get; set; }

    /// <summary>Gets or sets the scene containing the clone, for terminal diagnostics.</summary>
    internal string ActiveScene { get; set; } = string.Empty;
}

/// <summary>A provider trap snapshot. Facilities are only consulted for matching trigger ids.</summary>
internal sealed class ChimeTrapTargetObservation
{
    /// <summary>Gets or sets the trap's current trigger id.</summary>
    internal string? TriggerId { get; set; }

    /// <summary>Gets or sets whether the trap component is live, enabled and active.</summary>
    internal bool IsUsable { get; set; }

    /// <summary>Gets or sets whether every facility required to reuse its effect is ready.</summary>
    internal bool FacilitiesUsable { get; set; }
}

/// <summary>
/// Fresh side-effect-free snapshot of the linkage reachable from one owned Chime. A new snapshot
/// is requested for every bell; none of its contents is cached by the policy.
/// </summary>
internal sealed class ChimeTrapObservation
{
    internal bool OwnerAlive { get; set; }
    internal bool TriggererPresent { get; set; }
    internal bool TriggererEnabled { get; set; }
    internal bool TriggererActiveInHierarchy { get; set; }
    internal string? TriggererScene { get; set; }
    internal bool ManagerPresent { get; set; }
    internal bool ManagerEnabled { get; set; }
    internal bool ManagerActiveInHierarchy { get; set; }
    internal string? ManagerScene { get; set; }
    internal bool TrapListInitialized { get; set; }
    internal string? TriggerId { get; set; }
    internal string? ActiveScene { get; set; }

    /// <summary>Gets or sets a copy of the current list; null means uninitialized or unreadable.</summary>
    internal ChimeTrapTargetObservation?[]? Traps { get; set; }
}

/// <summary>Game-facing access to a fresh linkage snapshot.</summary>
internal interface IChimeTrapLinkageProbe
{
    /// <summary>Reads current state without dispatching a trap, relinking or repairing the game.</summary>
    ChimeTrapObservation? ObserveTrapLinkage();
}

/// <summary>Receives policy diagnostics instead of the core depending on Unity logging.</summary>
internal interface IChimeDiagnosticSink
{
    /// <summary>Records or logs one bounded policy diagnostic.</summary>
    void Report(ChimeDiagnostic diagnostic);
}

/// <summary>
/// Preparation and generic cleanup operations for one owned, inactive Chime clone. Probe methods
/// must return observations rather than mutate game state; implementation failures are reported
/// as false from the guard operations.
/// </summary>
internal interface IChimeActivationPort : IChimeTrapLinkageProbe
{
    ChimeStartupObservation? ObserveStartup();
    bool TryInstallGuard(ChimeTrapGuard guard);
    bool VerifyGuardInstalled(ChimeTrapGuard guard);
    void RollBackGuard(ChimeTrapGuard guard);
    void DeactivateOwner();
    void DestroyOwner();
    IChimeDiagnosticSink DiagnosticSink { get; }
}

/// <summary>Result of evaluating current trap linkage for one bell.</summary>
internal sealed class TrapLinkageAssessment
{
    private TrapLinkageAssessment(bool isUsable, TrapLinkageCategory category, TrapProviderState providerState, string activeScene)
    {
        IsUsable = isUsable;
        Category = category;
        ProviderState = providerState;
        ActiveScene = activeScene;
    }

    internal bool IsUsable { get; }
    internal TrapLinkageCategory Category { get; }
    internal TrapProviderState ProviderState { get; }
    internal string ActiveScene { get; }

    internal static TrapLinkageAssessment Unavailable(
        TrapLinkageCategory category,
        TrapProviderState state,
        string? activeScene)
    {
        return new TrapLinkageAssessment(false, category, state, Normalize(activeScene));
    }

    internal static TrapLinkageAssessment Usable(string? activeScene)
    {
        return new TrapLinkageAssessment(true, TrapLinkageCategory.None, TrapProviderState.Ready, Normalize(activeScene));
    }

    internal static string Normalize(string? value)
    {
        return string.IsNullOrEmpty(value) ? "<none>" : value!;
    }
}

/// <summary>
/// Pure part of pooled-effect hierarchy readiness. Native reuse enables only the queued root, so
/// that root's previous activeSelf value is ignored, while every strict ancestor and every
/// descendant on the component's path must already be active.
/// </summary>
internal static class ChimePoolReusePolicy
{
    /// <summary>
    /// Decides eligibility from two activeSelf paths, ordered from the component toward the root.
    /// The first excludes the pooled root itself; the second contains the pooled root's strict
    /// ancestors, beginning with its immediate parent (normally the native pool container).
    /// Null or incomplete path facts fail closed. Containment under the root is established by
    /// the adapter before it asks this pure rule.
    /// </summary>
    internal static bool IsEligibleAfterReusedRootEnabled(
        bool[]? componentToRootExclusiveActiveSelf,
        bool[]? pooledRootAncestorsActiveSelf)
    {
        if (componentToRootExclusiveActiveSelf == null || pooledRootAncestorsActiveSelf == null)
            return false;

        for (int i = 0; i < componentToRootExclusiveActiveSelf.Length; i++)
        {
            if (!componentToRootExclusiveActiveSelf[i])
                return false;
        }

        for (int i = 0; i < pooledRootAncestorsActiveSelf.Length; i++)
        {
            if (!pooledRootAncestorsActiveSelf[i])
                return false;
        }

        return true;
    }
}

/// <summary>
/// Per-owned-clone event guard. It is the object installed by the game adapter and consulted by
/// the Chime-local prefix. It never wraps the original dispatch; its answer alone decides whether
/// Harmony runs the untouched original body.
/// </summary>
internal sealed class ChimeTrapGuard
{
    /// <summary>First diagnostic plus one summary at this repeat; no further logs in one state run.</summary>
    internal const int RepeatSummaryAt = 2;

    private readonly IChimeTrapLinkageProbe _probe;
    private readonly IChimeDiagnosticSink _sink;
    private TrapLinkageCategory? _lastCategory;
    private TrapProviderState _lastState;
    private int _runCount;
    private bool _retired;

    internal ChimeTrapGuard(string ownerIdentity, IChimeTrapLinkageProbe probe, IChimeDiagnosticSink sink)
    {
        OwnerIdentity = ownerIdentity;
        _probe = probe;
        _sink = sink;
    }

    internal string OwnerIdentity { get; }

    /// <summary>Gets whether this lease is still allowed to permit its owner's dispatch.</summary>
    internal bool IsActive => !_retired;

    /// <summary>
    /// Evaluates fresh linkage. True lets the prefix return true so the original method runs once.
    /// False suppresses only that original method. No exception from the eventual original call
    /// is observed here.
    /// </summary>
    internal bool ShouldDispatch()
    {
        if (_retired)
            return false;

        TrapLinkageAssessment assessment;
        try
        {
            assessment = ChimeRingerPolicy.EvaluateTrapLinkage(_probe.ObserveTrapLinkage());
        }
        catch (Exception)
        {
            // This catch covers only the policy's own capability probe, never game dispatch.
            assessment = TrapLinkageAssessment.Unavailable(
                TrapLinkageCategory.ObservationUnavailable,
                TrapProviderState.Unknown,
                null);
        }

        if (assessment.IsUsable)
        {
            _lastCategory = null;
            _runCount = 0;
            return true;
        }

        RecordSuppression(assessment);
        return false;
    }

    /// <summary>Permanently retires this lease; rollback and owner destruction both call it.</summary>
    internal void Retire()
    {
        _retired = true;
        _lastCategory = null;
        _runCount = 0;
    }

    private void RecordSuppression(TrapLinkageAssessment assessment)
    {
        if (!_lastCategory.HasValue
            || _lastCategory.Value != assessment.Category
            || _lastState != assessment.ProviderState)
        {
            _lastCategory = assessment.Category;
            _lastState = assessment.ProviderState;
            _runCount = 1;
            _sink.Report(Warning(assessment, 1, false));
            return;
        }

        if (_runCount < int.MaxValue)
            _runCount++;

        if (_runCount == RepeatSummaryAt)
            _sink.Report(Warning(assessment, _runCount, true));
    }

    private ChimeDiagnostic Warning(TrapLinkageAssessment assessment, int count, bool summary)
    {
        return new ChimeDiagnostic(
            ChimeDiagnosticSeverity.Warning,
            ChimeDiagnosticMode.TrapDispatchSkipped,
            ToDiagnosticCategory(assessment.Category),
            assessment.ProviderState,
            OwnerIdentity,
            ChimeRingerPolicy.TypeId,
            assessment.ActiveScene,
            count,
            summary);
    }

    private static ChimeDiagnosticCategory ToDiagnosticCategory(TrapLinkageCategory category)
    {
        switch (category)
        {
            case TrapLinkageCategory.MissingTriggerer: return ChimeDiagnosticCategory.MissingTriggerer;
            case TrapLinkageCategory.MissingManager: return ChimeDiagnosticCategory.MissingManager;
            case TrapLinkageCategory.ProviderDisabled: return ChimeDiagnosticCategory.ProviderDisabled;
            case TrapLinkageCategory.ProviderInactive: return ChimeDiagnosticCategory.ProviderInactive;
            case TrapLinkageCategory.WrongSceneScope: return ChimeDiagnosticCategory.WrongSceneScope;
            case TrapLinkageCategory.UninitializedProvider: return ChimeDiagnosticCategory.UninitializedProvider;
            case TrapLinkageCategory.TrapTargetUnavailable: return ChimeDiagnosticCategory.TrapTargetUnavailable;
            case TrapLinkageCategory.TrapFacilitiesUnavailable: return ChimeDiagnosticCategory.TrapFacilitiesUnavailable;
            case TrapLinkageCategory.OwnerUnavailable: return ChimeDiagnosticCategory.OwnerUnavailable;
            default: return ChimeDiagnosticCategory.ObservationUnavailable;
        }
    }
}

/// <summary>
/// The single Unity-free Chime Ringer activation and combat policy core. Activation decides
/// whether the owned clone may be enabled with a verified Chime-local protection lease.
/// Event-time evaluation reads a fresh snapshot and never calls or catches the original path.
/// </summary>
internal static class ChimeRingerPolicy
{
    /// <summary>The corrected canonical public type id for the authentic Chime Ringer creator.</summary>
    internal const string TypeId = "enemy-brassRinger";

    /// <summary>
    /// Evaluates a snapshot without touching the provider. Component source facts make a live
    /// manager sufficient for OnStart to initialize its timer; facilities and dispatch readiness
    /// only decide whether a later bell may run its original trap path.
    /// </summary>
    internal static TrapLinkageAssessment EvaluateTrapLinkage(ChimeTrapObservation? observation)
    {
        if (observation == null)
            return TrapLinkageAssessment.Unavailable(TrapLinkageCategory.ObservationUnavailable, TrapProviderState.Unknown, null);

        string activeScene = TrapLinkageAssessment.Normalize(observation.ActiveScene);
        if (!observation.OwnerAlive)
            return TrapLinkageAssessment.Unavailable(TrapLinkageCategory.OwnerUnavailable, TrapProviderState.Unknown, activeScene);
        if (!observation.TriggererPresent)
            return TrapLinkageAssessment.Unavailable(TrapLinkageCategory.MissingTriggerer, TrapProviderState.Missing, activeScene);
        if (!observation.TriggererEnabled)
            return TrapLinkageAssessment.Unavailable(TrapLinkageCategory.ProviderDisabled, TrapProviderState.Disabled, activeScene);
        if (!observation.TriggererActiveInHierarchy)
            return TrapLinkageAssessment.Unavailable(TrapLinkageCategory.ProviderInactive, TrapProviderState.Inactive, activeScene);
        if (!observation.ManagerPresent)
            return TrapLinkageAssessment.Unavailable(TrapLinkageCategory.MissingManager, TrapProviderState.Missing, activeScene);
        if (!observation.ManagerEnabled)
            return TrapLinkageAssessment.Unavailable(TrapLinkageCategory.ProviderDisabled, TrapProviderState.Disabled, activeScene);
        if (!observation.ManagerActiveInHierarchy)
            return TrapLinkageAssessment.Unavailable(TrapLinkageCategory.ProviderInactive, TrapProviderState.Inactive, activeScene);

        if (string.IsNullOrEmpty(observation.ActiveScene)
            || !string.Equals(observation.TriggererScene, observation.ActiveScene, StringComparison.Ordinal)
            || !string.Equals(observation.ManagerScene, observation.ActiveScene, StringComparison.Ordinal))
        {
            return TrapLinkageAssessment.Unavailable(TrapLinkageCategory.WrongSceneScope, TrapProviderState.WrongScene, activeScene);
        }

        if (!observation.TrapListInitialized)
            return TrapLinkageAssessment.Unavailable(TrapLinkageCategory.UninitializedProvider, TrapProviderState.Uninitialized, activeScene);
        if (observation.Traps == null)
            return TrapLinkageAssessment.Unavailable(TrapLinkageCategory.ObservationUnavailable, TrapProviderState.Unknown, activeScene);

        for (int i = 0; i < observation.Traps.Length; i++)
        {
            ChimeTrapTargetObservation? trap = observation.Traps[i];
            if (trap == null)
                return TrapLinkageAssessment.Unavailable(TrapLinkageCategory.TrapTargetUnavailable, TrapProviderState.Ready, activeScene);

            // TriggerTrapManager compares the exact triggerID passed by this triggerer. Facilities
            // on traps with another id are unrelated to this Chime's dispatch.
            if (!string.Equals(trap.TriggerId, observation.TriggerId, StringComparison.Ordinal))
                continue;
            if (!trap.IsUsable)
                return TrapLinkageAssessment.Unavailable(TrapLinkageCategory.TrapTargetUnavailable, TrapProviderState.Ready, activeScene);
            if (!trap.FacilitiesUsable)
                return TrapLinkageAssessment.Unavailable(TrapLinkageCategory.TrapFacilitiesUnavailable, TrapProviderState.Ready, activeScene);
        }

        // An initialized empty list, or no trap carrying this id, is a harmless original no-op.
        return TrapLinkageAssessment.Usable(activeScene);
    }

    /// <summary>
    /// Prepares one owned Chime placement before the shared activator calls SetActive(true).
    /// A live triggerer and its live cached manager are required for ChimeRingerBehaviour.OnStart
    /// to initialize without a missing-reference failure. Provider enabled state, initialized
    /// trap lists and facilities are deliberately not activation requirements: the installed
    /// guard suppresses only later trap dispatch while the enemy remains a combat unit.
    /// </summary>
    internal static EnemyActivationPlan PrepareActivation(string identity, IChimeActivationPort port)
    {
        if (port == null)
            throw new ArgumentNullException(nameof(port));

        string ownerIdentity = string.IsNullOrEmpty(identity) ? "<unnamed-enemy-brassRinger>" : identity;
        IChimeDiagnosticSink sink = port.DiagnosticSink;
        ChimeStartupObservation? startup;
        try
        {
            startup = port.ObserveStartup();
        }
        catch (Exception)
        {
            return DiscardBeforeInstallation(ownerIdentity, sink, TrapLinkageAssessment.Normalize(null), ChimeDiagnosticCategory.PlacementProbeFailed, port);
        }

        string activeScene = TrapLinkageAssessment.Normalize(startup?.ActiveScene);
        if (startup == null)
            return DiscardBeforeInstallation(ownerIdentity, sink, activeScene, ChimeDiagnosticCategory.PlacementProbeFailed, port);
        if (!startup.IsAlive)
            return DiscardBeforeInstallation(ownerIdentity, sink, activeScene, ChimeDiagnosticCategory.PlacementUnavailable, port);
        if (!startup.IsOwnedChime)
            return DiscardBeforeInstallation(ownerIdentity, sink, activeScene, ChimeDiagnosticCategory.UnexpectedPlacement, port);
        if (!startup.IsInactive)
            return DiscardBeforeInstallation(ownerIdentity, sink, activeScene, ChimeDiagnosticCategory.PlacementAlreadyActive, port);
        if (!startup.HasLiveTriggerer)
            return DiscardBeforeInstallation(ownerIdentity, sink, activeScene, ChimeDiagnosticCategory.MissingTriggerer, port);
        if (!startup.HasLiveManager)
            return DiscardBeforeInstallation(ownerIdentity, sink, activeScene, ChimeDiagnosticCategory.MissingManager, port);

        ChimeTrapGuard guard = new ChimeTrapGuard(ownerIdentity, port, sink);
        bool installed;
        try
        {
            installed = port.TryInstallGuard(guard);
        }
        catch (Exception)
        {
            return TerminalPlan(
                ownerIdentity,
                sink,
                activeScene,
                ChimeDiagnosticCategory.GuardInstallFailed,
                port,
                guard);
        }

        if (!installed)
        {
            return TerminalPlan(
                ownerIdentity,
                sink,
                activeScene,
                ChimeDiagnosticCategory.GuardInstallFailed,
                port,
                guard);
        }

        bool verified;
        try
        {
            verified = port.VerifyGuardInstalled(guard);
        }
        catch (Exception)
        {
            return TerminalPlan(
                ownerIdentity,
                sink,
                activeScene,
                ChimeDiagnosticCategory.GuardVerificationFailed,
                port,
                guard);
        }

        if (!verified)
        {
            return TerminalPlan(
                ownerIdentity,
                sink,
                activeScene,
                ChimeDiagnosticCategory.GuardVerificationFailed,
                port,
                guard);
        }

        return EnemyActivationPlan.Activate;
    }

    private static EnemyActivationPlan DiscardBeforeInstallation(
        string identity,
        IChimeDiagnosticSink sink,
        string activeScene,
        ChimeDiagnosticCategory failure,
        IChimeActivationPort port)
    {
        return TerminalPlan(identity, sink, activeScene, failure, port, null);
    }

    /// <summary>
    /// Builds the one idempotent terminal cleanup for both pre-install and install/verify failure
    /// paths. Each external stage is independently contained so a defect in rollback, retirement,
    /// deactivation, destruction or reporting cannot skip later stages or escape to the shared
    /// activator. The diagnostic keeps the primary failure category; cleanup faults never replace
    /// it or trigger extra reports, and a failed stage is attempted at most once per cleanup.
    /// </summary>
    private static EnemyActivationPlan TerminalPlan(
        string identity,
        IChimeDiagnosticSink sink,
        string activeScene,
        ChimeDiagnosticCategory failure,
        IChimeActivationPort port,
        ChimeTrapGuard? guard)
    {
        bool cleaned = false;
        Action cleanup = () =>
        {
            if (cleaned)
                return;
            cleaned = true;

            if (guard != null)
            {
                TryTerminalStage(() => port.RollBackGuard(guard));
                TryTerminalStage(() => guard.Retire());
            }

            TryTerminalStage(() => port.DeactivateOwner());
            TryTerminalStage(() => port.DestroyOwner());
            TryTerminalStage(() => sink.Report(new ChimeDiagnostic(
                ChimeDiagnosticSeverity.Error,
                ChimeDiagnosticMode.TerminalSkip,
                failure,
                TrapProviderState.Unknown,
                identity,
                TypeId,
                activeScene,
                1,
                false)));
        };

        cleanup();
        return EnemyActivationPlan.TerminalSkip(cleanup);
    }

    /// <summary>
    /// Isolates a terminal side effect only. This is never used around native/original dispatch,
    /// whose exceptions must keep propagating to its caller.
    /// </summary>
    private static void TryTerminalStage(Action stage)
    {
        try
        {
            stage();
        }
        catch (Exception)
        {
            // Best-effort cleanup: continue with the remaining independently contained stages.
            // The single terminal diagnostic still reports the original failure, never this one.
        }
    }
}
