# Issue #216 - Chime Ringer animator capability protection

Date: 2026-12-26. Worker: `worker-216`. Worktree:
`C:\Users\28090\Documents\GitHub\Blasphemous.LevelFrameworkExtended\.wt\issue-213-slot-1`,
branch `issue-216-chime-ringer-animation`, starting HEAD
`c0ac60770e0114caf9b21d50e141166e9ddeac10`. Changes are uncommitted for coordinator review.
This worker did not stage, commit, push, change refs, write GitHub, or change an external file.

## Status and claim boundary

- **Runtime amendments (later on 2026-12-26):** two prerequisites were exposed only in the
  real-profile investigation documented in
  [`issue-217-real-profile-chime-runtime.md`](issue-217-real-profile-chime-runtime.md). First,
  the authentic D08 placement had no startup trap manager; the shared policy now permits only
  an owner-private startup preparation and reobserves it before this animator screen. Second,
  after that fix reached the animator, the still-inactive clone's never-enabled Animator
  reported `isInitialized=false` with zero layers/parameters while already holding its native
  controller. Empty runtime tables in that condition are not evidence of missing capabilities.
  The policy now defers the serialized shape only for an uninitialized Animator whose assigned
  controller's concrete type is native `RuntimeAnimatorController` (not an override/subclass),
  with a healthy runnable Animator and injector and no earlier confirmed defect. This is an
  eligibility screen, not asset-identity proof: another native-typed controller instance or a
  runtime-modified same-type asset is not distinguished. Initialized Animators and all earlier
  injector/Animator defects still take the unchanged real shape checks and terminal decisions.
  No initialization is forced, no callback is invoked, and the deferral trusts T1's evidence
  for the unobserved shape until after activation. It does not establish that the final path
  works in game or prove runtime binding/enabled state. The history below is retained.
- **Current disposition: F1 is handled under the user's Option A evidence standard; F2, F3,
  and F4 remain fixed. Independent re-review and integration are pending, not passed.**
  The first delivery was reviewed with changes requested. F1 correctly showed that the
  public `GetBehaviour<T>() != null` lookup proves only that a `ChimeRingerDeathBehaviour`
  instance is present somewhere in the Animator graph, not that it is bound to `Death` or
  that its engine-side serialized `m_Enabled` flag is true. On 2026-12-26 the user selected
  Option A and the coordinator published appended amendments to live #213 and #216. They
  accept T1's static serialized evidence of the authentic exported prefab/controller as a
  trust anchor for those facts, provided a fresh side-effect-free public probe confirms the
  required observable shape, including cleanup-behaviour type presence. This delivery is
  aligned to that decision. It claims no independent reviewer approval and no new native
  proof of binding or enabled state.
- **The supported path is a disclosed trusted-authentic-asset assumption, not direct runtime
  proof.** The T1 static evidence says the original authentic `ChimeRinger.prefab` /
  controller binds `ChimeRingerDeathBehaviour` to `Death` with `m_Enabled: 1`. The probe
  observes only the behaviour type's presence. Together with the trust anchor, a complete
  observable shape is sufficient for quiet normal activation under Option A. This cannot
  detect or exclude a runtime-modified or misconfigured controller that keeps the observed
  shape while disabling or relocating the behaviour. That residual risk is disclosed below
  and is for separately authorized #217 validation where observable; it is not claimed
  verified here.
- **The delivered decision for every capability the policy reports missing or unreadable is
  terminal skip.** This includes an absent behaviour type (and F2's disabled/unreachable
  injector). Such a placement is terminally skipped before the shared activator can enable
  it. There is no private engine reflection, callback, state switch, native animation repair,
  suppressed Unity error, global Harmony patch, asset/profile edit, or production
  limited-combat mode.
- **Runtime acceptance: PARTIAL / pending #217.** No game process, Modding/Real profile,
  deployment, manual session, or Computer Use was used. The native adapter and its log sink
  compile in the Release build but are **not executed by the net48 xUnit tests**. A green
  run is not evidence that an inactive `Animator` answers native probes, that the diagnostic
  reached a real log, or that Unity destruction ran as predicted. Nor is a simulated
  `DeathBehaviourTypePresent` fact evidence of a runtime enabled/bound behaviour.
- **The recorded Chime proof selects terminal skip for every missing capability the policy
  reports.** The
  policy core also accepts an explicit `LimitedCombatCoherent` proof value so its decision
  and composition with the T2 trap guard can be tested. That value is a general policy
  input only. No production call supplies it, and the repository records no evidence making
  limited combat coherent for the real Chime. No runtime degraded-animation mode is claimed.

## Authority, identity, and scope

Live GitHub `EltonZhang777/Blasphemous.LevelFrameworkExtended` #213 (including the opening
Revision notice and the 2026-12-25 Amendment), #214, #215, and #216 were read read-only
for this work. Before the Option A alignment, the live appended amendments were re-read:
#213 "Amendment — 2026-12-26: supported-path trust anchor for animation cleanup evidence"
(lines 145-157 of the fetched body) and #216 "Evidence-standard clarification — 2026-12-26"
(lines 27-33). The original bodies were not rewritten. The original #213/#216 spelling
`enemy-chimeRinger` is read as the canonical
`enemy-brassRinger`; the retired id was not restored and no alias was added. The real
`ChimeRinger` is distinct from `enemy-cauldronNun`. #214/#215/#219 are closed dependencies
already present in the starting integration tip. Their donor, registration, guard-prefix,
and generic opt-in behaviour were preserved.

Only the following production and adjacent test files were edited:

- `Blasphemous.LevelFrameworkExtended/ObjectModifiers/ChimeRingerPolicyCore.cs`
- `Blasphemous.LevelFrameworkExtended/ObjectModifiers/ChimeRingerRuntimeAdapter.cs`
- `Blasphemous.LevelFrameworkExtended.Tests/ChimeRingerPolicyTests.cs`

This record is the only new file. The shared `EnemyActivationPlan`, `EnemySpawnActivator`,
registration entries, other enemies, T1 documents, historical verdicts, profiles, and tools
were not changed.

## Source evidence and proof gate

The T1 research in `docs/implementation-records/issue-214-chime-ringer-seams.md` was read as
prior read-only evidence; its old wrong-donor registration finding is superseded by #219.
Its authentic-Chime facts at lines 88-111, 205-230, and 298-303 are controlling. The source
root is the existing decompiled `Assembly-CSharp` under the user's game documents; the
authentic serialized controller was also inspected read-only. No game code was executed.

| Source fact | Required startup capability |
| --- | --- |
| `Entity.cs:174-192` caches the child `Animator` in `Entity.Awake`; `ChimeRinger.cs:27,45-53` exposes `Animator` and caches `AnimatorInyector`; `ChimeRingerDeathBehaviour.cs:16-30` destroys the owning Chime on state exit. | The owned Chime must expose its `Animator`, and that component must be enabled on a hierarchy path that becomes active when only the clone root is enabled. An absent, disabled, or unreachable Animator is not a healthy animated combatant. |
| `ChimeRingerAnimatorInyector.cs:10-45` calls `EntityAnimator.SetTrigger("DEATH")`, `SetTrigger("CAST")`, and resets `DEATH`/`CAST` before `SetTrigger("HURT")`; each method returns silently when `EntityAnimator` is null. `EnemyAnimatorInyector.cs:13,31-38` assigns `EntityAnimator` only in `Start` from `OwnerEntity.Animator`. | The injector component must exist, its serialized `OwnerEntity` must still be this same Chime, the component itself must be enabled, and its hierarchy path must become active when this clone's root is enabled. A disabled or unreachable `MonoBehaviour` does not receive that first `Start`; `EntityAnimator` then stays null and the animation calls silently do nothing. Owner linkage alone is insufficient. |
| `ChimeRinger.controller:3-41` (authentic GUID `bb28571fa5f3ca24081e4e956ea8e19d`) has exactly the trigger parameters `CAST`, `DEATH`, `HURT`, and layer zero `Base Layer`. | A runtime controller must be present. Each required parameter must exist with trigger kind; a same-named float/int/bool is insufficient because the injector calls trigger APIs. Required layer zero must be named `Base Layer`; a same-named later layer cannot substitute for it. Extra unrelated layers are not rejected. |
| The controller states are default `Idle`, `Cast`, `Hurt`, and `Death`. The authentic serialized `Death` state carries an embedded state-machine behaviour whose `m_Script` is the authentic `ChimeRingerDeathBehaviour` and whose serialized `m_Enabled` is `1` (controller lines 42-68, 93-119, 168-204, 227-253, 299-324). | All four required states must resolve on the required layer, and the cleanup-behaviour type must be found by the side-effect-free public probe. The lookup observes type presence only. T1's static serialized evidence that the original `Death` owns the enabled behaviour is the accepted trust anchor for supported-path cleanup; see F1 below. A missing `Death` state is not reported as a separate missing behaviour type. |

The decisive proof is T1 lines 205-230: a lethal hit only sets the `DEATH` trigger after
disabling the damage collider. The only Chime-owned removal is the Death state's exit
callback. Without required animation capability a dead-statted object is left with cleanup
unfinished; the bell-to-trap call also depends on the cast clip event. Therefore a genuine
Chime lacking required animation support cannot be called coherent limited combat. The
2026-12-25 Amendment requires CR-06-A terminal skip before activation for every capability
the policy reports missing or unreadable. The 2026-12-26 amendment does not change that:
only a complete observable shape together with the trusted-authentic-asset anchor reaches
the quiet supported path. Wrong identity or startup references are rejected earlier by T2,
so this ticket does not hide another enemy's registration/template defect.

### F1: evidence boundary and disposition under Option A

The project references Unity 2017.4.40f1. Read-only reflection over the shipped reference
assemblies (`Blasphemous.GameLibs` 4.0.67 and the restored test output, identical
`UnityEngine.AnimationModule.dll`) shows that `StateMachineBehaviour` derives from
`ScriptableObject`, not `Behaviour`. It has no public or nonpublic managed `enabled` member;
its declared members are lifecycle callbacks. `Object` likewise has no `enabled` member.
The official Unity 2017.4 `StateMachineBehaviour` reference
(<https://docs.unity3d.com/2017.4/Documentation/ScriptReference/StateMachineBehaviour.html>)
lists only those callbacks plus inherited `hideFlags` and `name`. This is review of public
documentation and reference-assembly metadata, not native runtime proof. The engine-side
flag is real: the authentic `ChimeRinger.controller` embeds the Death behaviour as a
serialized `MonoBehaviour` at lines 195-204 with `m_Enabled: 1`. It is not exposed as a
managed property by this game's runtime reference.

The `Animator` reference declares `GetBehaviour(Type)` / `GetBehaviour<T>()` and the
array/key variants including `GetBehaviours<T>()`, `GetBehaviours(int,int)`, and
`InternalGetBehaviours*`. Their implementations are native `InternalCall`s or reference
stubs; the managed metadata does not reveal their filtering semantics.
`GetBehaviour<T>() != null` can establish that an instance of the authentic type exists
somewhere in the controller graph. It cannot establish that the instance belongs to the
`Death` state, nor that its engine-side enabled flag is true. Even a state-keyed existence
query would need native evidence that it excludes disabled behaviours; no such evidence was
obtained. Attempts to fetch the 2017.4 `GetBehaviour`/`GetBehaviours` reference pages timed
out. No internal-name native query, private engine flag, callback, state switch, asset
change, log filter, or Unity execution was used to bridge that gap.

The first delivery treated type presence as sufficient without disclosing this boundary.
The independent review correctly raised F1. The worker reported that no safe public query
proving both binding and enabled state had been established, and did not unilaterally add a
native workaround or reject every real Chime. **On 2026-12-26 the user chose Option A:
adjust the evidence standard and accept the original authentic-asset trust anchor.** The
coordinator published this decision as live appended amendments to #213 and #216, read
before this alignment. Under that controlling decision:

- T1's static serialized evidence of the authentic exported prefab/controller is accepted
  as the trust anchor for facts a safe public read-only probe cannot directly observe:
  the cleanup behaviour is attached to `Death` and is serialized enabled (`m_Enabled: 1`).
- A fresh side-effect-free public probe confirming the required runtime shape, including
  that the authentic `ChimeRingerDeathBehaviour` type is present on the Animator, is
  sufficient together with T1's evidence to use the supported quiet path for the canonical
  `enemy-brassRinger`.
- This is expressly a **trusted-authentic-asset assumption, not direct runtime proof** of
  the clone's binding or enabled state. A runtime-modified or misconfigured controller that
  retains the observed shape while disabling or moving the behaviour cannot be excluded.
  That residual risk is disclosed here and in code; #217 may check observable runtime facts
  only under separate authorization. Neither this record nor the tests assert that check
  passed. If the shipped authentic controller itself is unsafe, or stricter proof is
  requested, that requires a new specification decision.

The alignment uses honest observable names: `DeathBehaviourTypePresent` records only the
type-presence fact modelled as a port input, `MissingDeathBehaviourType` reports its absence,
and `HasRequiredObservableShape` describes the observable policy check rather than runtime
proof. The tests simulate that boolean; they do not verify what the native call means.
F1 is therefore dispositioned by the user's published acceptance standard, not technically
closed by a stronger query. Independent re-review of this aligned delivery remains pending.

## Implementation

### Unity-free policy core

`ChimeAnimatorObservation` is a fresh plain-data snapshot: animator present/runnable,
injector present/owner-linked/itself enabled/reachable when the clone root is enabled,
controller present, layer names, parameter names/kinds, required-state results, and
the cleanup-behaviour type-presence result. `ChimeAnimatorParameterKind` mirrors Unity's
four parameter kinds plus `Unknown`; it does not reference Unity. The profile contains only
names established above, not guesses from a particular failure.

`ChimeRingerPolicy.EvaluateAnimatorCapability` is pure and caches nothing. Its decisions
avoid cascades from facts that cannot exist without a prerequisite:

- No animator: only `MissingAnimator`.
- Animator disabled/unreachable: `AnimatorDisabled`. A present injector is independently
  checked for owner linkage, its own enabled flag, and reachability under the enabled clone
  root. These produce `MissingAnimatorInyectorOwner`, `AnimatorInyectorDisabled`, and/or
  `AnimatorInyectorUnreachable`. An absent injector reports only
  `MissingAnimatorInyector`, not derived disabled/unreachable findings. No controller facts
  are inferred while the Animator is disabled/unreachable.
- Runnable animator, absent controller: `MissingController`; no layer/state guesses.
- Present controller: layer zero and all trigger kinds are checked. A missing required layer
  stops state/behaviour evaluation. Otherwise each missing required state is named, and
  `MissingDeathBehaviourType` appears only when `Death` exists but the public type lookup
  returns no instance. That finding reports the observable type as absent. A non-null result
  records `DeathBehaviourTypePresent`: it means only that the type is observable somewhere
  on the Animator, not that this instance is bound to `Death` or enabled. Under Option A the
  supported path combines that observable half with T1's static authentic-asset trust anchor,
  as a disclosed assumption rather than direct runtime proof. The assessment property
  `HasRequiredObservableShape` describes exactly that observable check.
- Null observation, null layers/parameters after a present controller, or null states after
  a usable required layer means the probe could not establish capability. That is
  `AnimatorProbeFailed`, never healthy and never eligible for limited activation.

`ChimeMissingAnimatorCapability` carries a structured category and a specific capability
detail (`Animator`, `ChimeRingerAnimatorInyector`, `OwnerEntity`, `RuntimeAnimatorController`,
`Base Layer`, a required trigger/state name, or `ChimeRingerDeathBehaviour`). The injector's
linkage, enabled flag, and reachability are independent facts and may each be reported;
duplicate unusable list entries cannot multiply one required capability into several
findings.

`PrepareActivation(identity, port)` is the production entry and fixes the proof to
`LimitedCombatNotCoherent`. The overload accepting `ChimeAnimationProofOutcome` exists for
the policy contract: only the exact `LimitedCombatCoherent` input permits degraded
activation. An unknown enum value is treated as not proven. The flow is:

1. T2 startup placement/reference checks run first, unchanged.
2. `ObserveAnimator()` runs once while the owned clone is still inactive. A thrown, null,
   incomplete, or unreadable observation becomes `AnimatorProbeFailed` and terminal skip.
   No guard has been constructed or installed at this point.
3. A profile with the complete required observable shape proceeds through the existing T2
   install/verify guard path and returns `Activate`, with no animation warning. Under the
   accepted Option A standard, the observable cleanup-type presence is supplemented by
   T1's static evidence of the original prefab/controller as a trusted-authentic-asset
   assumption. That is not direct runtime proof of a bound enabled cleanup callback, and
   the residual modified-controller risk is recorded above and below. Any guard failure
   keeps its T2 rollback and terminal diagnostic.
4. With the recorded proof, any reported missing/unavailable capability returns terminal
   skip immediately, naming the first capability in deterministic evaluation order
   (Animator, injector, controller, layer, triggers, states, absent cleanup-behaviour type).
   It does not create or run a trap guard, warning burst, or bell callback. A permanently unavailable trap
   target cannot change this outcome. An unreadable probe is always terminal, even under
   the limited-proof input.
5. Only an explicit `LimitedCombatCoherent` input can carry a degraded profile past the
   decision. It must still install and verify the T2 guard. Only after verification does the
   core emit one `Warning`/`LimitedCombat` diagnostic per missing capability, then return
   `Activate`. Supported animators never emit that warning. Trap linkage remains a separate
   event-time guard concern. This branch is not reachable from the production adapter.

Terminal animation failure reuses T2's immediate, idempotent `TerminalPlan`: deactivate,
destroy, and report stages are independently contained, with no guard rollback stages
because no guard exists. The first cleanup already requests each operation once and reports
one `Error` in `TerminalSkip` mode with canonical type, edit id, active scene, primary
category/detail, count 1, and repeat=false. The shared activator subsequently calls
`EnsureCleanedUp()` (a no-op), clears callbacks, destroys its marker, and does not call
`SetActive(true)` or wake the clone. Later calls on the same plan cannot revive, destroy a
second time, or log again, regardless of later observation changes. T2's terminal
containment remains an attempt guarantee, not proof that a faulting native stage physically
succeeded.

### Thin native adapter and diagnostics

`ChimeRingerActivationAdapter.Prepare` still calls only the two-argument production policy.
`ChimeRingerActivationPort.ObserveAnimator` reads the `Animator` already cached by
`Entity.Awake`, the injector cached by `ChimeRinger`, and plain copies of:
`animator.enabled`, its path under the inactive Chime root, `runtimeAnimatorController`,
`layerCount`, names at valid indices only, `parameters`, required-state queries, and the
cleanup-behaviour type lookup. For the injector it also reads `injector.enabled` and predicts
whether the injector's own path would be active once the clone root is enabled. That prediction reuses
the existing `WouldBeActiveUnderReusedRoot(injector.transform, chime.transform)` helper:
strict ancestors must already be activeSelf, the injector's path to the root must be active,
and the root must contain it. The injector may be on the root or a descendant; no new
activation is performed by the probe. The adapter never calls `SetTrigger`, `ResetTrigger`,
`GotoState`, `CrossFade`, weight or speed setters, `Rebind`, a controller factory, or an
animation callback. It never reads or derives a layer index with `GetLayerIndex`; `-1`
cannot reach `HasState`. State checks run only when index zero is the required layer. Both
the full-path hash (`Base Layer.<state>`) and short state-name hash are tried as keys. The
cleanup behaviour is looked up by its authentic type without entering a state. The result
is stored as `DeathBehaviourTypePresent`: it only records that the type was found somewhere
on the Animator. It is neither a query of which state owns an instance nor of the engine-side
enabled flag. Under Option A, T1's static serialized authentic prefab/controller evidence
supplies the trusted-authentic-asset assumption for those unobservable facts on the supported
path. It is not direct runtime proof; a runtime-modified controller with the same observable
shape but a disabled or relocated behaviour remains outside what this probe can detect.

The injector's serialized `OwnerEntity` is a protected base-class field. The adapter reads it
via a cached `FieldInfo`, the same narrow reflection approach T2 uses for native pool
members. If that member or the Animator queries throw, the existing narrow probe boundary
in the policy core reports one `AnimatorProbeFailed` terminal error, cleans up once, and
does not enable anything. Missing link is a structured capability finding, not an exception
or repair attempt.

`ChimeDiagnosticFormatter.Format` is the single managed formatting rule; `ChimeModLogSink`
is the thin channel boundary that sends its `Error` result to `ModLog.Error` and its
`Warning` result to `ModLog.Warn`. Only a confirmed unavailable animator capability
(missing, or the observed disabled/unreachable states) is labelled
`missingCapability=<category>` with a specific detail where applicable. Animation terminal
errors keep `mode=TerminalSkip`, canonical `[enemy-brassRinger]`, `edit='...'`, and
`scene='...'`. An unknown probe outcome is `failure=AnimatorProbeFailed`; generic terminal
failures such as a guard failure keep `failure=<category>`. Neither is mislabelled as an
animator capability nor prints a capability detail. Limited-proof warnings use
`ModLog.Warn` in `LimitedCombat` mode with the identity fields and one unavailable
capability each. Trap suppression keeps its distinct `TrapDispatchSkipped` warning shape
and provider-linkage fields. No raw Unity log is captured, filtered, rewritten, or
consumed; no exception from original bell/game dispatch is caught by this change. Core
tests assert structured diagnostics and recording-port outcomes; formatter tests execute the
real pure formatter, but not `ModLog`, Unity, or the native sink.

## TDD, coverage, and final gate evidence

### First delivery (historical)

The animator DTO/profile/tests were written first against the intended internal policy seam.
After fixing a nullable test-helper compile error, the behavioral red run against the old T2
implementation exited 1 with **Failed 27, Passed 45, Total 72**: missing
animator/controller/layer/trigger/state/behaviour cases were still activating and the new
observation entry was not driving a decision. The minimal implementation then turned those
rows green. One first-green assertion expected deactivation on a limited-proof activation;
the test was corrected to require zero deactivation/destruction for `Activate`, and the
focused run exited 0 with **Passed 72, Failed 0, Skipped 0, Total 72**.

Self-review then tightened two edges: an injector must be linked to this owner, and only
layer index zero can satisfy `Base Layer`. Four rows were added/strengthened. The first
delivery's focused run was **Passed 76, Failed 0, Skipped 0, Total 76**, its build was clean,
and its normal/audit full runs each passed **522/522** with 76 Chime rows. Those numbers are
historical and were superseded by independent review and the remediation below.

### Independent review remediation (F2-F4)

The independent review requested changes: F1 (Major) Death behaviour binding+enabled is not
proven by `GetBehaviour<T>()`; F2 (Major) injector enabled and hierarchy reachability are
required startup capabilities; F3 (Low) `AnimatorProbeFailed` was mislabelled as a missing
animator capability; F4 (Low) the first record misstated the Unity version and overstated
what presence proves. F4 is corrected throughout this record. At the time of that
remediation F1 was escalated for architecture disposition; the later Option A decision is
recorded in the next subsection. F2 and F3 were fixed test-first:

1. New rows were added for an injector that is present but disabled, present but
   unreachable, missing without derived disabled/unreachable findings, disabled and
   unreachable independently, and combined with an Animator fault under both proof inputs.
   Three formatter rows covered a genuine missing capability, unknown probe failure, and a
   generic guard failure. The new observation names and a pure formatter shell (still using
   the old classification) were added only to compile those rows without changing old
   behavior.
2. The focused Release run against the old logic exited 1 with **Failed 7, Passed 79,
   Skipped 0, Total 86**. The seven failures were the two terminal disabled/unreachable
   injector cases, two limited-proof theory rows for disabled/unreachable injector, the
   independent both-defects row, the Animator+injector limited-proof row, and the
   `AnimatorProbeFailed` mislabel. The missing-injector limited-proof row and the existing
   genuine-missing/generic-failure format rows already passed, as expected.
3. Minimal implementation added the two policy checks and adapter facts for F2, and changed
   only the formatter classification for F3. The focused run then exited 0 with **Passed 86,
   Failed 0, Skipped 0, Total 86**.
4. Self-review added two rows exercising the real warning formatter for the new disabled and
   unreachable injector categories. Its first compile exposed CS0051 because a public test
   method took an internal enum directly; the rows now pass the enum as an `int` attribute
   value. The final focused Release run exited 0 with **Passed 88, Failed 0, Skipped 0,
   Total 88**, duration 126 ms.

### Option A evidence-standard alignment (F1 disposition, 2026-12-26)

After reading the live appended amendments to #213 and #216, tests were updated first to
stop naming type presence as cleanup-behaviour proof. The observation property became
`DeathBehaviourTypePresent`, the category became `MissingDeathBehaviourType`, affected
tests and helper initializers were renamed or reworded, and the absent-type test became
`AbsentCleanupBehaviourTypeIsNotConsideredSupported`. A new formatter row requires an absent
cleanup behaviour type to be reported as a genuine missing capability, not as a probe or
generic failure. This is a naming/evidence-boundary change; F2's enabled/reachability logic
and F3's distinction were not relaxed or rewritten.

The focused Release run before the production rename exited 1 with CS1061 at test references
to the old observation property and CS0117 for the old category; this was an expected compile
red against the old public-to-test surface, not a new behavioral regression. The preceding
F2/F3 behavioral red-to-green evidence remains recorded above. The minimal rename was then
applied to the observation, category, formatter switch, policy assessment and explanatory
comments, with no new native query or runtime claim. The focused Release run exited 0 with
**Passed 89, Failed 0, Skipped 0, Total 89**, duration 140 ms. The added row exercises the
real pure `ChimeDiagnosticFormatter.Format`. No test or production path was changed to claim
that simulated type presence proves binding or enabled state.

The recording port drives the same `ChimeRingerPolicy.PrepareActivation` entry as production
and records observations, guard registration/retirement, activation/deactivation/destruction,
original dispatch, and structured reports. The final 89 rows cover: the 46 T2 cases;
supported capability with normal quiet activation; absent/disabled animator; absent,
disconnected, disabled, or unreachable injector and independent combinations; missing
controller; missing/wrong-kind triggers; missing layer and each required state; absent
cleanup-behaviour type and partial faults with duplicates; proof-gated terminal versus
limited decisions; null/throwing/incomplete observations under either proof; limited-proof
guard failure and rollback before any warning; T2 guard usable/unavailable/recovering/
disabled-again while animation and injector warnings remain bounded to activation; both
unavailable with recorded proof causing no guard observation/bell; cleanup counts and order,
idempotence, later wake/re-enable, fresh same-identity placements and same-port mutation;
structured diagnostic identity/type/scene/category/detail/mode/count; and production
formatter semantics for terminal missing capability including absent cleanup-behaviour type,
probe failure, generic failure, and limited-proof warnings. The tests model
`DeathBehaviourTypePresent` as an already-computed port fact and verify the accepted policy
outcome, not runtime binding or enabled state. No test inspects a private production field.
The model tests are Unity-free; the formatter rows execute real managed production
formatting but not `ModLog`, Unity native APIs, the adapter, or Harmony.

### Final repository gates

These gates were run from the authorized worktree after the last production and test edit.
Each PowerShell process set `COMPLUS_LoadFromRemoteSources=1` only in that process; no
persistent environment or installation was changed.

| Gate | Actual command (after the process-scoped environment assignment) | Result |
| --- | --- | --- |
| Release build, no deployment | `dotnet build Blasphemous.LevelFrameworkExtended\Blasphemous.LevelFrameworkExtended.csproj -c Release -p:DeployToGame=false --no-restore -v:minimal` | Exit 0; `Build succeeded`, 0 Warning(s), 0 Error(s), elapsed 00:00:00.84. The project wrote its local ignored publish zip; deployment to the game remained disabled. Log: `%TEMP%\bfle216-option-a-release-build.log`. |
| Normal xUnit | `dotnet test Blasphemous.LevelFrameworkExtended.Tests\Blasphemous.LevelFrameworkExtended.Tests.csproj -c Release --no-restore --logger "trx;LogFileName=normal-full.trx" --results-directory "$env:TEMP\bfle216-option-a-normal-20261226" -v:minimal` | Exit 0; console **Passed 535, Failed 0, Skipped 0, Total 535**, duration 669 ms. TRX `Completed`: total=535, executed=535, passed=535; failed/error/timeout/aborted/inconclusive/notExecuted all 0. Of 535 result rows, **89 are ChimeRingerPolicyTests rows, all passed**. No `id-audit:` stdout appears in this run. TRX: `%TEMP%\bfle216-option-a-normal-20261226\normal-full.trx`; console log `%TEMP%\bfle216-option-a-normal-tests.log`. |
| ID audit xUnit | Same test command in a separate process with `$env:BFLE_ID_AUDIT='1'`, `LogFileName=id-audit-full.trx`, results directory `%TEMP%\bfle216-option-a-id-audit-20261226`. | Exit 0; console **Passed 535, Failed 0, Skipped 0, Total 535**, duration 772 ms. TRX `Completed`: total=535, executed=535, passed=535; all failure/error/timeout/aborted/inconclusive/notExecuted counters 0; **89/89 Chime rows passed**. The `Blasphemous.LevelFrameworkExtended.Tests.TypeIdConventionTests.RegisteredTypeIdsFollowTheConvention` row contains exact stdout `id-audit: 312 registered ids across 12 families; 0 violation(s).` TRX: `%TEMP%\bfle216-option-a-id-audit-20261226\id-audit-full.trx`; console log `%TEMP%\bfle216-option-a-id-audit-tests.log`. |
| Formatting whitespace | `dotnet format Blasphemous.LevelFrameworkExtended.sln whitespace --verify-no-changes --no-restore` | Exit 0, no diagnostics/output. |
| Formatting style | `dotnet format Blasphemous.LevelFrameworkExtended.sln style --verify-no-changes --no-restore` | Exit 0, no diagnostics/output. |
| Tracked C# line endings | `./scripts/check-crlf.ps1` | Exit 0, `All tracked C# files use CRLF.` |
| Diff whitespace | `git diff --check` | Exit 0, no output, covering the three tracked C# edits and the record. Direct byte checks on the final record found CRLF line endings only, zero bare LF, and zero trailing-whitespace lines; `git diff --no-index --check` against the null file emitted no diagnostics for it. |

Normal and audit are two real executions, not the same run inferred from equal counts.
The audit stdout is present in the audit TRX and absent from the normal TRX. The total rises
from the integration baseline's 492 by the 43 added Chime result rows (89 final Chime rows
versus the baseline's 46). Passing these gates establishes the automated model and build
results only; it does not turn the accepted trust assumption into runtime proof or supply
native runtime evidence.

## Limitations, unresolved risks, and work reserved for #217

- **Accepted trust assumption leaves a disclosed residual runtime risk.** F1 was not
  refuted by a stronger observation: the public lookup reports only that a
  `ChimeRingerDeathBehaviour` type instance is present somewhere on the Animator. It does
  not directly observe that the running clone's instance is enabled and attached to
  `Death`. Under the user's Option A decision, T1's static serialized evidence of the
  authentic original prefab/controller is accepted as the trust anchor for those facts,
  and the complete observable shape may take the supported path. This is a
  trusted-authentic-asset assumption, not proof about the live clone. A runtime-modified or
  misconfigured controller that preserves the observed shape while disabling or relocating
  the behaviour cannot be detected by this probe and could reach activation with the
  cleanup dependency from T1 unmet. That risk is explicitly accepted for this delivery
  standard, disclosed in code and here, and remains for #217 to examine where observable
  under separate authorization. If the shipped authentic controller itself proves unsafe,
  or stricter proof is required, a new specification decision is needed; green automation
  neither detects this case nor waives it.
- **Native probe semantics on the dormant clone are unverified.** T1 already established
  that a side-effect-free probe cannot be proven from static source. The adapter uses only
  read-only standard Animator properties/queries and avoids known failing mutations, but
  Unity 2017.4.40f1's behavior of `runtimeAnimatorController`, `layerCount`/`GetLayerName`,
  `parameters`, `HasState`, and `GetBehaviour<T>` on this inactive, never-started clone is
  not executed by net48 tests. Nor do tests execute `injector.enabled`, reflection on the
  protected owner field, or the transform traversal behind reachability. The tests supply
  already-computed booleans to the policy. A healthy real clone reporting empty/unavailable
  data or throwing would be conservatively terminal-skipped, not activated. #217 must
  confirm that ordinary authentic clones pass quietly and that none of these queries itself
  emits `Animator.GotoState: State could not be found` or `Invalid Layer Index '-1'`.
- **The probe checks the required observable shape, not full runtime correctness of every
  transition.** It observes the controller reference and
  required typed triggers/layer/states, not that every transition, exit-time clip event, or
  default-state evaluation will execute faithfully once Unity runs. Both hash forms are
  accepted because the exact dormant-runtime `HasState` naming convention is unverified.
  A false positive is possible for a controller with the same names but different
  transition/clip wiring; runtime acceptance must include healthy and degraded real
  scenarios.
- **Reflection and hierarchy prediction are native couplings.** The injector owner check
  depends on the protected `EnemyAnimatorInyector.OwnerEntity` member name and Unity's
  object comparison. A missing member fails closed as `AnimatorProbeFailed`; that branch and
  the other native reads have not been executed in Unity. Injector enabled/reachability are
  supplied to the core separately from owner linkage, so all independent known defects can be
  bounded. The path prediction deliberately models the moment after the shared activator
  enables this clone's root; it is not an observation that the native activation happened.
  T2's existing pool reflection and guard lease remain subject to their recorded runtime
  risks.
- **Diagnostic formatting and cleanup are attempts at the native boundary.** The tests
  prove the structured report requests, recording-port ordering/counts, and the pure
  formatter's channel/classification, not sink execution, actual `ModLog` output, or that
  Unity emitted no unrelated original error. Terminal cleanup stages
  are independently contained as in T2; a throwing native stage is attempted once and may
  not have had its physical effect. Immediate destruction is intended to remove the clone
  and leave no lease/marker/orphan, and the generic activator clears callbacks and marker.
  Native `OnDisable`/`OnDestroy` side effects, actual absence of the object, and log output
  need real-runtime observation. This change does not suppress any errors that native
  spawning or the probe itself might produce.
- **No limited-combat runtime implementation is claimed.** The explicit-proof branch only
  decides activation and warning/T2-guard composition in the pure core. It does not suppress
  or repair animations, transitions, or callbacks. Production never supplies that proof;
  every capability the policy actually reports unavailable on a real Chime follows terminal
  skip. The Option A trust assumption and its residual risk still apply to the supported
  path. If future evidence claims coherent limited combat for some capability, it requires
  a separately authorized design, not merely passing this enum to the adapter.
- **Runtime acceptance remains PARTIAL, linked to #217/T4.** No manual Real-profile result
  exists from this worker. F1 has been dispositioned by the user's Option A acceptance
  standard and published live amendments; this aligned delivery and its pending independent
  re-review are not a claim that review has passed. Integration, push, and tracker actions
  are reserved for the coordinator.
