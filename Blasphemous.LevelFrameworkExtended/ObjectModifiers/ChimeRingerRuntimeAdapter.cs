#nullable enable
using Blasphemous.LevelFrameworkExtended.Components;
using Blasphemous.ModdingAPI;
using Framework.Managers;
using Gameplay.GameControllers.Enemies.ChimeRinger;
using Gameplay.GameControllers.Enemies.ChimeRinger.AI;
using Gameplay.GameControllers.Entities;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Reflection;
using Tools.Level.Actionables;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers;

/// <summary>
/// Formats the core's structured decisions for the existing mod log. No game exception text or
/// Unity log is captured, rewritten, or forwarded through this sink.
/// </summary>
internal sealed class ChimeModLogSink : IChimeDiagnosticSink
{
    /// <inheritdoc/>
    public void Report(ChimeDiagnostic diagnostic)
    {
        if (diagnostic.Severity == ChimeDiagnosticSeverity.Error)
        {
            ModLog.Error(
                $"[{diagnostic.TypeId}] mode={diagnostic.Mode} edit='{diagnostic.Identity}' " +
                $"scene='{diagnostic.ActiveScene}' failure={diagnostic.Category}; " +
                "activation was denied; terminal cleanup was attempted.");
            return;
        }

        string repetitions = diagnostic.IsRepeatSummary
            ? $" repeated={diagnostic.Count} (further bells in this state are counted silently)"
            : string.Empty;
        ModLog.Warn(
            $"[{diagnostic.TypeId}] mode={diagnostic.Mode} edit='{diagnostic.Identity}' " +
            $"scene='{diagnostic.ActiveScene}' linkage={diagnostic.Category} " +
            $"providerReadiness={diagnostic.ProviderState}{repetitions}; " +
            "only this Chime's trap dispatch was skipped.");
    }
}

/// <summary>
/// Thin Unity-facing side of the Chime policy. It reads the native Chime, trap provider and pool
/// facts, owns one inert lease component per successfully prepared clone, and applies the core's
/// generic cleanup commands. It never calls the provider's dispatch or repairs/link/replaces it.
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

    private readonly Enemy _enemy;
    private readonly ChimeModLogSink _sink = new ChimeModLogSink();
    private GameObject? _guardHost;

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
