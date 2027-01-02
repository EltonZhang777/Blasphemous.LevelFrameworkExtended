# Issue #214 — Chime Ringer animation and trap seams

Status: **investigation complete for the current registration; implementation no-go**  
Ticket: #214, evidence child of #213  
Scope: read-only evidence and this implementation record. No production code, test hooks, game assets, profile,
staging fixtures, prior acceptance/verdict records, or GitHub state were changed.

## Decision in one paragraph

`enemy-chimeRinger` is registered at `Blasphemous.LevelFrameworkExtended/Components/EnemySpawnObjects.cs:67`
with a spawn template whose serialized `selectedEnemy` is **`CauldronNun.prefab`**, not the exported
`ChimeRinger.prefab`. The framework modifier renames the spawner and marker only; it never replaces
`EnemySpawnPoint.selectedEnemy`. Consequently the current creator instantiates a Cauldron Nun, and none of the
Chime animator, bell-event, or trap-dispatch code examined below runs on that clone. This is a wrong-donor /
spawn-template defect, not evidence that the exported Chime animator asset is missing. Repairing the donor is
outside #214–#216. Do not add a runtime workaround, terminal-skip the wrong clone, or alter shared enemy logic
to hide this registration defect.

The source-only review also supports the following answers **for a genuine Chime Ringer clone**. Its exported
controller has one layer and all four states addressed by its injector, and none of the Chime startup overrides
examined performs a missing-state or layer-index transition. The cast clip has one `RingAnimationEvent`; that event dispatches
scene traps but is not in the direct vulnerability/damage/death code path. However, destruction after death is
only performed by the Death state's `StateMachineBehaviour.OnStateExit`. A genuinely animation-less Chime is
therefore not a coherent limited combatant: losing that state also loses death cleanup. The approved outcome
for missing animation support is CR-06-A terminal skip, not limited combat. None of this makes a Chime terminal
decision applicable to the Cauldron Nun that the current registration actually creates.

The claimed native diagnostics `Animator.GotoState: State could not be found` and
`Invalid Layer Index '-1'` are not attributed here to a particular runtime frame. The recorded raw startup /
combat stack referenced by the ticket was not present in the repository or the accessible live issue threads,
and no game or Real-profile run was performed for #214. The registration defect is proven statically; who
emitted those two messages in a particular run remains an evidence gap, not something to invent from these
findings.

## Evidence roots and strength

Paths below are exact relative paths under these roots:

- `SRC` = `C:\Users\28090\Desktop\Games\Documents\渎神\渎神1\渎神 源码解包 仅Assembly-CSharp\Assembly-CSharp`
- `UNITY` = `C:\Users\28090\Desktop\Games\Documents\渎神\渎神1\渎神 unity文件解包3\渎神 unity文件解包3`
- `REPO` = this ticket's authoritative worktree; the first two paths in the decision are repo-relative.

`SRC` files are the supplied decompiler output and are cited by source line. `UNITY` YAML is serialized export
data, cited by asset line; GUIDs were resolved through adjacent `.meta` files. Repository code is quoted from
the current HEAD. Unity project navigation reported `ok`, no truncation, Unity `2017.4.40f1`; its prefab and
scene observations are flattened serializer evidence, not a running Editor. Existing repository records were
read only as prior evidence. No statement in this document is a new Unity runtime observation.

## 1. What the current Object Creator actually clones and enables

| Step | Verified fact | Evidence |
| --- | --- | --- |
| Registration | Type id `enemy-chimeRinger` loads `D02Z03S02_LOGIC`, path `CHARACTERS/ENEMIES/SPAWN`, with `EnemySpawnModifier("Chime Ringer", 0.10f)`. | `REPO/Blasphemous.LevelFrameworkExtended/Components/EnemySpawnObjects.cs:67` |
| Clone settings | `Apply` renames the spawner, gets its existing `EnemySpawnPoint`, sets spawn flags and `EntityName = "Chime Ringer"`, adds `EnemySpawnMarker`, and disables cloned renderers. It does not assign `selectedEnemy`, replace a prefab, or add a Chime component. | same file `:99-124` |
| Deferred activation boundary | `EnemySpawnActivator.Start` waits one frame, requires `point.SpawnedEnemy != null`, positions that already-created enemy, invokes `OnEnemyReady` while it is inactive, calls `SetActive(true)`, then `WakeLateSpawn`. `WakeLateSpawn` can enable behaviours and set a target; it cannot change the entity's type. | same file `:171-220` |
| Native creation | `EnemySpawnPoint.CreateEnemy` instantiates its own `this.selectedEnemy`; the created `Enemy` becomes `SpawnedEnemy`; `SetEntityName` only changes the GameObject's display name. If the configured clone is inactive, it calls `SetActive(false)` on that instantiated object. | `SRC/Tools/Level/Layout/EnemySpawnPoint.cs:88-135`, `:164-175` |
| The loaded donor scene | The scene's `SPAWN` GameObject is fileID `10`; component `&310` uses `EnemySpawnPoint.cs.meta` GUID `3192a6214d65d2e0d04619b4615d7819`; its serialized `selectedEnemy` is `{fileID: 1552116744045108, guid: 2809393ad13e957469fe515f7cf1e51f, type: 2}`. | `UNITY/Assets/#Design/#CVSTODIA/D02 - Convent District/D02Z03 - Convent/D02Z03S02 - Convent/D02Z03S02_LOGIC.unity:4368-4392`, especially `:4376`, `:4388`; `UNITY/Assets/Scripts/Assembly-CSharp/Tools/Level/Layout/EnemySpawnPoint.cs.meta:2` |
| Resolution of that GUID | GUID `2809393ad13e957469fe515f7cf1e51f` belongs to `Assets/Prefab/CauldronNun.prefab`; scanner resolution reports that path and the same GUID. FileID `1552116744045108` is that prefab's root GameObject `CauldronNun`. | `UNITY/Assets/Prefab/CauldronNun.prefab.meta:2`; `UNITY/Assets/Prefab/CauldronNun.prefab:29-34` |
| The clone's identity | The Cauldron Nun root carries `CauldronNunBehaviour` (script GUID `1aafd6a30f91ead6cd18f44ccc3b1367`) and `CauldronNun` (GUID `bede24a13ec34ea3f4e3addc4dbf0feb`, serialized `Id: EV14`, `EntityName: NOVICE_OF_THE_CHARRED_VISAGE`). Its injector is `CauldronNunAnimatorInyector` and its controller is `CauldronNun.controller` GUID `f1b069921bca8f8499354f46cbe8e0ed`. | `UNITY/Assets/Prefab/CauldronNun.prefab:126-157`, `:360-369`, `:435-446`; `UNITY/Assets/Scripts/Assembly-CSharp/Gameplay/GameControllers/Enemies/CauldronNun/AI/CauldronNunBehaviour.cs.meta:2`; `UNITY/Assets/Scripts/Assembly-CSharp/Gameplay/GameControllers/Enemies/CauldronNun/CauldronNun.cs.meta:2`; `UNITY/Assets/Scripts/Assembly-CSharp/Gameplay/GameControllers/Enemies/CauldronNun/Animator/CauldronNunAnimatorInyector.cs.meta:2`; `UNITY/Assets/AnimatorController/CauldronNun.controller.meta:2` |

The exported authentic Chime asset is a different object:
`UNITY/Assets/Prefab/ChimeRinger.prefab.meta:2` has GUID `f1adfc437a0891d49905c359bd4c0fc8`, and the
prefab root is `ChimeRinger`. The repo audit already establishes the relevant cloning rule: the id must own
the components carried by the instantiated subtree (`REPO/docs/registration-audit.md:27-40`). Its `enemy-EV05`
row (`:95`) resolved a mismatch through the spawner's serialized `selectedEnemy`; the method applies here even
though that older row reached a different verdict on shared class identity. Cauldron Nun and Chime Ringer are
different C# entity classes, not two names for one entity.

### Why this is the decisive root cause

- The registration's explanatory comment says the prefab reference is already serialized on the cloned
  spawner (`EnemySpawnObjects.cs:16-20`). For this entry that serialized reference is the wrong template.
- `EntityName = "Chime Ringer"` and `point.EntityName` affect naming/diagnostics. Neither causes an instance of
  `ChimeRinger`, adds `ChimeRingerBehaviour`, or changes `selectedEnemy`.
- On the actual clone, the entity type is `CauldronNun`. `CauldronNunBehaviour.OnStart` builds its own
  `CauldronTrap` list and its periodic `PullChain` / `TriggerAllTraps` route belongs to Cauldron Nun
  (`SRC/Gameplay/GameControllers/Enemies/CauldronNun/AI/CauldronNunBehaviour.cs:18-24`, `:27-40`, `:63-75`);
  its prefab serialized `trapTriggerer` is null (`UNITY/Assets/Prefab/CauldronNun.prefab:143`). These are not
  Chime's `GlobalTrapTriggerer` or bell event.
- Therefore a probe, guard, or prefix restricted to `ChimeRingerBehaviour` or
  `ChimeRingerAnimatorInyector` has **no target on an object created by the current registration**. Applying
  anything to `CauldronNun` instead would affect vanilla Cauldron Nuns and is expressly not Chime-owned.
- The authentic Chime prefab and controller exist in the export. That contradicts the diagnostic hypothesis
  "missing animator asset" at the exported-data level. It does not by itself prove how a built game resolves
  every asset, nor prove that the reported native messages came from this wrong clone. Those require the raw
  stack/runtime evidence that is absent here.

## 2. Authentic Chime animator profile and startup path

### Serialized controller and required states

- `UNITY/Assets/Prefab/ChimeRinger.prefab:362-378`: enabled `Animator` on the Sprite child with
  `m_Controller` `{fileID: 9100000, guid: bb28571fa5f3ca24081e4e956ea8e19d, type: 2}`.
- `UNITY/Assets/AnimatorController/ChimeRinger.controller.meta:2` resolves that GUID to
  `UNITY/Assets/AnimatorController/ChimeRinger.controller`.
- `UNITY/Assets/Prefab/ChimeRinger.prefab:415-426`: same child carries `ChimeRingerAnimatorInyector` and its
  serialized `OwnerEntity` is the root `ChimeRinger`.
- The controller declares trigger parameters `CAST`, `DEATH`, `HURT` and exactly **one** layer,
  `Base Layer` (`UNITY/Assets/AnimatorController/ChimeRinger.controller:3-41`).
- Its state machine has default state **Idle** and states **Cast**, **Hurt**, **Death**
  (`...ChimeRinger.controller:42-68`, `:93-119`, `:168-194`, `:227-253`, `:299-324`).
- Transitions used by the injector: Idle `CAST` → Cast; Idle `HURT` → Hurt; AnyState `DEATH` → Death. Cast and
  Hurt return to Idle on exit time; Death has exit time and no conditions. Death carries the enabled
  `ChimeRingerDeathBehaviour` script GUID `bd66e3394d790216401e07b7d6e4d300`
  (`...ChimeRinger.controller:69-92`, `:120-167`, `:195-226`, `:254-298`, `:325-345`;
  `UNITY/Assets/AnimatorController/ChimeRinger.controller.meta:2`; `ChimeRingerDeathBehaviour.cs.meta:2`).

Thus the source-backed capability profile for the authentic asset is: an `Animator` linked to an
`ownerEntity.Animator` on the root; a controller with the `CAST`, `DEATH`, and `HURT` triggers; layer
`Base Layer` (index 0); default `Idle`, `Cast`, `Hurt`, and `Death`, including the death-state behaviour.
No second layer or named state outside this controller is referenced by Chime code.

### What `OnStart` really does

- `Entity.Awake` caches a child `Animator`; `Entity.Start` calls virtual `OnStart`
  (`SRC/Gameplay/GameControllers/Entities/Entity.cs:174-192`, `:245-252`).
- `EnemyBehaviour.Start` subscribes non-null sensors and calls virtual `OnStart`; base `OnStart` is empty
  (`SRC/Gameplay/GameControllers/Enemies/Framework/IA/EnemyBehaviour.cs:164-182`). It does not select a state
  or layer.
- `ChimeRinger.OnStart` calls `base.OnStart`, assigns the Penitent target, sets initial orientation
  (`SRC/Gameplay/GameControllers/Enemies/ChimeRinger/ChimeRinger.cs:56-61`). No animator operation.
- `ChimeRingerBehaviour.OnStart` calls `base.OnStart`, caches `ChimeRinger`, then reads
  `trapTriggerer.trapManager.GetSceneTrapLapse()` and `GetFirstTrapLapse()`. No animator operation
  (`SRC/Gameplay/GameControllers/Enemies/ChimeRinger/AI/ChimeRingerBehaviour.cs:18-24`).
- `EnemyAnimatorInyector.Start` assigns `EntityAnimator = OwnerEntity.Animator` when the owner exists and calls
  empty virtual `OnStart` (`SRC/Gameplay/GameControllers/Entities/Animations/EnemyAnimatorInyector.cs:31-43`).
  Its private `Awake` can log the project's `"Any or all of the properties have not been initialized"` error
  for a null serialized owner (`:16-23`), not either native diagnostic in the ticket.
- Runtime animator commands in this family are `SetTrigger` / `ResetTrigger` only:
  `ChimeRingerAnimatorInyector.Ring` sets `CAST`; `Death` sets `DEATH`; `Hurt` resets `DEATH` and `CAST` and
  sets `HURT` (`SRC/.../ChimeRinger/Animator/ChimeRingerAnimatorInyector.cs:10-45`). Neither base nor derived
  injector calls `GotoState`, `GetLayerIndex`, or a layer-weight API. A search of `SRC/**/*.cs` for those calls
  found no Chime call and no C# literal for the two native messages.

### Diagnostic attribution

The ticket says these messages were recorded from startup. In this checkout and the live issue bodies/comments
available on 2026-12-25, there is no raw log or managed stack to tie them to a callback, prefab, or frame.
There is no reachable source path here that performs `Animator.GotoState` from either cited `OnStart`; the
authentic serialized controller's referenced states and sole layer are present in the export. The exact
emitter of `Animator.GotoState: State could not be found` / `Invalid Layer Index '-1'` is therefore
**UNRESOLVED**, not proven to be Chime's `OnStart`. Do not write a test-only trigger or filter these strings.
If a real stack is later supplied, read it before attributing a native animator failure; the wrong donor finding
below already prevents this registration from exercising the authentic Chime startup path.

## 3. Bell animation event, trap dispatch, and combat coherence

### Event to dispatch, in order

1. `UNITY/Assets/AnimationClip/ChimeRinger_cast.anim:131-138` has exactly one event: time `0.48`,
   `functionName: RingAnimationEvent`, no data. The cast clip's motion is sprite sampling; stop time is
   `1.8900005`, loop off (`:111`, `:116`). The other three exported Chime clips contain no event hit.
2. `ChimeRingerBehaviour.OnUpdate` returns while `ChimeRinger.Status.Dead`; otherwise it adds
   `Time.deltaTime` to `_currentRingLapse`. At `>= ringLapse` it resets the counter and calls private `RingTheBell`
   (`SRC/.../ChimeRingerBehaviour.cs:27-40`, `:63-66`). `RingTheBell` only calls
   `AnimatorInyector.Ring()`, which sets trigger `CAST` if the animator property is non-null
   (`ChimeRingerAnimatorInyector.cs:26-33`). The trigger and cast clip are the animation-driven entry.
3. `ChimeRingerAnimatorInyector.RingAnimationEvent` returns if `OwnerEntity == null`, casts it to
   `ChimeRinger`, then calls `chimeRinger.Behaviour.TriggerAllTraps()` and
   `chimeRinger.Audio.PlayCall()` in that order (`...ChimeRingerAnimatorInyector.cs:48-57`). No catch or
   validation around dispatch.
4. `ChimeRingerBehaviour.TriggerAllTraps` immediately dereferences its own serialized `trapTriggerer` and calls
   `TriggerAllTrapsInTheScene()` (`...ChimeRingerBehaviour.cs:69-72`, field `:101`). In the authentic prefab,
   root `ChimeRingerBehaviour.trapTriggerer` points to the enabled attached
   `GlobalTrapTriggerer` on child `#Abilities/TrapTriggerer`; that component has `trapManager: {fileID: 0}`,
   `TriggerTrapID: SHOCK` (`UNITY/Assets/Prefab/ChimeRinger.prefab:126-145`, `:789-830`).
5. `GlobalTrapTriggerer.TriggerAllTrapsInTheScene` calls `this.trapManager.Trigger(this.TriggerTrapID)`
   (`SRC/Tools/Level/Actionables/GlobalTrapTriggerer.cs:19-22`); `TriggerTrapManager` filters its list for the
   same id and calls `Use()` on each match (`.../TriggerTrapManager.cs:31-38`). `TriggerBasedTrap.Use` is
   `OnUsed()` (`.../TriggerBasedTrap.cs:73-76`).
6. Only after that call returns does the injector play `ChimeRingerCall` via `Audio.PlayCall`
   (`ChimeRingerAnimatorInyector.cs:55-56`; `SRC/.../ChimeRinger/Audio/ChimeRingerAudio.cs:24-28`). If the
   event never runs, neither the call audio nor trap dispatch happens.

### What it changes on the enemy

On that direct path, `RingAnimationEvent` → `TriggerAllTraps` → `GlobalTrapTriggerer` → `TriggerTrapManager` →
`TriggerBasedTrap.Use` has no assignment to the enemy's `IsVulnerable`, life/damage stats, death state, or any
phase/encounter API. `ChimeRinger` has no phase code in its namespace; the searched namespace has no
`IsVulnerable`, encounter, or phase reference. `Enemy.IsVulnerable` is a public field
(`SRC/Gameplay/GameControllers/Entities/Enemy.cs:396`), writable by inherited
`EnemyAnimatorInyector.SetVulnerable` (`.../Animations/EnemyAnimatorInyector.cs:57-65`), but the Chime injector
neither calls nor overrides that facility. The bell event itself does not change vulnerability.

The enemy's hit path is separate: `ChimeRinger.Damage(Hit)` calls
`DamageArea.TakeDamage(hit,false)`; if `Status.Dead`, it disables the collider and calls
`Behaviour.Death()`, otherwise it flashes and calls `Behaviour.Damage()`; then it applies hit sleep timing
(`SRC/.../ChimeRinger/ChimeRinger.cs:104-118`). Base `DamageArea.TakeDamage` forwards its UnityEvent
(`.../Entities/DamageArea.cs:89-95`), and the generic entity damage path reduces life and raises
`OnDamaged` / death events (`.../Entities/Entity.cs:344-369`, `:395-413`). These are not called by the bell
callback. Chime's `Damage` and `Death` methods route to `HURT` / `DEATH` triggers as quoted above; the bell is
not a prerequisite for receiving damage.

Trap dispatch is nevertheless a real external side effect, not a harmless notification: `TriggerBasedTrap.Use`
either activates immediately or schedules `DelayedActivateTrap`; activation reuses `toInstantiate`, optionally
sets animator trigger `ATTACK`, and targets a `ShockwaveArea` component
(`SRC/Tools/Level/Actionables/TriggerBasedTrap.cs:34-70`). `ShockwaveArea` is a `Weapon` with its own damage
tick and attack path (`.../Actionables/ShockwaveArea.cs:12`, `:20-37`, `:64-68`), and subscribers to
`OnUsedEvent` are invoked too (`TriggerBasedTrap.cs:45-48`). Whether a particular dispatched shockwave hits
the Penitent, this Chime, or anything else depends on the chosen prefab, target masks, colliders, and live
physics/state; no scene trap instance or real run was audited here. The source proves only that the bell can
cause these external trap effects and does not directly mutate the Chime's vulnerability/phase/encounter
bookkeeping. It does not prove "no indirect damage to anyone" in every scene.

### Is limited combat coherent when animation support is missing?

**No, not from source.** The decisive dependency is death cleanup:

- On a lethal hit Chime calls only `Behaviour.Death()` after disabling its damage collider
  (`ChimeRinger.cs:107-111`).
- `ChimeRingerBehaviour.Death` only calls `AnimatorInyector.Death()` (`ChimeRingerBehaviour.cs:85-92`), which
  only sets trigger `DEATH` when the Animator property exists (`ChimeRingerAnimatorInyector.cs:10-23`). It
  does not destroy the GameObject or deactivate the entity.
- `ChimeRingerDeathBehaviour.OnStateEnter` caches the owner; `OnStateExit` calls
  `UnityEngine.Object.Destroy(this.ChimeRinger.gameObject)` (`SRC/Gameplay/GameControllers/AnimationBehaviours/Enemies/ChimeRinger/ChimeRingerDeathBehaviour.cs:16-30`).
  That is the only `Destroy` in the Chime namespace. The Death state in the authentic controller is the state
  carrying that behaviour. If the controller/that state cannot run, a lethal hit leaves a dead-statted object
  with its collider/behaviour cleanup unfinished rather than a cleanly removed combatant.
- Destruction has downstream semantics: `Entity.OnDestroy` removes the entity from the living list and raises
  `OnDestroyEntity` (`Entity.cs:195-202`); the framework registers the custom spawner against
  `OnDeath` and `OnDestroyEntity` (`EnemySpawnPoint.cs:139-155`, `:178-189`). Encounter bookkeeping outside
  Chime was not executed or traced in a runtime. The source already shows that no animation-independent
  Chime-owned removal path exists to substitute for this.

Likewise the only bell-to-trap call is delivered by the cast clip's event. A limited-combat design cannot claim
to preserve normal bell effects when that capability is missing. This record does not prove the complete
real-runtime encounter outcome; it proves enough source dependence to reject limited combat as the safe
default. **Where a real Chime clone lacks required animation support, the approved CR-06-A terminal skip is
the required outcome, before activation.** That conclusion is subordinate to the root-cause stop: the clone
the current creator actually produces is not a Chime at all, so deleting it would only conceal the wrong
registration.

## 4. What linkage `GlobalTrapTriggerer` really requires

There is no capability predicate in the game source: no `CanTrigger`, readiness flag, validation call, or
retry. The exact current algorithm is unconditional dereferences over mutable fields. The following are the
conditions a Chime-owned event-time policy would have to evaluate, and the limits of static proof.

| Concern | Source-proven behaviour | Consequence / evidence gap |
| --- | --- | --- |
| Triggerer instance | `ChimeRingerBehaviour.trapTriggerer` is a serialized reference, valid on the authentic prefab. `TriggerAllTraps` does not null-check it. | A missing/destroyed triggerer faults on that field before `GlobalTrapTriggerer` executes. Required for original call. |
| Initialization and provider cache | `GlobalTrapTriggerer.Awake` tests `trapManager == null` and only then assigns `FindObjectOfType<TriggerTrapManager>()`. Dispatch checks neither null nor initialization. No lazy lookup or retry exists. | A live triggerer with a null slot cannot be made ready by the bell call. If no manager exists when its one `Awake` runs, the slot stays null until some other code explicitly assigns it; ordinary dispatch then throws NullReferenceException at `Trigger`. `FindObjectOfType` selection among several managers is not scoped or deterministic in source. |
| Enabled state | `m_Enabled: 1` on authentic Chime triggerer; prefab manager field is null (`ChimeRinger.prefab:789-830`). `GlobalTrapTriggerer` and `TriggerTrapManager.Trigger` never read `enabled`, `isActiveAndEnabled`, or `Locked`. | Enabled is not a guard in the original algorithm. A directly invoked method on a disabled Unity component can still execute its C# body; disabled/destroyed-object and `Awake` lifecycle details require runtime verification. Do not pretend `enabled` is sufficient readiness. |
| Manager list initialized | `TriggerTrapManager.Trigger` runs `this.traps.FindAll(...)` without a null check (`TriggerTrapManager.cs:31-38`). `traps` is a public serialized `List<TriggerBasedTrap>` (`:41`). `LinkToSceneTraps` replaces it with `FindObjectsOfType<TriggerBasedTrap>()` (`:13-16`). The only C# caller found is `TriggerTrapManagerAutogenerator.Start`, only when it finds no manager; it creates one and immediately links (`TriggerTrapManagerAutogenerator.cs:11-24`). | Null list faults. An initialized empty list or no matching id completes without invoking a trap; it is a harmless no-op, but not evidence that any effect occurred. Source does not show an automatic relink for an existing serialized manager. |
| Active scope / chosen manager | `FindObjectsOfType` is the only discovery mechanism; there is no scene id, ownership, or destination parameter on either class. `TriggerTrapID` is fixed to `SHOCK` on Chime's prefab. | Link-time list contains whatever Unity returns at that moment; dispatch uses that captured list through the cached manager regardless of the bell's active scene. Additive/streaming objects are not automatically represented after the snapshot. Scene-local lifetime normally limits stale references, but reload/persistence/manager lifetime was not runtime-tested. |
| Matching traps and liveness | For each snapshot entry with `triggerID == id`, `Use()` is invoked. No enabled/current-state/locked/reactToPlayer/cooldown gate occurs in `Use` or `OnUsed`. | A matched disabled trap can still have `Use` called directly; state gates belong to trigger/damage entry points, not this dispatch. Destroyed/stale entries in a captured list and null `triggerID` dereferences need runtime evidence; nothing removes them at trigger time. |
| Trap facilities | With `maxDelay == 0`, `OnUsed` calls `ActivateTrap` inline. Otherwise it stores a random delay and starts a coroutine, then raises `OnUsedEvent`. `ActivateTrap` requires `PoolManager.Instance` and `toInstantiate` usable by `ReuseObject`; dereferences `ReuseObject(...).GameObject.GetComponent<ShockwaveArea>()`; guards only optional `animator`, then reads a child collider and stores cooldown/state. `TriggerBasedTrap.Start` eagerly calls `CreatePool(toInstantiate, 1)`, and `PoolManager.CreatePool` calls `prefab.GetInstanceID()` / `Instantiate(prefab)` without guards. `ReuseObject` requires an existing queue when `createPoolIfNeeded` is false and dequeues an instance. | Null prefab, missing pool/manager, missing `ShockwaveArea`, or broken pooled reuse can fault inside the original call; these are not validated by provider. Matching traps whose facilities are not ready make the call unsafe. Source alone does not prove every native pooling failure mode or deferred coroutine failure; those need runtime validation. An optional animator with a missing `ATTACK` trigger is also a potential native diagnostic surface. |
| Targets / effects | `ShockwaveArea.OnObjectReuse` resets damage-area scale/counter, gets its animator and activates; its weapon attack enumerates damageable targets. Optional `OnUsedEvent` subscribers run arbitrary callbacks. | There is no target-existence predicate in linkage. Zero targets is not itself a fault. Conversely a syntactically valid dispatch can change scene state, emit sound/visuals, schedule delayed effects, damage targets, or fire subscribers. A side-effect-free predicate cannot promise "no effect" merely because no direct enemy state is written. Combat geometry and exact victims require scene/runtime evidence. |

### Event-time changes that the stock classes do not repair

- **Late readiness:** triggerer resolves only at its `Awake`; manager `traps` is set only by `LinkToSceneTraps`.
  A manager/trap that becomes available after those points is not discovered by calling `Trigger`.
- **Removal / disablement:** cached manager is never re-resolved; cached list is never pruned when a trap is
  disabled or destroyed. Conversely, disabling a trap is not respected by `Use`. Recovery by simply
  re-enabling is not a reliable readiness contract.
- **Removal / re-addition / replacement:** destroying and recreating a manager or trap produces new
  instances; no source subscription updates `trapManager` or `traps`. A previously initialized shadow value
  must not be used as a permanent negative or positive cache.
- **Streaming / additive / reload:** a new loaded scene does not automatically append its traps to an older
  manager's list. A new Chime activation calls `Awake` again and may choose a new first manager; existing
  providers are not rebuilt. Whether a particular manager survives a transition is a Unity lifetime question,
  not established here.
- **Multiple Chimes:** each instance owns its serialized child triggerer, but all independently call the same
  ambient manager choice. There is no per-Chime reservation or consumption in `Trigger`; every bell walks all
  matches. A policy must not treat one Chime's negative state as global or one positive state as permanent.

These observations define the read-only facts an event-time guard would have to re-evaluate on every bell:
live Chime triggerer, live initialized manager with non-null list, and for the matches of `SHOCK` the required
liveness/facilities. Empty matches need no trap facilities. There is no such guard in the game source and no
runtime-validated predicate yet; a future implementation must not promote the table's necessary conditions
into an untested claim that invoking through Unity can never log or throw.

### Additional startup dependency relevant to #215

`ChimeRingerBehaviour.OnStart` unconditionally dereferences `trapTriggerer.trapManager` twice to read lapse
values (`ChimeRingerBehaviour.cs:18-24`). `GetSceneTrapLapse` and `GetFirstTrapLapse` simply return serialized
defaults `5` / `2` (`TriggerTrapManager.cs:19-28`), but the manager instance must exist for those reads.
Therefore "only trap dispatch is unusable" splits into two materially different cases:

1. A live initialized manager exists (even if `traps` is null or has no usable match): the timer can start and
   an event-time guard at the bell can skip only dispatch.
2. No live manager exists at `Awake` / `Start`: the provider caches null, then Chime's own `OnStart` faults
   before scheduling any bell. An event-time bell guard alone cannot preserve this as a combat unit. A fallback
   for that startup dependency would be a new Chime behaviour policy, not a narrow interception of
   `TriggerAllTrapsInTheScene`; it is not authorized or designed by this evidence ticket.

## 5. Probe and Chime-owned interception points

### Existing pre-activation boundary

`EnemySpawnModifier.Apply` adds the marker; `EnemySpawnMarker.OnEnemyReady` is documented to attach what an
enemy needs while it is still disabled; `EnemySpawnActivator.Start` calls it before `SetActive(true)`
(`EnemySpawnObjects.cs:118-121`, `:137-155`, `:189-194`). That is the correct generic, opt-in boundary for any
future T2/T3 plan, and it already works for existing users. It is not a capability probe by itself. On the
current entry the `Enemy` handed to it is a Cauldron Nun.

No side-effect-free probe is implemented in `SRC` for Chime's required animator shape. The expected shape is
known from serialized data, but the native `Animator`/controller can only be safely queried before activation
if the actual clone is the right type and the chosen queries do not schedule transitions, alter weights, or
emit the errors. That native behaviour was not exercised by this read-only ticket. For the current creator,
there is nothing legitimate to probe: checking Cauldron Nun's controller cannot establish that a Chime clone
would be safe, and activating a substitute is out of scope.

### Bell-dispatch interception candidates

- For a **correctly instantiated vanilla or creator Chime**, the narrow semantic boundary is the public
  instance method `ChimeRingerBehaviour.TriggerAllTraps()` (`ChimeRingerBehaviour.cs:69-72`). It contains only
  the provider call, while its caller owns the following audio call. A Chime-type interception there could,
  in principle, be installed before activation and, for instances bearing the creator's marker only, either
  allow exactly one original invocation or return without touching an unusable provider. That would be an
  instance-filtered Harmony-type interception on a Chime-owned method, not a prefix on
  `GlobalTrapTriggerer.TriggerAllTrapsInTheScene`. It is a candidate, not implemented or runtime-proven here.
- Intercepting `ChimeRingerAnimatorInyector.RingAnimationEvent` by simply suppressing the entire original
  would also suppress `Audio.PlayCall`; using it would require a more careful replacement. Intercepting the
  generic `EnemyAnimatorInyector.Start`, Animator native methods, or any Cauldron Nun method is broader and
  would affect other enemies. Filtering logs or catching unrelated exceptions is not interception.
- **Today, no permissible Chime-owned interception point exists on the object the creator actually spawns.**
  It is a Cauldron Nun with different behaviour, injector and controller. A global patch that happens to match
  Cauldron Nun would alter vanilla instances and violate the ownership constraint. This is a blocker for
  #215 on the current registration, caused by the wrong donor rather than by an inability to name Chime's
  bell method.

An activation failure policy for #216 is likewise type-owned. The generic pre-activation hook could in theory
deactivate/destroy a never-activated wrong clone under CR-06-A cleanup semantics, but doing so would turn a
wrong-enemy registration into an invisible absence. That masks the root cause and is not an approved
substitute for correcting the registration in its proper scope.

## 6. Go / no-go and binding constraints for follow-up tickets

| Item | Conclusion |
| --- | --- |
| #214 evidence delivery | **Complete as a docs-only report**, with native diagnostic provenance explicitly unresolved. No implementation claim, test claim, or runtime claim. |
| #215 on the current donor | **NO-GO / BLOCKED for scope decision.** It cannot guard a Chime object that is never instantiated. Do not patch Cauldron Nun, shared provider code, or generic enemy startup to compensate. A future corrected registration still needs separate proof for the provider-absent startup dependency in §4. |
| #216 on the current donor | **NO-GO / STOP for specification scope agreement.** There is no Chime animator startup to probe or degrade. Do not swap assets, rewrite the donor, terminal-skip the Cauldron Nun and call the issue fixed, or claim the two native diagnostics were eliminated without runtime proof. |
| Missing-animation combat outcome for a real Chime | **Limited combat is not coherent; CR-06-A terminal skip is the approved required outcome**, before activation, if the right clone genuinely lacks the required capability. This is a source-based design conclusion; real-runtime evidence is pending. |
| Root-cause repair | Wrong donor / spawn template is the actionable defect. Any registry/donor correction is outside the authorized #214–#216 implementation scope and requires the coordinator/specification owner to decide its own ticket and tests. This report does not nominate an unverified replacement donor path. |

Concrete instructions for #215 if it is ever rebased onto a corrected donor: keep the generic activation boundary
opt-in and free of Chime/trap/animator knowledge; re-evaluate linkage per bell from live state without
side-effectful relinking or permanent caches; for usable linkage invoke the original path exactly once with
unchanged arguments/order/effects; for unusable linkage suppress only Chime's dispatch, leaving its audio and
combat path intact; do not catch provider defects to simulate readiness; bound diagnostics to missing
capability/readiness transitions; and treat a missing manager at `OnStart` as a startup failure requiring its
own approved disposition, not something the bell guard can retroactively repair.

Concrete instructions for #216 if it is ever rebased onto a corrected donor: first verify the actual clone
type and authentic asset binding; define any pre-activation probe from the profile in §2 and prove it native-
safe; do not label limited combat approved while death cleanup remains animation-only; do not emit failing
triggers merely to discover capability; keep terminal cleanup atomically before activation and idempotent;
with terminal skip no trap guard/bell callback may run; keep T2 and T3 cross-product behavior tested in the
Unity-free policy layer where possible. Actual net48 tests of a future implementation would not exercise the
Unity `Animator` or Harmony adapter. Manual Real-profile evidence belongs only to an authorized runtime ticket,
not to this report or to an agent self-launch.

## 7. Unresolved evidence ledger

1. **Raw native stacks absent.** The live ticket text states the two native messages were seen, but the
   accessible issues contain no stack dump; repo-wide tracked searches found no such recorded Chime error and
   no file under this worktree supplied one. Which old build/profile emitted them and from which component
   cannot be checked here. Do not cite this report as reproducing or explaining their exact Unity-internal
   frame.
2. **No runtime execution.** Nothing in this report is a Real-profile observation, a manual game test, a Unity
   Editor test, a pool exercise, a native Animator probe, or a Harmony interception result. Such runs were
   prohibited for this worker.
3. **No exhaustive scene inventory of trap placements.** The decisive donor scene was inspected. The generic
   trap algorithm and exported authentic Chime prefab were read, but no particular runtime scene's matching
   `SHOCK` trap count, prefab validity, target layers, hit victims, or manager lifetime statistics are claimed.
4. **Native lifecycle questions need runtime proof if someone later implements guards:** `Awake` behaviour for
   disabled components, destroyed-object/null semantics for cached providers and list entries, delayed trap
   coroutine failures, and whether a read-only check can guarantee no native diagnostic without invoking the
   original. Static source establishes only the explicit checks and dereferences listed above.

## Core source index

- Registration / activation:
  `REPO/Blasphemous.LevelFrameworkExtended/Components/EnemySpawnObjects.cs:16-20,67,99-155,171-220`;
  `REPO/docs/registration-audit.md:27-40,95`;
  `SRC/Tools/Level/Layout/EnemySpawnPoint.cs:88-135,139-155,164-189`.
- Donor proof:
  `UNITY/Assets/#Design/#CVSTODIA/D02 - Convent District/D02Z03 - Convent/D02Z03S02 - Convent/D02Z03S02_LOGIC.unity:4368-4392`;
  `UNITY/Assets/Prefab/CauldronNun.prefab:29-34,126-157,360-369,435-446`;
  `UNITY/Assets/Prefab/CauldronNun.prefab.meta:2`;
  `UNITY/Assets/AnimatorController/CauldronNun.controller.meta:2`;
  `SRC/Gameplay/GameControllers/Enemies/CauldronNun/AI/CauldronNunBehaviour.cs:18-24,27-40,63-75`;
  `SRC/Gameplay/GameControllers/Enemies/CauldronNun/Animator/CauldronNunAnimatorInyector.cs:15-19,36-44,52-59`.
- Authentic Chime animator:
  `UNITY/Assets/Prefab/ChimeRinger.prefab:126-145,362-378,415-426,789-830`;
  `UNITY/Assets/Prefab/ChimeRinger.prefab.meta:2`;
  `UNITY/Assets/AnimatorController/ChimeRinger.controller:3-345`;
  `UNITY/Assets/AnimatorController/ChimeRinger.controller.meta:2`;
  `UNITY/Assets/AnimationClip/ChimeRinger_cast.anim:111-138`.
- Chime managed seams:
  `SRC/Gameplay/GameControllers/Enemies/ChimeRinger/ChimeRinger.cs:44-71,104-118`;
  `SRC/Gameplay/GameControllers/Enemies/ChimeRinger/AI/ChimeRingerBehaviour.cs:18-40,63-92,101-108`;
  `SRC/Gameplay/GameControllers/Enemies/ChimeRinger/Animator/ChimeRingerAnimatorInyector.cs:10-57`;
  `SRC/Gameplay/GameControllers/Enemies/ChimeRinger/Audio/ChimeRingerAudio.cs:24-28`;
  `SRC/Gameplay/GameControllers/AnimationBehaviours/Enemies/ChimeRinger/ChimeRingerDeathBehaviour.cs:16-30`;
  `SRC/Gameplay/GameControllers/Enemies/Framework/IA/EnemyBehaviour.cs:164-182`;
  `SRC/Gameplay/GameControllers/Entities/Animations/EnemyAnimatorInyector.cs:16-65`;
  `SRC/Gameplay/GameControllers/Entities/Entity.cs:174-202,245-252,344-369,395-413`;
  `SRC/Gameplay/GameControllers/Entities/Enemy.cs:86-98,396`;
  `SRC/Gameplay/GameControllers/Entities/DamageArea.cs:89-95`.
- Trap dispatch and pooling:
  `SRC/Tools/Level/Actionables/GlobalTrapTriggerer.cs:10-26`;
  `SRC/Tools/Level/Actionables/TriggerTrapManager.cs:13-41`;
  `SRC/Tools/Level/Actionables/TriggerTrapManagerAutogenerator.cs:11-24`;
  `SRC/Tools/Level/Actionables/TriggerBasedTrap.cs:28-76,125-148,175-205`;
  `SRC/Tools/Level/Actionables/ShockwaveArea.cs:12,20-37,47-68`;
  `SRC/Framework/Managers/PoolManager.cs:26-74,109-125`.
