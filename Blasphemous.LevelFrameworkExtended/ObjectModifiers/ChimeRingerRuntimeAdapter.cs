#nullable enable
using Blasphemous.LevelFrameworkExtended.Components;
using Blasphemous.ModdingAPI;
using Framework.Managers;
using Gameplay.GameControllers.AnimationBehaviours.Enemies.ChimeRinger;
using Gameplay.GameControllers.Enemies.ChimeRinger;
using Gameplay.GameControllers.Enemies.ChimeRinger.AI;
using Gameplay.GameControllers.Enemies.ChimeRinger.Animator;
using Gameplay.GameControllers.Entities;
using Gameplay.GameControllers.Entities.Animations;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Reflection;
using Tools.Level.Actionables;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers;

/// <summary>
/// Channel and bounded message produced from one structured Chime diagnostic. This is plain
/// managed formatting and can be asserted without executing ModLog or any Unity API.
/// </summary>
internal sealed class ChimeFormattedDiagnostic
{
    internal ChimeFormattedDiagnostic(ChimeDiagnosticSeverity severity, string message)
    {
        Severity = severity;
        Message = message;
    }

    internal ChimeDiagnosticSeverity Severity { get; }
    internal string Message { get; }
}

/// <summary>
/// Formats the core's structured decisions without reading game exception text or Unity logs.
/// Only a confirmed missing capability is labelled missing; an unknown probe outcome and a
/// generic preparation/guard failure keep their own failure category.
/// </summary>
internal static class ChimeDiagnosticFormatter
{
    internal static ChimeFormattedDiagnostic Format(ChimeDiagnostic diagnostic)
    {
        if (diagnostic == null)
            throw new ArgumentNullException(nameof(diagnostic));

        if (diagnostic.Severity == ChimeDiagnosticSeverity.Error)
        {
            string outcome = IsMissingCapability(diagnostic.Category)
                ? $"missingCapability={diagnostic.Category}{DetailSuffix(diagnostic)}"
                : $"failure={diagnostic.Category}";
            return new ChimeFormattedDiagnostic(
                ChimeDiagnosticSeverity.Error,
                $"[{diagnostic.TypeId}] mode={diagnostic.Mode} edit='{diagnostic.Identity}' " +
                $"scene='{diagnostic.ActiveScene}' {outcome}; " +
                "activation was denied; terminal cleanup was attempted.");
        }

        if (diagnostic.Mode == ChimeDiagnosticMode.LimitedCombat)
        {
            return new ChimeFormattedDiagnostic(
                ChimeDiagnosticSeverity.Warning,
                $"[{diagnostic.TypeId}] mode={diagnostic.Mode} edit='{diagnostic.Identity}' " +
                $"scene='{diagnostic.ActiveScene}' missingCapability={diagnostic.Category}{DetailSuffix(diagnostic)}; " +
                "limited combat was activated without this required animator capability.");
        }

        string repetitions = diagnostic.IsRepeatSummary
            ? $" repeated={diagnostic.Count} (further bells in this state are counted silently)"
            : string.Empty;
        return new ChimeFormattedDiagnostic(
            ChimeDiagnosticSeverity.Warning,
            $"[{diagnostic.TypeId}] mode={diagnostic.Mode} edit='{diagnostic.Identity}' " +
            $"scene='{diagnostic.ActiveScene}' linkage={diagnostic.Category} " +
            $"providerReadiness={diagnostic.ProviderState}{repetitions}; " +
            "only this Chime's trap dispatch was skipped.");
    }

    private static string DetailSuffix(ChimeDiagnostic diagnostic)
    {
        return string.IsNullOrEmpty(diagnostic.CapabilityDetail)
            ? string.Empty
            : $" capability='{diagnostic.CapabilityDetail}'";
    }

    private static bool IsMissingCapability(ChimeDiagnosticCategory category)
    {
        switch (category)
        {
            case ChimeDiagnosticCategory.MissingAnimator:
            case ChimeDiagnosticCategory.AnimatorDisabled:
            case ChimeDiagnosticCategory.MissingAnimatorInyector:
            case ChimeDiagnosticCategory.MissingAnimatorInyectorOwner:
            case ChimeDiagnosticCategory.AnimatorInyectorDisabled:
            case ChimeDiagnosticCategory.AnimatorInyectorUnreachable:
            case ChimeDiagnosticCategory.MissingController:
            case ChimeDiagnosticCategory.MissingLayer:
            case ChimeDiagnosticCategory.MissingTrigger:
            case ChimeDiagnosticCategory.MissingState:
            case ChimeDiagnosticCategory.MissingDeathBehaviourType:
                return true;
            default:
                return false;
        }
    }
}

/// <summary>
/// Sends the formatter's bounded decisions to the existing mod log. No game exception text or
/// Unity log is captured, rewritten, or forwarded through this sink.
/// </summary>
internal sealed class ChimeModLogSink : IChimeDiagnosticSink
{
    /// <inheritdoc/>
    public void Report(ChimeDiagnostic diagnostic)
    {
        ChimeFormattedDiagnostic formatted = ChimeDiagnosticFormatter.Format(diagnostic);
        if (formatted.Severity == ChimeDiagnosticSeverity.Error)
            ModLog.Error(formatted.Message);
        else
            ModLog.Warn(formatted.Message);
    }
}

/// <summary>
/// Thin Unity-facing side of the Chime policy. It reads the native Chime, trap provider and pool
/// facts, owns one inert lease component per successfully prepared clone, and applies the core's
/// generic cleanup commands. For a missing startup manager it may attach one private inactive
/// native manager to that clone; it never repairs another actor's provider, calls its dispatch or
/// replaces a live native manager.
/// </summary>
internal static class ChimeRingerActivationAdapter
{
    /// <summary>Prepares one authentic Chime placement delivered by the canonical creator.</summary>
    internal static EnemyActivationPlan Prepare(string identity, Enemy enemy)
    {
        return ChimeRingerPolicy.PrepareActivation(
            identity,
            new ChimeRingerActivationPort(enemy));
    }
}

/// <summary>Result of probing and preparing one owned clone. It performs no game dispatch.</summary>
internal sealed class ChimeRingerActivationPort : IChimeActivationPort
{
    private static readonly FieldInfo? PoolManagerInstanceField = typeof(PoolManager).GetField(
        "_instance",
        BindingFlags.Static | BindingFlags.NonPublic);

    private static readonly FieldInfo? PoolDictionaryField = typeof(PoolManager).GetField(
        "poolDictionary",
        BindingFlags.Instance | BindingFlags.NonPublic);

    private static readonly FieldInfo? InjectorOwnerField = typeof(EnemyAnimatorInyector).GetField(
        "OwnerEntity",
        BindingFlags.Instance | BindingFlags.NonPublic);

    private readonly Enemy _enemy;
    private readonly ChimeModLogSink _sink = new ChimeModLogSink();
    private GameObject? _guardHost;
    private TriggerTrapManager? _privateStartupFallbackManager;

    internal ChimeRingerActivationPort(Enemy enemy)
    {
        _enemy = enemy;
    }

    /// <inheritdoc/>
    public IChimeDiagnosticSink DiagnosticSink => _sink;

    /// <inheritdoc/>
    public ChimeStartupObservation ObserveStartup()
    {
        string activeScene = ActiveSceneName();
        Enemy enemy = _enemy;
        if (enemy == null)
        {
            return new ChimeStartupObservation
            {
                IsAlive = false,
                ActiveScene = activeScene,
            };
        }

        ChimeRingerBehaviour? behaviour = ResolveBehaviour();
        GlobalTrapTriggerer? triggerer = behaviour != null ? behaviour.trapTriggerer : null;
        TriggerTrapManager? manager = triggerer != null ? triggerer.trapManager : null;
        return new ChimeStartupObservation
        {
            IsAlive = true,
            IsOwnedChime = enemy is ChimeRinger && behaviour != null,
            IsInactive = !enemy.gameObject.activeSelf,
            HasLiveTriggerer = triggerer != null,
            HasLiveManager = manager != null,
            ActiveScene = activeScene,
        };
    }

    /// <inheritdoc/>
    /// <remarks>
    /// The authentic prefab roots are active, so Instantiate can run native Awake before the
    /// spawn modifier makes the clone inactive. GlobalTrapTriggerer.Awake only caches a manager
    /// once. Real-profile D08 evidence shows the authentic prefab serializes that field as null,
    /// while D08 provides neither a TriggerTrapManager nor the native autogenerator that would
    /// create one. When that one-time lookup found nothing, this method supplies its missing
    /// reference before OnStart without waking the enemy.
    ///
    /// A native manager found by the same lookup is adopted. Otherwise a native manager component
    /// is attached as a child of this exact clone and linked with the stock LinkToSceneTraps
    /// routine. Its GameObject is then made inactive: the stock manager is directly callable by
    /// its owner's native triggerer, while keeping this private fallback invisible to other
    /// actors' FindObjectOfType lookups. The guard's policy allows this inactive provider only
    /// while the port still identifies that exact child. No other Chime, triggerer or trap is
    /// modified. The stock Trigger/TriggerAllTrapsInTheScene path still performs all dispatch.
    /// </remarks>
    public bool TryEstablishMissingStartupManager()
    {
        Enemy enemy = _enemy;
        if (enemy == null || !(enemy is ChimeRinger) || enemy.gameObject.activeSelf)
            return false;

        ChimeRingerBehaviour? behaviour = ResolveBehaviour();
        GlobalTrapTriggerer? triggerer = behaviour != null ? behaviour.trapTriggerer : null;
        if (triggerer == null)
            return false;
        if (triggerer.trapManager != null)
            return true;

        TriggerTrapManager? existing = UnityEngine.Object.FindObjectOfType<TriggerTrapManager>();
        if (existing != null)
        {
            triggerer.trapManager = existing;
            return triggerer.trapManager != null;
        }

        GameObject? candidate = null;
        TriggerTrapManager? fallback = null;
        try
        {
            // New GameObject receives the active scene; parenting makes its scope and lifetime
            // exactly those of this clone, including terminal destruction and scene unload.
            candidate = new GameObject("ChimeRingerStartupTrapManager");
            candidate.transform.SetParent(enemy.transform, false);
            fallback = candidate.AddComponent<TriggerTrapManager>();
            if (fallback == null)
            {
                DestroyIncompleteFallback(candidate);
                return false;
            }

            fallback.LinkToSceneTraps();
            candidate.SetActive(false);
            triggerer.trapManager = fallback;
            if (!ReferenceEquals(triggerer.trapManager, fallback))
            {
                triggerer.trapManager = null;
                DestroyIncompleteFallback(candidate);
                return false;
            }

            _privateStartupFallbackManager = fallback;
            return true;
        }
        catch (Exception)
        {
            if (triggerer != null
                && fallback != null
                && ReferenceEquals(triggerer.trapManager, fallback))
            {
                triggerer.trapManager = null;
            }

            _privateStartupFallbackManager = null;
            DestroyIncompleteFallback(candidate);
            return false;
        }
    }

    /// <inheritdoc/>
    /// <remarks>
    /// Reads only the animator already cached by Entity.Awake and the injector cached by the
    /// authentic Chime. EnemyAnimatorInyector.Start assigns that owner's Animator to the injector
    /// used by the behaviour, so the probe reads whether the injector is enabled and whether its
    /// path would become active when this clone's root is enabled. It checks the injector's
    /// serialized OwnerEntity still names this Chime as well. It never writes a
    /// parameter/trigger, evaluates a transition, changes a controller, or creates another
    /// Animator. Layer names are enumerated using only indices below layerCount; GetLayerIndex is
    /// deliberately not called, so no "-1" is ever passed to a native query. State existence is
    /// checked only when layer zero is Base Layer. The cleanup behaviour lookup records only
    /// whether the authentic type is present on the Animator; it does not observe which state owns
    /// an instance or its engine-side enabled flag. Under the accepted trusted-authentic-asset
    /// assumption, T1's serialized evidence of the original prefab/controller (the enabled cleanup
    /// behaviour on Death) supplements that observable type-presence fact for the supported path.
    /// This is not direct runtime proof and cannot exclude a runtime-modified controller which
    /// preserves the observed shape while disabling or relocating the behaviour. That residual risk
    /// and native query behavior remain for separately authorized #217 runtime validation.
    /// An inactive, never-enabled Animator on the inert clone can report isInitialized=false and
    /// expose empty runtime tables. Those reads prove no missing capability; the adapter returns
    /// immediately with only the animator/injector/controller facts and lets the core defer the
    /// serialized shape to the authentic-asset trust anchor only for the exact native controller
    /// type. No initialization is forced. An initialized Animator is still fully inspected here.
    /// Fresh plain-data copies are returned for every preparation. The native semantics of these
    /// queries on a never-started clone remain Real-profile evidence, not net48 test coverage.
    /// </remarks>
    public ChimeAnimatorObservation? ObserveAnimator()
    {
        ChimeAnimatorObservation observation = new ChimeAnimatorObservation();
        Enemy enemy = _enemy;
        ChimeRinger? chime = enemy != null ? enemy as ChimeRinger : null;
        if (chime == null)
            return observation;

        // EnemyAnimatorInyector.Start assigns EntityAnimator from OwnerEntity.Animator, which
        // Entity.Awake populated from the child Animator. Probe that same owned reference only.
        Animator? animator = chime.Animator;
        if (animator == null)
            return observation;

        observation.AnimatorPresent = true;
        observation.AnimatorRunnable = animator.enabled
            && WouldBeActiveUnderReusedRoot(animator.transform, chime.transform);
        ChimeRingerAnimatorInyector? injector = chime.AnimatorInyector;
        observation.InjectorPresent = injector != null;
        if (injector != null)
        {
            observation.InjectorOwnerLinked = IsInyectorOwnedBy(injector, chime);
            observation.InjectorEnabled = injector.enabled;
            observation.InjectorReachableAfterRootEnabled =
                WouldBeActiveUnderReusedRoot(injector.transform, chime.transform);
        }
        if (!observation.AnimatorRunnable)
            return observation;

        RuntimeAnimatorController? controller = animator.runtimeAnimatorController;
        if (controller == null)
            return observation;
        observation.ControllerPresent = true;
        observation.AnimatorInitialized = animator.isInitialized;
        observation.ControllerIsNativeRuntimeController =
            controller.GetType() == typeof(RuntimeAnimatorController);
        if (!observation.AnimatorInitialized)
            return observation;

        int layerCount = animator.layerCount;
        string?[] layers = new string?[layerCount > 0 ? layerCount : 0];
        for (int i = 0; i < layerCount; i++)
        {
            string layerName = animator.GetLayerName(i) ?? string.Empty;
            layers[i] = layerName;
        }

        observation.Layers = layers;
        int baseLayerIndex = layers.Length > 0
            && string.Equals(
                layers[0],
                ChimeRingerAnimationProfile.BaseLayer,
                StringComparison.Ordinal)
            ? 0
            : -1;

        AnimatorControllerParameter[] parameters = animator.parameters;
        int parameterCount = parameters != null ? parameters.Length : 0;
        ChimeAnimatorParameterObservation?[] parameterCopies =
            new ChimeAnimatorParameterObservation?[parameterCount];
        for (int i = 0; i < parameterCount; i++)
        {
            AnimatorControllerParameter parameter = parameters![i];
            if (parameter == null)
                continue;
            parameterCopies[i] = new ChimeAnimatorParameterObservation
            {
                Name = parameter.name,
                Kind = ParameterKind(parameter.type),
            };
        }

        observation.Parameters = parameterCopies;

        // State ids are meaningful only on a layer that actually exists. The core infers the
        // missing layer from this bounded-name snapshot; this adapter never mints or uses -1.
        if (baseLayerIndex < 0)
            return observation;

        string[] requiredStates = ChimeRingerAnimationProfile.RequiredStates;
        ChimeAnimatorStateObservation?[] states =
            new ChimeAnimatorStateObservation?[requiredStates.Length];
        for (int i = 0; i < requiredStates.Length; i++)
        {
            string stateName = requiredStates[i];
            bool exists = animator.HasState(
                    baseLayerIndex,
                    Animator.StringToHash(ChimeRingerAnimationProfile.BaseLayer + "." + stateName))
                || animator.HasState(
                    baseLayerIndex,
                    Animator.StringToHash(stateName));
            states[i] = new ChimeAnimatorStateObservation
            {
                Name = stateName,
                Exists = exists,
            };
        }

        observation.States = states;
        // Public type-presence observation only; no claim about runtime binding or enabled state.
        // The policy combines this with T1's static authentic-asset evidence as its trust anchor.
        observation.DeathBehaviourTypePresent =
            animator.GetBehaviour<ChimeRingerDeathBehaviour>() != null;
        return observation;
    }

    /// <inheritdoc/>
    /// <remarks>
    /// This is a read-only snapshot. In particular it does not evaluate
    /// <c>PoolManager.Instance</c>, because that getter caches its result; it reads the cached
    /// reference and otherwise performs only the same non-mutating scene lookup. Pool queues are
    /// peeked, never dequeued or reused. A failed reflection/lookup throws or reports an unusable
    /// facility; only the guard catches a probe failure and converts it to a bounded warning.
    /// </remarks>
    public ChimeTrapObservation ObserveTrapLinkage()
    {
        ChimeTrapObservation observation = new ChimeTrapObservation
        {
            ActiveScene = ActiveSceneName(),
        };
        Enemy enemy = _enemy;
        if (enemy == null)
            return observation;

        observation.OwnerAlive = true;
        ChimeRingerBehaviour? behaviour = ResolveBehaviour();
        GlobalTrapTriggerer? triggerer = behaviour != null ? behaviour.trapTriggerer : null;
        if (triggerer == null)
            return observation;

        observation.TriggererPresent = true;
        observation.TriggererEnabled = triggerer.enabled;
        observation.TriggererActiveInHierarchy = triggerer.gameObject.activeInHierarchy;
        observation.TriggererScene = SceneName(triggerer.gameObject);
        observation.TriggerId = triggerer.TriggerTrapID;

        TriggerTrapManager? manager = triggerer.trapManager;
        if (manager == null)
            return observation;

        observation.ManagerPresent = true;
        observation.ManagerEnabled = manager.enabled;
        observation.ManagerActiveInHierarchy = manager.gameObject.activeInHierarchy;
        observation.ManagerIsOwnerPrivateFallback = ReferenceEquals(manager, _privateStartupFallbackManager)
            && manager.gameObject.activeSelf == false
            && manager.transform.parent == enemy.transform;
        observation.ManagerScene = SceneName(manager.gameObject);

        List<TriggerBasedTrap>? traps = manager.traps;
        if (traps == null)
            return observation;

        observation.TrapListInitialized = true;
        ChimeTrapTargetObservation?[] targets = new ChimeTrapTargetObservation?[traps.Count];
        for (int i = 0; i < traps.Count; i++)
        {
            TriggerBasedTrap? trap = traps[i];
            if (trap == null)
                continue;

            ChimeTrapTargetObservation target = new ChimeTrapTargetObservation
            {
                TriggerId = trap.triggerID,
                IsUsable = trap.enabled && trap.gameObject.activeInHierarchy,
            };
            if (target.IsUsable
                && string.Equals(target.TriggerId, observation.TriggerId, StringComparison.Ordinal))
            {
                target.FacilitiesUsable = AreFacilitiesUsable(trap);
            }

            targets[i] = target;
        }

        observation.Traps = targets;
        return observation;
    }

    /// <inheritdoc/>
    public bool TryInstallGuard(ChimeTrapGuard guard)
    {
        ChimeRingerBehaviour? behaviour = ResolveBehaviour();
        if (behaviour == null || _enemy == null)
            return false;

        GameObject host = behaviour.gameObject;
        if (host.GetComponent<ChimeTrapGuardLease>() != null)
            return false;

        _guardHost = host;
        ChimeTrapGuardLease lease = host.AddComponent<ChimeTrapGuardLease>();
        if (lease == null)
            return false;

        lease.Guard = guard;
        return ReferenceEquals(lease.Guard, guard);
    }

    /// <inheritdoc/>
    public bool VerifyGuardInstalled(ChimeTrapGuard guard)
    {
        GameObject? host = _guardHost;
        if (host == null || !guard.IsActive)
            return false;

        ChimeTrapGuardLease? lease = host.GetComponent<ChimeTrapGuardLease>();
        return lease != null && ReferenceEquals(lease.Guard, guard);
    }

    /// <inheritdoc/>
    public void RollBackGuard(ChimeTrapGuard guard)
    {
        try
        {
            GameObject? host = _guardHost;
            if (host != null)
            {
                ChimeTrapGuardLease? lease = host.GetComponent<ChimeTrapGuardLease>();
                if (lease != null && ReferenceEquals(lease.Guard, guard))
                {
                    lease.Guard = null;
                    UnityEngine.Object.DestroyImmediate(lease);
                }
            }
        }
        finally
        {
            _guardHost = null;
            guard.Retire();
        }
    }

    /// <inheritdoc/>
    public void DeactivateOwner()
    {
        Enemy enemy = _enemy;
        if (enemy != null)
            enemy.gameObject.SetActive(false);
    }

    /// <inheritdoc/>
    /// <remarks>
    /// The clone is an inactive scene instance that has never run Start. Immediate destruction
    /// removes it and its lease before this method returns, so a deferred frame-end Destroy cannot
    /// leave a window in which another wake/re-enable could start it.
    /// </remarks>
    public void DestroyOwner()
    {
        Enemy enemy = _enemy;
        if (enemy != null)
            UnityEngine.Object.DestroyImmediate(enemy.gameObject);
    }

    private ChimeRingerBehaviour? ResolveBehaviour()
    {
        Enemy enemy = _enemy;
        ChimeRinger? chime = enemy != null ? enemy as ChimeRinger : null;
        if (chime == null)
            return null;
        if (chime.Behaviour != null)
            return chime.Behaviour;
        return chime.GetComponentInChildren<ChimeRingerBehaviour>(true);
    }

    private static void DestroyIncompleteFallback(GameObject? candidate)
    {
        try
        {
            if (candidate != null)
                UnityEngine.Object.DestroyImmediate(candidate);
        }
        catch (Exception)
        {
            // The clone is still never active and terminal cleanup also destroys its hierarchy.
            // Cleanup failure must not escape preparation or disguise the missing-manager result.
        }
    }

    private static string ActiveSceneName()
    {
        Scene scene = SceneManager.GetActiveScene();
        return scene.name ?? string.Empty;
    }

    private static string SceneName(GameObject gameObject)
    {
        string? name = gameObject.scene.name;
        return name ?? string.Empty;
    }

    private static ChimeAnimatorParameterKind ParameterKind(AnimatorControllerParameterType type)
    {
        switch (type)
        {
            case AnimatorControllerParameterType.Float: return ChimeAnimatorParameterKind.Float;
            case AnimatorControllerParameterType.Int: return ChimeAnimatorParameterKind.Int;
            case AnimatorControllerParameterType.Bool: return ChimeAnimatorParameterKind.Bool;
            case AnimatorControllerParameterType.Trigger: return ChimeAnimatorParameterKind.Trigger;
            default: return ChimeAnimatorParameterKind.Unknown;
        }
    }

    private static bool IsInyectorOwnedBy(ChimeRingerAnimatorInyector injector, ChimeRinger owner)
    {
        FieldInfo? ownerField = InjectorOwnerField;
        if (ownerField == null)
        {
            // A missing reflected contract is a probe failure, never evidence of a healthy link.
            throw new MissingFieldException(
                typeof(EnemyAnimatorInyector).FullName,
                "OwnerEntity");
        }

        return ReferenceEquals(ownerField.GetValue(injector) as ChimeRinger, owner);
    }

    /// <summary>
    /// Predicts the native immediate path's required facilities without activating anything. The
    /// checks follow TriggerBasedTrap.ActivateTrap / PoolManager.ReuseObject / ShockwaveArea.
    /// Runtime-only defects that these read-only probes cannot establish remain runtime evidence.
    /// </summary>
    private static bool AreFacilitiesUsable(TriggerBasedTrap trap)
    {
        Animator? trapAnimator = trap.animator;
        if (trapAnimator != null
            && (!trapAnimator.enabled
                || !trapAnimator.isActiveAndEnabled
                || trapAnimator.runtimeAnimatorController == null))
        {
            return false;
        }

        GameObject? prefab = trap.toInstantiate;
        if (prefab == null)
            return false;

        PoolManager? poolManager = EffectivePoolManager();
        if (poolManager == null)
            return false;

        Dictionary<int, Queue<PoolManager.ObjectInstance>>? pools =
            PoolDictionaryField?.GetValue(poolManager) as Dictionary<int, Queue<PoolManager.ObjectInstance>>;
        if (pools == null)
            return false;

        Queue<PoolManager.ObjectInstance>? pool;
        if (!pools.TryGetValue(prefab.GetInstanceID(), out pool) || pool == null || pool.Count == 0)
            return false;

        PoolManager.ObjectInstance? instance = pool.Peek();
        if (instance == null)
            return false;
        GameObject? pooled = instance.GameObject;
        if (pooled == null)
            return false;

        ShockwaveArea? area = pooled.GetComponent<ShockwaveArea>();
        // The pooled root is deliberately inactive while queued. ObjectInstance.Reuse enables
        // it before ShockwaveArea.OnObjectReuse runs, so only the serialized enabled flag is
        // meaningful here; requiring activeSelf would reject every normally pooled effect.
        if (area == null || !area.enabled)
            return false;
        GameObject? damageArea = area.damageArea;
        if (damageArea == null || damageArea.transform == null)
            return false;

        // The pooled root is currently disabled but becomes active inside ObjectInstance.Reuse
        // before OnObjectReuse runs. That enables only the root: every strict ancestor (including
        // the native prefab pool container), every descendant on the animator's path, and the
        // animator's enabled/controller state must already be usable.
        Animator[] animators = pooled.GetComponentsInChildren<Animator>(true);
        for (int i = 0; i < animators.Length; i++)
        {
            Animator animator = animators[i];
            if (animator == null || !WouldBeActiveUnderReusedRoot(animator.transform, pooled.transform))
                continue;

            // This is the first Animator that native GetComponentInChildren<Animator>() can
            // select after the root is enabled. A later, healthier sibling is irrelevant because
            // ShockwaveArea uses this first component for SetTrigger.
            return animator.enabled && animator.runtimeAnimatorController != null;
        }

        return false;
    }

    private static PoolManager? EffectivePoolManager()
    {
        if (PoolManagerInstanceField == null)
            return null;

        PoolManager? cached = PoolManagerInstanceField.GetValue(null) as PoolManager;
        if (cached != null)
        {
            // The native getter returns a live cached reference even when disabled. Such a
            // provider cannot be relied on to make its pooled effects active, so it is reported
            // as unusable rather than replaced or repaired.
            return cached.enabled && cached.gameObject.activeInHierarchy ? cached : null;
        }

        // Instance was null: its getter would search, not cache here. This lookup has the same
        // non-mutating read semantics and never assigns the private cache.
        PoolManager? found = UnityEngine.Object.FindObjectOfType<PoolManager>();
        return found != null && found.enabled && found.gameObject.activeInHierarchy ? found : null;
    }

    private static bool WouldBeActiveUnderReusedRoot(Transform componentTransform, Transform pooledRoot)
    {
        List<bool> componentToRootExclusive = new List<bool>();
        Transform? current = componentTransform;
        while (current != null && !ReferenceEquals(current, pooledRoot))
        {
            componentToRootExclusive.Add(current.gameObject.activeSelf);
            current = current.parent;
        }

        if (current == null)
            return false;

        List<bool> rootStrictAncestors = new List<bool>();
        for (Transform? ancestor = pooledRoot.parent; ancestor != null; ancestor = ancestor.parent)
            rootStrictAncestors.Add(ancestor.gameObject.activeSelf);

        return ChimePoolReusePolicy.IsEligibleAfterReusedRootEnabled(
            componentToRootExclusive.ToArray(),
            rootStrictAncestors.ToArray());
    }
}

/// <summary>
/// Inert per-owned-clone lease installed while the clone is inactive. The Harmony prefix only
/// consults it on the exact ChimeRingerBehaviour instance; no static guard registry is used.
/// </summary>
internal sealed class ChimeTrapGuardLease : MonoBehaviour
{
    /// <summary>Gets or sets the guard owned by this clone, or null after rollback.</summary>
    internal ChimeTrapGuard? Guard { get; set; }

    private void OnDestroy()
    {
        // Owner destruction is the end of this lease. Retire before clearing so a stale guard
        // reference cannot permit dispatch even if some other code retained it.
        ChimeTrapGuard? guard = Guard;
        Guard = null;
        if (guard != null)
            guard.Retire();
    }
}

/// <summary>
/// Chime-local prefix on the method that owns the serialized triggerer. Returning false skips
/// only this instance's original TriggerAllTraps body. Returning true runs the untouched original
/// exactly once, with its original dispatch arguments/order and caller-owned call audio after it.
/// </summary>
[HarmonyPatch(typeof(ChimeRingerBehaviour), "TriggerAllTraps")]
internal static class ChimeRinger_TriggerAllTraps_TrapGuardPatch
{
    [HarmonyPrefix]
    private static bool Prefix(ChimeRingerBehaviour __instance)
    {
        if (__instance == null)
            return true;

        ChimeTrapGuardLease lease = __instance.GetComponent<ChimeTrapGuardLease>();
        if (lease == null)
            return true;

        ChimeTrapGuard? guard = lease.Guard;
        return guard != null && guard.IsActive && guard.ShouldDispatch();
    }
}
