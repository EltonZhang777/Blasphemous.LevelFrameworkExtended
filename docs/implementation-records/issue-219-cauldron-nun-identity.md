# Issue #219 — Cauldron Nun identity and the Chime Ringer public id

Status: **implementation complete in the ticket worktree; uncommitted for coordinator integration**
Date: 2026-12-25
Ticket: #219, identity child of #218; the revised #213 applies its safety requirements to the authentic
Chime Ringer through `enemy-brassRinger`.

## Decision and scope

`enemy-brassRinger` is the canonical public type id for the genuine Unity `ChimeRinger`: its existing
registration was not changed. The other ringer-named registration loads EV14 `CauldronNun.prefab`, so it is now
published as `enemy-cauldronNun`, with display label `"Cauldron Nun"`. Its donor
(`D02Z03S02_LOGIC` / `CHARACTERS/ENEMIES/SPAWN`), lift (`0.10f`) and the shared `EnemySpawnModifier` behavior
did not change. The intermediate id `enemy-chimeRinger` is retired with no alias, shim, or second registration.

This is an identity and naming repair. It does not repair the Chime Ringer animation/trap seams (#215/#216),
add a guard to EV14, change another creator or shared placement logic, or edit a prefab, asset, game install,
profile, or frozen staging fixture. The historical [issue #214 investigation record](issue-214-chime-ringer-seams.md)
is unchanged: its serialized-asset observations are consistent with this record, while #218/#219 decide which
public identity each loaded prefab must have. In particular, the mismatch is now resolved as a mislabelled
EV14 registration, not by pretending that EV13 is EV14 or by redirecting either donor.

## Evidence roots, method and limits

Paths below are exact relative paths under these roots:

- `SRC` = `C:\Users\28090\Desktop\Games\Documents\渎神\渎神1\渎神 源码解包 仅Assembly-CSharp\Assembly-CSharp`
- `UNITY` = `C:\Users\28090\Desktop\Games\Documents\渎神\渎神1\渎神 unity文件解包3\渎神 unity文件解包3`
- `REPO` = `C:\Users\28090\Documents\GitHub\Blasphemous.LevelFrameworkExtended\.wt\issue-219-cauldron-nun-identity`,
  at base HEAD `b718e2cbb1ef97d2e2e873e4103fdac9dfd893fc`; the #219 edits are the uncommitted worktree changes.

This record was prepared from direct reads of the exported Unity YAML and adjacent `.meta` files, the supplied
decompiled C# files, the repository source, and read-only `git show` history. The helper configuration was read
only; no helper setting was written. These are **static source and serialized-asset observations**. No game,
Unity Editor, Real-profile, or in-game test was run for #219, so this record makes no new runtime observation and
does not claim that the raw native diagnostic stacks mentioned by #214 have been attributed to either prefab.

## Serialized identity of the two donors

| Public creator after #219 | Donor scene and hierarchy path | `selectedEnemy` in the scene | Resolved prefab root | Serialized identity |
| --- | --- | --- | --- | --- |
| `enemy-brassRinger` (unchanged) | `D03Z02S01_LOGIC` / `CHARACTERS/ENEMIES/SPAWN (1)` | fileID `1000611601977637`, GUID `f1adfc437a0891d49905c359bd4c0fc8` | `ChimeRinger.prefab` / `ChimeRinger` | `Id: EV13`, `EntityName: BRASS_RINGER` |
| `enemy-cauldronNun` (renamed from `enemy-chimeRinger`) | `D02Z03S02_LOGIC` / `CHARACTERS/ENEMIES/SPAWN` | fileID `1552116744045108`, GUID `2809393ad13e957469fe515f7cf1e51f` | `CauldronNun.prefab` / `CauldronNun` | `Id: EV14`, `EntityName: NOVICE_OF_THE_CHARRED_VISAGE` |

### EV13: the authentic Chime Ringer is already `enemy-brassRinger`

- Donor scene:
  `UNITY\Assets\#Design\#CVSTODIA\D03 - Inverted Bell District\D03Z02 - The Inverted Bell\D03Z02S01 - The Inverted Bell\D03Z02S01_LOGIC.unity`.
  The spawn `MonoBehaviour` `&412` is at lines 1585-1609: it is attached to GameObject `&13`
  (`m_GameObject`, line 1590), uses script GUID `3192a6214d65d2e0d04619b4615d7819`
  (line 1593), and serializes
  `selectedEnemy: {fileID: 1000611601977637, guid: f1adfc437a0891d49905c359bd4c0fc8, type: 2}`
  at line 1605.
- Hierarchy: `UNITY\Assets\Scripts\Assembly-CSharp\Tools\Level\Layout\EnemySpawnPoint.cs.meta:2` gives
  that script GUID as the game's `EnemySpawnPoint`. GameObject `&13` is named `SPAWN (1)`
  (scene lines 9070-9088). Its Transform `&177` (lines 11336-11350) has `m_Father: {fileID: 203}`, Transform
  `&203` (line 11539) belongs to GameObject `&73` `ENEMIES` and has father `&260`, and Transform `&260`
  (line 10767) belongs to GameObject `&126` `CHARACTERS` with father `0`. The serialized ancestry is therefore
  `CHARACTERS/ENEMIES/SPAWN (1)`.
- Prefab resolution: `UNITY\Assets\Prefab\ChimeRinger.prefab.meta:2` declares GUID
  `f1adfc437a0891d49905c359bd4c0fc8`. In `UNITY\Assets\Prefab\ChimeRinger.prefab`, the `Prefab` header's
  `m_RootGameObject` is `{fileID: 1000611601977637}` (line 12), the matching GameObject `&1000611601977637`
  is named `ChimeRinger` (lines 14-34; `m_Name` at line 29), and the entity `MonoBehaviour`
  `&114532102597005423` on that root (lines 145-157; `m_GameObject`, line 150) carries `Id: EV13` (line 156)
  and `EntityName: BRASS_RINGER` (line 157).
- Game class: `SRC\Gameplay\GameControllers\Enemies\ChimeRinger\ChimeRinger.cs:14-17` declares the namespace
  `Gameplay.GameControllers.Enemies.ChimeRinger` and `public class ChimeRinger : Enemy, IDamageable`
  (line 17). This is the genuine class whose name the public family token `enemy-brassRinger` must not lose.

### EV14: the second registration loads Cauldron Nun, not Chime Ringer

- Donor scene:
  `UNITY\Assets\#Design\#CVSTODIA\D02 - Convent District\D02Z03 - Convent\D02Z03S02 - Convent\D02Z03S02_LOGIC.unity`.
  The spawn `MonoBehaviour` `&310` is at lines 4368-4392: it is attached to GameObject `&10`
  (`m_GameObject`, line 4373), uses the same native `EnemySpawnPoint` script GUID
  `3192a6214d65d2e0d04619b4615d7819` (line 4376), and serializes
  `selectedEnemy: {fileID: 1552116744045108, guid: 2809393ad13e957469fe515f7cf1e51f, type: 2}`
  at line 4388. Its own `EntityName:` is blank at line 4390 before the mod configures the clone.
- Hierarchy: GameObject `&10` is named `SPAWN` (scene lines 15084-15101). Its Transform `&136`
  (line 16844) has father `&163`, Transform `&163` (line 15779) belongs to GameObject `&55` `ENEMIES`
  and has father `&203`, and Transform `&203` (line 2276) belongs to GameObject `&96` `CHARACTERS`
  with father `0`. The serialized ancestry is therefore `CHARACTERS/ENEMIES/SPAWN`.
- Prefab resolution: `UNITY\Assets\Prefab\CauldronNun.prefab.meta:2` declares GUID
  `2809393ad13e957469fe515f7cf1e51f`. In `UNITY\Assets\Prefab\CauldronNun.prefab`, the `Prefab` header's
  `m_RootGameObject` is `{fileID: 1552116744045108}` (line 12), the matching GameObject `&1552116744045108`
  is named `CauldronNun` (lines 14-34; `m_Name` at line 29), and the entity `MonoBehaviour`
  `&114071204655624966` on that root (lines 145-157; `m_GameObject`, line 150) carries `Id: EV14` (line 156)
  and `EntityName: NOVICE_OF_THE_CHARRED_VISAGE` (line 157).
- Game class: `SRC\Gameplay\GameControllers\Enemies\CauldronNun\CauldronNun.cs:13-16` declares
  `Gameplay.GameControllers.Enemies.CauldronNun` and `public class CauldronNun : Enemy, IDamageable`
  (line 16). The root prefab and managed class name are the source of the display label `"Cauldron Nun"`.
  The game-owned `EntityName: NOVICE_OF_THE_CHARRED_VISAGE` is evidence to preserve, not a value rewritten by
  this ticket.

The fileIDs above are local to their owning asset and are matched together with the GUID; the same numeric
value in another asset is unrelated. The two `.meta` resolutions and serialized root references above are the
identity chain from each donor's `selectedEnemy` to its prefab. The serialized identity fields are not inferred
from the current registration names, display labels, or wishful naming.

## Why the selected prefab, not the name, decides what spawns

`SRC\Tools\Level\Layout\EnemySpawnPoint.cs` is the game's decompiled implementation (static source reading,
not a trace from a run):

- `EnemySpawnPoint` is declared at line 18. Its serialized `private GameObject selectedEnemy` is at line 342
  (attributes lines 338-342), exposed read-only as `SelectedEnemy` at lines 58-64.
- `CreateEnemy` is lines 88-136. It refuses a missing `selectedEnemy` at line 99 and instantiates the object
  reference at line 103:
  `GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.selectedEnemy, this.spawnPoint.position, Quaternion.identity);`
  It then finds the spawned `Enemy` at line 105 and records it as `SpawnedEnemy` at line 108.
- `SetEntityName(this.SpawnedEnemy)` is called at line 119, after instantiation. Its whole implementation
  (lines 164-175) only assigns `instance.gameObject.name` at line 173. Neither that method nor an incoming
  display label chooses or replaces `selectedEnemy`. Both serialized donor components at the scene lines above
  reference the same native script GUID, so the reference-bearing component is `EnemySpawnPoint`.

On the mod side, `REPO\Blasphemous.LevelFrameworkExtended\Components\EnemySpawnObjects.cs` registers the two
objects at lines 66-67. `EnemySpawnModifier` (lines 85-134) stores the display label and lift, and its `Apply`
(lines 99-125) gets the cloned `EnemySpawnPoint` at line 103, configures its spawn flags, assigns
`point.EntityName = _entityName` at line 116, and writes the placement marker at lines 118-120. It never assigns
`selectedEnemy`. Thus changing a public id or label cannot change which prefab comes from these donors, and
renaming EV14 truthfully requires no prefab or modifier workaround.

## Why the intermediate name was a misnomer

- Commit `8c26947a7a59147328bd24f6d4c1018abb7aa474` (2026-12-08 21:43:13 +08:00,
  `refactor(naming)!: rename type ids and every consumer`) renamed the public ids in `EnemySpawnObjects.cs`.
  Its parent has the two rows at lines 69-70 of that file:

  ```csharp
  new LevelObject("enemy-EV13", new SceneLoader("D03Z02S01_LOGIC", "CHARACTERS/ENEMIES/SPAWN (1)"), new EnemySpawnModifier("Brass Ringer", 0.10f)),
  new LevelObject("enemy-EV14", new SceneLoader("D02Z03S02_LOGIC", "CHARACTERS/ENEMIES/SPAWN"), new EnemySpawnModifier("Chime Ringer", 0.10f)),
  ```

  The rename produced `enemy-brassRinger` for the first row and `enemy-chimeRinger` for the second, keeping
  both donors, both labels and both lifts. EV14 was already labelled `"Chime Ringer"` before that commit;
  the rename turned that pre-existing wrong label into a public type id.
- Commit `825d62adefc38efe1dd98821bc74fc42bf650a3f` (2026-12-08 22:09:50 +08:00,
  `docs: announce the breaking change where a level editor sees it`) put that mapping in the migration notice.
  The first-pass table at `docs/type-id-migration.md:310-311` records `enemy-EV13` -> `enemy-brassRinger`
  and `enemy-EV14` -> `enemy-chimeRinger`. The first mapping was true; the second carried the EV14 label
  mistake into the public vocabulary. #219 leaves that historical table intact and records the correction
  under `Renamed after this release` at `docs/type-id-migration.md:727-738`.
- The serialized evidence above is independent of both names: EV13's genuine `ChimeRinger.prefab` is selected
  by the `enemy-brassRinger` donor, and EV14's `CauldronNun.prefab` is selected by the donor that was called
  `enemy-chimeRinger`. #219 keeps the true name on EV13 and gives EV14 its truthful id and label.

## Implementation evidence

- `REPO\Blasphemous.LevelFrameworkExtended\Components\EnemySpawnObjects.cs:66` remains exactly the existing
  `enemy-brassRinger` / `D03Z02S01_LOGIC` / `CHARACTERS/ENEMIES/SPAWN (1)` / `"Brass Ringer"` / `0.10f` row.
  Line 67 is now:

  ```csharp
  new LevelObject("enemy-cauldronNun", new SceneLoader("D02Z03S02_LOGIC", "CHARACTERS/ENEMIES/SPAWN"), new EnemySpawnModifier("Cauldron Nun", 0.10f)),
  ```

  Only that row's public id and display label changed. No registration was added, no second entry instantiates
  either prefab, and there is no alias or shim that would let `enemy-chimeRinger` place anything. The registry
  still has 312 creators.
- `REPO\Blasphemous.LevelFrameworkExtended.Tests\RegistryTests.cs:72-88` adds the ordinary, ungated public-seam
  regression `Ev13AndEv14EnemyRegistrationsUseTheirTruthfulTypeIds`. It reads only
  `LevelFrameworkExtended.Creators` and asserts ordinal membership of `enemy-brassRinger` and
  `enemy-cauldronNun`, and non-membership of `enemy-chimeRinger`. It does not inspect private fields or source
  text and does not claim to instantiate a prefab under net48. The existing registry uniqueness/pattern check is
  unchanged and also runs in the normal suite.
- The tracked live level-object fixture
  `REPO\test\all-levelobjects-enemy-spawns-variant\D08Z01S01.json:76` now names `enemy-cauldronNun`; its
  `enemy-brassRinger` entry at line 67 is unchanged. A tracked case-insensitive search found no other live
  registry or fixture consumer to update; historical records and migration text are retained as history.
- `REPO\Blasphemous.LevelFrameworkExtended.Tests\TypeIdConventionTests.cs:121-141` adds `enemy-chimeRinger`
  to the advisory audit's `DeletedTypeIds` fixed guard, with the reason that #219 retired the misnomer for the
  EV14 Cauldron Nun now published as `enemy-cauldronNun`, with no runtime alias. The existing deleted-id check
  therefore reports the retired id if it returns to a scanned creator source or to a fixture `"type"`, while the
  corrected fixture resolves and supplies coverage for the new registered id. This is an advisory text guard;
  absence of an executable alias is enforced by the registry itself.
- `REPO\docs\agents\id-audit.md` records the seven-id fixed set and the retirement reason, and distinguishes
  what the text audit can guard from the registry's enforcement. `REPO\docs\type-id-migration.md:310-311`
  keeps the historical first-pass rows `enemy-EV13` -> `enemy-brassRinger` and
  `enemy-EV14` -> `enemy-chimeRinger`. Its additive `Renamed after this release` note at `:727-738` records
  the #219 correction `enemy-chimeRinger` -> `enemy-cauldronNun`, explains the EV14 misnomer and lack of an
  alias, and keeps `enemy-EV13` -> `enemy-brassRinger` as well as the authentic Chime Ringer registration
  under `enemy-brassRinger`. No historical mapping or unrelated row is rewritten.

## Verification performed for #219

All results below were observed in this authoritative worktree on the final code:

- TDD red, before the production edit: focused
  `RegistryTests.Ev13AndEv14EnemyRegistrationsUseTheirTruthfulTypeIds` on the Release build ran one test:
  `total=1 executed=1 passed=0 failed=1`, exit 1. The failure was the missing `enemy-cauldronNun` registration
  (`Expected: True Actual: False`); the old tree reported 312 creators.
- TDD green, after the one-row registration change and rebuild: the same focused test reported
  `total=1 executed=1 passed=1 failed=0`, exit 0, with 312 registered creators.
- `dotnet build Blasphemous.LevelFrameworkExtended.sln -c Release -p:DeployToGame=false --nologo`:
  Build succeeded, 0 warning(s), 0 error(s), exit 0.
- Ungated full xUnit with process-only `COMPLUS_LoadFromRemoteSources=1` and `--no-build`:
  TRX counters `total=446 executed=446 passed=446 failed=0 error=0 timeout=0`, exit 0; the registry output was
  `registry-test: 312 registered creators.` The audit's gated convention check returns without evaluating its
  convention assertions in this run.
- Full xUnit with process-only `COMPLUS_LoadFromRemoteSources=1` and `BFLE_ID_AUDIT=1`:
  `total=446 executed=446 passed=446 failed=0 error=0 timeout=0`, exit 0. The audit test ran and its output was
  `id-audit: 312 registered ids across 12 families; 0 violation(s).` The variables were not written to any
  persistent environment.
- `dotnet format Blasphemous.LevelFrameworkExtended.sln whitespace --verify-no-changes`: exit 0.
  `dotnet format Blasphemous.LevelFrameworkExtended.sln style --severity warn --verify-no-changes`: exit 0.
  `./scripts/check-crlf.ps1`: `All tracked C# files use CRLF.`, exit 0.

Runtime acceptance remains pending and was not performed for #219. The evidence here is static identity,
serialized asset references, source control-flow reading, and the Unity-free automated checks above.
