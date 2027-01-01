# Issue #217 — Real-profile Chime Ringer runtime findings

Date: 2026-12-26. Worktree: `.wt/issue-213-chime-ringer-safe`, branch
`issue-213-chime-ringer-safe`, starting from `297fb4609c61b43e6b58424cdf835fef1b765f54`.
This is an additive runtime amendment to the #214/#215/#216 source research. It does not
rewrite their historical review evidence or turn any automated result into player acceptance.

## Status and authority

- The user authorized a Release deployment to the helper's Real profile
  `C:\Users\28090\Desktop\Games\Games\versions_of_blasphemous_1\渎神_mod测试_开发中mod`
  and identified it as disposable. They authorized the observations below and asked the
  coordinator to continue fixing the reported absence. Every prior launch was separately
  approved. The user's standing instruction now requires the proposed tests and expected
  behavior to be presented and a new explicit approval to be obtained before any further
  launch. This record does not treat an earlier approval as authorization for the final build.
- Player-performed in-game observation remains the only evidence for human acceptance.
  `mod_loaded`, `ready`, `launched`, a Release build, diagnostic output, or these tests do not
  establish that a Chime is visible, fights, rings, damages anything, or cleans up in game.
- The product changes and this evidence record are committed locally on the integration
  branch, not pushed or merged. Only the authorized Real profile was used; the game
  installation, production assets and historical verdicts were not edited. The old profile
  D08 files were preserved as timestamped backups under `%TEMP%`, not deleted. Each
  temporary replacement was limited to the separately disclosed fixture for its run.
- **Explicit final-review specification approval (2027-01-01).** Final-review round 1 reported
  two P1 conflicts between the frozen requirements and the runtime amendments below. The earlier
  runtime text inferred authorization from a general instruction to continue; that inference
  was not a specification amendment. The user was shown the exact boundaries and explicitly
  approved remediation specification #229, `[Spec] Authorize the verified Chime Ringer startup exceptions`, on 2027-01-01. That approval is the authority for the two narrow amendments
  recorded below. It does not retroactively change the historical issue snapshots or broaden
  either exception.
- The genuinely final Release artifact described below was built and tested locally. At the
  time the runtime-fix findings were written it had not been deployed or launched; the most
  recent deployment then was a temporary diagnostic build. Two separately approved player runs
  later used that final artifact: the 20:18 minimal Chime-only run and the 20:56 linked-trap T3
  run. Both and their distinct dispositions are recorded in the 2026-12-31 sections at the end.
  Earlier diagnostic sessions and their artifacts remain distinct from those runs.
- **Current disposition after the controlled non-interference diagnostic and its complete
  log snapshot:** the supported-path T3 positive outcome passed for its explicitly placed
  fixture and session, including repeated natural rings and recovery after death/respawn.
  The separately approved controlled multi-Chime/shared-provider and non-interference
  diagnostics each passed **only within their disclosed facilities-unavailable scopes**;
  their player reports, snapshot evidence, and remaining boundaries are recorded in the
  2027-01-01 sections at the end. After being shown that those diagnostics were not
  unmodified final Release runs, the user explicitly accepted the existing controlled
  diagnostics as the remaining #217 acceptance evidence. That user-owned scope decision is
  recorded below; it does not relabel any controlled run as a final Release run. Every pass
  is player-performed evidence where claimed, not an inference from startup or log success.
- **Controlled-fault diagnostic amendment:** the user approved a test-only perturbation plan
  but initially limited approval to **one launch**. That animation-capability diagnostic
  (`fb24cb4d037347cfb28615c313f7bbed`) passed within its explicitly diagnostic scope, as
  recorded below. It used a separate diagnostic artifact, not the unmodified final Release,
  and did not change the final Release artifact's recorded hash. After that result the user
  said `判断测试是否通过，并继续任务`; the planned trap-facility diagnostic
  (`02ae69288eef4bd395f6700ab336487e`) was then deployed once as the second and last run of
  the approved two-scenario plan. The player reported `全部按预期。无可见异常。继续任务`,
  and its complete snapshot confirms the injected facilities-unavailable condition, one
  initial warning plus one `repeated=2` summary, and no repeated warning thereafter. It
  likewise used a distinct test-only diagnostic artifact and passed within that disclosed
  controlled-fault scope, not as an unmodified final Release run.
- **Controlled multi-Chime/shared-provider amendment:** the user separately approved one
  diagnostic launch with two `enemy-brassRinger` additions sharing the single disabled-animator
  `SHOCK` trap. That run (`77fd1c9c1ea848c6bd369d935ce50498`) passed within its disclosed
  controlled scope. Its complete snapshot and the player's report are recorded in the
  2027-01-01 section below. This was another temporary diagnostic deployment, not a change
  to the frozen final Release package or product source.
- **Controlled non-interference amendment:** the user separately approved one diagnostic
  launch containing the two disabled-target Chimes, one unrelated `trap-spear`, and one
  unrelated `enemy-newFlagellant`. Run `49988a60234546b8a68216d33b255e65` passed within its
  disclosed controlled scope. Its complete snapshot, player report, and limits are recorded
  below. It used the same temporary diagnostic package and did not change the frozen final
  Release package, product source, or repository fixtures.

## Findings from the player-performed runs

### Rendering/startup prerequisites exposed by the real profile

1. The first baseline run logged
   `MethodAccessException: Method 'UnityEngine.SceneManagement.Scene:get_handle ()' is inaccessible`
   from `DonorLoader.GetLoadedSceneHandles`. The sequential template-loading coroutine stopped,
   so the requested `enemy-brassRinger` was never instantiated. This was a pre-existing loader
   defect, not a Chime policy decision. The loader now reads public `Scene.GetHashCode()`, the
   same numeric runtime scene identity in the installed Unity runtime.
2. Subsequent runtime logs showed new additive donor scenes can have negative signed identities.
   `DonorSceneSelectionPolicy.Select` rejected `selected <= 0`, so it failed to select the only
   newly loaded scene and did not unload it. It now rejects only zero. The signed-handle helper
   and selection rules are recorded in `docs/agents/donor-loading.md`; unit coverage includes a
   negative identity for a newly loaded scene.
3. The original D08 profile fixture also contained old test ships, traps, doors and platforms.
   With the player's authorization those profile edits were quarantined. The player then
   reported that the scene and camera looked normal and that no enemy was present at `(-70, 8)`;
   the latter was expected from the empty rebuilt fixture. Only a minimal profile fixture was
   then added with one `enemy-brassRinger`, id `s0-chime-ringer-1`, at `(-70.0, 8, 0)`.
   The stale profile edits are not evidence about the supported Chime path, and none of them
   were restored or copied into the repository.

### Why the first Chime startup prediction was insufficient

In the clean minimal-fixture run the player still saw no Chime near `(-70, 8)`. A temporary
bound-and-debug-only startup observation, since removed from source and replaced by this build,
reported for that exact edit:

```text
[DEBUG-a4f2] startup probe edit='s0-chime-ringer-1' scene='D08Z01S01_LOGIC'
triggerer=True triggererEnabled=True triggererActiveInHierarchy=False
cachedManager=False activeManagers=0 autogenerators=0 allManagerObjects=0 canResolve=False.
```

The following line was the production terminal decision:

```text
[enemy-brassRinger] mode=TerminalSkip edit='s0-chime-ringer-1' ... missingCapability=MissingManager;
activation was denied; terminal cleanup was attempted.
```

The first attempted fix only predicted that a future native `GlobalTrapTriggerer.Awake` might
find a manager. The authentic prefab serializes `trapManager` as null, its root is active when
instantiated, and by the time the clone was observed its triggerer was already inactive with a
null cache. The real D08 scene also had no active manager and no native autogenerator. There was
therefore no future native lookup that could fill this reference merely by waiting. Keeping that
prediction would have left the real requested placement terminally skipped.

## Startup-manager amendment

Final-review round 1 correctly found that the frozen #213/#215 requirement snapshots did not
authorize the private fallback below; a general instruction to continue resolving the observed
absence was not itself a specification amendment. On 2027-01-01 the user explicitly approved
remediation specification #229, which authorizes this narrowly owner-scoped startup-reference
preparation. It does not authorize globally creating native trap managers, modifying unrelated
enemies/traps or catching the original bell dispatch exception. The bell-time protection from
#215 remains in force.

`IChimeActivationPort.TryEstablishMissingStartupManager` is called only after the core has freshly
observed a live, owned, still-inactive Chime with a live triggerer and a null manager:

1. `ChimeRingerActivationPort` first uses the native `FindObjectOfType<TriggerTrapManager>()`
   lookup. An already-cached non-null reference is left alone. An active manager object returned
   by that lookup is adopted even if its manager component is disabled: a disabled manager is
   not proof of healthy dispatch, but the existing #215 startup rules already allowed a live
   disabled provider to initialize the stock timer, and its bell dispatch is still guarded and
   rejected while disabled. Inactive objects are not returned by this lookup.
2. Otherwise it creates `ChimeRingerStartupTrapManager` as a child of this exact enemy clone and
   adds the stock `TriggerTrapManager` component. It invokes stock `LinkToSceneTraps()` while
   the new object is still active, then sets that child inactive **before** publishing the
   reference to the clone's `GlobalTrapTriggerer.trapManager`.
3. The inactive child is a private startup service owned by this clone. Hiding it from Unity's
   active-object lookups prevents other triggerers from registering or adopting it. The native
   triggerer already holds the direct reference; `ChimeRingerBehaviour.OnStart` can read the
   stock lapse getters, and native `Trigger(id)` can call the stock list and `Use()` methods.
   The fallback performs no trap dispatch itself. It travels with the clone's hierarchy and is
   destroyed with it, including terminal cleanup.
4. Any failure clears the reference if this attempt published it, uses immediate destruction for
   the incomplete child and returns false. The core then reaches its normal terminal decision.
   After a reported success the core performs a completely fresh startup observation. An alive,
   owned, inactive Chime with live triggerer and live manager is still required before animator
   probing or guard installation. A stale success claim cannot skip that check.

At each bell the unchanged policy observes the real provider and trap facilities. The observation
distinguishes the exact manager object stored by this port, still an inactive direct child of
this enemy, from an arbitrary inactive provider. Only that private fallback may satisfy the
provider's active-hierarchy requirement; it must still be a live, enabled manager in the active
scene, and the triggerer, matching traps and pooled facilities are evaluated by the existing
rules. Disabling the fallback, reassigning the triggerer, destroying it, or presenting any other
inactive provider does not bypass the guard. Neither successful startup preparation nor a
supported animation shape constitutes proof that a particular bell will be allowed to dispatch:
that remains a fresh event-time decision with bounded diagnostics.

The original #215 design statements that the adapter could never write a manager reference or
synthesize any provider accurately record the earlier approval boundary; they were not silently
superseded by the runtime work. Remediation specification #229 now explicitly authorizes only
the private startup fallback described above. The implementation still never repairs an
arbitrary live provider, relinks a live manager's trap list, replaces a cached manager,
suppresses a native dispatch exception, or calls `Trigger` from the adapter.

### Runtime observation after the manager-only fix

A Release build containing the manager amendment and temporary bound diagnostic logging was
deployed as SHA-256 `374843D0F28F5EF28AD310234D5CF11442D3B2EAC06F047D2982AFA7CBD4A1BF` in session
`4bf21d79c11149628c28834bb3d5e610` (process 37200). It is not the final artifact in this record.
The player reported that the Chime was still not visible. BepInEx and Unity output contained:

```text
[DEBUG-b7e3] animator probe enemy='Brass Ringer-2136099712' animatorObject='Sprite'
animatorEnabled=True animatorActiveSelf=True animatorActiveInHierarchy=False
animatorActiveAndEnabled=False isInitialized=False controller='ChimeRinger'
controllerType='UnityEngine.RuntimeAnimatorController' layerCount=0 rawParameterCount=0
layers=[] baseLayerIndex=-1.
```

The manager stage had passed; the production decision moved to:

```text
[enemy-brassRinger] mode=TerminalSkip edit='s0-chime-ringer-1' scene='D08Z01S01_LOGIC'
missingCapability=MissingLayer capability='Base Layer'; activation was denied; terminal
cleanup was attempted.
```

Unity initializes Animator runtime tables lazily. The observed Animator was enabled on its own
object but inactive in the hierarchy on a clone that had never been enabled. It reported
`isInitialized=false`, zero layers and parameters, and invalid `-1` layer lookups even though a
native controller asset named `ChimeRinger` was already assigned. The previous policy treated
those uninitialized empty tables as proof that the real controller lacked its capabilities.

## Uninitialized-native-Animator amendment

Final-review round 1 correctly found that the frozen #216 requirement snapshot required the
runtime shape check and did not authorize this deferral. On 2027-01-01 the user explicitly
approved remediation specification #229, which authorizes this narrow eligibility amendment to
the #216 Option A screen for the exact conditions below. It is not a claim that the unobserved
controller shape was runtime-confirmed.

- `ChimeAnimatorObservation` now carries `AnimatorInitialized` and
  `ControllerIsNativeRuntimeController`. After the adapter has checked that a controller is
  present, it reads `Animator.isInitialized` and checks the controller object's concrete
  runtime type with `controller.GetType() == typeof(RuntimeAnimatorController)`. If Unity has
  not initialized this Animator, the adapter returns before querying layers, parameters or
  states. It does not force initialization. If the Animator is initialized, the previous full
  enumeration and shape checks are unchanged.
- `ChimeRingerPolicy.EvaluateAnimatorCapability` still checks the Animator's runnable state,
  reachability and healthy owned injector first. In the previously observed state those
  prerequisites pass. Only when the Animator is uninitialized, its controller's concrete type
  is native `RuntimeAnimatorController`, and no earlier prerequisite defect was confirmed does
  the assessment report `ShapeAwaitsRuntimeInitialization`. A non-native/override type with
  uninitialized tables is `ProbeFailed`, not deferred. An earlier missing/unreadable Animator
  or injector remains an ordinary defect and cannot be excused by this new state. An initialized
  Animator with missing layers, parameters, triggers, states or cleanup type is still rejected
  by the existing capability findings.
- `ChimeAnimatorCapabilityAssessment.HasRequiredObservableShape` is false for a deferred
  assessment as well as for incomplete or failed probes. `PrepareActivation` additionally
  accepts only `ShapeAwaitsRuntimeInitialization` beside the existing complete-shape path.
  Production still supplies only #216's limited proof selection. A deferred placement must
  still install and verify its per-clone guard before the shared activator is called. There is
  no activation, guard bypass, animation callback, native repair or log-error suppression.

The trust boundary is explicit. For this deferred case only, T1's static serialized evidence of
the authentic Chime prefab/controller is trusted for the shape Unity has not yet materialized.
The runtime probe did not confirm layers, parameters, states or cleanup-type presence, and the
policy cannot prove enabled runtime binding. The type check is not asset identity: another
controller instance of the same native runtime type, or a runtime-modified same-type asset,
would be eligible for the same deference. This residual risk is inherent in the narrow deferral
and is not reported as verified. The final in-game behavior of this amendment is unknown until
a player-performed run.

## Local verification and remaining runtime uncertainty

- The temporary diagnostic methods and log markers were removed. Final Release build of the
  solution: 0 warnings, 0 errors.
- Full normal net48 suite: 547/547 passed, zero failed/error/timeout/aborted/inconclusive.
- Full suite with `BFLE_ID_AUDIT=1` and `COMPLUS_LoadFromRemoteSources=1`: 547/547 passed, and
  only that run reported `id-audit: 312 registered ids across 12 families; 0 violation(s).`
- Focused `ChimeRingerPolicyTests`, including the new cases below: 100 tests passed.
- `git diff --check`, `dotnet format ... whitespace --verify-no-changes` and
  `dotnet format ... style --verify-no-changes` passed for the final sources.
- Manager tests cover private fallback activation followed by permitted stock dispatch,
  unavailable preparation, throwing preparation, a success claim without a fresh manager,
  throwing reobservation and a disabled manager that cannot use the private-fallback exception.
  Existing provider-fault tests still reject other inactive providers. Animator tests cover
  deferred activation followed by ringing, initialized empty shape still rejected, uninitialized
  override rejected, earlier injector defect not waived, and missing controller still rejected.
- These tests use recording/fake ports. They do not execute Unity `AddComponent`, parenting,
  `SetActive`, `FindObjectOfType`, native `LinkToSceneTraps`, native `Trigger`, or a real
  `Animator.isInitialized` transition. A green suite is not runtime validation of any of them.

The final local Release DLL is 200192 bytes, SHA-256
`FF057F399CC6A8C835C6DC4BE325F207D6CB9845679D5047E1FE1DAFD9003FF5`; the publish zip SHA-256 is
`1C0448D462AD00A0B3C5FC5001DC1F25E63EDD94E3D917F0D5D3D94C0724EE12`. Earlier separately
approved deployments included manager-only builds; the last from this work was the diagnostic
build above. None was this final local artifact, and no game process or deployment was started
while preparing and checking it.

At the time the final artifact was prepared, runtime acceptance was pending a newly approved
player-performed run of the final build. The central unverified facts then were whether the
native manager's direct methods and stock linking work on the inactive private child in this
Unity runtime, whether the deferred native Animator initializes and animates correctly when
the clone root is actually enabled, and whether the authentic Chime becomes visible and
behaves as a combatant at the minimal fixture. The 2026-12-31 player report below supplies
limited positive evidence for visibility, animation, combat/death and lifecycle. It does not
establish the unexercised trap or unsupported-capability paths; startup success or automated
tests alone cannot establish those outcomes or close #213/#217.

## Final Release player run — 2026-12-31

### Authority, artifact and lifecycle

- The user separately authorized this Release run of the Real profile
  `C:\Users\28090\Desktop\Games\Games\versions_of_blasphemous_1\渎神_mod测试_开发中mod`
  after being told the test items and expected behavior. The standing instruction remains
  that every new launch requires the proposed observations to be presented and a new
  explicit approval. This run is not authorization for another launch.
- The deployed plugin was the final Release artifact described above: 200192 bytes, SHA-256
  `FF057F399CC6A8C835C6DC4BE325F207D6CB9845679D5047E1FE1DAFD9003FF5`. The publish archive
  was rechecked at 101581 bytes with SHA-256
  `1C0448D462AD00A0B3C5FC5001DC1F25E63EDD94E3D917F0D5D3D94C0724EE12`. No source or rebuild
  changed the artifact between that check and the run.
- The helper launched Release configuration in unique Test session
  `c0daf8a7741641df980052dc3b124e40`, tracked game PID 2436. The manifest records creation at
  20:18:07, process start at 20:18:09, both planned files completed, and `mod_loaded`/`ready`
  evidence at 20:18:45 (+08:00). These are startup and deployment facts only.
- Before the run the disposable profile had drifted outside this work to another plugin
  build (`905384A8593D461680DC1C07CC8DE16C120EFBB226FC854C18ABAE60D169883A`) and a different
  D08 fixture. The external fixture was copied intact to a timestamped quarantine under
  `%TEMP%`, not deleted, and the authorized minimal fixture was restored. The helper backed
  up the other plugin before deployment. Both completed deployment hashes are recorded in the
  session manifest; the final plugin was rechecked after exit and still had the final
  SHA-256 above.
- The tested fixture is the same 226-byte, 2026-12-31T20:17:50+08:00 file, SHA-256
  `E62E0885F7ABB7F6DDB385750DC0ED2716B5408555D127CB8D2BB20938D8EA3F`. It contains only one
  addition: `enemy-brassRinger`, id `s0-chime-ringer-1`, at `x=-70.0, y=8, z=0`, with no
  modifications or deletions. It supplies no other enemy or authored trap/bell apparatus.
  No repository fixture, game-installation file, other profile, or historical verdict was
  edited for this run.
- After the player reported a clear result, the helper captured both logs at
  20:27:52.276978+08:00 with process state `exited`, snapshot state `complete`. The helper's
  explicit `stop` check returned `exited`: the tracked game had already exited and no process
  was terminated. The session remains `active`/`deployed` with cleanup pending; the final
  artifact and fixture were left in the authorized disposable profile rather than applying a
  destructive clean. The orchestration used the previously disclosed temporary helper copy
  whose only compatibility change was treating a missing tracked child identity as not
  alive. The installed helper and game were not modified by that workaround.

### Player-performed observations

The player's report was received at approximately 20:26 (+08:00). The player did not supply
separate per-operation timestamps, an exact key sequence, or repetition counts; those details
must not be reconstructed from gameplay guesses or logs. The verdicts below are bound to the
session above and use the test-item labels supplied before the run.

| Item | Player action / observation | Player-reported result | Acceptance disposition |
| --- | --- | --- | --- |
| T1 — supported spawn and animation | Natural in-game observation and play of the single placed Chime; exact inputs not itemized. | `t1 ... 全部正常` — the Chime was visibly present and its normal animation/support behavior was reported normal; no T1 error or anomaly was reported. | **SUCCESS for T1 as reported.** This is player evidence for visibility/animation, not a log inference. |
| T2 — combat and death | In-game combat with the Chime; exact attack inputs and timing not itemized. | `t2全部正常` — normal combat and defeat/death were reported; no T2 error or anomaly was reported. | **SUCCESS for T2 as reported.** |
| T3 — bell and trap outcome | Player observed the Chime ring. The tested scene had no bell/trap apparatus whose positive or degraded response could be observed. | `t3因为测试场景中无铃，其在摇铃时无可见错误` — no visible error during ringing; no trap effect was available to confirm or deny. | **PARTIAL / UNKNOWN for acceptance.** Ringing without a visible error is reported; stock trap activation and trap-dispatch skipping were not exercised and are not passes. |
| T4 — repetition, lifecycle and non-interference | Player carried out the T4 checks as presented using the single-Chime fixture. Exact actions, counts and timing not itemized. | `t4也正常` — no T4 error or anomaly was reported. | **SUCCESS for the single-Chime T4 behavior actually exercised, as reported.** It does not establish repeated-bell diagnostic bounds, unsupported paths, or multi-Chime/shared-provider behavior. |

The player saw no visible failure in the operations above. Absence of an error is not proof
that a path ran: T3 in particular did not furnish the apparatus for the desired trap effect.
The report does not establish any test that was not run.

### Auxiliary log snapshot — separately classified

The helper's archived BepInEx log is 319666 bytes, SHA-256
`b7c64baaa5150666c9a7001e9df2b8e966e83d55b2d4ba4354ab2ab9318eb2c5`; the archived Unity log
is 434731 bytes, SHA-256
`ed4e310083f06987c62528470561ed2e0da70391634207d3c19daa5efc703d3c`. Both on-disk copies
matched the manifest hashes. These snapshots are auxiliary and were collected only after
the clear report; they are not the source of T1/T2/T4 success or of any trap verdict.

- Both snapshots contain the Level Framework registration of `enemy-brassRinger` and
  `Successfully loaded object of type enemy-brassRinger`. They contain no other line naming
  this Chime and no `TerminalSkip`, trap-dispatch diagnostic or debug probe marker. The
  production supported path is intentionally quiet, so only registration/loading can be
  inferred here; the logs do not identify when or how often the player heard a bell or
  fought the enemy.
- Neither snapshot contains `Animator.GotoState`, `Invalid Layer Index`,
  `NullReferenceException`, a Level Framework Extended exception on the Chime path, or a
  Chime-specific warning/error. This bounded text observation cannot prove an exception was
  absent at a particular action time.
- The snapshots are not error-free overall. Both repeat a pre-existing external Editor Mode
  input error: Level Framework Extended reports a `JsonReaderException` for the malformed
  `Modding/levels/Editor Mode/D03Z01S02.json` (`Unexpected end of content ... 'additions'`).
  Both also contain Custom Backgrounds Test Mod's rejection of its own
  `probe-animated-invalid-duration` startup logo. These are recorded as unrelated
  pre-existing profile noise, not hidden, and neither support nor refute a Chime outcome.

### Remaining acceptance and next boundary

Runtime acceptance is **PARTIAL, not complete**. #217 asked for more than the limited
supported-path evidence obtained here. The following remain unverified in a player-performed
Real-profile run:

1. T3's positive trap effect: with an authentic linked bell/trap present, the player sees the
   stock effect still occur on a supported Chime bell and sees no degradation diagnostic.
   Repeated bell events under the supported path also need observation of that same effect.
2. The approved unsupported-trap-linkage outcome: the Chime stays a visible, vulnerable,
   damaging, killable combat unit, only its trap dispatch is skipped without a native
   `NullReferenceException`, and diagnostics are bounded across repeated bells. The minimal
   D08 fixture has no linked trap apparatus and does not exercise this case.
3. The approved unsupported-animation outcome: terminal skip with no active clone, marker,
   guard or orphan, and the expected bounded diagnostic and no animator layer/state faults.
   No such placement was deployed or observed in this run. Green fake-port tests do not
   substitute for it.
4. Any separately approved repeated-bell diagnostic-bound check, multi-Chime case,
   shared-provider case or broader non-interference check beyond the single-Chime T4 that the
   player reported normal. None is claimed here.

Preparing another fixture or scene, editing the profile, building/deploying again, or
launching again requires the user's prior approval after a concrete list of proposed
operations, scenes, controls and expected observations. Until those gaps are closed with the
required player evidence or explicitly waived by the user, #217 and parent #213 remain open.
The implementation changes in this worktree retain only their automated/source claims and
the limited player-supported facts above.

## Linked-trap T3 player run — 2026-12-31

### Authority, artifact, fixture and lifecycle

- The user separately approved the concrete T3 proposal after it disclosed the two additions,
  the temporary profile edit, the existing final Release artifact, one launch, the observation
  items and the pass threshold. That approval covered this run only. It is not approval for
  any other fixture or launch described as remaining below.
- The deployed plugin was the same final Release DLL, 200192 bytes, SHA-256
  `FF057F399CC6A8C835C6DC4BE325F207D6CB9845679D5047E1FE1DAFD9003FF5`, from the same 101581-byte
  publish zip with SHA-256
  `1C0448D462AD00A0B3C5FC5001DC1F25E63EDD94E3D917F0D5D3D94C0724EE12`. No build, source edit or
  asset edit occurred. The helper deployed only `plugins/LevelFrameworkExtended.dll` and
  `data/Blasphemous.NewbieEltonLibs.dll`; the deployed plugin hash was rechecked after launch.
- The disposable profile had drifted again to an unrelated 355-byte D08 fixture (type
  `platform-solid-brotherhood-1`, id `lg-unknown-key-warning`). Before editing, that fixture
  was copied to `%TEMP%\bfle217-t3-linked-trap-20261231-2055\D08Z01S01.before.json`; source
  and backup matched SHA-256
  `355CADCBEC0FAE9F48C418161B04E9C2747A29D0EABA18E4CC2A23C6866B70D2`. The original backup was
  retained, not deleted. No other profile history was cleaned and no repository fixture was
  changed.
- The temporary D08 profile fixture is 329 bytes, SHA-256
  `CE87F9D22B09789FE708D6F30F2AA3B449B0575827A368E8C4D2980369BDC10F`. Its only additions
  were `trap-bell-face` id `t3-bell-face-1` at `(-100, 10, 0)` and `enemy-brassRinger` id
  `s0-chime-ringer-1` at `(-70, 8, 0)`; modifications and deletions were empty. The trap
  addition is the registered stock D03Z02S06 `TRAPS/TRAP_SHOCK_ENEMY` clone, whose stock
  `triggerID` is `SHOCK` and whose `maxDelay` is zero. This is a positive supported-path
  fixture, not a malformed or unsupported one.
- Helper Test session `3448a21f3e1b4d039153ba25d3c9c55a` deployed both files and launched the
  profile-local executable once. The manifest records creation at 20:56:21.502751 and
  process start at 20:56:23.788629 (+08:00), PID 36788; the process was still responding during
  the post-launch hash check. Startup evidence was `launched`, `mod_loaded` and `ready` with the
  target mod's registration and loading records. No claim about gameplay comes from those
  startup states.
- Launch used a fresh temporary copy of the installed helper whose only compatibility change
  was the previously disclosed liveness interpretation: a tracked PID now owned by a different
  process is reported not alive, never signalled or otherwise touched. The installed skill was
  not edited. After the player's result, the installed helper's `snapshot` command was used
  because the tracked process had already exited; it requested no stop.

### Player-performed observations and T3 disposition

The user's report was received after this handoff and is bound to session
`3448a21f3e1b4d039153ba25d3c9c55a`. The user reported:

> 确认陷阱钟铃能被怪物多次正常触发，能正常受伤，摇铃和响铃时间符合；击杀怪物后响铃停止，怪物重生后响铃继续。无可见异常。结合log判断测试是否通过，并继续任务

The player did not itemize an exact key sequence, exact per-ring clock times, or a numeric
count beyond "多次" (multiple times). Those details are not reconstructed from input traces
or logs. The session's scene was D08; the player entered and played it, left and returned, and
engaged the placed enemy. The following disposition uses the player's direct observations as
the primary evidence.

| Item | Player action / observation | Player-reported result | Disposition |
| --- | --- | --- | --- |
| T3-1 — first positive trap effect | Let the placed Chime ring naturally and watched its stock bell/trap response; exact input log not itemized. | The trap bell was normally triggered by the monster; the bell shake and ringing timing matched; normal damage occurred; no visible anomaly. | **PASS as reported.** This closes the previously UNKNOWN positive trap-effect item for this linked fixture. |
| T3-2 — repeated and lifecycle persistence | Observed multiple natural rings, then killed the monster, observed silence, and observed it again after respawn. | Multiple normal triggers; ringing stopped after the kill and resumed after the monster respawned. | **PASS as reported.** This is direct evidence of repeated supported dispatch and recovery across the native death/respawn lifecycle, not merely one isolated effect. |
| T3-3 — degraded/error check | Played through the same supported scenario and watched/listened for visible errors. | `无可见异常` — no visible anomaly. | **PASS for the observed run.** Both complete log snapshots also contain no target-path exception or trap-dispatch degradation diagnostic, as bounded below. |
| T3-4 — interference / damage / abnormal termination | Took hits, killed the monster and observed the aftermath and respawn; did not report abnormal self-kill, freezing, lost enemy or other interference. | Normal damage reported, no visible anomaly; post-kill silence and post-respawn ringing reported. | **No T3 anomaly reported.** Stock trap damage is part of the positive behavior, not a Mod failure. |

**T3 verdict for this fixture: PASS (player-performed, supported path).** At least multiple
independent natural bell events each produced the stock trap outcome as observed by the player,
the monster remained subject to normal damage/death/respawn, and no visible error was reported.
This does not change the earlier minimal Chime-only session's T3 disposition: that distinct run
had no trap apparatus for a positive outcome and remains PARTIAL/UNKNOWN as recorded above.

### Test log snapshot — auxiliary evidence, separately classified

After the clear player result was bound to this session, the helper captured the complete logs
at `2026-12-31T13:00:56.813552Z` (21:00:56 +08:00) with process state `exited` and snapshot
state `complete`. The manifest records `stop_decision: not_requested`; no stop or cleanup was
performed and no unrelated process was touched.

- BepInEx snapshot: 255427 bytes, 1516 lines, SHA-256
  `46e8e585b33522afc704924d6dbec495cb73dbab2b6f93eab8f1101529f0a0fe`.
- Unity snapshot: 345578 bytes, 4501 lines, SHA-256
  `a03144d6a48cb706c0b3ab1e1a54c991738743d7e66e5421e298e440aa98f19e`.

Both on-disk snapshots match their recorded hashes. They are auxiliary session logs, not a
substitute for the player's direct observations:

- Both streams show the custom creators for `trap-bell-face` and `enemy-brassRinger` registered
  and their object preparation reported `Successfully loaded object of type` during startup.
  At runtime, `Applying level modifications for D08Z01S01` occurs twice, including the return
  to D08 after visiting D01Z03S06. These establish that the authorized fixture was applied;
  they do not by themselves identify each rendered effect or each ring.
- During the first D08 interval, BepInEx records four `ON AREA HIT` / `PenitentMagicDamage`
  pairs, a `PenitentLungeAttackHit`, and one `ENTITY_DEAD` event before leaving the room. After
  returning to D08 and using the Prie-Dieu, it records two more `ON AREA HIT` entries (one with
  `PenitentMagicDamage`), followed by `Respawning dead enemies on level`. These are consistent
  with the player's report of taking hits, killing the enemy and its subsequent respawn. They
  do not identify the attacker or victim of every generic hit/event, prove which hit came from
  the shockwave, or count bell events. The native trap path is intentionally quiet here; text
  names such as `BellReceiverSound`, `ShockwaveArea` and `TriggerAllTraps` do not appear.
- Neither snapshot contains `Animator.GotoState`, `Invalid Layer Index`,
  `NullReferenceException`, `TrapDispatchSkipped`, `TerminalSkip`, `MissingManager`,
  `MissingAnimation`, or a Chime-specific warning/error. The Level Framework Extended hits are
  the expected startup registration and the pre-existing unrelated Editor Mode JSON error.
  Absence of text is bounded evidence for this session, not proof about an unlogged runtime
  condition at a particular action instant.
- The logs are not globally warning-free. Startup still carries pre-existing failures from the
  shared profile: Editor Mode's malformed `Modding/levels/Editor Mode/D03Z01S02.json`
  (`JsonReaderException`), Custom Backgrounds Test Mod's rejected
  `probe-animated-invalid-duration` startup logo, and missing resource/typemap/optional
  assembly warnings. Editor Mode also reports `ORIGINAL_OBJECT_UNADDRESSABLE` diagnostics for
  the stock D08 `Scapular Shine` and Redento objects in D01; these are not Chime or linked-trap
  diagnostics. Font, localization and FMOD listener warnings are likewise not evidence of a
  Mod trap failure.
- **Methodology caveat retained:** the BepInEx stream includes
  `[Message: Debug Mod] Toggling Free_Cam` between the first two hit pairs and the later
  attack/death. That is an existing third-party mod message, not a Level Framework Extended
  diagnostic. The profile is not a mod-free test environment and the log cannot establish that
  every input was vanilla-only. This caveat does not negate the player's direct report of the
  trap/bell damage and death/respawn behavior, but the PASS is scoped to this actual shared
  profile and is not a claim of a clean-environment or no-third-party-mod run.

### Remaining acceptance and next boundary

The T3 positive supported-path item is now closed for the approved linked fixture. Overall
runtime acceptance remains **PARTIAL, not complete**; #217 and #213 remain open:

1. The unsupported trap-linkage outcome still needs a separately approved fixture that makes
   matching stock trap facilities unusable (or otherwise reaches the guarded refusal path).
   The healthy trap here exercised the positive path. The earlier no-trap fixture was only a
   harmless initialized-empty original no-op, not evidence of a logged guarded skip.
2. The unsupported-animation outcome still needs a separately approved placement and
   player-observed check of terminal skip with no active clone, marker, guard or orphan and
   bounded diagnostics. No such placement was deployed in this run, and fake-port tests do not
   substitute for it.
3. Repeated-bell diagnostic bounds on an exercised unsupported path, multi-Chime or
   shared-provider arrangements, and broader non-interference beyond the reported single-Chime
   lifecycle remain unverified unless separately specified and approved.

### Static feasibility check for the two unsupported paths (2026-12-31, read-only)

After the T3 pass, the production creators and the local unpacked game assets were inspected
read-only to find a profile-only placement for either unsupported path. This was a static
feasibility check, not runtime evidence.

- Across the source creator registrations, the only scene-loader target that resolves to a
  stock active `TriggerBasedTrap` with exact id `SHOCK` is `trap-bell-face` at
  `D03Z02S06_LOGIC/TRAPS/TRAP_SHOCK_ENEMY`. Its stock resources are the same healthy ones used
  by the T3 run. The other objects in that scene target different trap ids or non-trap paths.
- A static scan of all 1970 unpacked `.unity` scenes found 12 stock `TriggerBasedTrap`
  instances with `triggerID: SHOCK` in eight scenes. Their serialized GameObject/ancestor and
  component flags are active/enabled, their effect prefab resolves, and their trap Animator is
  enabled with a controller where present. This does not establish runtime health, but it
  found no disabled, inactive, or obviously incomplete stock matching target to place.
- The canonical `enemy-brassRinger` creator always clones the same authentic spawn donor and
  the `NoModifier`/`EnemySpawnModifier` paths used here do not accept arbitrary component
  edits through JSON properties. Placement position/id alone cannot disable its Animator,
  remove its controller capability, or disable the stock trap Animator.

Consequently, the unmodified final Release plus an ordinary profile JSON fixture has no known
way to force either unsupported path with the existing registered stock objects. Exercising
the guarded trap refusal or terminal animation decision in a real game would need a separately
authorized test-only perturbation (for example a temporary diagnostic build or companion
injector which changes only the tested instance before the production policy observes it).
Such evidence must identify its separate diagnostic artifact and limitation, must not be
presented as an unmodified-Release run, and must leave production code/assets unchanged after
the experiment. No such perturbation was built or deployed in this check.

At the end of this read-only check, before the later controlled-fault approval, the profile
remained in the T3 deployed state and no diagnostic perturbation had been built, deployed or
launched. The later separately authorized state is recorded below; no destructive cleanup or
restoration has been performed.

## Animation capability controlled-fault diagnostic — 2026-12-31

### Authority and scope

- The user approved the proposed test-only perturbation plan but stated
  `支持上述计划，但当前仅批准一次启动` (approved the plan, but currently only approved one
  launch). This authorization is for **one** diagnostic session covering animation capability
  absence. The separately proposed trap-facility diagnostic and any second launch are not
  authorized.
- The unmodified final Release zip was not rebuilt, edited or replaced on disk. This session
  uses a distinct diagnostic-only artifact, built and kept outside the repository and
  explicitly selected as the helper `--artifact`. It is not valid evidence for an unmodified
  final-artifact run.

### Diagnostic artifact and narrow fault hook

- A source copy was made under
  `%TEMP%\bfle217-diag-anim-20261231-2116\repo\Blasphemous.LevelFrameworkExtended` from the
  current worktree, excluding prior build outputs. All production source files matched the
  worktree byte-for-byte except the temporary diagnostic copy's
  `ObjectModifiers/ChimeRingerRuntimeAdapter.cs`. No repository source or asset was edited for
  this diagnostic.
- That one temporary file adds `Bfle217DiagnosticAnimationFault.TryInject` and a single call
  to it at the start of `ChimeRingerActivationAdapter.Prepare`, before the unchanged
  production policy call. It acts only for edit id `diag-anim-disabled-1`: if that canonical
  `ChimeRinger` has its own cached Animator, the hook sets `animator.enabled = false` and logs
  `[BFLE217-DIAGNOSTIC] injected fault=AnimatorDisabled ...`. If no owned Animator exists, it
  logs `INJECTION_FAILED` instead. All other ids pass through unchanged. The hook does not
  select activation, skip a check, write a fake observation, or adjust the policy result; the
  production startup, animator capability, decision and cleanup code remains responsible for
  what happens next.
- The diagnostic build succeeded with 0 warnings and 0 errors. Diagnostic zip:
  101789 bytes, SHA-256
  `F8507D521CCF330B4871F49397B19D33A7ADD1AED31819F34CB83D551E074920`.
  It contains the diagnostic `plugins/LevelFrameworkExtended.dll` (201216 bytes, SHA-256
  `C88141496081A2776B506BED5F2EB3AC5004E4B37E3BBFF97277D675C93FB229`)
  and the unchanged `data/Blasphemous.NewbieEltonLibs.dll` (65536 bytes, SHA-256
  `79F362EA4DD2402C99F06401CF80C800985E90E5EBA46F22BB709F27AE7C2761`). The original final
  Release zip still has its recorded size/SHA-256; this diagnostic is a separate artifact.

### Temp fixture and session

- At 21:16:22 the tracked game process was absent. The then-current 329-byte T3 D08 fixture
  (SHA-256
  `CE87F9D22B09789FE708D6F30F2AA3B449B0575827A368E8C4D2980369BDC10F`)
  was backed up byte-for-byte to
  `%TEMP%\bfle217-diag-anim-profile-20261231-2117\D08Z01S01.before.json`, and its source and
  backup hashes matched before replacement.
- The authorized 202-byte temporary D08 fixture has SHA-256
  `0306C4DC5DB34DE16AF1EC2E9F419ABF192D26E7AD3CB26A1ACE07C6686DF269`.
  Its sole addition is canonical `enemy-brassRinger`, id `diag-anim-disabled-1`, at
  `(-70, 8, 0)`; modifications and deletions are empty. It has no trap apparatus.
- Helper session `fb24cb4d037347cfb28615c313f7bbed` deployed the diagnostic artifact and
  launched the profile-local game once at about 21:17:20 (+08:00), PID 2324. At 21:17:46 the
  process was running and responding, the deployed plugin matched the diagnostic hash above,
  the fixture matched its hash above, and the original final Release zip hash remained
  `1C0448D462AD00A0B3C5FC5001DC1F25E63EDD94E3D917F0D5D3D94C0724EE12`. Helper startup evidence
  was `launched`, `mod_loaded`, `ready`; those states are not gameplay evidence and the generic
  shared-profile startup warnings remain unrelated.

### Player report, complete snapshot and verdict

The user reported, for this session and the requested D08 area:

> (-70, 8) 附近完全没有敌人，之前一次测试中摆放钟铃陷阱的位置也完全没有关卡物品（使用 hitbox viewer 核验，这些位置也没有相关hitbox）。无其他可见异常。判断测试是否通过，并继续任务

The player saw no live Chime, health bar, animation, natural ringing or other enemy around
`(-70, 8)`, and also confirmed that the earlier `(-100, 10)` trap position held no level
object or related hitbox. The logs independently record existing Debug Mod `Hitbox_Viewer` and
`Info_Display` toggles, corroborating that the reported inspection method was used for
observation; it does not alter the controlled fault or count as gameplay evidence by itself.

- After the clear report, the helper captured the complete logs at
  `2026-12-31T13:22:14.348387Z` (21:22:14 +08:00). Process state was `exited`, snapshot state
  `complete`, and stop was not requested or performed. BepInEx snapshot: 249733 bytes, 1434
  lines, SHA-256
  `EC4192ED4EFBB61EDEF36657B8CF2684C4FD8B9830F8330A9AAFCF2B3A61F850`.
  Unity snapshot: 335287 bytes, 4274 lines, SHA-256
  `956E46CA7CF6CC4AE16C5D95A68841E6BA3DFE1979364C3A164909AC426218C6`.
- Both streams record the diagnostic hook exactly once during D08 load:
  `[BFLE217-DIAGNOSTIC] injected fault=AnimatorDisabled edit='diag-anim-disabled-1' animatorEnabled=False; test-only hook ran before production preparation.`
  (BepInEx line 1364; Unity line 4087). This is the test-only line, not a production
  diagnostic, and it establishes that the intended disabled-Animator condition existed before
  the product observed the clone.
- Immediately after it, the product emitted exactly one terminal decision:
  `[enemy-brassRinger] mode=TerminalSkip edit='diag-anim-disabled-1' scene='D08Z01S01_LOGIC' missingCapability=AnimatorDisabled capability='Animator'; activation was denied; terminal cleanup was attempted.`
  (BepInEx line 1365; Unity line 4088, Error). There was no second target error or warning over
  the rest of the session, no `TrapDispatchSkipped`, no installed-guard diagnostic or guard
  activity, and no `Animator.GotoState`, `Invalid Layer Index`, NullReferenceException or
  other Animator fault. Existing shared-profile startup noise and Editor Mode D08 diagnostics
  remain unrelated and are not attributed to this placement.

**Verdict: PASS for the controlled unsupported-animation diagnostic.** The real clone had its
own Animator disabled before preparation, the product took terminal skip with the specific
`AnimatorDisabled`/`Animator` capability finding, activation was denied, cleanup was attempted,
and no live entity or related hitbox remained where the placement had been. The single bounded
terminal error and absence of repeated diagnostics over the rest of the run support the
bounded-diagnostic expectation. This is evidence for the production terminal-decision path
under a disclosed test-only fault, not for an unmodified final Release and not a claim that
scripted enumeration inspected every invisible marker or guard object. In particular, absence
of an installed guard follows from the ordered policy (the animator screen precedes guard
construction and denied activation) and the absence of any guard diagnostic; marker/orphan
absence is supported by the single cleanup attempt plus the player's visual and hitbox
inspection rather than independent internal object enumeration. No broader runtime acceptance
is claimed from this diagnostic alone.

## Trap-facility controlled-fault diagnostic — 2026-12-31

### Authority, artifact and narrow fault hook

- The user's `继续任务` after the animation result authorized execution of the remaining
  scenario in the already approved two-scenario plan. Only this one further launch was made;
  no additional run is authorized.
- A fresh source copy was made under
  `%TEMP%\bfle217-diag-trap-20261231-2124\repo\Blasphemous.LevelFrameworkExtended`, again
  without prior build outputs. A hash comparison against the worktree showed 83 files each,
  identical file sets and hashes for every file except the temporary diagnostic copy's
  `ObjectModifiers/ChimeRingerRuntimeAdapter.cs`. The repository and unmodified final Release
  artifact were not edited or rebuilt.
- This temporary copy adds `Bfle217DiagnosticTrapFault.TryInject` and one call at the start of
  `ChimeRingerActivationAdapter.Prepare`, before the unchanged production policy call. It acts
  only for edit id `diag-trap-owner-1`. At that moment it enumerates active
  `TriggerBasedTrap` objects, selects exact id `SHOCK`, requires exactly one active matching
  trap with a non-null own Animator, sets only that trap Animator's `enabled` to false, and
  logs `[BFLE217-DIAGNOSTIC] injected fault=TrapAnimatorDisabled ... trapAnimatorEnabled=False`.
  Zero or multiple matching traps, or no Animator, logs `INJECTION_FAILED` and makes no change.
  It does not alter the Chime Animator, make the trap invisible, invoke a trap, or skip the
  product guard.
- The diagnostic build succeeded with 0 warnings and 0 errors. Diagnostic zip:
  101965 bytes, SHA-256
  `7C20EB9876A18AEAB507A25B0401A1204A7FD6DAED6F0D4AA1E339E317F6A178`.
  It contains the test-only `plugins/LevelFrameworkExtended.dll` (202240 bytes, SHA-256
  `A1C55BC9EA45B27B80E907B5E511943221367F443AE68672C31162E524256DC3`)
  and unchanged `data/Blasphemous.NewbieEltonLibs.dll` (65536 bytes, SHA-256
  `79F362EA4DD2402C99F06401CF80C800985E90E5EBA46F22BB709F27AE7C2761`). The original final
  Release zip remains 101581 bytes with SHA-256
  `1C0448D462AD00A0B3C5FC5001DC1F25E63EDD94E3D917F0D5D3D94C0724EE12`.

### Temp fixture and session

- Before changing the profile, the previous authorized animation diagnostic fixture (202 bytes,
  SHA-256
  `0306C4DC5DB34DE16AF1EC2E9F419ABF192D26E7AD3CB26A1ACE07C6686DF269`)
  was backed up byte-for-byte to
  `%TEMP%\bfle217-diag-trap-profile-20261231-2127\D08Z01S01.before.json`; source and backup
  hashes matched and no Blasphemous process was running.
- The new approved 290-byte D08 fixture has SHA-256
  `178EEDCCD59AD7A4C1124F64FC076CABF677BB8DC5F98EFF2D4B0BA8B3959DCD`.
  Its additions are stock `trap-bell-face`, id `diag-trap-target-1`, at `(-100, 10, 0)`, then
  canonical `enemy-brassRinger`, id `diag-trap-owner-1`, at `(-70, 8, 0)`; modifications and
  deletions are empty. The trap is placed first so it is active when the test hook runs at
  Chime preparation.
- Helper session `02ae69288eef4bd395f6700ab336487e` deployed the two-file diagnostic artifact
  and launched the profile-local game once at about 21:32:29 (+08:00), PID 34336. At 21:32:54
  the process was running and responding, the deployed plugin hash matched the diagnostic hash
  above, the fixture matched its hash above, and the original final Release zip remained
  unchanged. Helper startup evidence was `launched`, `mod_loaded`, `ready`; shared-profile
  startup warnings are the same unrelated categories, and startup is not gameplay evidence.

### Player report, complete snapshot and verdict

The player was asked to enter D08, let the Chime naturally ring at least four times without
first killing it, compare each ring with the stock trap effect, and only then attack the Chime
to confirm it remained vulnerable and killable. The clear report bound to this handoff was:

> 全部按预期。无可见异常。继续任务

The player did not separately itemize a numeric bell count, key sequence or clock time, so
those are not reconstructed. `全部按预期` confirms the observation list actually supplied
(including at least four natural rings, no corresponding stock trap effect, normal Chime
activity and a vulnerable/killable enemy); it does not claim that the player stood in the
trap area to absorb a native shockwave, which was not requested and should have been
suppressed. The logs below are independent auxiliary evidence, not a substitute for that
report.

- After the clear report, the helper captured the complete logs at
  `2026-12-31T13:35:59.757633Z` (21:35:59 +08:00). Process state was `exited`, snapshot state
  `complete`, and stop was not requested or performed. BepInEx snapshot: 221283 bytes, 1260
  lines, SHA-256
  `863ADD8C41A977C87DC2896259D21AF83264BEFD982926936ECACCC059189C1D`.
  Unity snapshot: 291975 bytes, 3599 lines, SHA-256
  `F54DE6B296A850B2C2438B618B17C84A0B3B7702D69AB8A944DC4CF4F3D2F82F`.
- D08 was applied once in this session and both object types were prepared. Before production
  preparation, the diagnostic hook logged exactly once (BepInEx line 1211; Unity line 3478):
  `[BFLE217-DIAGNOSTIC] injected fault=TrapAnimatorDisabled edit='diag-trap-owner-1' trapObject='trap-bell-face' matchedShockTraps=1 trapAnimatorEnabled=False; test-only hook ran before production preparation.`
  The injection thus found exactly the one active matching stock trap and disabled only that
  trap's Animator; it did not touch the Chime Animator or invoke dispatch.
- The product emitted exactly two target warnings across the whole session. At BepInEx line
  1223 (Unity 3502):
  `[enemy-brassRinger] mode=TrapDispatchSkipped edit='diag-trap-owner-1' scene='D08Z01S01_LOGIC' linkage=TrapFacilitiesUnavailable providerReadiness=Ready; only this Chime's trap dispatch was skipped.`
  At BepInEx line 1235 (Unity 3538) the second bell emitted the bounded repeat summary:
  `...[same linkage=TrapFacilitiesUnavailable providerReadiness=Ready] repeated=2 (further bells in this state are counted silently); only this Chime's trap dispatch was skipped.`
  There is no later target warning or error after that summary, matching the expected first
  warning plus one repeat-count summary and later silence. The player confirmed the at-least-
  four-ring protocol as expected; the quiet later bells are intentionally not individually
  logged.
- After the second warning the Chime remained available to normal combat and was killed by the
  player. BepInEx lines 1248, 1250, 1252 and 1254 record four `PenitentSimpleEnemyHit` audio
  events, lines 1249/1251/1253/1255 raise `SHOW_ENEMY_BAR`, and line 1256 raises one
  `ENTITY_DEAD`; the session then saves/disposes normally. This is consistent with the
  player's report that the Chime remained visibly active, received player hits and could be
  killed. The generic events do not identify the victim by name; their association with the
  placed Chime uses the player's report and single-Chime fixture. There are no further
  `TrapDispatchSkipped` warnings after the death. No `PenitentMagicDamage` event (a player-hit
  audio path) appears in this short run, so this run does not independently add a separate
  demonstration of the Chime damaging the player; the earlier supported T3 run and the
  unchanged combat policy are not overwritten by that absence.
- Neither snapshot contains a target `NullReferenceException`, native Animator
  `GotoState`/`Invalid Layer Index`, `TerminalSkip`, guard installation failure,
  `MissingManager`, `MissingAnimation`, or repeated warning/error. Shared-profile warnings and
  the pre-existing Editor Mode JSON/Editor diagnostics and Custom Backgrounds probe remain
  unrelated. Existing Debug Mod toggles (`Info_Display`, `Hitbox_Viewer`, hitbox camera creation
  and `Free_Cam`) are disclosed as observation-method context; this was again not a mod-free
  environment. No claim is made that a hitbox viewer was necessary for or itself proves the
  reported gameplay outcome.

**Verdict: PASS for the controlled unsupported-trap-facilities diagnostic.** The stock trap was
present and its Animator was specifically disabled before production preparation. The product
allowed the healthy Chime to remain an active combatant while the guard suppressed only its
out-of-service trap dispatch with the exact `TrapFacilitiesUnavailable` category at `Ready`
provider state. Diagnostics were bounded to the first warning and `repeated=2`; the player saw
no trap effect at any ring and no visible anomaly, then killed the still-vulnerable Chime
without further dispatch warnings. This is evidence for the guard's facilities-unavailable
refusal under a disclosed test-only fault, not an unmodified final Release run. It also does
not retroactively turn the earlier no-trap Chime-only no-op into a guarded refusal, nor prove
arbitrary other unavailable states (missing triggerer/manager, wrong scene, etc.).

## Closure and verification limits — 2026-12-31

The approved work for this runtime-validation round is complete. The evidence separates these
outcomes rather than collapsing them into one pass:

- On the unmodified final Release, the earlier player runs support the healthy Chime's visible
  spawn and behaviour, combat and death, the single-Chime scope, and the supported linked-trap
  path with repeated natural rings, visible stock trap effects, and recovery after death and
  respawn. The earlier minimal Chime-only run still did not positively demonstrate trap
  dispatch, and its no-effect result is not relabelled as a guarded refusal.
- The animation-capability and trap-facility diagnostics each passed **only in their disclosed
  test-only artifacts and player-observed scope**. They demonstrate the intended activation
  denial and degradation diagnostic respectively; they are not evidence that unmodified Release
  handles those injected states, nor that every other unsupported linkage/provider state has
  been exercised.
- The complete repository test command `dotnet test Blasphemous.LevelFrameworkExtended.Tests
  --nologo -v q` exited 0 after the diagnostics. No product source was changed for either
  controlled-fault run; the diagnostic hooks existed only in the separately built temporary
  copies. No commit, push, pull request or merge was performed in this round. Product changes
  and this implementation record remain uncommitted in the worktree.
- **Packaging incident and restoration:** running that test command triggered the project's
  `PackageMod.targets` packaging step with the Debug build and temporarily overwrote
  `publish\LevelFrameworkExtended.zip` with a 106265-byte package
  (`DE0AF6C81CEFF8730A57714763E303E4A8BF30A99905709BB5CE95275E8CBBBF`) containing the
  210944-byte Debug DLL (`30781FA4E8C192A3F0903296F39C39A9A4B605355B68EC6622153A033991DDBD`).
  The original Release DLL in `bin\Release` had not been replaced; it was preserved in a
  timestamped temporary recovery directory together with the data DLL, both with the hashes
  recorded above. A `dotnet build Blasphemous.LevelFrameworkExtended.csproj --configuration
  Release --no-restore` then rebuilt the package from those Release binaries. The resulting
  package again has exactly **101581 bytes** and SHA-256
  `1C0448D462AD00A0B3C5FC5001DC1F25E63EDD94E3D917F0D5D3D94C0724EE12`; its publish plugin
  again has 200192 bytes and SHA-256
  `FF057F399CC6A8C835C6DC4BE325F207D6CB9845679D5047E1FE1DAFD9003FF5`. Only the zip's
  filesystem modification time changed on restoration. The build reported 0 warnings and
  0 errors. This restores the original package contents and hash, but is not a claim that the
  packaging target is side-effect free or that the recorded incident was absent.

Runtime acceptance therefore remains **partial for #217 overall**, despite all three supported
and controlled-fault outcomes now recorded. In particular, the final dispositions do not
establish arbitrary malformed animation shapes outside the disclosed injected condition,
other trap-provider states outside the facilities-unavailable condition, multi-Chime or
shared-provider edge cases, or release readiness of uncommitted changes. Issues #217 and #213
are not closed by this record. The disposable profile still reflects the last approved
diagnostic deployment unless separately restored; no further launch or profile change was
made while closing this round.

## Controlled multi-Chime/shared-provider diagnostic — 2027-01-01

### Authority, scope, and artifacts

After reviewing the earlier controlled results, the user approved one further diagnostic
launch for two `enemy-brassRinger` additions sharing one target provider. The proposed scope
was: both Chimes remain active and fight normally; neither produces the deliberately disabled
stock trap bell/effect; both remain killable; after one is killed the other still acts and
attempts its bell; reload/respawn behavior and diagnostics are observed; any ambiguity is
recorded as partial or unknown. The disposable profile was the same authorized Real profile.
The game installation, production assets, repository fixtures, product source, and frozen
final Release package were not changed. No second launch or cleanup was performed.

The test-only package was the already recorded
`%TEMP%\bfle217-diag-trap-20261231-2124\artifacts\LevelFrameworkExtended.diag-trap.zip`
(101965 bytes, SHA-256
`7C20EB9876A18AEAB507A25B0401A1204A7FD6DAED6F0D4AA1E339E317F6A178`). Its plugin DLL has
202240 bytes and SHA-256
`A1C55BC9EA45B27B80E907B5E511943221367F443AE68672C31162E524256DC3`. It is distinct from
the frozen final Release package (101581 bytes, SHA-256
`1C0448D462AD00A0B3C5FC5001DC1F25E63EDD94E3D917F0D5D3D94C0724EE12`; DLL 200192 bytes,
SHA-256 `FF057F399CC6A8C835C6DC4BE325F207D6CB9845679D5047E1FE1DAFD9003FF5`).

The temporary profile fixture was a 468-byte JSON document with SHA-256
`32D7E0EF075EF0FA0C22CFBFEF0B4FEB18B0F3911E79B4A41C62744FE822AE92`. Its ordered
additions were `trap-bell-face` id `diag-trap-target-1` at `(-100, 10, 0)`,
`enemy-brassRinger` id `diag-trap-owner-1` at `(-70, 8, 0)`, and `enemy-brassRinger` id
`diag-trap-shared-2` at `(-84, 8, 0)`; modifications and deletions were empty. The original
853-byte profile fixture was backed up before replacement to
`%TEMP%\bfle217-diag-multi-profile-20270101-101401\D08Z01S01.original.json` (SHA-256
`0207D00ECE43C62753627FFF0947CAA7B892688B5A4BDC8F440B942FE67019D1`). The temporary helper
copy was `%TEMP%\bfle217-helper-diag-trap-20261231-2128\scripts\blasphemous_modding_test.py`;
the installed helper was not edited.

The helper `run --configuration Release --artifact ... --startup-timeout 60` returned exit
code 0 for session `77fd1c9c1ea848c6bd369d935ce50498`, PID `6148`, launcher
`Blasphemous.exe` in that profile. The launch attempt was 2027-01-01 10:14:51 +08:00, the
process manifest records `started_at` 10:14:53.801632 +08:00, and the product reached
`mod_loaded`/ready at 10:15:06. These startup facts are lifecycle evidence only, not gameplay
evidence. The deployed profile plugin had SHA-256 `A1C55BC9...` and the fixture remained the
468-byte proposal throughout the run.

### Player observation

The player report bound to this session was: **“两只怪物动作都正常，但铃铛不被触发，测试项均无异常。判断是否通过并继续”**.
The player was asked to move naturally, fight both Chimes, ring bells repeatedly, kill one
and then the other, test reload/respawn behavior, and report visible effects and anomalies.
No exact key presses, per-action timestamps, or player-counted ring totals were supplied, so
those details are **unknown** and are not reconstructed from logs. “铃铛不被触发” is read
as the expected absence of the deliberately disabled stock trap bell/effect; the logs below
show that both Chime instances did reach the bell-dispatch path. The player reported both
Chimes' actions normal and no visible anomaly.

### Complete snapshot evidence

The snapshot was collected only after the player's explicit report. The manifest records
`snapshot.status=complete`, `capture_condition=process_exited`,
`captured_at=2027-01-01T10:20:35.03583+08:00`, `stop_decision=not_requested`, and PID 6148
`exited`. The helper did not kill the process. The copied BepInEx log is 221892 bytes,
1532 lines, SHA-256
`2DC5B90FF4F09CA4A9F9F12B0824D47679EFC3A2CCC36039F4FFE57263D16949`; the copied Unity log
is 307227 bytes, 4339 lines, SHA-256
`B501E4FE3516D35F23E533106EBB52C456B490321400F8168A3470C65783C115`.

The BepInEx log records three fresh D08 loads. On each load the diagnostic hook found the
single active `SHOCK` trigger and disabled that trap animator before preparation:

| Fresh D08 load | BepInEx lines | Injection | First `TrapDispatchSkipped` | `repeated=2` summary | Hit events | Enemy-bar events | `ENTITY_DEAD` |
| --- | --- | --- | --- | --- | ---: | ---: | ---: |
| 1 | 1047–1235 | L1074 | shared L1086; owner L1087 | shared L1090; owner L1091 | 8 | 8 | 2 |
| 2 | 1236–1394 | L1271 | shared L1280; owner L1281 | shared L1307 | 7 | 7 | 1 |
| 3 | 1395–1532 | L1430 | shared L1442; owner L1443 | shared L1469 | 8 | 8 | 2 |

Across the session: **3** successful injections and **0** `INJECTION_FAILED`; **10**
`TrapDispatchSkipped` events (4 for `diag-trap-owner-1`, 6 for `diag-trap-shared-2`),
including **4** `repeated=2` summaries; **0** skipped dispatches with a linkage other than
`TrapFacilitiesUnavailable`; **23** `PenitentSimpleEnemyHit`, **23** `SHOW_ENEMY_BAR`, and
**5** `ENTITY_DEAD` events. Every skip reports `linkage=TrapFacilitiesUnavailable
providerReadiness=Ready`. `repeated=2` is emitted exactly at the second suppressed dispatch;
later same-state suppressions are intentionally silent. Thus the log establishes at least
two dispatch attempts by each Chime on load 1, at least two by the shared Chime and one by
the owner on each of loads 2 and 3, but it does not expose later unlogged attempt counts or
name the victim of each generic hit/death event. The player observed both Chimes acting
normally. After the third load's deaths, the log records one Prie-Dieu use (L1482), one
respawn (L1489), then MainMenu (L1512) and EXIT_GAME (L1523); direct post-respawn ringing
was therefore not observed. Two door round trips produced the three D08 loads, so reload
persistence of both placements is observed even though a single process stayed alive.

The planned expectation had been one injection. The diagnostic hook runs on every fresh D08
load, so three reloads produced three successful injections, each matching the single
active target trap before preparation. This is a deviation in the temporary test harness's
per-load behavior, not a product behavior or anomaly; there was no injection failure.

Targeted scanning found **0** occurrences of `NullReferenceException`, `Animator.GotoState`,
`Invalid Layer Index`, `TerminalSkip`, `missingCapability=AnimatorDisabled`, or
`INJECTION_FAILED`. Existing unrelated BepInEx/Unity noise (the malformed Editor Mode
`D03Z01S02.json` import, the CustomBackgrounds probe logo, and unrelated menu/font warnings)
was still present and is not claimed absent. No Chime-specific exception or unbounded
diagnostic was found.

### Verdict and limits

**PASS for the controlled multi-Chime/shared-provider facilities-unavailable diagnostic
only.** Combined player and auxiliary log evidence supports two active, normal-acting,
vulnerable Chime instances sharing one target provider; per-instance independent suppression;
bounded first-warning/second-summary diagnostics on each fresh load; continued activity and
combat events; reload persistence; and absence of target exceptions. The player's report is
the authority for visible activity and absence of visible anomalies; logs only corroborate
that both instances reached dispatch and that the bounded diagnostic state was active.

This result is not an unmodified final Release run. It does not demonstrate outgoing
Chime-to-player damage, non-interference with unrelated enemies or traps, other provider
states or animation shapes, or direct post-PWR-respawn ringing. Exact player inputs and
per-action times/counts are unknown. The multi-instance/shared-provider gap in the earlier
controlled facilities-unavailable evidence is now covered only to the extent above; #217
overall and #213 remain open for the remaining boundaries and final acceptance.

After the complete snapshot and player report, and with no game process running, the
original 853-byte D08 profile fixture was restored from its backup and rechecked (SHA-256
`0207D00ECE43C62753627FFF0947CAA7B892688B5A4BDC8F440B942FE67019D1`); the backup was
unchanged. The diagnostic plugin remains deployed in the disposable profile because no
cleanup or redeployment was authorized or performed. The repository still has no product
code change from this diagnostic; only this implementation record is updated.

## Controlled non-interference diagnostic — 2027-01-01

### Authority, scope, artifacts, and fixture

After the multi-Chime result, the user separately approved one further diagnostic launch
with two deliberately suppressed Chimes and unrelated objects in the same D08 fixture. The
proposed observations were: both Chimes remain visible and act and ring normally while the
deliberately disabled target trap produces no effect; the unrelated `enemy-newFlagellant`
acts normally and remains vulnerable and killable; the unrelated `trap-spear` still hurts
the player normally; and no visible anomaly occurs. Ambiguous or unobserved items were to
remain unknown. This approval covered one launch of the concrete proposal only, on the same
authorized disposable Real profile. No game installation, production asset, repository
fixture, product source, or frozen final Release artifact was changed.

The test-only artifact was the same diagnostic archive already used for the controlled
facilities-unavailable runs:
`%TEMP%\bfle217-diag-trap-20261231-2124\artifacts\LevelFrameworkExtended.diag-trap.zip`
(101965 bytes, SHA-256
`7C20EB9876A18AEAB507A25B0401A1204A7FD6DAED6F0D4AA1E339E317F6A178`). Its 202240-byte
plugin DLL has SHA-256
`A1C55BC9EA45B27B80E907B5E511943221367F443AE68672C31162E524256DC3`. This remains distinct
from the frozen final Release archive (101581 bytes, SHA-256
`1C0448D462AD00A0B3C5FC5001DC1F25E63EDD94E3D917F0D5D3D94C0724EE12`; DLL 200192 bytes,
SHA-256 `FF057F399CC6A8C835C6DC4BE325F207D6CB9845679D5047E1FE1DAFD9003FF5`).

The approved proposal was saved as
`%TEMP%\bfle217-diag-noninterference-proposal-20270101\D08Z01S01.proposed.json`, 501 bytes,
SHA-256 `DAD7A1FFD9A5AC44A9D57A63464D1DD74222E06C17EC8A1328C314EDB87A4591`. Its ordered
additions, with empty modifications and deletions, were:

| Type | Edit id | Position |
| --- | --- | --- |
| `trap-bell-face` | `diag-trap-target-1` | `(-100, 10, 0)` |
| `trap-spear` | `diag-unrelated-trap-1` | `(-36, 10, 0)` |
| `enemy-newFlagellant` | `diag-unrelated-enemy-1` | `(-48, 10, 0)` |
| `enemy-brassRinger` | `diag-trap-owner-1` | `(-70, 8, 0)` |
| `enemy-brassRinger` | `diag-trap-shared-2` | `(-84, 8, 0)` |

Before replacement, the original 853-byte D08 fixture was backed up to
`%TEMP%\bfle217-diag-noninterference-profile-20270101-103444\D08Z01S01.original.json`; source
and backup had SHA-256
`0207D00ECE43C62753627FFF0947CAA7B892688B5A4BDC8F440B942FE67019D1`. The approved
proposal was written to the disposable profile only for this run. The launch used the same
temporary helper copy at
`%TEMP%\bfle217-helper-diag-trap-20261231-2128\scripts\blasphemous_modding_test.py`;
the installed helper and game were not edited.

The helper returned exit code 0 for Test session
`49988a60234546b8a68216d33b255e65`, configuration `Release`, tracked PID `26984`. The
manifest records creation at 2027-01-01 10:35:17.350751 +08:00 and process start at
10:35:19.748533 +08:00. Startup evidence reached `mod_loaded`/ready. These are deployment
and startup facts, not gameplay evidence. Both planned profile files completed deployment:
the plugin DLL above and `data/Blasphemous.NewbieEltonLibs.dll` (65536 bytes, SHA-256
`79F362EA4DD2402C99F06401CF80C800985E90E5EBA46F22BB709F27AE7C2761`). The manifest has
`session_state=active`, `status=deployed`, and `cleanup_state=pending`.

### Player observation and disposition

The report bound to this session was: **“确认全部测试项无误。继续任务”**. The player did not
itemize a separate verdict for each object, an exact key sequence, per-action clock times,
or player-counted ring, hit, or death totals. Those details are **unknown** and are not
reconstructed from logs or assumed controls. The report is read as confirming the concrete
test items presented before the run, with no visible anomaly:

| Proposed observation | Player-reported result | Disposition |
| --- | --- | --- |
| Both Chimes visible, acting and ringing normally; disabled target trap produces no effect | All test items correct | **PASS as reported within the controlled fixture.** |
| Unrelated `enemy-newFlagellant` behaves normally, can be damaged and killed | All test items correct | **PASS as reported within the controlled fixture.** |
| Unrelated `trap-spear` still hurts normally | All test items correct | **PASS as reported within the controlled fixture.** |
| No visible interference or anomaly | All test items correct; no anomaly reported | **No anomaly reported for the observed run.** |

**Verdict: PASS for the controlled non-interference scope only.** The player report is the
authority for visible Chime behavior, the unrelated enemy and trap outcomes, and absence of
visible anomaly. The diagnostic package deliberately injects the target-trap fault and is
not the unmodified final Release. Exact action times and counts are unavailable.

### Complete snapshot evidence

Only after that explicit report, the helper collected both snapshots. The manifest records
`snapshot.status=complete`, `capture_condition=process_exited`,
`captured_at=2027-01-01T02:40:41.325233+00:00` (10:40:41.325233 +08:00),
`stop_decision=not_requested`, and PID 26984 `exited`. No stop was requested and no process
was terminated. The copied BepInEx log is 279025 bytes, 1806 lines, SHA-256
`0a1d73c799d9e9dd76408ae55ecaf59c9c2af27821baab07c12da2d3dd14d989`; the copied Unity log
is 386912 bytes, 5383 lines, SHA-256
`f26edf56177c70587532a78e7371be8a4cb512fdd320823b0829d2308e7dd1f2`. Both on-disk copies
matched the manifest and recorded hashes.

- The BepInEx log records two fresh D08 loads, at L1278 and L1647. Each load successfully
  injected the target-trap fault before production preparation: L1306 and L1682 each report
  `injected fault=TrapAnimatorDisabled`, `edit='diag-trap-owner-1'`,
  `trapObject='trap-bell-face'`, `matchedShockTraps=1`, and `trapAnimatorEnabled=False`.
  There were **2 successes and 0** `INJECTION_FAILED` records. As in the multi-Chime run,
  the temporary hook runs per fresh D08 load; that repeat is test-harness behavior, not a
  product defect.
- Each load records the two bounded first warnings for `diag-trap-shared-2` then
  `diag-trap-owner-1` (L1320–1321; L1694–1695), followed by the two `repeated=2` summaries
  (L1335–1336; L1714–1715). That is **8** logged `TrapDispatchSkipped` records total: 4 for
  each Chime id, consisting of 4 first warnings and 4 summaries. Every record has
  `linkage=TrapFacilitiesUnavailable providerReadiness=Ready`. The summary is emitted at the
  second suppressed dispatch and later same-state attempts are silent, so each Chime reached
  at least two suppressed attempts on each of two loads. The logs do not expose a total
  number of later bell attempts.
- Every logged skipped dispatch names only `diag-trap-shared-2` or `diag-trap-owner-1`.
  There are no skipped-dispatch records for `diag-unrelated-enemy-1` or
  `diag-unrelated-trap-1`. This corroborates that the production guard suppressed only the
  two Chime dispatches under test; it does not by itself establish the unrelated objects'
  visible effects.
- Both unrelated custom types were prepared from the fixture: `trap-spear` at L1216 and
  `enemy-newFlagellant` at L1217. The BepInEx log later records
  `Starting using: ACT_NewFlagellantExecution(Clone)` at L1749, progress flag
  `NEWFLAGELLANT_EXECUTED_FOR_AC27` at L1757, and
  `Finished using: ACT_NewFlagellantExecution(Clone)` at L1760. This corroborates that the
  unrelated enemy was present in the loaded fixture and reached its native execution
  interaction/progression; it does not name every damage source or prove each reported
  hit/death. The player report remains the authority for the unrelated enemy's normal
  vulnerability/killability and for `trap-spear` still hurting normally. The logs do not
  attribute a player hit to `trap-spear`, and that attribution is not inferred here.
- Targeted scans of both complete logs found **0** occurrences of `NullReferenceException`,
  `Animator.GotoState`, `Invalid Layer Index`, `TerminalSkip`,
  `missingCapability=AnimatorDisabled`, `INJECTION_FAILED`, or an unexpected Chime-specific
  diagnostic. The logs are not globally error-free: BepInEx still contains the pre-existing
  malformed external `Modding/levels/Editor Mode/D03Z01S02.json` import error at L75 and
  Custom Backgrounds' rejection of its own invalid `probe-animated-invalid-duration` logo at
  L106. Those unrelated profile errors are disclosed, not suppressed or relabelled.

### Limits and profile state

This controlled pass covers only the injected disabled target trap plus the one unrelated
`trap-spear` and one unrelated `enemy-newFlagellant` in this fixture. It is not evidence
that unmodified final Release handles unsupported animation or linkage naturally, nor does
it cover other provider states, other animation shapes, vanilla Chime Ringers, other
unrelated objects, or broader gameplay. Player inputs, exact action times, and per-object
repetition counts are unknown. The test package remains distinct from the frozen Release
artifact, and #217 overall and #213 are not closed by this controlled result alone.

After the complete snapshot and with no game process running, the original 853-byte D08
profile fixture was restored from its backup and rechecked (SHA-256
`0207D00ECE43C62753627FFF0947CAA7B892688B5A4BDC8F440B942FE67019D1`); the backup was
unchanged. The diagnostic plugin (202240 bytes, SHA-256 `A1C55BC9...`) and its data DLL
remain deployed in the disposable profile because no cleanup or redeployment was authorized
or performed. No product source changed for this run; only this implementation record is
updated.

### User acceptance decision

After the evidence above and the prior controlled diagnostic results were summarized, the
user was explicitly asked how to complete #217 given that the controlled animation,
facilities-unavailable, multi-Chime/shared-provider, and non-interference runs used
test-instrumented packages rather than the unmodified final Release. The user selected:
**“接受现有受控诊断作为验收”** — accept the existing controlled diagnostics as acceptance.

This is the user's explicit acceptance/waiver of the remaining unmodified-final-Release,
uninjected unsupported-scene evidence for #217. It accepts the controlled results for their
disclosed scopes and closes the runtime acceptance evidence gap under that decision. It
does not convert the diagnostic package into the frozen Release artifact, prove unexercised
provider/animation states, or waive any separate merge approval. With the supported final
Release runs, the bounded controlled diagnostics, their recorded limits, and this explicit
user acceptance, the runtime evidence requested by #217 is complete for closeout.
