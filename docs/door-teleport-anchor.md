# Door teleport anchor

`interactable-doorTeleportAnchor` turns a placed door into a teleport anchor. It clones a door from `D17Z01S10_LOGIC`, renames the placement from the level edit's instance `id`, points the door at another scene and door, and places the arrival point at an offset relative to the placement. The type is registered in the `Door` region of `Blasphemous.LevelFrameworkExtended/LevelFrameworkExtended.cs`; the loader path is `DOORS/{0}`, where `{0}` is the framework's zero-based child index. The `DOORS` root's first child is `ACT_Door_D17Z01S13E (W)` in the exported scene.

The registration deliberately passes no display name. The placed object is named `Door[<data.id>]`, and the door's `identificativeName` is the same level-edit `id`, never the type id.

## Properties

Every property is one element of `ObjectData.properties` in the flat `<key> = <value>` form. Leading and trailing whitespace is trimmed from both sides; the key is matched ignoring case; the value is never case-folded. All five keys are required.

| Key | Type | Meaning |
| --- | --- | --- |
| `target_scene` | string | Section-less level name the door leads to, for example `D01Z02S01`. Do not add a section suffix such as `_LOGIC` or `_DECO`, and do not use a scene asset path. |
| `target_door` | string | `identificativeName` of the destination door, which is the destination anchor's placement id (`id`) or, in the active level, the `identificativeName` of any loaded door. It is never the type id. The game compares this ordinally, so its case matters. |
| `exit_orientation` | string | Exit direction, exactly `left` or `right`. The value is not an enum and is never case-folded: `Left`, `RIGHT` and any other word are rejected. |
| `spawn_offset_x` | float | Arrival point X offset relative to the placed object. Negative and fractional values are valid. |
| `spawn_offset_y` | float | Arrival point Y offset relative to the placed object. Negative and fractional values are valid. |

Example addition:

```json
{
  "type": "interactable-doorTeleportAnchor",
  "id": "cistern-anchor-west",
  "position": { "x": -100.0, "y": 10, "z": 0 },
  "properties": [
    "target_scene = D01Z02S01",
    "target_door = door-albero",
    "exit_orientation = right",
    "spawn_offset_x = -2.5",
    "spawn_offset_y = 0"
  ]
}
```

`target_scene` and `target_door` are not validated when the level loads: the game's level list and the destination's doors only exist at run time. They are resolved when the door is used; see [Unresolvable destinations](#unresolvable-destinations). The loader validates only presence, the two orientation words, and the two offsets.

## Local-offset semantics

The arrival point is written as:

```csharp
door.spawnPoint.localPosition = new Vector3(spawnOffsetX, spawnOffsetY, 0f);
```

This is a local position, not a world position. It is relative to the placed object's transform, so it follows the placement's rotation and scale; the Z component is always zero. This differs from the LostDreams1 source edit, which writes an absolute world position to the spawn point.

To convert an arrival point copied from an absolute-world edit:

1. Read the intended world arrival point `T` and the placed door's world position `P`.
2. Compute `d = T - P`.
3. Undo the placement rotation `θ` (in degrees) and scale `S`:

   ```text
   localX = ( d.x * cos(θ) + d.y * sin(θ) ) / S.x
   localY = ( -d.x * sin(θ) + d.y * cos(θ) ) / S.y
   ```

4. Use those values for `spawn_offset_x` and `spawn_offset_y`.

If the placement has no rotation and unit scale, `spawn_offset_x` and `spawn_offset_y` are simply `T.x - P.x` and `T.y - P.y`. The formula assumes the template's `Spawn Point` is a direct child of the placed object; an extra intermediate parent would add that parent's own rotation and scale to the result.

## Failure behaviour

The modifier never throws on a configuration problem, so a broken edit cannot stop the level from loading. The following are configuration failures:

- a missing required key, or a value that is empty after trimming;
- an `exit_orientation` other than exactly `left` or `right`;
- a `Door` component that is absent from the loaded object;
- a `null` `spawnPoint` on the `Door` component.

On a failure the modifier logs an error that names the type id and the instance id, leaves the object in place, and makes it inert:

- disables the `Door` component;
- on the children named `Interactable` and `Interactor`, disables every `Collider2D` and every `Behaviour`.

Every component and child lookup is null-checked, so a template change that removes one of those children does not turn the fallback into an exception. A successful configuration instead sets `identificativeName`, `targetScene`, `targetDoor`, `exitOrientation`, and the local spawn point described above, and records the door in `DoorTeleportAnchorRegistry`.

## Unresolvable destinations

Before `Door.EnterDoor` starts a fade or a travel, `DoorDestinationGuardPatch` checks every door that `DoorTeleportAnchorModifier` configured successfully. Base-game doors and doors that failed load-time validation are not checked. A destination resolves when:

- `target_scene` is one of the level names the game reports through `LevelManager.DEBUG_GetAllLevelsName`, compared ordinally; and
- `target_door` names an existing door of that destination: a loaded `Door` whose
  `identificativeName` matches ordinally when the target scene is the active level, or an
  `interactable-doorTeleportAnchor` addition whose placement `id` matches ordinally in the target
  scene's loaded level edits otherwise. The anchor placements are recorded from every mod's edits
  as the level framework loads them.

When either check fails, the door is made inert with the same treatment as a load-time failure — `Door` disabled, `Interactable` and `Interactor` children disabled — and an error is logged that names the type id and the placement id and says why the destination did not resolve. `Door.EnterDoor` is skipped, so no fade starts, no scene is loaded, the penitent stays where it is, and the level keeps running. A validated same-level target proceeds to `DoorSameLevelTeleportPatch` as before; cross-level travel itself is left to the base game.

## Targets in the active level

A door target may name the level that is already loaded. The base game does not finish that
arrival on its own: `Door.EnterDoor` fades to black and `Door.OnDoorActivated` calls
`SpawnManager.SpawnFromDoor`, which moves the penitent in place when the target level equals
`LevelManager.currentLevel.LevelName`. Only `LevelManager.LoadAndActivateLevel` fades back in,
clears the `DOOR` input blocker and un-hides the penitent, and a same-level target never loads a
level. Left alone, the game therefore stays on a black screen without accepting input.

`DoorSameLevelTeleportPatch` runs after `Door.OnDoorActivated` and performs that part of the
arrival sequence for a same-level target only: it opens the destination door through
`ExitFromThisDoor`, restores the penitent's sprite, damage area, colliders, physics and shadow,
clears the `DOOR` input blocker, and fades back in with the same 0.6-second fade a level load
uses. It logs the arrival. A target door that does not resolve is stopped before `EnterDoor` by
`DoorDestinationGuardPatch`, so a configured anchor never reaches the spawn fallback. Cross-level
targets are left to the base game.

## Releasing the door that was entered

A first in-game retest faded back in but left the penitent beside the door it had entered, and
that door no longer accepted interaction. The entering animation keeps `Interactable.BeingUsed`
true until its `INTERACTION_END` animation event fires, and the event arrives after the
same-level patch has already placed the penitent. While it is true, `Door.OnUpdate` calls
`PlayerReposition` every frame and writes the penitent back to the source door's
`interactorAnimator` position. A level load removes that door before this matters; a same-level
arrival leaves it in the room, so it pulls the penitent away from the destination. The entry also
leaves `passingThrougDoor` true, which disables `autoEnter` on that door for the rest of the room.

`DoorSameLevelTeleportPatch` now releases the source door when the arrival completes: it clears
`BeingUsed` and the `INTERACTABLE` input blocker so `PlayerReposition` stops, then waits in a
coroutine until the penitent has left the source door's trigger and clears `passingThrougDoor`,
so the same door can be used again. Both members are private (`Interactable.BeingUsed` has a
private setter, `Door.passingThrougDoor` is a private field) and are written through cached
reflection handles.