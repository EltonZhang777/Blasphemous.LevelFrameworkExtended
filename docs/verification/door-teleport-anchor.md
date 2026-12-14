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

The temporary level edit is `resources/levels/Level Framework Extended/D08Z01S01.json` (untracked, never committed). It contains 21 additions covering the 19 migrated type ids: the door type appears three times (`verify-door-teleport`, `verify-door-return`, `verify-door-inert`), so 21 additions have 21 unique addition ids but only 19 distinct type ids. All other ids appear once. This is deliberate and is what the run sheet records.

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
| -44 | #157 | `verify-rock-platform` |
| -40 | #157 | `verify-wall` |
| -36 .. -24 | #158 | four interior decorations |

The profile fixture that this run overwrites is backed up at `%TEMP%\lostdreams-145-fixture-backup-20261212-135742\D08Z01S01.json` (546 bytes, SHA-256 `326A729C2431FF06726FF155E97191E5449E4B92698CB4ABC850459C54C035F4`); the run sheet at `tmp/issue-145-in-game/RUNSHEET.md` carries the restore command.

The in-game run itself uses the profile copy merged with the wallclimb ticket's three walls. The batch orchestrator composed it by reserializing the file (indentation and blank-line normalization) and replacing the three wallclimb `type` values; the 21 additions above keep their field values, their coordinates and their door properties unchanged. The three extra entries are `wallclimb-v1`, `wallclimb-v2` and `wallclimb-v3` at x = -112, -20 and -14, y = 10.5; they belong to the wallclimb ticket and are out of scope for #154 to #158. That merged file was 5003 bytes, SHA-256 `92ADE61D001C97C5389C074F5AC3D19D5668EBCCE8852F86CED8C934BC10E35E`.

On 2026-12-14 the user asked for every test object to be moved to y = 20 because the original heights made testing inconvenient. All 21 additions were rewritten in place: only `position.y` changed, to 20; ids, types, x, z, door properties and the order of the additions are untouched. The user separately placed the three wallclimb walls at y = 11, so those three stay at that height and the 21 additions stay at y = 20. The pre-move copy is at `%TEMP%\lostdreams-145-fixture-y20-20261214-181631\profile-D08Z01S01.json` and the copy before the wall move is at `%TEMP%\S01-before-walls-y11.json`. These moves change only the height at which the acceptance criteria are observed, not what they assert.

The first in-game session then showed the two teleporting doors failing: entering either door at x = -108 or x = -100 blacked the screen and eventually killed the player. The user suspected the air placement, so those two doors were moved to y = 8 (the `D08Z01S01` floor) and left in place for a retest; the other 19 test objects stay at y = 20 and the walls stay at y = 11. The fixture now in the profile is 4959 bytes, SHA-256 `A315CE99DF0470C30BBB93D265366623C7265A0AA1DBB3D3F28C5624F3DB3874`. The result of the retest is pending; no code change is implied yet.

## Status

- Automated and static acceptance: pass. The door tests, the registry audit (305 ids, 0 violations), the Release build, the whitespace/style format checks and the CRLF check were run on the integration branch at `d0eff52217bc2ffceda7bdda5400157a99333c41`.
- In-game acceptance: pending, scheduled as a single session on the fixture above. It covers the A/B round trip (landing x, facing and offset), the door art sorting, and the inert fallback with its log line.
- Unverified by design: cross-scene arrival. No vanilla door in `D01Z02S01` has a non-empty `identificativeName`, and this fixture cannot create a destination door in another scene within one edit, so the cross-scene part of `target_scene` stays unverified until a real vanilla anchor name is known. The A/B round trip is therefore recorded as evidence for name resolution, teleport, facing and offset, not for cross-scene loading.
