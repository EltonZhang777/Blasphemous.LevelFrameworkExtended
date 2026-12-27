# Donor loading

Some creators clone an object that already exists in a shipped scene instead of building one. The
prie-dieu, the health upgrade, and the fervour upgrade do that: each one addresses a *donor* by
name through `ObjectLoaders/DonorLoader`. The decision and its alternatives are recorded in
[ADR 0010](../adr/0010-name-based-donor-loading.md).

## Address a donor by literal names

A donor is a scene plus a `/`-separated path of exact object names, outermost first:

| Type id | Donor scene | Donor path | Object used |
| --- | --- | --- | --- |
| `interactable-prieDieu` | `D01Z04S03_LOGIC` | `LOGIC/INTERACTABLES/ACT_PrieDieu` | The shrine with its `PrieDieu` component and animations. |
| `interactable-healthUpgrade` | `D01Z05S22_LOGIC` | `CHARACTERS/NPCs/DaggerLady` | The Dagger Lady NPC and her `Interaction with NPC` FSM. |
| `interactable-fervourUpgrade` | `D02Z02S10_LOGIC` | `LOGIC/INTERACTABLES/ACT_BAPTISMAL_FONT` | The baptismal font and its `FSM`. |
| `interactable-meaCulpaAltar` | `D01Z02S06_LOGIC` + `D01Z02S06_DECO` | `LOGIC/INTERACTABLES/ACT_MeaCulpaAltar`; art `MIDDLEGROUND/AfterPlayer/Gameplay/altar` | The interaction root plus its DECO art as a `CompositeLoader(preserveOffset: true)` pair. |
| `interactable-teleporter` | `D01Z02S07_LOGIC` + `D01Z02S07_DECO` | `LOGIC/INTERACTABLES/ACT_Teleport`; art `MIDDLEGROUND/AfterPlayer/Gameplay/teleport-spritesheet_5` | The same composite shape as the altar. |

Rules the loader enforces:

- Every segment is a literal name. `{0}` and other index syntax is rejected, because a donor is
  chosen for what it is, not for where it currently sits among its siblings.
- Names are matched exactly, against direct children of the previous segment; only the first
  segment is matched against the scene's root objects. Duplicate names resolve to the first match.
- The scene is loaded additively. `DonorLoader` snapshots every loaded scene's identity token
  before the load and, when it completes, accepts exactly one valid token that was not present
  before.
  It resolves and uses only that newly loaded scene; it never looks a donor up by name. An older
  same-name scene, including the level being played, is therefore excluded even though Unity can
  hold several additive instances of one scene. No new token, an invalid token, or more than one
  new token logs one diagnostic and leaves every already loaded scene untouched. The selected
  scene's roots are disabled while it is read, the donor is instantiated while inactive, and that
  scene is unloaded. `DonorLoader` implements
  `ISceneLoadingLoader`, so `SceneLoaderScope` raises `LevelObject.IsLoadingSceneObject` for the
  whole window, and `DonorLevelInitPatch` skips `LevelInitializer.Awake` while
  `DonorLoader.IsLoadingDonorScene` is set.
- The identity token comes from `Scene.GetHashCode()`, a public override that returns the scene's
  stored signed handle. Real scenes can have negative handles, so every nonzero value is valid
  identity and only zero is invalid. Do not read `Scene.handle` directly: the getter is internal in
  the runtime `UnityEngine.CoreModule`, and although the publicized GameLibs compile-time reference
  allows the call to compile, Mono rejects it from the mod with `MethodAccessException`. That
  exception was observed live when a donor-backed creator loaded, and `DonorLoaderRuntimeApiTests`
  inspects the compiled loader IL so a direct `get_handle` call cannot return unnoticed. After that
  switch, a Real-profile run logged a newly loaded donor scene with handle `-17018`; the former
  positive-only policy rejected it. `DonorSceneSelectionPolicyTests` pins negative signed handles,
  including `-17018`, as valid and zero as invalid. The corrected path still awaits live confirmation.
- The clone is given the donor's world position in that additive scene. An unparented
  `Object.Instantiate` copies the donor's local transform, which would put a donor that sits
  under a moved root at its local coordinates. `CompositeLoader(preserveOffset: true)` subtracts
  the two halves' positions to store the donor offset, so **both halves must be `DonorLoader`s**:
  the framework `SceneLoader` clones under `Main.Instance.transform` with
  `instantiateInWorldSpace: false` and keeps the donor's local coordinates instead. Mixing the
  two put the altar art at `(-6.25, -6.47)` for a placement at `(-426, 9)`. The altar and the
  teleporter therefore load their DECO art with `DonorLoader` too. The game's own components still
  read relative transforms inside the clone.
- A `CompositeLoader` does not leave a half-built placement published when it fails. If its base
  is missing, `Result` is null and the addition loader is not applied. If the base succeeds but
  the addition is missing, the composite first clears `Result`, then deactivates and destroys the
  base clone exactly once and does not attach anything. A repeated rejection cannot clean it up
  again. When both halves succeed, the addition is parented under the base, keeps its offset
  only when `preserveOffset` is true, and is activated as before. `CompositeLifecycle<T>` owns
  these rules without Unity references so the failure cases are covered by the offline tests.

## What a missing segment reports

A miss produces exactly one `ModLog.Error`:

```
Donor 'D01Z05S22_LOGIC' path 'CHARACTERS/NPCs/DaggerLady': segment 'DaggerLady' was not found
under 'NPCs'; it holds: Candelaria, Viridiana
```

The message names the donor scene and path, the segment that did not match, the parent it was
looked up under, and every child name that parent holds. If the outermost segment is missing, the
parent is reported as `the scene root` and the list is the scene's root names. `Result` is left
null, the scene is unloaded, and the framework logs the failed type and skips the placements; the
rest of the level still loads.

## Per-placement save identity

The game keys a `PersistentObject` by `UniqueId.uniqueId`: `PersistentObject.GetPersistenID()`
reads that component and `CreatePersistentData<T>()` stores the string on the save record. The
donor scenes therefore ship a ready-made id (`ACT_PrieDieu` has
`0c160f00-3901-4bf2-b67f-99c2830819cf`, `ACT_BAPTISMAL_FONT` has
`0b41bd2e-639b-4fe3-b7ad-6c7947724c1d`). Cloning without replacing it would make every placement
share one save record.

`DonorIdentity` rewrites every `UniqueId` on the clone from `ObjectData.id`:

- `lfx-<edit id>` for the first `UniqueId`;
- `lfx-<edit id>-1`, `-2`, … for any additional one.

The prefix keeps a mod id from ever colliding with a vanilla GUID. If an edit omits `id` (which the
contract treats as required), the registered type id is used as the stem.

The Dagger Lady carries no `UniqueId`; her save record is the encounter flag below, so there is
nothing to rewrite on that clone.

## Health upgrade: six vanilla encounters

The donor's `Interaction with NPC` FSM switches on its integer variable `Location`:

- `Location` 0 selects `Arkane 01` → checks and later raises `DAGGER_ENCOUNTER_1_DONE`;
- … and `Location` 5 selects `Arkane 06` → `DAGGER_ENCOUNTER_6_DONE`.

The state `Life Upgrade` runs `Tools.Playmaker2.Action.LifeUpgrade`, which calls
`Core.Logic.Penitent.Stats.Life.Upgrade()` and `SetToCurrentMax()`. The mod only chooses the index
and writes the FSM variable before `ON LEVEL READY` asks the FSM which altar this is.

`location` is optional and 0-5:

| Input | Behaviour |
| --- | --- |
| `location=3` and `DAGGER_ENCOUNTER_4_DONE` is clear | Encounter 3 is granted. |
| `location=3` and the flag is set | The placement is discarded with one error naming location 3. |
| `location` outside 0-5 | Discarded with one error naming the 0-5 range. |
| `location` absent, encounters 0 and 1 spent | Encounter 2 is granted (first unused). |
| `location` absent, all six spent | Runs the first branch under the placement's own encoded `lfx-health-<hex>` flag; grants one extra life upgrade without touching vanilla flags. |

The check reads `Core.Events.GetFlag("DAGGER_ENCOUNTER_n_DONE")`, the same flag the donor's
`FlagModification` state writes. The first-unused and explicit paths use those flags directly; do
not replace them with a second mod-side flag. The placement-owned flag below is used only for the
completed-save fallback.

The last row is the completed-save fallback, and it is the intended completed-save rule. Live
review found that a save with all six vanilla encounters spent made the health placement
unavailable. The maintainer chose to keep the fallback and recorded it as an amendment to the
original discard-on-exhaustion wording in #198. The donor FSM discards itself when its selected
`DAGGER_ENCOUNTER_n_DONE` flag is already set. Once all six vanilla flags are set, the modifier
instead rewrites every `FlagExists` and `FlagModification` action on `Interaction with NPC` that
names one of the six vanilla encounter flags to `lfx-health-` followed by the uppercase UTF-8
hexadecimal encoding of the placement identity (the edit id, or the registered type id when the
edit id is absent), writes `Location = 0`, and lets the donor FSM run its first-visit branch. For
example, edit id `health-a` gives `lfx-health-6865616C74682D61`. The placement therefore grants one
extra `LifeUpgrade` and marks only its own flag; on a later visit that flag is set and the donor FSM
destroys the clone as it does for a spent vanilla encounter. A second placement with a different
edit id has a different encoded flag and grants its own upgrade. This fallback applies only when
`location` is absent; an explicit spent or out-of-range location is still refused. If the donor FSM
has no encounter flag actions to rebind, the placement is discarded with one diagnostic rather than
falling back to a vanilla flag.

## Fervour upgrade: one flag per placement

The font's `FSM` keeps its save flag in the string variable `Flag Name`. `FlagExists` reads
`this.flagName.Value` (upper-cased, spaces replaced by `_`) through `Core.Events.GetFlag`, and
`FlagModification` writes the same value through `Core.Events.SetFlag`. The mod writes that
variable, so two placements read and write different flags and grant separate upgrades.

`flag` is optional:

- `flag=MY_FONT_FLAG` writes exactly that name into `Flag Name`;
- absent, the default is `lfx-fervour-` followed by the uppercase UTF-8 hexadecimal encoding of the
  placement identity (the edit id, or the registered type id when the edit id is absent). Edit id
  `shrine-a` gives `lfx-fervour-736872696E652D61`.

The game normalises ids with `id.Replace(' ', '_').ToUpper()`. The generated suffix is already
uppercase and contains no spaces, so normalisation only uppercases the fixed lowercase prefix; it
cannot merge two encoded suffixes. Because UTF-8 hexadecimal is injective, distinct automatic flags
stay distinct even when edit ids differ only in case, spaces, underscores, punctuation or non-ASCII
characters. The health fallback above uses the same encoding. An explicit `flag` is written verbatim
and the game normalises it; two placements that deliberately set the same explicit `flag` share one
upgrade by design. The clone's own `UniqueId` is rewritten as well, so the object record is also per
placement.

## Fail-closed behaviour

If the donor clone no longer has the FSM or the variable the modifier writes, the placement is
deactivated and destroyed with one `ModLog.Error` naming the FSM and variable. A clone that would
fall back to the donor's own `Location` or `BAPTISMAL_01_USED` flag is worse than no clone: it could
consume a vanilla encounter or share a save record.

`HealthUpgradeModifierCore` owns the modifier-facing sequence of planning, writing `Location`,
rebinding the encounter actions when the completed-save fallback requires it, and deciding whether
the placement was granted. Only a granted outcome names the clone and assigns its placement
identity. A refused plan or a failed write/rebind is deactivated, destroyed, and reported once,
and is never named or assigned an identity. The production modifier supplies the Unity/PlayMaker
adapter; the regression tests drive the same core with a recording placement and valid parsed
properties, including a completed-save placement whose location write succeeds but whose
encounter-flag rebind fails.

## How this was verified

Verified statically from the exported Unity project and the decompiled source:

- the three donor paths and the components on each donor object;
- `PrieDieu`, `LifeUpgrade`, `FervourUpgrade`, `FlagExists`, and `FlagModification` bodies;
- the `UniqueId` → `PersistentObject` save path;
- the FSM names, variable names, and flag spellings used above;
- the ordering that lets a modifier write an FSM variable before `ON LEVEL READY`: ModdingAPI
  subscribes `LevelManager.OnLevelLoaded` in `PostInitialize` (from the `Core.Initialize` postfix),
  while `EventManager` subscribes in its `Start` (from `Core.Start`).

The original static verification left these confirmations; their live-review status is noted
after the list:

1. A placed prie-dieu lights and behaves as a checkpoint, and two placed shrines keep separate
   lighted states.
2. On a save with an unused vanilla encounter, a Dagger Lady clone grants that life upgrade,
   raises the matching `DAGGER_ENCOUNTER_n_DONE`, and is gone on a later visit. On a save with all
   six spent, the completed-save fallback grants one placement-owned upgrade and persists under
   its encoded `lfx-health-<hex>` flag (confirmed in live review: the clone appeared and worked on
   the completed save).
3. Two font placements grant two separate fervour upgrades, and a spent font refuses a second use.
4. A missing donor segment logs the message above during a real level load and the remaining
   placements still appear.

Live review before the fallback was added confirmed the prie-dieu and both fervour placements in
game; the health placement remained absent because the test save already had all six
`DAGGER_ENCOUNTER_n_DONE` flags set and the log recorded the exhausted pool diagnostic. The
completed-save fallback above is the response to that finding; the next live review reported it
among the items that behaved correctly. That live run predates #198's encoding of automatic flags,
so it confirms the fallback's gameplay and persistence, not the encoded spelling; the tests pin the
latter. A later live round also covered the composite donors: with
the altar and teleporter DECO additions loaded as `DonorLoader`s as well as their LOGIC bases, the
altar art appeared at `D01Z02S05` `(-426, 9)` and at the `D01Z02S03` control `(-463, 10)`, and the
reviewer reported the round as passed. Each half of those composite donors was cloned at its own
donor's world position, so the preserved offset remains the donor's real relative offset. No live
run is recorded here for a save with an unused
vanilla encounter, for two placed shrines with independent lighting, or for a missing donor segment
logging during a real level load. The handle-based donor selection, composite rollback, and
modifier-facing failed-rebind discard were added after those live runs and are covered by the
offline tests only.
