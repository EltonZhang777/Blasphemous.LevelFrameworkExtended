# ADR 0010: Address donor objects by name through a dedicated loader

- Status: Accepted
- Date: 2026-12-12

## Context

Three registered creators cloned a level object through the framework's `SceneLoader`:

| Type id | Donor before | Problem |
| --- | --- | --- |
| `interactable-prieDieu` | `D01Z04S03_LOGIC`, `LOGIC/{0}/{0}/{1}` | Index syntax selected whichever sibling sat at that position; the donor is named `ACT_PrieDieu`. |
| `interactable-healthUpgrade` | `D01Z05S21_LOGIC`, `CHARACTERS/NPCs` | The path ended at a container, so the clone was the empty NPC group, not the Dagger Lady. |
| `interactable-fervourUpgrade` | `D02Z02S10_LOGIC`, `LOGIC/INTERACTABLES/{0}` | Index syntax selected the first interactable in the donor scene, not the baptismal font. |

These were silently wrong rather than loudly wrong: `LevelExtensions.FindObject` interprets `{n}` as a child index and returns the first name match, and `Loaders/SceneLoader.cs` (lines 46-49) calls `sceneObject.SetActive(false)` before checking `sceneObject != null`, so a path that no longer matches either picks an unrelated object or throws on load. A donor is a specific object with specific components and PlayMaker state; "first child" and "first interactable" are not stable identities across scenes or game updates.

Issue #164 (under parent spec #163) requires the three creators to clone the named donor and to keep each placement's save record separate. The golden switch (`trap-switch-convent-golden`) is not part of this decision.

## Decision

- **Donor addressing is by name.** A donor is identified by a scene and a `/`-separated path of literal object names, outermost first, for example `D01Z05S22_LOGIC` + `CHARACTERS/NPCs/DaggerLady`. Index syntax is rejected by the parser instead of being treated as a name, and a missing segment is reported rather than guessed. Intro includes scene roots.
- **One dedicated loader.** `ObjectLoaders/DonorLoader` loads the scene additively, disables its roots, walks the hierarchy by exact name, instantiates the found object while it is inactive, and unloads the scene. The framework's `SceneLoader` stays untouched; it is still used by the creators that intentionally use index paths.
- **The loading guard moves to a marker.** `SceneLoaderScope` already raises `LevelObject.IsLoadingSceneObject` (which `CameraAssistedPan_OnDestroy_Patch` reads) for `SceneLoader` and `CompositeLoader`. A loader that opens a scene implements the small `ISceneLoadingLoader` marker, and the scope raises the same flag. The loader does not duplicate the flag logic. A separate Harmony prefix, `DonorLevelInitPatch`, skips `LevelInitializer.Awake` while `DonorLoader.IsLoadingDonorScene` is set, matching what the framework's patch does for its own `SceneLoader`.
- **A missing segment is one diagnostic and a skipped placement.** `DonorLoader` logs one `ModLog.Error` naming the missing segment and listing the children its parent holds (the scene roots when the outermost segment is missing), leaves `Result` null, unloads the scene, and yields. `LoadNecessaryObjects` already logs the failed type and skips it, so the rest of the level still loads.
- **Save identity is rewritten from the edit id.** `PersistentObject.GetPersistenID()` returns the `UniqueId.uniqueId` component value, and `CreatePersistentData<T>()` stores that string on the save record. The donor's own id would therefore be shared by every placement. `DonorIdentity` rewrites every `UniqueId` on the clone to `lfx-<edit id>` (later components get `-1`, `-2`). Automatic upgrade flags use an encoded form of the same placement identity rather than the raw stem.
- **The two upgrades use the donor's FSM variables, not new components.** The Dagger Lady's FSM `Interaction with NPC` reads `DAGGER_ENCOUNTER_n_DONE` and writes it after `LifeUpgrade`; its integer variable `Location` selects `n - 1`. The health modifier writes `Location`; an explicit location that is out of range or already spent is refused, and an absent one takes the first unused vanilla encounter. When all six vanilla encounters are spent, an absent `location` falls back to a placement-owned encounter, as amended in #198: the modifier rebinds every `FlagExists` and `FlagModification` action that names one of the six `DAGGER_ENCOUNTER_n_DONE` flags to `lfx-health-` plus uppercase UTF-8 hexadecimal of the placement identity, and runs the first branch. The clone then grants one extra life upgrade under its own flag and never clears or reuses a vanilla progress flag. The baptismal font's FSM keeps its save flag in the string variable `Flag Name`, read by `FlagExists` and written by `FlagModification`; the fervour modifier writes that variable from `flag`, or when absent from `lfx-fervour-` plus the same encoding of the placement identity.
- **Unchanged ids and families.** The three type ids keep their spellings and `interactable` family; the four level JSON files are not edited. `docs/level-object-type-ids.md` and `docs/type-id-migration.md` remain owned by other tickets.

## Alternatives

- **Fix the existing `SceneLoader` in place.** Rejected: its index syntax is used by many working creators, the vendored framework is read-only here, and changing its null handling and path grammar would widen one ticket into a framework rewrite. A separate loader also makes the name-only contract explicit.
- **Keep index paths and pin the indices.** Rejected: the index depends on sibling order in a scene this repository does not own, and it is exactly the failure being fixed.
- **Copy the donor into a prefab/asset bundle.** Rejected: no build pipeline for that exists here, and assets must keep working across game versions.
- **Identify a placement by its own `UniqueId` only, and leave FSM flags alone.** Rejected for the upgrades: the donor gates its own reuse on the FSM flag, so a shared flag would make the second placement see the first as used even with a unique object id.
- **Set the two upgrade flags through a new mod-side component.** Rejected: the donor's FSM is the code that actually grants the upgrade and raises the flag; writing its variable keeps one mechanism and one save format instead of racing a second one.

## Consequences

- A failure now names the segment and the candidate children; a missing donor cannot silently clone the wrong object or throw halfway through a load.
- Each placement gets its own save record: `lfx-<edit id>` for `UniqueId` objects, and per-placement flags for the two upgrades.
- The mod now depends on donor FSM names and variable names (`Interaction with NPC`/`Location`, `FSM`/`Flag Name`). If a game update renames them, the modifier discards the placement with one `ModLog.Error` instead of cloning something that shares vanilla state.
- `interactable-healthUpgrade` moves from `D01Z05S21_LOGIC` to the Dagger Lady's scene `D01Z05S22_LOGIC`; an author's `location` must be 0-5.
- Two placements that deliberately set the same explicit `flag` still share a flag: the game normalises an author's value to upper case with spaces replaced by `_`. Automatically derived fervour and health flags encode their placement identity as uppercase UTF-8 hexadecimal, so distinct edit ids remain distinct after normalisation even when they differ only in case or spaces.
- A health-upgrade placement on a completed save keeps working. Live review found all six `DAGGER_ENCOUNTER_n_DONE` flags set on the test save, so the original fail-closed exhausted branch discarded every automatic health placement. The original #164 acceptance required that discard; the maintainer chose to retain the live-verified fallback and recorded the change as an explicit amendment in #198. An absent `location` now occupies its own encoded `lfx-health-<hex>` flag, which means an extra life upgrade is granted beyond the six vanilla ones; explicit out-of-range or spent locations and a donor FSM missing the rebindable actions still discard with a diagnostic.

## Runtime boundary

This work was implemented without launching the game. Statically verified: the donor scenes and hierarchy paths in the exported Unity project; the `PrieDieu`, `LifeUpgrade`, `FervourUpgrade`, `FlagExists`, and `FlagModification` bodies in the decompiled source; the `UniqueId`/`PersistentObject` save path; and the FSM variables and flag spellings listed above. Also verified statically: ModdingAPI subscribes `LevelManager.OnLevelLoaded` in `PostInitialize` (from the `Core.Initialize` postfix), while `EventManager` subscribes in its `Start` (from `Core.Start`), so a mod's placement runs before `ON LEVEL READY` is broadcast and the FSM reads the location or flag this mod wrote.

Live review confirmed a placed prie-dieu works as a checkpoint and two font placements grant two separate fervour upgrades. It also found that the test save already has all six `DAGGER_ENCOUNTER_n_DONE` flags set, so the original exhausted-pool branch discarded the health placement; a later live review confirmed the placement-owned fallback above works on that completed save. Those live runs predate #198's encoding of automatic flags, so they establish the fallback's gameplay and persistence rather than the new spelling; the tests pin the encoded flags. A further live round confirmed the composite altars: with both the LOGIC base and the DECO art loaded as `DonorLoader`s, the altar art appeared at `D01Z02S05` `(-426, 9)` and at the `D01Z02S03` control `(-463, 10)`. The missing-segment path remains statically verified only. The donor-loading page records the remaining open confirmations rather than claiming them.
