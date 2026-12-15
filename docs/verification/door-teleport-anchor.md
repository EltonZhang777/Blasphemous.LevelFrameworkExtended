# Door teleport anchor verification record (#154)

Scope: the `interactable-doorTeleportAnchor` registration, its properties contract, the inert fallback, and the in-game acceptance plan for ticket #154. The destination-door evidence below was collected before the in-game run so the run does not depend on a door name taken from an example.

## Destination-door evidence

Question: does `D01Z02S01` contain a door whose `identificativeName` is `door-albero`, the pair used by the example in `docs/door-teleport-anchor.md`?

Method:

- Byte scan of every file under `Blasphemous_Data` of `渎神_mod测试_LD`, including the 182 MB `data.unity3d`: zero occurrences of `door-albero`, `door-albero-2` or `door-albero-church`.
- UnityPy 1.25.4 decompression of `data.unity3d`, which holds 3944 serialized files including the scene files (`levelN`). The concatenated object data of every object was scanned for `door-albero`: zero hits. Both paths therefore agree.
- Scene identification: only `level88` contains the strings `ACT_Door_D01Z02` and `D01Z02S01E (W)`; it also holds the Tirso FSM and the `DOORS` root, so it is the D01Z02S01 logic scene. Its five door GameObjects are `ACT_Door_D01Z02S01E (W)`, `ACT_Door_D01Z02S03NW (NE)`, `ACT_Door_D01Z02S06E (SW)`, `ACT_Door_D01Z02S03W (E)` and `ACT_Door_D01Z02S04W (SE)`.
- Field semantics: `Tools.Level.Interactables.Door` field order read from `Blasphemous_Data\Managed\Assembly-CSharp.dll` with dnfile is `identificativeName, autoEnter, ladderRequired, exitOrientation, startClosed, enterDelay, showTextLockDoor, targetScene, targetDoor, streamingLevel, openSound, useFade, objectNeeded, objectId, ...`.

Result for the five D01Z02S01 doors: each door `MonoBehaviour` is 264 bytes and yields exactly three strings, for example for `ACT_Door_D01Z02S01E (W)`:

- `D01Z02S01`: `targetScene`
- `event:/SFX/Level/DoorWood`: `openSound`
- `FORGOTTEN_KEY`: `objectId`

The other four carry `targetScene` values `D01Z02S03`, `D01Z02S03`, `D01Z02S06` and `D01Z02S04`. `identificativeName` and `targetDoor` are empty on all five.

Conclusion: `door-albero` is a documentation example, not a usable anchor. A non-empty `identificativeName` only exists on doors created by a level edit, so a run that needs a resolvable destination must create that destination itself.

## In-game fixture

The temporary level edit is `resources/levels/Level Framework Extended/D08Z01S01.json` (untracked, never committed). It started with 21 additions covering the 19 migrated type ids: the door type appears three times (`verify-door-teleport`, `verify-door-return`, `verify-door-inert`), so the additions had unique ids but only 19 distinct type ids. The in-game pass then removed one addition, `verify-rock-platform`, because its type duplicated an existing sprite (see below), leaving 20 additions and 18 distinct type ids.

Doors:

- `verify-door-teleport` at x = -108: `target_scene = D08Z01S01`, `target_door = verify-door-return`, `exit_orientation = right`, offsets (2, 0).
- `verify-door-return` at x = -100: `target_scene = D08Z01S01`, `target_door = verify-door-teleport`, `exit_orientation = left`, offsets (-2, 0).
- `verify-door-inert` at x = -96: no `exit_orientation`, so the fallback must keep it in place, inert, and log the type id, the instance id and the missing key.

Walking order, 4 units apart on the `D08Z01S01` floor (solid from x = -113 to -5 at y = 8). The table keeps the original heights, y = 8.5 for ground objects and y = 10 for decorations; the run fixture later moved every test object to y = 20 (see below), keeping x, ids, types and properties unchanged.

| x | Ticket | Object |
| --- | --- | --- |
| -108 | #154 | `verify-door-teleport` |
| -100 | #154 | `verify-door-return` |
| -96 | #154 | `verify-door-inert` |
| -92 | #155 | `verify-solid` |
| -88 | #155 | `verify-droppable` |
| -84 | #156 | `verify-patio-column` |
| -80 | #156 | `verify-patio-bricks` |
| -76 .. -48 | #157 | eight field decorations, `-56` and `-48` animated |
| -40 | #157 | `verify-wall` |
| -36 .. -24 | #158 | four interior decorations |

The profile fixture that this run overwrites is backed up at `%TEMP%\lostdreams-145-fixture-backup-20261212-135742\D08Z01S01.json` (546 bytes, SHA-256 `326A729C2431FF06726FF155E97191E5449E4B92698CB4ABC850459C54C035F4`); the run sheet at `tmp/issue-145-in-game/RUNSHEET.md` carries the restore command.

The in-game run itself uses the profile copy merged with the wallclimb ticket's three walls. The batch orchestrator composed it by reserializing the file (indentation and blank-line normalization) and replacing the three wallclimb `type` values; the additions above keep their field values, their coordinates and their door properties unchanged. The three extra entries are `wallclimb-v1`, `wallclimb-v2` and `wallclimb-v3` at x = -112, -20 and -14, y = 10.5; they belong to the wallclimb ticket and are out of scope for #154 to #158. That merged file was 5003 bytes, SHA-256 `92ADE61D001C97C5389C074F5AC3D19D5668EBCCE8852F86CED8C934BC10E35E`.

On 2026-12-14 the user asked for every test object to be moved to y = 20 because the original heights made testing inconvenient. All the additions present at the time were rewritten in place: only `position.y` changed, to 20; ids, types, x, z, door properties and the order of the additions are untouched. The user separately placed the three wallclimb walls at y = 11. The pre-move copy is at `%TEMP%\lostdreams-145-fixture-y20-20261214-181631\profile-D08Z01S01.json` and the copy before the wall move is at `%TEMP%\S01-before-walls-y11.json`. These moves change only the height at which the acceptance criteria are observed, not what they assert.

The first in-game session then showed the two teleporting doors failing: entering either door at x = -108 or x = -100 blacked the screen and eventually killed the player. The user suspected the air placement, so those two doors were moved to y = 8 (the `D08Z01S01` floor) and left in place for a retest; the other 18 test objects stay at y = 20 and the walls stay at y = 11. The result of the retest is pending; no code change is implied yet.

The same session found the wasteland rock platform at x = -44 redundant: its type loaded the `churches-field-spritesheet-improved_0` sub-sprite that the pre-existing `platform-solid-wasteland-floor` already renders from `D01Z03S01_DECO`. The product owner therefore removed `platform-droppable-wasteland-rock` from the registry, its test row and its audit fixture, and dropped the in-game instance. The registry total fell from 305 to 304 (inline list 253 to 252, `platform` 135 to 134); the audit re-run at `eb46d9a` reported 304 ids and 0 violations. The remaining fixture in the profile is 4770 bytes, SHA-256 `2628186D34845A03439CCA3B6B7CD990A2D618A769A0FD92659A1A073365D3FB`.

## Same-level doors and the black screen

The retest at y = 8 still blacked the screen, so the session log in the development copy
(`BepInEx\LogOutput.log`) was read together with the decompiled base game. Both trial doors
target `target_scene = D08Z01S01`, the level they stand in. The log shows a `Door has been
activated` trace for each of them (lines 653 and 739) followed by no `LevelManager: Load and
activate level` line; the session only continued through the cheat console `load d08z01s01`.
Every later activation in the log belongs to a vanilla door and is followed by a level load.

`Door.EnterDoor` fades to black and `Door.OnDoorActivated` hands the travel to
`SpawnManager.SpawnFromDoor`. When the target level equals `LevelManager.currentLevel.LevelName`,
`SpawnManager.SpawnPlayer` takes the in-place branch and calls `SpawnPlayerOnLevelLoad(false)`,
which only repositions the existing penitent. The fade back in, the `DOOR` input unlock and the
restoration of the penitent's sprite, damage area, colliders, physics and shadow live only in
`LevelManager.LoadAndActivateLevel`, which a same-level target never reaches. The door
configuration was correct; the base game simply does not finish this arrival.

`DoorSameLevelTeleportPatch` (commit `f8aca94`) adds that missing tail for same-level targets
only, as described in `docs/door-teleport-anchor.md`. Cross-level behaviour is unchanged. The two
doors therefore stay where they are and need one more run with the rebuilt mod.

## Second retest: the entered door held the penitent

On 2026-12-15 the build containing `51a904a` was retested with both doors at y = 8. The log shows
the patch running for both directions (`arrived at door ... in the current level.`), but the
penitent faded in beside the door it had entered and that door no longer accepted interaction.

The log for one entry reads `INPUT ... DOOR enabled`, `FADE enabled`, `INTERACTABLE enabled`,
the fade completes, `Door has been activated.` and the arrival line follow, and only then
`INPUT ... INTERACTABLE disabled`. The `INTERACTABLE` blocker is set by the entering animation's
`INTERACTION_START` event and cleared by its `INTERACTION_END` event, so the source door is still
`BeingUsed` after the arrival. While it is, `Door.OnUpdate` calls `PlayerReposition`, which writes
the penitent to the source door's `interactorAnimator` position every frame and undoes the
placement the patch performed. The same entry leaves `passingThrougDoor` true, so the `autoEnter`
path of that door no longer fires in the same room.

`c705fca` releases the source door in the postfix: it clears `BeingUsed` and the `INTERACTABLE`
blocker immediately, and clears `passingThrougDoor` in a coroutine once the penitent has left the
source door's trigger. The next retest uses the same fixture with the two doors moved to
x = -70 and x = -50, and must run with a build that contains `c705fca`.

## Final retest: accepted in game

The first attempt to test `c705fca` still ran the previous build: the running game held the
loaded plugin open, so the copy into `Modding\plugins` had failed and the file was still the
145408-byte `E96100E2695379C9928F07746E4D780D344E91CD5D03CF126ACB38C6B8738A66` build from
15:59:39. The log of that session ends at line 710 with the `arrived at door` lines for both
directions but no release of the source door. After the game was closed the plugin was replaced
and verified on disk: 146432 bytes, SHA-256
`49AF70000E60031CD46015CFDC1CDC1BAB3014B60273AF98B1A91BC4C6764DFB`, the output of the local
merge `c0c8b87` of the shared test branch `verify/batch-1` at `bbca2aa` and this branch's
`c705fca`.

The fixture used for the accepted run is 1391 bytes, SHA-256
`DDAB7D858A7808C63DE6CD6984DD75A56D00E25B615C5EA95C8A44C18FCDB699`: the three wallclimb walls
belonging to the other ticket, `verify-door-teleport` at x = -70, y = 8, and
`verify-door-return` at x = -50, y = 8. In the development copy's `BepInEx\LogOutput.log`
(58066 bytes, written 2026-12-15 17:30:39, 690 lines) the new build logs the release before the
arrival from line 601 on:

- `INTERACTABLE enabled` (line 602), `Door has been activated.` (604), `INTERACTABLE disabled`
  (605) and then `interactable-doorTeleportAnchor 'verify-door-return': arrived at door
  'verify-door-teleport' in the current level.` (606); the `FADE` blocker is disabled at 608
  after the fade-in.
- The same sequence repeats in both directions at lines 613-620, 623-630, 633-638 and 641-650
  and again from 656 on, so each source door accepted another entry in the same room after it
  had been used.

The user confirmed the round trip twice on 2026-12-15: "-50 -> -68; -70 -> -52" is correct
(17:31) and repeated the confirmation at 18:12. The arrivals are therefore the destination
door's placement (-50 or -70) plus the configured offset (respectively -2 facing left, or +2
facing right), not the source door's position.

## P1 retest: unresolvable destinations stay inert (#174)

The first final-review round of #145 found that a door teleport anchor whose `target_scene` or
`target_door` did not resolve was not kept inert: an unknown scene returned silently and a missing
same-level door still ran the arrival's fade-in. The remediation spec is #173 and the fix ticket
is #174; P2 findings are deferred in #175 to #180. The fix is commit `0dcf686aed7a65934e0696f68476dfa2cc790b7f`
on the integration branch. Before `Door.EnterDoor` starts a fade or a travel, the new
`DoorDestinationGuardPatch` checks every door that `DoorTeleportAnchorModifier` configured: the
scene must be one the game reports and the door must name a loaded door of the active level, or an
`interactable-doorTeleportAnchor` placement in the loaded edits of another known scene. A failure
logs an error naming the type and placement id, disables the `Door` component and the
`Interactable` and `Interactor` children, and skips `Door.EnterDoor` entirely.

The verification build was the local merge `a4ea3c6` of the shared test branch `verify/batch-1`
at `bbca2aa` with `0dcf686`; its Release build has 0 warnings and 0 errors, and the same commit
passed 247 tests on the integration branch (365 on the merged branch). The deployed plugin was
150016 bytes, SHA-256 `9600888A20073C0BF2E279FBA7E59F01B95CC412CE4113EC25F16124DFAD5B42`; the
previous deployed plugin (146944 bytes, SHA-256
`A41AE51853C71184672D15C0A067DE46FA327D4DBB156F3BCD3994BAE52A2306`) was backed up first.

The fixture `D08Z01S01.json` was 2194 bytes, SHA-256
`3845CC8ED1B4F4FF0879B1A4050CD625188697024A5F0E7A2B1A9A502F238F38`: the accepted two-door
fixture plus two anchors. `verify-door-bad-scene` at x = -60, y = 8 has
`target_scene = D99Z99S99`, `target_door = verify-door-return`, `exit_orientation = right`,
offsets (2, 0). `verify-door-bad-door` at x = -40, y = 8 has `target_scene = D08Z01S01`,
`target_door = verify-door-absent`, `exit_orientation = left`, offsets (-2, 0). The valid pair
stayed at x = -70 and x = -50. The previous fixture (1391 bytes, SHA-256
`DDAB7D858A7808C63DE6CD6984DD75A56D00E25B615C5EA95C8A44C18FCDB699`) was backed up first. The
build and fixture were written to the game directory after the user approved the deployment
("同意部署实机验收", 2026-12-15 20:25) and with the game closed; both hashes were re-read from
the deployed files.

On 2026-12-15 the user ran the fixture and reported "全部通过，游戏内无可见异常" at 20:41. The
development copy's `BepInEx\LogOutput.log` of that run is 98329 bytes, 1124 lines, written
20:41:46 and ends with `All mods disposed!` (snapshot SHA-256
`DEF3FD6ED299CC877DEEB795CE9582CC1C9498F003EA0ED9F3F9F1FDEF095E6E`). It contains:

- line 623: `[Error  :Level Framework Extended] interactable-doorTeleportAnchor 'verify-door-bad-scene': target_scene 'D99Z99S99' is not a level the game knows. The door teleport anchor was left in place and made inert.`
- line 664: `[Error  :Level Framework Extended] interactable-doorTeleportAnchor 'verify-door-bad-door': target_door 'verify-door-absent' names no loaded door in the active level 'D08Z01S01'. The door teleport anchor was left in place and made inert.`
- no `LevelManager: Load and activate level` or `FADE` line follows either error; the user saw no
  fade, no black screen and the penitent stayed movable, and neither door accepted another entry.
- the valid pair still works: the log has 21 arrivals at `verify-door-return` from
  `verify-door-teleport` and 13 in the other direction (for example lines 601-610:
  `Door has been activated.`, the `INTERACTABLE` blocker disabled, the `arrived at door
  'verify-door-return' in the current level.` message, then the `DOOR` and `FADE` blockers
  disabled), so the round trip and the source-door release were exercised many times.
- one `[Warning: Unity Log] SpawnManager: Pending spawn Door with id verify-door-returnnot found, trying spanw first PrieDeu or Debug or Zero` at line 892, when the session returned
  to the main menu. It is the base game's pending-spawn fallback, has no visible effect, and is
  not emitted by the destination guard.
## Status
- Automated and static acceptance: pass. The door tests, the registry audit (304 ids, 0 violations, re-run at `eb46d9a`), the Release build, the whitespace/style format checks and the CRLF check were run on the integration branch.
- In-game acceptance: pass for the same-level A/B round trip. The accepted run used the deployed 146432-byte build containing `c705fca` (SHA-256 `49AF7000…C6764DFB`) and the fixture described under "Final retest": entering -70 lands at about -52 facing left and entering -50 lands at about -68 facing right; the penitent fades back in, can move, and each source door accepts another entry in the same room. The door art sorting was observed in the earlier rounds, and the inert fallback (`verify-door-inert`, missing `exit_orientation`) logged its diagnostic without breaking the level.
- P1 retest (#174): pass. The deployed 150016-byte build containing `0dcf686` (SHA-256 `9600888A…DFAD5B42`) and the 2194-byte fixture (SHA-256 `3845CC8E…02F238F38`) produced `[Error  :Level Framework Extended]` lines at 623 and 664 naming the type id, the placement id and the unresolved target; neither was followed by a fade or a level load, and the user reported "全部通过，游戏内无可见异常" (20:41). The log also records 21 + 13 arrivals of the valid pair, so the same-level round trip and source-door release were unaffected. Details: "P1 retest: unresolvable destinations stay inert (#174)".
- Unverified by design: cross-scene arrival. No vanilla door in `D01Z02S01` has a non-empty `identificativeName`, and this fixture cannot create a destination door in another scene within one edit, so the cross-scene part of `target_scene` stays unverified until a real vanilla anchor name is known. The A/B round trip is therefore recorded as evidence for name resolution, teleport, facing and offset, not for cross-scene loading.
