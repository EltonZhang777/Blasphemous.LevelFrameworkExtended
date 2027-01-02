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
    LimitedCombat,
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
    MissingAnimator,
    AnimatorDisabled,
    MissingAnimatorInyector,
    MissingAnimatorInyectorOwner,
    AnimatorInyectorDisabled,
    AnimatorInyectorUnreachable,
    MissingController,
    MissingLayer,
    MissingTrigger,
    MissingState,
    MissingDeathBehaviourType,
    AnimatorProbeFailed,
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
        bool isRepeatSummary,
        string? capabilityDetail = null)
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
        CapabilityDetail = capabilityDetail;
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
    internal string? CapabilityDetail { get; }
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

/// <summary>Unity-free copy of the animator parameter kinds needed by the Chime profile.</summary>
internal enum ChimeAnimatorParameterKind
{
    Unknown,
    Float,
    Int,
    Bool,
    Trigger,
}

/// <summary>One already-read controller parameter; the adapter never writes through this copy.</summary>
internal sealed class ChimeAnimatorParameterObservation
{
    internal string? Name { get; set; }
    internal ChimeAnimatorParameterKind Kind { get; set; }
}

/// <summary>Whether one required state was found on the required layer.</summary>
internal sealed class ChimeAnimatorStateObservation
{
    internal string? Name { get; set; }
    internal bool Exists { get; set; }
}

/// <summary>
/// Fresh read-only snapshot of the owned clone's animator capability. Null collections mean the
/// probe could not read that part of a controller which was present, never "missing"; a missing
/// prerequisite short-circuits downstream facts so one root cause is not reported as several.
/// </summary>
internal sealed class ChimeAnimatorObservation
{
    internal bool AnimatorPresent { get; set; }
    internal bool AnimatorRunnable { get; set; }
    internal bool InjectorPresent { get; set; }
    internal bool InjectorOwnerLinked { get; set; }
    /// <summary>Whether the injector component itself is enabled to receive its first Start.</summary>
    internal bool InjectorEnabled { get; set; }
    /// <summary>
    /// Whether enabling this clone's root makes the injector's own path active (its strict
    /// ancestors are already active). This predicts MonoBehaviour.Start eligibility; it does not
    /// claim that the native activation has already happened.
    /// </summary>
    internal bool InjectorReachableAfterRootEnabled { get; set; }
    internal bool ControllerPresent { get; set; }
    /// <summary>
    /// Whether Unity had initialized this Animator when it was probed. An Animator on an inactive,
    /// never-enabled clone reports false and exposes empty runtime layer/parameter tables even
    /// when its assigned controller is the authentic ChimeRinger asset.
    /// </summary>
    internal bool AnimatorInitialized { get; set; }
    /// <summary>
    /// Whether the assigned controller's concrete type is UnityEngine.RuntimeAnimatorController
    /// itself. This is a type-only eligibility check, not asset identity: another native-typed
    /// controller object cannot be distinguished here. Override/subclass types are ineligible;
    /// their uninitialized shape is never inspected or assumed.
    /// </summary>
    internal bool ControllerIsNativeRuntimeController { get; set; }
    internal string?[]? Layers { get; set; }
    internal ChimeAnimatorParameterObservation?[]? Parameters { get; set; }
    internal ChimeAnimatorStateObservation?[]? States { get; set; }
    /// <summary>
    /// Whether the public animation query found an instance of the authentic
    /// <c>ChimeRingerDeathBehaviour</c> type. This is observable type presence only, not direct
    /// evidence that an instance is bound to <c>Death</c> or has its engine-side enabled flag set.
    /// The supported path accepts this fact together with T1's authentic-asset serialization
    /// evidence as a trusted-authentic-asset assumption; it cannot detect a runtime-modified
    /// controller which keeps this observable shape while disabling or relocating the behaviour.
    /// </summary>
    internal bool DeathBehaviourTypePresent { get; set; }
}

/// <summary>
/// The observable capability shape this creator's Chime needs before it may be enabled. T1's
/// static serialized evidence of the authentic prefab/controller, including its enabled cleanup
/// behaviour on Death, is the accepted trust anchor for the unobservable binding/enabled facts.
/// The public-probe shape is not itself runtime proof of those facts; see the implementation
/// record for the trusted-authentic-asset assumption and its residual risk.
/// </summary>
internal static class ChimeRingerAnimationProfile
{
    internal const string BaseLayer = "Base Layer";
    internal const string CastTrigger = "CAST";
    internal const string DeathTrigger = "DEATH";
    internal const string HurtTrigger = "HURT";
    internal const string IdleState = "Idle";
    internal const string CastState = "Cast";
    internal const string HurtState = "Hurt";
    internal const string DeathState = "Death";

    internal static readonly string[] RequiredTriggers = { CastTrigger, DeathTrigger, HurtTrigger };
    internal static readonly string[] RequiredStates = { IdleState, CastState, HurtState, DeathState };
}

/// <summary>
/// Evidence supplied by the caller of the policy's degraded-combat gate. The production adapter
/// always supplies <see cref="LimitedCombatNotCoherent"/>: T1 found no coherent limited combatant
/// without Chime's animation capability. That value rules out degraded activation when an
/// observable capability is missing or unreadable; it does not reject a fresh observation which
/// supplies the complete required shape. That shape takes the supported, quiet path under the
/// accepted T1 authentic-asset trust anchor. <see cref="LimitedCombatCoherent"/> is only an
/// explicit general policy input for testing degraded decisions and how they compose with T2's
/// guard; it is not an alternative production configuration or a claim that runtime degradation
/// was implemented.
/// </summary>
internal enum ChimeAnimationProofOutcome
{
    LimitedCombatNotCoherent,
    LimitedCombatCoherent,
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
    /// <summary>
    /// Gets or sets whether this exact manager is the inactive private startup fallback created
    /// by this clone's activation port. The native manager's direct Trigger method remains usable
    /// on that service object; it is kept inactive only so other native lookups cannot adopt it.
    /// This never excuses a disabled manager or any other inactive provider.
    /// </summary>
    internal bool ManagerIsOwnerPrivateFallback { get; set; }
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
    /// <summary>
    /// Prepares startup references for this already-observed, owned inactive Chime when its
    /// triggerer has no manager. The adapter adopts a native manager if one is active in the
    /// scene; otherwise it may attach one private inactive native manager to this clone and point
    /// only this clone's triggerer at it. It does not activate the clone or dispatch a trap, and
    /// returns false without changing the startup contract if it cannot establish one.
    /// </summary>
    bool TryEstablishMissingStartupManager();
    ChimeAnimatorObservation? ObserveAnimator();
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

/// <summary>One source-backed animator capability which the fresh observation could not supply.</summary>
internal sealed class ChimeMissingAnimatorCapability
{
    internal ChimeMissingAnimatorCapability(ChimeDiagnosticCategory category, string capabilityDetail)
    {
        Category = category;
        CapabilityDetail = capabilityDetail;
    }

    internal ChimeDiagnosticCategory Category { get; }
    internal string CapabilityDetail { get; }
}

/// <summary>
/// Result of evaluating one fresh snapshot; no observation is cached or mutated here. Complete
/// observable shape is the public-probe half of the supported-path decision. It is not direct
/// proof of runtime binding or enabled state; that decision also relies on T1's static evidence
/// of the authentic asset as the accepted trust anchor. A runnable native controller which Unity
/// has not initialized yet cannot expose that shape; only that case is recorded separately as
/// awaiting initialization rather than as observed complete or observed missing.
/// </summary>
internal sealed class ChimeAnimatorCapabilityAssessment
{
    internal ChimeAnimatorCapabilityAssessment(
        ChimeMissingAnimatorCapability[] missing,
        bool probeFailed,
        bool shapeAwaitsRuntimeInitialization = false)
    {
        Missing = missing;
        ProbeFailed = probeFailed;
        ShapeAwaitsRuntimeInitialization = shapeAwaitsRuntimeInitialization;
    }

    internal ChimeMissingAnimatorCapability[] Missing { get; }
    internal bool ProbeFailed { get; }
    internal bool ShapeAwaitsRuntimeInitialization { get; }
    internal bool HasRequiredObservableShape =>
        !ProbeFailed && !ShapeAwaitsRuntimeInitialization && Missing.Length == 0;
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
    /// Compares a fresh read-only animator snapshot with the observable shape T1 and the authentic
    /// Chime source identify as necessary. A complete shape is sufficient for the supported,
    /// quiet path only together with T1's static serialized evidence of the authentic prefab and
    /// controller as the accepted trusted-authentic-asset assumption. Type presence is not direct
    /// proof that a runtime instance is bound to Death or enabled, and a modified controller which
    /// preserves this shape while disabling or relocating the behaviour is not detected here.
    /// A never-enabled Animator on the inactive clone may not have initialized its runtime tables
    /// yet. Its empty layer/parameter arrays are then unavailable facts, not evidence of missing
    /// capabilities. Only after the runnable animator, healthy owned injector and controller whose
    /// concrete type is native RuntimeAnimatorController have passed that screen may the shape be
    /// deferred to the same T1 authentic-asset trust anchor until activation. This screen checks
    /// type, not which native controller instance is assigned. An initialized Animator is always
    /// evaluated from its runtime tables; an override/subclass type or unreadable tables get no
    /// such deferral.
    /// Missing or unreadable facts fail closed. Missing prerequisites stop downstream evaluation:
    /// an absent animator is not also reported as a missing controller, and an absent layer is
    /// not reported as four missing states. Independent known defects (for example a missing
    /// trigger and a missing layer) remain separate capabilities. There is no process-wide or
    /// per-identity cache. No native API is called from this method.
    /// </summary>
    internal static ChimeAnimatorCapabilityAssessment EvaluateAnimatorCapability(
        ChimeAnimatorObservation? observation)
    {
        List<ChimeMissingAnimatorCapability> missing = new List<ChimeMissingAnimatorCapability>();
        if (observation == null)
            return new ChimeAnimatorCapabilityAssessment(missing.ToArray(), true);

        if (!observation.AnimatorPresent)
        {
            missing.Add(new ChimeMissingAnimatorCapability(
                ChimeDiagnosticCategory.MissingAnimator,
                "Animator"));
            return new ChimeAnimatorCapabilityAssessment(missing.ToArray(), false);
        }

        if (!observation.AnimatorRunnable)
        {
            missing.Add(new ChimeMissingAnimatorCapability(
                ChimeDiagnosticCategory.AnimatorDisabled,
                "Animator"));
        }

        if (!observation.InjectorPresent)
        {
            missing.Add(new ChimeMissingAnimatorCapability(
                ChimeDiagnosticCategory.MissingAnimatorInyector,
                "ChimeRingerAnimatorInyector"));
        }
        else
        {
            if (!observation.InjectorOwnerLinked)
            {
                // EnemyAnimatorInyector.Start copies its serialized OwnerEntity.Animator into the
                // injector used by every Chime animation call. An injector wired to anything else
                // (or to nothing) never drives the Animator inspected above.
                missing.Add(new ChimeMissingAnimatorCapability(
                    ChimeDiagnosticCategory.MissingAnimatorInyectorOwner,
                    "OwnerEntity"));
            }

            if (!observation.InjectorEnabled)
            {
                // ChimeRingerBehaviour starts bells, hurt and death through this MonoBehaviour.
                // A disabled injector never receives its Start callback, so its EntityAnimator
                // stays null and those animation calls silently return without driving the
                // otherwise healthy Animator. It is a separate required startup capability.
                missing.Add(new ChimeMissingAnimatorCapability(
                    ChimeDiagnosticCategory.AnimatorInyectorDisabled,
                    "ChimeRingerAnimatorInyector"));
            }

            if (!observation.InjectorReachableAfterRootEnabled)
            {
                // Unity calls Start only once the enabled component is active. Enabling the
                // reused clone's root cannot reach an inactive injector/descendant path, so its
                // EntityAnimator would likewise remain null after activation.
                missing.Add(new ChimeMissingAnimatorCapability(
                    ChimeDiagnosticCategory.AnimatorInyectorUnreachable,
                    "ChimeRingerAnimatorInyector"));
            }
        }

        // A disabled or unreachable Animator cannot execute its controller. Read no controller
        // facts in that case, so its own unavailability is the only reported root cause here.
        if (!observation.AnimatorRunnable)
            return new ChimeAnimatorCapabilityAssessment(missing.ToArray(), false);

        if (!observation.ControllerPresent)
        {
            missing.Add(new ChimeMissingAnimatorCapability(
                ChimeDiagnosticCategory.MissingController,
                "RuntimeAnimatorController"));
            return new ChimeAnimatorCapabilityAssessment(missing.ToArray(), false);
        }

        // Unity populates an Animator's layer/parameter/state tables lazily. On an inactive,
        // never-enabled clone isInitialized is false and those queries report zeros. Do not turn
        // that absent runtime state into MissingLayer/MissingTrigger/MissingState evidence.
        if (!observation.AnimatorInitialized)
        {
            if (!observation.ControllerIsNativeRuntimeController)
                return new ChimeAnimatorCapabilityAssessment(missing.ToArray(), true);
            // A confirmed defect in an earlier prerequisite is never waived by deferring the
            // controller's serialized shape. Keep it as an ordinary incomplete assessment.
            if (missing.Count > 0)
                return new ChimeAnimatorCapabilityAssessment(missing.ToArray(), false);
            return new ChimeAnimatorCapabilityAssessment(
                missing.ToArray(),
                false,
                shapeAwaitsRuntimeInitialization: true);
        }

        if (observation.Layers == null || observation.Parameters == null)
            return new ChimeAnimatorCapabilityAssessment(missing.ToArray(), true);

        // T1 records Base Layer as the controller's first and only layer. Extra layers are
        // unrelated, but a same-named layer elsewhere cannot replace index 0 as Chime's layer.
        bool hasBaseLayer = observation.Layers.Length > 0
            && string.Equals(
                observation.Layers[0],
                ChimeRingerAnimationProfile.BaseLayer,
                StringComparison.Ordinal);

        if (!hasBaseLayer)
        {
            missing.Add(new ChimeMissingAnimatorCapability(
                ChimeDiagnosticCategory.MissingLayer,
                ChimeRingerAnimationProfile.BaseLayer));
        }

        string[] requiredTriggers = ChimeRingerAnimationProfile.RequiredTriggers;
        for (int i = 0; i < requiredTriggers.Length; i++)
        {
            string triggerName = requiredTriggers[i];
            bool usableTrigger = false;
            for (int j = 0; j < observation.Parameters.Length; j++)
            {
                ChimeAnimatorParameterObservation? parameter = observation.Parameters[j];
                if (parameter != null
                    && parameter.Kind == ChimeAnimatorParameterKind.Trigger
                    && string.Equals(parameter.Name, triggerName, StringComparison.Ordinal))
                {
                    usableTrigger = true;
                    break;
                }
            }

            if (!usableTrigger)
            {
                missing.Add(new ChimeMissingAnimatorCapability(
                    ChimeDiagnosticCategory.MissingTrigger,
                    triggerName));
            }
        }

        // State ids on a missing layer cannot be probed. Absence of those derived facts is not
        // independent evidence of missing states, so only MissingLayer is reported in that case.
        if (!hasBaseLayer)
            return new ChimeAnimatorCapabilityAssessment(missing.ToArray(), false);
        if (observation.States == null)
            return new ChimeAnimatorCapabilityAssessment(missing.ToArray(), true);

        bool deathStateExists = false;
        string[] requiredStates = ChimeRingerAnimationProfile.RequiredStates;
        for (int i = 0; i < requiredStates.Length; i++)
        {
            string stateName = requiredStates[i];
            bool exists = false;
            for (int j = 0; j < observation.States.Length; j++)
            {
                ChimeAnimatorStateObservation? state = observation.States[j];
                if (state != null
                    && state.Exists
                    && string.Equals(state.Name, stateName, StringComparison.Ordinal))
                {
                    exists = true;
                    break;
                }
            }

            if (string.Equals(
                stateName,
                ChimeRingerAnimationProfile.DeathState,
                StringComparison.Ordinal))
            {
                deathStateExists = exists;
            }

            if (!exists)
            {
                missing.Add(new ChimeMissingAnimatorCapability(
                    ChimeDiagnosticCategory.MissingState,
                    stateName));
            }
        }

        // Once the required state exists, require the public lookup to find the authentic cleanup
        // behaviour type somewhere on the Animator. This probe cannot show which state owns the
        // instance or read its engine-side enabled flag. The supported path accepts this observable
        // type-presence fact together with T1's serialized authentic-controller evidence (Death
        // owns the enabled behaviour) as a trusted-authentic-asset assumption, not direct runtime
        // proof. A runtime-modified controller preserving the shape while disabling or relocating
        // the behaviour remains outside what this check can exclude. If Death itself is absent,
        // MissingState already names the root cause and no second finding is derived.
        if (deathStateExists && !observation.DeathBehaviourTypePresent)
        {
            missing.Add(new ChimeMissingAnimatorCapability(
                ChimeDiagnosticCategory.MissingDeathBehaviourType,
                "ChimeRingerDeathBehaviour"));
        }

        return new ChimeAnimatorCapabilityAssessment(missing.ToArray(), false);
    }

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
        if (!observation.ManagerActiveInHierarchy && !observation.ManagerIsOwnerPrivateFallback)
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
    /// A live triggerer and a live manager are required for ChimeRingerBehaviour.OnStart to
    /// initialize without a missing-reference failure. If the prefab's serialized null manager
    /// was not filled by native Awake (D08 has no native provider or autogenerator), the port is
    /// asked once to establish one before the fresh startup observation is validated again.
    /// Adopting a native manager or attaching the port's private inactive fallback is a startup
    /// reference preparation, never a claim that an unsafe placement is usable. Provider enabled
    /// state, initialized trap lists and facilities are deliberately not activation requirements:
    /// the installed guard suppresses only later trap dispatch while the enemy remains a combat
    /// unit. This
    /// production entry always supplies T1's <see cref="ChimeAnimationProofOutcome.LimitedCombatNotCoherent"/>;
    /// a fresh complete observable shape takes the supported, quiet path under the accepted
    /// authentic-asset trust anchor, while any missing or unreadable capability is terminal.
    /// </summary>
    internal static EnemyActivationPlan PrepareActivation(string identity, IChimeActivationPort port)
    {
        return PrepareActivation(identity, port, ChimeAnimationProofOutcome.LimitedCombatNotCoherent);
    }

    /// <summary>
    /// Policy entry with an explicit degraded-combat proof input. Production never supplies a
    /// positive proof; this overload is the Unity-free seam for the policy contract and its
    /// composition with the shared trap guard.
    /// </summary>
    internal static EnemyActivationPlan PrepareActivation(
        string identity,
        IChimeActivationPort port,
        ChimeAnimationProofOutcome animationProof)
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
        {
            bool established;
            try
            {
                established = port.TryEstablishMissingStartupManager();
            }
            catch (Exception)
            {
                return DiscardBeforeInstallation(ownerIdentity, sink, activeScene, ChimeDiagnosticCategory.PlacementProbeFailed, port);
            }

            if (!established)
                return DiscardBeforeInstallation(ownerIdentity, sink, activeScene, ChimeDiagnosticCategory.MissingManager, port);

            try
            {
                startup = port.ObserveStartup();
            }
            catch (Exception)
            {
                return DiscardBeforeInstallation(ownerIdentity, sink, activeScene, ChimeDiagnosticCategory.PlacementProbeFailed, port);
            }

            activeScene = TrapLinkageAssessment.Normalize(startup?.ActiveScene);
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
        }

        // Probe capability only after the owned inactive placement and its live startup
        // references are established. This is a read-only snapshot on every preparation; it is
        // never derived from a previous clone, a type-wide flag, or a cached decision.
        ChimeAnimatorObservation? animatorObservation;
        try
        {
            animatorObservation = port.ObserveAnimator();
        }
        catch (Exception)
        {
            return DiscardBeforeInstallation(
                ownerIdentity,
                sink,
                activeScene,
                ChimeDiagnosticCategory.AnimatorProbeFailed,
                port);
        }

        ChimeAnimatorCapabilityAssessment animator = EvaluateAnimatorCapability(animatorObservation);
        if (animator.ProbeFailed)
        {
            return DiscardBeforeInstallation(
                ownerIdentity,
                sink,
                activeScene,
                ChimeDiagnosticCategory.AnimatorProbeFailed,
                port);
        }

        bool limitedCombatProven = animationProof == ChimeAnimationProofOutcome.LimitedCombatCoherent;
        if (!animator.HasRequiredObservableShape
            && !animator.ShapeAwaitsRuntimeInitialization
            && !limitedCombatProven)
        {
            ChimeMissingAnimatorCapability primary = animator.Missing[0];
            return DiscardBeforeInstallation(
                ownerIdentity,
                sink,
                activeScene,
                primary.Category,
                port,
                primary.CapabilityDetail);
        }

        // Under production's recorded T1 proof every missing capability has already returned
        // terminal above; a complete observable shape, or the narrowly deferred uninitialized
        // native-controller shape, reaches here as the supported, quiet path under the accepted
        // authentic-asset trust anchor. Only an explicit positive
        // limited-combat policy input can reach the shared guard preparation with a degraded
        // profile. Even then the guard must install and verify first.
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

        if (!animator.HasRequiredObservableShape)
        {
            for (int i = 0; i < animator.Missing.Length; i++)
            {
                ChimeMissingAnimatorCapability missing = animator.Missing[i];
                sink.Report(new ChimeDiagnostic(
                    ChimeDiagnosticSeverity.Warning,
                    ChimeDiagnosticMode.LimitedCombat,
                    missing.Category,
                    TrapProviderState.Unknown,
                    ownerIdentity,
                    TypeId,
                    activeScene,
                    1,
                    false,
                    missing.CapabilityDetail));
            }
        }

        return EnemyActivationPlan.Activate;
    }

    private static EnemyActivationPlan DiscardBeforeInstallation(
        string identity,
        IChimeDiagnosticSink sink,
        string activeScene,
        ChimeDiagnosticCategory failure,
        IChimeActivationPort port,
        string? capabilityDetail = null)
    {
        return TerminalPlan(identity, sink, activeScene, failure, port, null, capabilityDetail);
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
        ChimeTrapGuard? guard,
        string? capabilityDetail = null)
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
                false,
                capabilityDetail)));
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
