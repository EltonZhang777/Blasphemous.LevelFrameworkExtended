# Issue #215 — Chime Ringer trap-linkage protection

Date: 2026-12-26. Worker: `worker-215`. Worktree:
`C:\Users\28090\Documents\GitHub\Blasphemous.LevelFrameworkExtended\.wt\issue-213-slot-1`,
branch `issue-215-chime-ringer-trap-guard`, starting HEAD
`e04b522ac9cd5d4490a9a2892c4b95ca31122fc2`. The implementation is left uncommitted for
coordinator review; this worker did not stage, commit, push, or write to GitHub.

## Status and claim boundary

- **Runtime amendment and explicit specification approval:** the real-profile diagnosis added a
  bounded startup-reference preparation. Final-review round 1 found that the frozen #215 and
  #213 requirements did not authorize it. On 2027-01-01 the user explicitly approved remediation
  specification #229, which authorizes only the owner-scoped startup trap-manager fallback and
  preserves the bell-time guard and the prohibitions on repairing or replacing existing
  providers and on synthesizing a global provider. The original decision text below records
  the first implementation and review accurately; statements that no manager reference is ever
  written or that a provider is never created are superseded only for this approved fallback.
  See
  [`issue-217-real-profile-chime-runtime.md`](issue-217-real-profile-chime-runtime.md). Bell-time
  protection and the prohibition on repairing/relinking/replacing an existing live provider are
  unchanged. The real-profile automated counts and pending manual boundary are recorded there.
- **Implementation and automated evidence: complete for #215's approved scope; both Standards
  major findings confirmed fixed on re-review, and its one remaining minor diagnostic-wording
  finding is corrected and awaiting final review.** The initial independent review recorded
  Spec axis PASS/0 findings and Standards axis CHANGES REQUESTED for incomplete pooled-root
  ancestor checks and non-isolated terminal cleanup stages. Both fixes, their regression
  tests, the refreshed gates, and the narrow wording correction are recorded below. Standards
  re-review confirmed both major fixes. Its sole minor noted that the native Error text
  claimed the clone was never activated and had been deactivated/destroyed, although cleanup
  stages can throw and the already-active terminal classification cannot prove that history.
  The sink now states only `activation was denied; terminal cleanup was attempted.` No
  decision, cleanup ordering, or scope changed in that follow-up. The policy core, opt-in
  activation contract, authentic-Chime registration, thin native adapter, and recording-port
  tests remain the same bounded design.
- **Runtime acceptance: PARTIAL / pending #217.** No game process, Modding/Real profile,
  deployment, manual session, or Computer Use was used. The native adapter and Harmony prefix
  compile in the Release build but are **not executed by the net48 xUnit tests**. Do not read a
  green test run as proof of native startup, animation, trap damage, or cleanup callbacks.
- **#216 is not implemented here.** There is no Chime animator/controller/layer/state capability
  profile and no animation-limited combat mode. The trap adapter's read-only checks of a pooled
  effect's `Animator` are trap facilities checks, not a Chime animation capability feature.
- **This ticket implements the #215 trap-protection terminal path, not an animation terminal
  path.** CR-06-A is used before activation when the authentic Chime's live triggerer/cached
  manager needed by its own `OnStart` is absent/unreadable, when the supplied placement is not
  the expected inactive authentic clone, or when the per-clone guard cannot be installed and
  verified. A live initialized provider with missing trap facilities is instead a guarded
  combat activation; only its bell trap dispatch is suppressed.

## Authority, identity, and scope

Live GitHub #213 (revised, including the 2026-12-25 Amendment), #214, and #215 were read
read-only before design. The snapshot in `%TEMP%\issue-213-live-20261226.md:114–141` is binding:

- `enemy-brassRinger` is the **only** canonical public id for the authentic `ChimeRinger`
  (`BRASS_RINGER`, donor GUID `f1adfc437a0891d49905c359bd4c0fc8`, D03Z02S01 donor). The
  original #215 wording `enemy-chimeRinger` is read as `enemy-brassRinger`.
- `enemy-chimeRinger` is retired. The live #215 snapshot still contains that old wording; it is
  not an instruction to resurrect the id.
- EV14 `CauldronNun` is `enemy-cauldronNun` and receives neither a guard nor a terminal skip.
- #219's corrected registration is already present in the starting HEAD. This worker changed
  only which modifier the existing `enemy-brassRinger` entry receives; it did not touch donor
  identity, other creators, assets, frozen fixtures, historical verdicts, profiles, or tooling.

The earlier registration investigation in
`docs/implementation-records/issue-214-chime-ringer-seams.md` is source research, not the
current registration. Its T1 call-chain evidence remains controlling where the Amendment
redirects it to the authentic Chime.

## Read-only source facts

The decompiled game root used for these citations (`SRC`) is
`C:\Users\28090\Desktop\Games\Documents\渎神\渎神1\渎神 源码解包 仅Assembly-CSharp\Assembly-CSharp`.
These are static source facts, not observations from a running game. The #214 report records
the prior T1 research and unresolved runtime limits; it was not re-performed as a runtime test.

### Startup: why the activation decision is narrower than the bell predicate

| Source fact | Consequence for #215 |
| --- | --- |
| `SRC\Gameplay\GameControllers\Enemies\ChimeRinger\AI\ChimeRingerBehaviour.cs:18–24`: `OnStart` calls `base.OnStart()`, stores the entity, then reads `this.trapTriggerer.trapManager.GetSceneTrapLapse()` at line 22 and `...GetFirstTrapLapse()` at line 23. There is no null/enabled guard. | Without a live triggerer and its live manager, native `OnStart` can fault before any bell exists. A bell prefix cannot make that placement a normal combatant. No catch is authorized. The original no-provider-synthesis boundary was later amended only for the owner-private startup fallback described in the runtime record above. |
| `SRC\Tools\Level\Actionables\TriggerTrapManager.cs:19–28`: both getters only return serialized `loopTrapLapse` / `firstTrapLapse`. `OnStart` does not enumerate traps or use a pooled effect. | A live cached manager is the startup prerequisite proven by source. A disabled/inactive/wrong-scene manager, an uninitialized `traps` list, or missing matching facilities does not block these two direct C# property-return calls. The timer can initialize; a later bell is the point at which trap dispatch must be policed. |
| `SRC\Gameplay\GameControllers\Enemies\ChimeRinger\ChimeRinger.cs:22,45–53`: `Behaviour` is resolved once in `OnAwake` via `GetComponentInChildren<ChimeRingerBehaviour>()`; lines 56–61 are the Chime's own `OnStart`. | Pre-activation preparation runs before native activation/`OnStart`. The guard targets the actual authentic Chime behaviour of this clone, not a global provider. |

Accordingly `ChimeRingerPolicy.PrepareActivation` requires a live owned clone, still inactive,
with a live `ChimeRingerBehaviour` and a live non-null `trapManager` reference. This is only the
startup decision. It deliberately does **not** require provider enabled state, list
initialization, scene equality, or facilities. Those are evaluated at every bell, and an absent
manager there is also guarded if it disappears after activation.

### Bell event and the narrow interception point

- `SRC\Gameplay\GameControllers\Enemies\ChimeRinger\AI\ChimeRingerBehaviour.cs:27–40,63–66`:
  the timer calls `RingTheBell`, which asks the animator injector to trigger `CAST`.
- `SRC\Gameplay\GameControllers\Enemies\ChimeRinger\Animator\ChimeRingerAnimatorInyector.cs:48–57`:
  the animation event calls `chimeRinger.Behaviour.TriggerAllTraps()` at line 55 and
  `chimeRinger.Audio.PlayCall()` at line 56. Audio belongs to the caller **after** dispatch.
- `SRC\Gameplay\GameControllers\Enemies\ChimeRinger\AI\ChimeRingerBehaviour.cs:69–72`:
  `TriggerAllTraps()` has exactly one statement,
  `this.trapTriggerer.TriggerAllTrapsInTheScene();`. Line 101 declares the serialized
  `GlobalTrapTriggerer trapTriggerer`.
- `SRC\Tools\Level\Actionables\GlobalTrapTriggerer.cs:10–28`: `Awake` only looks up a manager
  when the field is null; `TriggerAllTrapsInTheScene` directly calls
  `this.trapManager.Trigger(this.TriggerTrapID)` with no guard. The default id is `"SHOCK"`.
  This is the missing instance on the original path, and it is not replaced or called by a
  suppressing guard.
- `SRC\Tools\Level\Actionables\TriggerTrapManager.cs:31–41`: `Trigger(id)` runs
  `this.traps.FindAll(x => x.triggerID == id)` and calls `Use()` on every match. A null list or
  null entry faults even while evaluating the filter. An initialized empty list or no exact-id
  match is a harmless no-op. Disabled traps in the list are not skipped by this method.
- `SRC\Tools\Level\Actionables\TriggerBasedTrap.cs:28–31,34–57,60–76`: `Use` reaches `OnUsed`;
  zero `maxDelay` activates inline, otherwise stock schedules a delayed coroutine. `ActivateTrap`
  reuses the pooled `toInstantiate`, expects a `ShockwaveArea`, optionally triggers a separate
  trap animator, and continues with damage/cooldown/event code. Arbitrary damage victims are not
  required for this call to run.
- `SRC\Tools\Level\Actionables\TriggerTrapManagerAutogenerator.cs:11–24`: only when no manager
  exists, its one-time `Start` creates one and calls `LinkToSceneTraps`. An existing manager is
  not relinked. `TriggerTrapManager.cs:13–16` replaces `traps` with a fresh
  `FindObjectsOfType<TriggerBasedTrap>()` only when that method is invoked.

`ChimeRingerBehaviour.TriggerAllTraps` is therefore the narrow Chime-owned boundary. A prefix
here suppresses only that one original method body for one leased owned instance. It is before
`PlayCall`, so skipping the trap call leaves the caller free to play its normal call audio.
Patching `RingAnimationEvent` would suppress audio; patching the generic triggerer/provider
would affect vanilla or unrelated traps. Neither is done.

The predicate uses the actual triggerer id with ordinal comparison and inspects only matching
traps' enabled/active/facility state. A null entry is rejected conservatively because stock's
filter dereferences every entry. Disabled/inactive matching traps are treated as unavailable
even though stock would still call `Use`; this is deliberate protective suppression, not a claim
that stock already had such a check. Non-matching traps' facilities are irrelevant, and a truly
empty/no-match initialized list remains a supported no-op original call.

### Pooled trap facilities inspected without mutation

`SRC\Framework\Managers\PoolManager.cs:13–23,26–55,58–80,86–124` shows the stock path:
`Instance` lazily finds and caches a manager; `ReuseObject` takes the queued `ObjectInstance`,
then `ObjectInstance.Reuse` enables its root, positions it, and calls cached `PoolObject`
instances. A queued pooled root is normally **inactive** (constructor line 90).
`SRC\Tools\Level\Actionables\ShockwaveArea.cs:20–27,47–51,88,112,115` shows
`OnObjectReuse` using `damageArea.transform` and `GetComponentInChildren<Animator>()`, then
`Activate` using `_animator.SetTrigger("ACTIVATE")`.

Before permitting a bell, the adapter reads current native references only. For a matching
usable trap it checks:

1. optional `trap.animator`, when present, is enabled, active and has a controller;
2. `toInstantiate` is live; there is an effective enabled, active `PoolManager`; its private
   pool dictionary has this prefab's instance id with a non-null, non-empty queue, whose
   `Peek()` is a live pooled root;
3. the pooled root has an enabled `ShockwaveArea`, a live `damageArea` transform, and its first
   Animator eligible after stock enables the root has `enabled` and a
   `runtimeAnimatorController`. The queued root itself being inactive is normal: reuse enables
   that root, so its previous `activeSelf` is deliberately not an input. Every other GameObject
   on the animator's path up to but excluding the pooled root (the component's own GameObject
   and intermediate descendants), and **every strict ancestor of the pooled root**, must have
   `activeSelf == true`. The strict-ancestor walk starts at the pooled root's immediate parent
   and continues outward. It therefore includes the native `prefab.name + " pool"` container
   and any higher parent that could keep the reused root inactive. A root animator has an empty
   component-to-root path but is still rejected when any strict ancestor is disabled. Existing
   `EffectivePoolManager` checks still require an enabled, active-in-hierarchy pool manager.

`ChimeRingerPolicyCore.cs:230–265` contains the Unity-free `ChimePoolReusePolicy`: its only
rule rejects a null path fact or any false `activeSelf` in the component-to-root-exclusive path
or the pooled root's strict-ancestor path. The adapter's `WouldBeActiveUnderReusedRoot` at
`ChimeRingerRuntimeAdapter.cs:371–391` verifies that the animator is under this pooled root,
collects those two actual paths, and calls the pure rule at lines 388–390; line 339 applies
that eligibility check to each discovered Animator. The root's old state is structurally
absent from both arrays because reuse enables it. This fail-closed rule covers both root and
descendant animators.

It peeks, never dequeues, and never calls stock `Instance`, `CreatePool`, `ReuseObject`, or
`OnObjectReuse`. It reads the private `_instance` cache by reflection so it can avoid the
stock getter's assignment; when that cache is null it only performs a non-assigning lookup.
A disabled/inactive cached pool manager is reported unavailable. These are read-only,
conservative prerequisites, not a guarantee that arbitrary trap effects or Unity object
lifetimes cannot fail later.

## Implementation

| File | Change and reason |
| --- | --- |
| `Blasphemous.LevelFrameworkExtended/Components/EnemyActivationPlan.cs:5–55` | Adds the opt-in result consumed by the existing shared boundary: default singleton `Activate`, `TerminalSkip(Action ensureCleanedUp)`, and no-op default/idempotent `EnsureCleanedUp`. It contains no Chime, trap, or animation knowledge. |
| `Blasphemous.LevelFrameworkExtended/Components/EnemySpawnObjects.cs:66` | Replaces only the canonical `enemy-brassRinger` generic modifier with `ChimeRingerSpawnModifier("Brass Ringer", 0.10f)`; id, donor, label, and lift stay unchanged. Line 67 `enemy-cauldronNun` and every other entry stay generic. |
| `Blasphemous.LevelFrameworkExtended/Components/ChimeRingerSpawnModifier.cs:11–27` | Creator-specific subclass overrides `ConfigureMarker` only. It captures the edit id and assigns `marker.PrepareActivation`; it does not replace or write `OnEnemyReady`. |
| `Blasphemous.LevelFrameworkExtended/Components/EnemySpawnObjects.cs:136–165,182–255` | Adds optional `PrepareActivation` to the marker. Existing frame delay, position/lift, `OnEnemyReady`, `SetActive(true)`, `WakeLateSpawn`, and activator destruction remain in the same order for the default path. A non-activating plan runs generic cleanup, nulls both callbacks and destroys this creator's marker in `finally`, then continues without enabling or waking. |
| `Blasphemous.LevelFrameworkExtended/ObjectModifiers/ChimeRingerPolicyCore.cs:9–228` | One Unity-free, warning-as-error-clean policy core's immutable structured observations/diagnostics, ports, and sink abstraction. No Unity, Harmony, or game type is referenced. |
| `Blasphemous.LevelFrameworkExtended/ObjectModifiers/ChimeRingerPolicyCore.cs:230–265` | Pure `ChimePoolReusePolicy.IsEligibleAfterReusedRootEnabled`: fail-closed hierarchy eligibility for the component path and strict pooled-root ancestors; the queued root's pre-reuse state is excluded. |
| `Blasphemous.LevelFrameworkExtended/ObjectModifiers/ChimeRingerPolicyCore.cs:272–389` | Per-clone `ChimeTrapGuard`: fresh observations, total dispatch decision, warning dedup/summary, and permanent retirement. |
| `Blasphemous.LevelFrameworkExtended/ObjectModifiers/ChimeRingerPolicyCore.cs:396–626` | `TypeId = "enemy-brassRinger"`; pure total linkage predicate; `PrepareActivation` decides activation vs terminal, installs/verifies protection, and delegates every terminal outcome to the shared exception-isolated, exactly-once `TerminalPlan` cleanup (lines 565–626). |
| `Blasphemous.LevelFrameworkExtended/ObjectModifiers/ChimeRingerRuntimeAdapter.cs` | Thin Unity/Harmony side: `ModLog` formatting, fresh native observations, pool probes including rooted strict-ancestor evaluation, per-clone inert `ChimeTrapGuardLease`, install/verify/rollback, terminal deactivate/destroy commands, and the instance-filtered prefix. The original implementation never repaired or dispatched a provider. The current adapter additionally performs only the private startup-manager preparation in the runtime amendment; it still does not dispatch or repair an existing live provider. |
| `Blasphemous.LevelFrameworkExtended.Tests/ChimeRingerPolicyTests.cs:13–1063` | 46 executed xUnit cases through the single production core entry points with recording fake ports, including pure pool-eligibility and failure-injected terminal cleanup cases. No new harness, fixture, Test Mod, Unity execution, or adapter test claim. |

### Generic and Chime responsibilities

For this authentic placement the marker has only `PrepareActivation`; `OnEnemyReady` remains
available to the pre-existing users. `EnemySpawnActivator.Start` already has the inactive
`point.SpawnedEnemy` after native `CreateEnemy`; it positions it and invokes
`OnEnemyReady`, then asks the optional plan callback. On `Activate` it performs the original
single `SetActive(true)` and `WakeLateSpawn`. With no callback it uses the singleton default,
so generic enemies and other creators do not enter any Chime policy or cleanup code.
`MeltedLadySpawnModifier` and the generic `EnemySpawnModifier` were not changed.

The Chime core owns observation, category/state decisions, diagnostics, install/verify choice,
rollback/retirement, and the idempotent terminal work. The shared activator owns only whether
to enable/wake or honour the terminal result and remove its own marker/callbacks. The generic
file contains no animator-, trap-, provider-, or Chime-type reference.

`PrepareActivation` calls `ObserveStartup` before any install. The classified terminal cases
are dead/missing owner, non-Chime placement, already-active placement, missing live triggerer,
missing live manager, or an unreadable/throwing startup observation. They install nothing.
They run the shared terminal cleanup: deactivate (idempotently forcing inactive), destroy, then
attempt one structured error. `EnemyActivationPlan.EnsureCleanedUp` is safe to call again: the
core closure has a `cleaned` guard, so the generic call after `PrepareActivation` returns is a
no-op.

For a successful live-manager check, a new guard is created. The adapter resolves the owned
Chime behaviour, refuses a second lease, adds one `ChimeTrapGuardLease` to that behaviour's
object, assigns this guard, and verifies the same live lease/guard. Only `install`, `verify`
succeeding allows normal activation. On either failure, including a thrown `AddComponent`,
verification exception, or false result, core cleanup requests rollback, then retires the
guard, deactivates, destroys and attempts one error. The real rollback clears its assignment first,
destroy-immediately removes only its own matching lease, clears its host, and retires. A
pre-existing other lease is not removed as if it were this attempt. Rollback never activates.

#### Exception-isolated terminal cleanup (review remediation)

Every terminal path goes through `ChimeRingerPolicy.TerminalPlan` at
`ChimeRingerPolicyCore.cs:572–609`. Its `cleaned` flag is set before the first stage, making one
whole attempt idempotent: the immediate call and the generic `EnsureCleanedUp` handshake never
repeat any stage, including a stage that threw. When a guard exists, rollback and `Retire` are
requested before deactivation. Deactivation, destruction, and the single Error report follow.
Each external stage is independently invoked through `TryTerminalStage` at lines 615–626;
retirement is isolated too. Thus a rollback, deactivate, destroy, or report exception cannot
skip the later stages. In particular, a throwing rollback still reaches retirement,
deactivation, destruction and report; a throwing destroy still reaches report. No such
exception escapes `PrepareActivation`: it still returns a `TerminalSkip` plan, so the generic
activator can take its terminal branch and run its own `finally`.

The deliberate containment policy is **best-effort physical cleanup with one primary
diagnostic**, not retry. Cleanup exceptions are not logged as extra Errors, do not replace the
original classified failure category, and do not emit a second report. The Error report itself
is attempted once inside the same isolation; a recording sink that records the Error and then
throws still leaves one recorded Error, and `PrepareActivation` returns normally. If a native
implementation threw before delivering its log, the core cannot guarantee delivery or retry it
without violating the one-attempt contract. Likewise a thrown native deactivate/destroy is an
attempt that did not complete; policy guarantees every remaining attempt and no escape, not
that Unity performed a failed native operation. These caveats require #217 runtime evidence.
This isolation applies only to terminal cleanup. The guard's capability probe isolation and
the original dispatch exception boundary are unchanged.

The lease is per owned clone; there is no static guard dictionary. Its inert `OnDestroy` takes
the guard, clears the property, and permanently retires it. Thus normal owner destruction or
scene reload ends that lease; an old guard cannot dispatch after retirement. A later respawn
is a new clone/lease/guard and does not reuse the retired one. The adapter uses
`DestroyImmediate` for the still-inactive terminal clone so no frame-end window remains for a
different wake/re-enable to start it. No `Start`, `OnEnable` wake, animation call, or original
dispatch is issued by policy or adapter during terminal cleanup.

### Event-time prefix and exception boundary

`ChimeRinger_TriggerAllTraps_TrapGuardPatch` at adapter lines 414–434 is attributed to the
exact `ChimeRingerBehaviour.TriggerAllTraps` method. Its prefix returns `true` when there is no
instance lease (vanilla, other enemies and other callers are untouched), or when the leased
guard is active and its fresh predicate allows dispatch. Return `true` lets Harmony run the
untouched original once. Return `false` skips only this original method body; the guard never
invokes a substitute or calls a missing triggerer. It carries no try/catch around the original.

`ChimeTrapGuard.ShouldDispatch` catches only a defect from its own capability probe and turns
that observation into `ObservationUnavailable/Unknown`. It does not wrap original dispatch.
The supported-path test intentionally throws a `NullReferenceException` after the predicate
allows the call and verifies the same instance escapes to the caller without diagnostics.
No Unity log is intercepted, filtered, rephrased, or forwarded. `ModLog.Warn`/`Error` are
separate policy reports.

## Trap-case behaviour and automated evidence

All line references in this section are to
`Blasphemous.LevelFrameworkExtended.Tests/ChimeRingerPolicyTests.cs`; the executed total and
TRX counters are reported in the gate section. “Warn” and “quiet” below are structured core
results formatted by the thin sink in the native build; these tests do not execute that sink.

| Required case | Policy decision and observable behaviour | Recording-port coverage |
| --- | --- | --- |
| Supported linkage | Fresh usable snapshot permits original once per bell; caller audio follows; no warning; guard installed and verified before activation. | Lines 17–57 (ordering/quiet, three bells and three fresh observations); 78–99 (initialized empty or non-matching list is harmless original no-op). |
| Unrelated original defect | A supported predicate does not catch/produce a blanket degradation for a thrown original `NullReferenceException`. | Lines 59–76. |
| Missing instance | Event-time missing triggerer or manager warns `MissingTriggerer`/`MissingManager`, skips dispatch and still allows caller audio. Missing manager at startup invokes the bounded preparation; failed or unconfirmed preparation is still terminal before activation. | Original event-time theory and startup cases are recorded in the historical gate below. The amended preparation, fresh reobservation and negative cases are in the runtime record; the recording-port line references below shifted accordingly. |
| Missing/unusable target or facilities | Every exact-id matching trap is inspected. Unusable matching target or missing facility warns its own category and suppresses the **whole** dispatch, avoiding partial native `Use` loop; non-matching defects do not block. Null entry is unavailable because stock filter would fault. | Lines 101–151 (mixed targets, whole suppression, null entry vs facility category). Facilities remain distinct from target and readiness states. |
| Uninitialized or disabled provider | Event-time disabled/inactive triggerer or manager and uninitialized list are classified, skipped, and warned. A still-live manager at startup permits guarded activation even if disabled/uninitialized, because its getters can initialize stock timer; first bell then warns/skips. | Theory lines 153–192 (disabled/inactive triggerer and manager, uninitialized row); activation lines 410–431. |
| Wrong scene scope | Triggerer and manager scene names must both be non-empty and ordinal-equal to the active scene; otherwise `WrongSceneScope/WrongScene`. A missing/unknown manager scene also fails closed. Active scene is in the warning. | Theory lines 160–162, assertions lines 182–190. Adapter supplies native `Scene.name` values at runtime; not exercised here. |
| Total/read-only observation | Null or throwing observation is `ObservationUnavailable/Unknown`, not an exception escaping suppression and not a per-bell throw. Real pool probe reads only and never mutates queues/provider. | Lines 194–214. Native read-only reflection/probes require #217 runtime review. |
| Late readiness | Missing capability at earlier bells counts/warns and keeps suppressing; when fresh snapshot becomes usable, original runs; later loss warns again on first new degraded event. No permanent positive or negative cache. | Lines 216–242 (missing manager then present then missing; four observations for four bells). This needs the native graph to actually change; stock limitations are below. |
| Positive→negative disable/removal | With no cache, disabling the manager or a previously usable target is observed at the next bell and suppresses/warns. Provider removal after readiness is covered by the late-readiness negative step. | Lines 244–269 (manager enabled → disabled → enabled → disabled); 357–381 (a usable target becomes unusable for one Chime). |
| Negative→positive recovery | Re-enabling the same provider, restoring facilities, or growing the current list with a now-usable target is seen on a later fresh observation and permits original again. | Lines 216–242, 244–269, 271–292. |
| Additive/streaming changes | Current list is copied/read every bell. Growth adding another matching trap with unusable facilities suppresses the entire call; readying that target recovers without a sticky state. | Lines 271–292. Actual old managers not relinked by stock remain a native limit below; no claim to discover unseen traps. |
| Repeated bells / bounded diagnostics | First unavailable bell warns count 1; second in same instance/category/state emits one repeat summary count 2; further bells are counted silently. 200 suppressed bells still produce only two warnings and 200 untouched caller-audio actions. | Lines 294–321; category/readiness transitions lines 323–354. |
| Multiple Chimes sharing one provider | Every owned instance has its own guard and diagnostic run. All supported bells dispatch independently and quietly; a fault seen for one does not suppress or consume the other's warning budget. Fresh native reads see shared provider changes on each instance's next bell. | Lines 356–381 (two guards not same; one degraded remains two warnings; other still dispatches quiet). |
| Reload/respawn and owner scope | Retirement is permanent for the old guard, emits no suppression warning on a retired guard, and does not affect a new respawn's fresh guard. Adapter lease is on that owner and retires on owner destruction. | Lines 383–408. Native scene reload/engine callbacks remain runtime evidence. |
| No duplicate or surviving guard | Second preparation of the same already-leased owner fails install, rolls back/retires the new attempt, leaves only the original registration object (retired on destroy), and never activates twice. Owner destruction retires old lease. | Lines 751–775; earlier terminal failure cases lines 464–498. |
| Pooled root's strict ancestors | The queued root may be inactive because reuse enables it; its strict ancestors (starting with native pool container) and component-to-root-exclusive descendants may not. A disabled ancestor makes root or descendant Animator ineligible; missing path facts fail closed. | Pure production rule exercised at lines 571–613. Native hierarchy traversal/reflection itself is not executed here and remains a #217 runtime check. |
| Terminal cleanup stage throws | Rollback throw still retires and reaches deactivate/destroy/one Error; deactivate throw still destroys/reports; destroy throw still reports; report throw is contained and returns TerminalSkip. Original failure category survives, one attempt only, repeated cleanup/wake changes nothing, and the generic cleanup handshake already ran during the modeled activation. | Lines 615–737, one failure injection per Fact. The recording fake models native operations; their physical success when they throw is not provable by these tests. |

### Diagnostics contract

`ChimeDiagnostic` carries severity, mode, category, provider readiness, edit/marker identity,
`enemy-brassRinger`, active scene, count, and summary flag. The native sink at adapter lines
22–45 maps warnings to one `ModLog.Warn` including edit, type id, active scene, linkage category,
provider readiness, mode and bounded repeat count. Supported observations call no sink. A
category/readiness change within a suppression run starts a new first diagnostic; a usable
observation resets the run, so a genuine later loss reports its first warning again. A
same-category change of active scene alone is not assigned a new diagnostic key.

Terminal outcomes use one `ModLog.Error` with type id, edit, active scene, terminal mode, and
failure category. Its closing statement is exactly `activation was denied; terminal cleanup
was attempted.` It asserts only what the policy guarantees: activation is denied, and the
terminal cleanup sequence is attempted under the containment contract above. It does **not**
claim the clone was never activated or physically deactivated/destroyed. In particular,
`PlacementAlreadyActive` cannot establish never-activated history, and a rollback,
deactivation, destruction, or reporting exception can leave a stage uncompleted even though
every remaining stage is still attempted. Install/verify failures distinguish their category;
startup faults are classified as described above. These are policy messages, never captured
native exception stacks or Unity engine errors. Tests assert semantic enum/field values and
counts rather than whole log sentences; no recording-port assertion depended on the corrected
native wording, so the test code and count are unchanged. The native sink text itself is thin
adapter behavior not executed by those tests.

Activation with a live manager but currently unusable traps is **quiet until a bell proves
the dispatch linkage is unusable**. The warning belongs to actual event-time suppression;
the policy does not emit a speculative activation warning for a target that might become ready
before the first bell. This is also why the healthy activation plus disabled-provider test
asserts no diagnostics before `Ring`.

## TDD and final gate evidence

TDD red: `ChimeRingerPolicyTests.cs` was added against the intended production entry points
before the core existed and failed to compile because that seam was absent. The first green
focused run executed the core cases; review then hardened the adapter's normal inactive-pool
assumption and added coverage for repeated preparation and throwing prepare/install/verify.
That initial implementation had 40 focused cases passing: 40 passed, 0 failed, 0 skipped.

After the independent review returned two Standards major findings, regression evidence was
added before remediation:

- For cleanup containment, four failure-injection Facts were added to the existing recording
  port while the old sequential cleanup was still in production. The focused run exited 1
  with **Failed 4, Passed 40, Total 44**. Each raw cleanup exception escaped the core:
  `RollbackFailure`, `DeactivateFailure`, `DestroyFailure`, and `DiagnosticFailure`. Log:
  `%TEMP%\bfle215-remediation-red-cleanup.log`.
- For pooled-root eligibility, two pure policy Facts were added before
  `ChimePoolReusePolicy` existed. Compilation failed with `CS0103` for the missing production
  entry point. Log: `%TEMP%\bfle215-remediation-red-pool.log`.

The minimal green implementation added the pure hierarchy rule and adapter path collection,
and replaced both raw cleanup closures with the shared contained `TerminalPlan`. The focused
green run then exited 0 with **Passed 46, Failed 0, Skipped 0, Total 46**, duration 90 ms. Log:
`%TEMP%\bfle215-remediation-focused-green.log`. The two pure rule Facts expand to 9 asserted
eligibility decisions; together with the four new cleanup Facts, the Chime suite contains 46
executed result rows. This remains automated model evidence only, not native verification.

Standards re-review then confirmed both major fixes and raised one remaining minor: the native
Error suffix claimed a never-activated clone had been deactivated and destroyed, which is
stronger than the attempt guarantee and cannot be established from `PlacementAlreadyActive`.
The narrow follow-up changed only that suffix in `ChimeModLogSink.Report` at
`ChimeRingerRuntimeAdapter.cs:29–32` to `activation was denied; terminal cleanup was
attempted.` The recording-port tests intentionally assert structured fields, counts, and
recording outcomes rather than formatted native sentences; none asserted the old wording, so
no test assertion needed changing and the executed case count remains 46. The refreshed gates
below were run after this wording correction. The native sink sentence itself remains outside
net48 execution and awaits #217 runtime observation.

The final repository gates were run from the authorized worktree on 2026-12-26. Each
PowerShell process that invokes the SDK sets `$env:COMPLUS_LoadFromRemoteSources='1'` only
within that process; no persistent environment or machine configuration was changed.

| Gate | Actual command (after the process-scoped environment assignment) | Result |
| --- | --- | --- |
| Release build, no deployment | `dotnet build Blasphemous.LevelFrameworkExtended\Blasphemous.LevelFrameworkExtended.csproj -c Release -p:DeployToGame=false --no-restore -v:minimal` | Exit 0; `Build succeeded`, 0 warning(s), 0 error(s), elapsed 00:00:01.08. Produced `bin\Release\LevelFrameworkExtended.dll`; deployment remained disabled. Log: `%TEMP%\bfle215-wordfix-release-build.log`. |
| Normal xUnit | `dotnet test Blasphemous.LevelFrameworkExtended.Tests\Blasphemous.LevelFrameworkExtended.Tests.csproj -c Release --no-restore --logger "trx;LogFileName=normal-full.trx" --results-directory "$env:TEMP\bfle215-wordfix-normal-20261226" -v:minimal` | Exit 0; console and TRX agree: total 492, executed 492, passed 492, failed 0, skipped 0; TRX outcome `Completed` (error/timeout/aborted/inconclusive all 0), duration 617 ms. 46 result rows are the Chime suite (40 earlier plus 6 remediation rows); the other 446 are unchanged. Absolute TRX: `C:\Users\28090\AppData\Local\Temp\bfle215-wordfix-normal-20261226\normal-full.trx`. Log: `%TEMP%\bfle215-wordfix-normal-tests.log`. |
| ID audit xUnit | Same test command with process-scoped `$env:BFLE_ID_AUDIT='1'`, `LogFileName=id-audit-full.trx`, and results directory `%TEMP%\bfle215-wordfix-id-audit-20261226`. | Exit 0; total 492, executed 492, passed 492, failed 0, skipped 0; TRX outcome `Completed` (error/timeout/aborted/inconclusive all 0), duration 587 ms, including the 46 Chime rows. Absolute TRX: `C:\Users\28090\AppData\Local\Temp\bfle215-wordfix-id-audit-20261226\id-audit-full.trx`. Log: `%TEMP%\bfle215-wordfix-id-audit-tests.log`. |
| Formatting whitespace | `dotnet format Blasphemous.LevelFrameworkExtended.sln whitespace --verify-no-changes --no-restore` | Exit 0, no diagnostics. Log: `%TEMP%\bfle215-wordfix-format-whitespace.log`. |
| Formatting style | `dotnet format Blasphemous.LevelFrameworkExtended.sln style --verify-no-changes --no-restore` | Exit 0, no diagnostics. Log: `%TEMP%\bfle215-wordfix-format-style.log`. |
| Tracked C# line endings | `./scripts/check-crlf.ps1` | Exit 0, `All tracked C# files use CRLF.` The script uses `git ls-files`, so the five new C# files were also measured directly: each had CRLF-only line endings and zero bare LF (56, 28, 627, 435, and 1063 lines). The new evidence document also uses CRLF. |
| Diff whitespace | `git diff --check` | Exit 0, no output. With the coordinator's intent-to-add index entries for the new paths, this covers all seven changed files; no whitespace errors were reported. |

The normal and audit runs are separate real executions. Audit execution is proved by the
`TypeIdConventionTests.RegisteredTypeIdsFollowTheConvention` audit TRX result containing
`<Output><StdOut>id-audit: 312 registered ids across 12 families; 0 violation(s).</StdOut></Output>`;
the corresponding normal-TRX result has no output node. This is not inferred from the equal
test counts or from assuming an environment variable took effect.

## Limitations, unresolved risks, and work reserved for #217

- **Native execution is unverified.** Harmony attribute discovery/patching in the built mod,
  `AddComponent` on an inactive clone, immediate lease destruction, Unity overloaded-null
  behaviour for destroyed objects, native `OnDestroy` event unregistration, and the actual
  loaded-scene snapshots need real-runtime evidence. The tests execute no Unity or Harmony
  code and cannot close these.
- **Stock does not repair itself.** No automatic retry/relink exists for an already-created
  missing provider; existing managers are not auto-updated on additive scenes; triggerers
  resolve a manager only in `Awake`; a stale list is not pruned. Policy re-evaluates only what
  the game actually exposes at each bell. Originally it never wrote a reference, appended traps,
  retried `LinkToSceneTraps`, or synthesized a provider. The later owner-scoped startup fallback,
  explicitly authorized by remediation specification #229, allows exactly one owner-private
  native manager preparation when the clone's triggerer has no manager; it does not change
  stock or patch any existing provider. A frozen unusable graph at
  bell time stays suppressed
  (bounded warnings); late recovery works only when native readiness/state really changes
  (including reload/respawn or another authorized owner of that state).
- **Delayed trap activation is outside the prefix once dispatch is allowed.** `TriggerBasedTrap`
  can schedule native work after `Use` returns. The guard checks facilities before allowing
  that call, but does not wrap a later coroutine or claim the facilities cannot change between
  snapshot and stock reuse. A failure after a correctly allowed original call belongs to the
  original path and is not swallowed.
- **Read-only pool probing depends on native private member names and conservative rules.**
  `_instance` and `poolDictionary` are read from the decompiled/compiled reference. A missing
  reflection member makes facilities unavailable (fail closed), not a replacement provider.
  Requiring enabled/active providers and effects may suppress cases stock code would attempt
  despite disabled components. This is intentional for safety but needs runtime confirmation
  that normal supported pools/effects satisfy the checks. The checks cannot prove every
  arbitrary effect, target list, collider, animation state, or native callback is healthy.
  The strict-ancestor eligibility rule is pure and automatically tested, but the native
  `Transform.parent`/`activeSelf` path collection and Unity's actual `GetComponentInChildren`
  selection after reuse are adapter/runtime behavior. A disabled native pool container is now
  conservatively ineligible, never repaired by policy; #217 must confirm the hierarchy probes
  and supported effect behavior in the real engine.
- **Terminal hygiene at the mod boundary versus native spawner internals.** The core
  deactivates/destroys the clone once and the shared activator clears its callbacks and
  destroys its marker. Native `EnemySpawnPoint.CreateEnemy` created and subscribed the clone
  before returning it; `SpawnedEnemy` has a private setter in the decompiled source. This
  worker did not reflectively rewrite the native spawner. The destroyed clone, its guard lease
  and mod marker are gone; native event unregistration/normal Unity destruction and whether the
  native spawn point retains only an inert destroyed wrapper are among the #217 runtime checks.
- **Contained terminal cleanup is an attempt guarantee, not proof that a failed native
  operation had its physical effect.** The independently contained stages always continue
  and the primary failure category is retained with one bounded report attempt. A stage that
  throws may not have rolled back, deactivated, destroyed, or delivered its Error; there is
  deliberately no retry or second log on the startup path. Runtime verification of the native
  port's success and of resulting absence of marker/lease/orphan remains part of #217.
- **Animation capability remains #216.** A Chime with the required live triggerer/manager but
  missing Chime controller/layer/state capability is not screened by this #215 code. Do not
  represent the green #215 tests as animation-degraded or animation-terminal verification.
- **Runtime acceptance remains PARTIAL, linked to #217/T4.** No game launch, deployment,
  Real-profile operation, player-performed verification, or log collection was performed or
  claimed. Independent review and integration remain with the coordinator.
