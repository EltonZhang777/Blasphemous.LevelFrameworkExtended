# Object registration audit

This page records the audit of the 46 registrations the registration-repair batch (#163) inherited as
unconfirmed. It covers every one of them with a verdict, and the deletions the batch made.

The batch ran last, after the switch-flag-binding root and the lostdreams root were merged, because both
of them move the registry. The count below is measured at that merged tip — `cdbb2f7`, which includes
the switch placement-identity fix — and not carried over from an earlier estimate: the registry held
**313 registered ids** there, the id audit reported `313 registered ids across 12 families; 0
violation(s)`, and ticket #169 ran last and owned that number. The in-game review of the lostdreams root
then dropped `platform-droppable-wasteland-rock`, a migrated platform that loads the same
`churches-field-spritesheet-improved_0` sub-sprite as the pre-existing
`platform-solid-wasteland-floor`, so the registry this batch leaves behind holds **312** ids and the id
audit reports `312 registered ids across 12 families; 0 violation(s)`.

Ticket #170 then repaired the five registrations the audit had proved were load defects, and settled the
sixth as a decoration; the verdicts below are the ones after that repair, so the table is final.

| Verdict | Rows |
| --- | --- |
| correct | 23 |
| corrected | 13 |
| deleted | 5 |
| unresolved | 5 |
| **total** | **46** |

## Method

An id is `correct` only when the object its loader reaches is the element the id names and the
component that makes the id work sits on that object or inside the subtree `Object.Instantiate`
clones with it. Level Framework resolves a path by matching the first segment against the scene roots,
taking the first child of that name for each literal segment, and taking `Transform.GetChild(n)` for a
`{n}` segment; a component on the parent of the resolved object, or on a sibling, is not cloned and
does not come with the placement. That boundary decides most of the rows below.

Each row was resolved against the Unity export of the game: the `.unity` file of the loader scene named
in `LevelFrameworkExtended.cs`, the serialized `m_Children` order for every child index, and the
`m_Script` GUID of each component block to identify the class that owns it. A scene that a loader
reaches is opened for that row; component lists below are read from the block that carries them, not
inferred from an object's name.

`corrected` means the registration that HEAD carries differs from the one the audit first examined, and
the new form reaches the named element; the table names what changed. `deleted` means the id is gone
and no creator registers it again. `unresolved` means no working object could be located — the five rows
where the id cannot be matched to any object in the export.

## Where the counts differ from the ticket

#163's Further Notes stated 28 correct, 6 corrected, 5 deleted and 7 unresolved. Three things moved that,
and none of them is a change of standard:

- Six rows the ticket counted as `correct` were **real defects**, not confirmed rows: the loader path
  reaches a child, a grouping transform or a decoration sprite while the working component stays on the
  parent or in another scene. #170 repaired five of them by loading the object that carries the behaviour
  and settled the sixth as a decoration.
- Two rows the ticket counted as `unresolved` were repaired by the merged switch-flag-binding root, not
  by this batch: `trap-glassSwitchBulb` and `trap-lever` now load the object that carries the component
  they need.
- The audit itself left 11 unresolved and 8 corrected. #170 then moved five rows from unresolved to
  corrected and one row to correct, which is the 23 / 13 / 5 / 5 in the table above.

## Corrected (13)

| id | registration the audit examined | what changed |
| --- | --- | --- |
| `interactable-fervourUpgrade` | `D02Z02S10_LOGIC` / `LOGIC/INTERACTABLES/{0}` | Name-based donor (`ACT_BAPTISMAL_FONT`) replaces the index; `FervourUpgradeModifier` derives its own save flag from the placement identity with the shared collision-free encoding. Delivered by #164. |
| `interactable-healthUpgrade` | `D01Z05S21_LOGIC` / `CHARACTERS/NPCs/{0}` — an empty container | Name-based donor (`D01Z05S22_LOGIC` / `CHARACTERS/NPCs/DaggerLady`) replaces it; `HealthUpgradeModifier` drives the pickup. On a save with all six vanilla encounters spent, an absent `location` rebinds the FSM's encounter flags to `lfx-health-` followed by the uppercase UTF-8 hexadecimal placement identity (for example `lfx-health-6865616C74682D61` for `health-a`), so the clone still grants one independent upgrade; explicit spent or out-of-range locations still discard. Delivered by #164, extended after live review and made an explicit requirement by the #198 amendment. |
| `interactable-meaCulpaAltar` | `D01Z02S06_DECO` / `MIDDLEGROUND/AfterPlayer/Gameplay/altar` — the altar sprite only | The same scene's `LOGIC/INTERACTABLES/ACT_MeaCulpaAltar` carries the `CustomInteraction`; a `CompositeLoader(preserveOffset: true)` holds it as a `DonorLoader` base and the DECO altar as a second `DonorLoader`. Both halves now return clones at the donors' world positions, so the stored offset is the real relative offset (about 5 units up). A framework `SceneLoader` addition kept its local coordinates under a differently placed root, which is why the art disappeared. Fixed by #170 and corrected after two live reviews; the fifth-round build showed the altar art at `D01Z02S05` `(-426, 9)` and at the `D01Z02S03` control `(-463, 10)`, confirmed in live review. |
| `interactable-prieDieu` | `D01Z04S03_LOGIC` / `LOGIC/INTERACTABLES/{0}/{0}` | Name-based donor (`ACT_PrieDieu`) replaces the indexed path that reached `Interactable Animation_level1`. Delivered by #164. |
| `interactable-teleporter` | `D01Z02S07_DECO` / `MIDDLEGROUND/AfterPlayer/Gameplay/teleport-spritesheet_5` — the sprite only | `LOGIC/INTERACTABLES/ACT_Teleport` in the same scene carries the `CustomInteraction` and the teleport state machine; both the base and the DECO sprite are loaded by `DonorLoader` and combined with `CompositeLoader(preserveOffset: true)`, keeping the vanilla sprite-to-hitbox offset. Fixed by #170 and corrected after live review. |
| `trap-censer-cathedral-huge` | `D04Z02S16_LOGIC` / `TRAPS/{0}/{0}` — the `Head` child | `TRAPS/TRAP_GiantCenserPendulum`, which carries `GuillotineTrap`; the `Head` and `ShakeEffect` children are cloned with it. Fixed by #170. |
| `trap-foldedLadder` | `D20Z02S04_LOGIC` / `LOGIC/INTERACTABLES/{0}` | The Sea Cave `ACT_Ladder` root plus `FoldedLadderModifier`, which unfolds the ladder from a named flag and derives its persistent id from the edit id. Delivered by #167. |
| `trap-guillotine` | `D05Z02S11_LOGIC` / `TRAPS/{0}/{0}` — the `Head` child | `TRAPS/TRAP_Guillotine`, which carries `GuillotineTrap`; the `Head` is cloned with it. Fixed by #170. |
| `trap-poisonMist` | `D01Z05S08_LOGIC` / `TRAPS/PoisonAreaEffect/{0}` | Same scene and path, now paired with `PoisonAreaEffectModifier`, which adds a trigger collider for the reviewed contact area inside the assigned sprite's tight mesh and the `PoisonAreaEffect` script at the vanilla 28-damage values. The tight mesh (`Sprite.vertices`, 4.5625 x 2.0625 units for `PoisonFog_0`) is inset by the margins measured from the live hitbox screenshot to 3.37 x 1.64 units at local centre (-0.143, 0.130). The untrimmed frame that both `Renderer.bounds` and `Sprite.bounds` report (150 x 150 px cell, 4.6875 units square) is deliberately not used. Delivered by #166, collider corrected after live review; the fifth-round inset trigger matched the reviewed red box in game and the area outside it no longer dealt damage, confirmed in live review. |
| `trap-ship` | `D20Z02S09_LOGIC` / `LOGIC/INTERACTABLES/{3}/{1}` — the boat `Body` | `LOGIC/INTERACTABLES/GEO_BlockOWD_Moving (128x32)`, which carries `StraightMovingPlatform` and owns the destination as its own child, plus the sibling `LOGIC/INTERACTABLES/ACT_BoatInteraction` that starts it; the `Body` child still supplies the boat art. `ShipPlatformModifier` wires the interaction clone to the platform and its trail, makes the platform one-way, and limits the FSM listener to this boat; `ShipPlatformBehaviour` releases `BoatBlock` and restores the layer at the destination. Fixed by #170 and completed after live review. |
| `trap-switch-convent-golden` | `D02Z03S02_LOGIC` / `LOGIC/INTERACTABLES/{1}/{2}` — the `Interactor Animation` child | `LOGIC/INTERACTABLES/ACT_Lever_Golden` itself, with `LeverModifier(…, OneActivation)`. Delivered by the switch-flag-binding root (#149), and present at this HEAD. |
| `trap-glassSwitchBulb` | `D01Z04S01_LOGIC` / `LOGIC/{0}/{2}/{0}` — the `Graphic` sprite | `LOGIC/INTERACTABLES/ACT_SHOCK_RECEIVER`, which carries `TriggerReceiver`, the collider and the `UniqueId` that `GlassSwitchModifier` needs. Delivered by the switch-flag-binding root (#150/#152), and present at this HEAD. |
| `trap-lever` | `D20Z01S04_LOGIC` / `LOGIC/INTERACTABLES/{2}` — the lamp `jibrael-single-lamp2` | `D01Z05S02_LOGIC` / `LOGIC/INTERACTABLES/ACT_Lever`, which carries `Lever`, with `LeverModifier(…, OneActivation)`. Delivered by the switch-flag-binding root (#151), and present at this HEAD. |

The three switch ids above are worth separating: `trap-switch-convent-golden` was already on the
switch root's repair list, while `trap-glassSwitchBulb` and `trap-lever` were not. Their new loaders
reach the working component, so they are no longer among the unconfirmed rows.

## Deleted (5)

The batch deleted five ids, and ticket #165 deleted them. None of the five is registered again, and a
test enforces that no creator may re-register one (#168).

| id | the registration | why deleted |
| --- | --- | --- |
| `collectible` | `D01Z04S11_LOGIC` / `LOGIC/{0}/{0}/{2}` with `NoModifier("collectible")` | Level Framework already registers `item-ground` — `SceneLoader("D02Z02S14_LOGIC", "LOGIC/INTERACTABLES/ACT_Collectible")` with `GroundItemModifier()`, at `.references/Blasphemous.Framework.Levels/LevelFramework.cs:279-281`. This entry advertised the same capability under a second id and a placeholder path. |
| `sprite-albero-stone` | `D01BZ02S01_DECO` / `MIDDLEGROUND/{0}/{0}/{1}` | The path resolves to `MIDDLEGROUND/AfterPlayer/Props/Shelfs`, an element the shop scene already places as part of its own decoration. The creator cloned an object the scene already contains rather than adding a distinct one; the adjacent source comment `//和{2}合并注册` recorded that the entry had been merged with another child index. |
| `enemy-EN10` | `D05Z01S02_LOGIC` / `CHARACTERS/ENEMIES/SPAWN (2)`, entity `HeadThrower`, lift `0.34f` | Identical loader arguments to the live `enemy-headThrower`, so the two registrations resolved to one spawner and the registry would drop one silently. |
| `enemy-EN18` | `D01Z05S02_LOGIC` / `CHARACTERS/ENEMIES/SPAWN (3)`, entity `ReekLeader`, lift `0.14f` | Identical loader arguments to the live `enemy-reekLeader`. |
| `enemy-EV05` | `D05Z01S06_LOGIC` / `CHARACTERS/ENEMIES/SPAWN (7)`, entity `HeadThrower`, lift `0.34f` | The spawner's serialized `selectedEnemy` is `HeadThrower_Exploding.prefab` (guid `d3776bf5249fb0b4b9473c26013dc679`) where the live entry uses `HeadThrower.prefab` (guid `d45b1086fcd1e0445821f0ac331012f4`). Both prefabs carry the same `HeadThrower` class and the registration named the same entity at the same lift, so no distinct identity was proven. |

No file under `resources/levels/` names any of the five, and the fixture entries that did were removed
with them.

**Three of the five were never registered.** `enemy-EN10`, `enemy-EN18` and `enemy-EV05` were parked
as commented-out lines under those spellings before this batch, so they had never counted in the
registry; only `collectible` and `sprite-albero-stone` were live creators. That is why the count falls
by two and not by five: 286 at the previous release, minus these two, plus ten from the switch root and
eighteen that survive from the lostdreams root, is the **312** this batch ends on. A future audit that
subtracts all five deletions lands three short, and one that keeps all nineteen migrations lands one
over.

## The six rows #170 settled

The audit found six registrations whose loader reached a child, a grouping transform or a decoration
sprite while the behaviour sat elsewhere. #170 repairs five of them by loading the object that carries
the behaviour, and settles the sixth as a decoration. The evidence below is the audit's, kept because it
is what justifies each choice.

### `trap-guillotine`

- **Was:** `D05Z02S11_LOGIC` / `TRAPS/{0}/{0}`, which reaches `TRAPS/TRAP_Guillotine/Head` —
  `PolygonCollider2D`, `SimpleDamageArea`, `AreaAttackDummyEntity`, `AttackArea`, and two sprite
  children `HeadGraphic` and `ChainGraphic`. It is the static damaging head.
- **Now loads:** `D05Z02S11_LOGIC` / `TRAPS/TRAP_Guillotine` through `DonorLoader`. That is the object
  carrying `GuillotineTrap` (`oscillationTime: 3`, `oscillationAngle: 80`,
  `MotionAudioFx: event:/SFX/Level/Pendulum`), and the `Head` with the damage area is cloned with it.
- **Residual risk:** `GuillotineTrap` swings the transform it sits on, so the placement origin becomes
  the pivot; a placement whose pivot is not at the vanilla hinge swings about the wrong point, and only
  an in-game test shows whether the arc covers the intended lane.

### `trap-censer-cathedral-huge`

- **Was:** `D04Z02S16_LOGIC` / `TRAPS/{0}/{0}`, which reaches `TRAPS/TRAP_GiantCenserPendulum/Head` —
  the same damaging-head construction, with three `VisualFeedback` children and a `ShakeEffect` child.
- **Now loads:** `D04Z02S16_LOGIC` / `TRAPS/TRAP_GiantCenserPendulum` through `DonorLoader`, the object
  carrying `GuillotineTrap`, with its `Head` and `ShakeEffect` children cloned with it.
- **Residual risk:** the same pivot dependency, and the `ShakeEffect` child drives `PlayMakerFSM` shake
  states, so a clone whose visual scale differs from the vanilla giant censer may shake at the wrong
  amplitude.

### `trap-ship`

- **Was:** `D20Z02S09_LOGIC` / `LOGIC/INTERACTABLES/{3}/{1}`, which reaches
  `LOGIC/INTERACTABLES/GEO_BlockOWD_Moving (128x32)/Body` — a transform with no components, grouping
  `naval-cave-boat`, `naval-cave-boat-afterplayer`, `naval-cave-boat (1)` and a `Trails` object of
  animated sprites.
- **Now loads:** a `CompositeLoader` whose base is `LOGIC/INTERACTABLES/GEO_BlockOWD_Moving (128x32)`
  through `DonorLoader` — the object carrying `StraightMovingPlatform` (`Speed: 2`), `BoxCollider2D`
  (8 × 1, trigger off), `UniqueId` and `NoSafePosition`, with `BOAT_Destination` as its own child — and
  whose addition is the sibling `LOGIC/INTERACTABLES/ACT_BoatInteraction` through `DonorLoader`, with
  `preserveOffset: true`. The interaction object sits five units to the right of the platform root and
  carries the `CustomInteraction`, its sensor and animator children, and the `PlayMakerFSM`
  `BoatInteraction`.
- **What the modifier does:** `ShipPlatformModifier` re-enables the destination's GameObject so
  `StraightMovingPlatform.Start` can find it before `MovingPlatformDestination.Update` turns that
  object off again (the donor clone had it inactive already, after the first Update in the donor
  scene). It rewires the interaction FSM's
  scene references to the clones: `ActionableActivation.target` and `SetLayer.gameObject` now point at
  the cloned platform root, both `ActivateGameObject` actions point at the cloned `Body/Trails` child,
  and `InteractableInteractionStarted.listenOnlySelf` is set so another interactable's event cannot start
  this boat. It also sets the platform's serialized `OneWay` option through reflection, so
  `StraightMovingPlatform.Update` stops at its destination after the first journey instead of
  ping-ponging, and attaches `ShipPlatformBehaviour`. That component captures the platform's original
  layer, waits for `IsRunning` to finish, then restores the layer and clears the FSM's `BoatBlock`
  input blocker; it also releases the blocker if the boat is destroyed mid-trip. Finally the modifier
  rewrites every `UniqueId` on the composite from the edit id.
- **Boat art is not lost:** the platform root's own `SpriteRenderer` has no sprite and
  `m_SortingOrder: -100`, so it draws nothing; the `Body` child and its boat graphics are cloned with it.
- **Residual risk:** the clone moves to its own cloned destination at the vanilla offset, so a
  placement that needs a different route has to move that child. The one-way setting, layer restore
  and `BoatBlock` name are tied to `StraightMovingPlatform`/`BoatInteraction`; a donor update that
  renames those fields or actions, or a future placement that deliberately expects a looping ferry,
  would need this modifier revised. The first live ride showed the looping and input-blocker softlock,
  and re-entry showed another interactable restarting the boat; the changes above address those three
  symptoms.

### `interactable-meaCulpaAltar`

- **Was:** `D01Z02S06_DECO` / `MIDDLEGROUND/AfterPlayer/Gameplay/altar` — `Transform` and
  `SpriteRenderer` only; the DECO scene contains nothing interaction-capable at all.
- **Now loads:** a `CompositeLoader` whose base is `D01Z02S06_LOGIC` / `LOGIC/INTERACTABLES/ACT_MeaCulpaAltar`
  through `DonorLoader` — the object carrying `CustomInteraction`, `UniqueId` and `PlayMakerFSM`, with
  its sensor, animator and cutscene children — and whose addition is the same DECO sprite. The LOGIC
  object's own sprite is empty (`m_Sprite: {fileID: 0}`), so the addition supplies the visible altar.
- **Placement offset:** `CompositeLoader(preserveOffset: true)` keeps the donor world offset between
  the addition and the base. In `D01Z02S06` the LOGIC root stands at `(-500, -4)` and the DECO altar at
  `(-500.031, 0.969)`, so the sprite sits about five units above the interaction root, as in vanilla.
  Live review first showed the hitbox around the statue's middle because the sprite had been moved down
  to the root. Preserving the offset put the trigger on the altar base but the sprite disappeared:
  `Object.Instantiate(donor)` without a parent copies the donor's local transform, so the
  `DonorLoader` base stood at its local coordinate `(-181.969, 95.969)` while the framework
  `SceneLoader` addition stood at its world position `(-500.031, 0.969)`. Attaching with
  `SetParent(..., true)` then stored a local offset of `(-318.0625, -95)`; once the template was
  zeroed and placed at `(-426, 9)`, the art landed at `(-744, -86)`. Giving the `DonorLoader` clone
  the donor's world position fixed the base but not the addition: the framework `SceneLoader`
  instantiates under `Main.Instance.transform` with `instantiateInWorldSpace: false`, so its clone
  keeps the donor's **local** coordinates (altar local `(-80.25, -19.469)` under `MIDDLEGROUND`),
  not its world position. With the base now at `(-500, -4)`, `SetParent(..., true)` stored
  `(419.75, -15.469)` and the art landed at `(-6.25, -6.469)` once placed at `(-426, 9)`; that is
  why the second live review still reported no altar art on `D01Z02S05`.
- **Fix:** the DECO addition is now also a `DonorLoader`, so both halves come back in donor world
  space. `SetParent(..., true)` stores the real offset `(-0.03125, 4.96875)` and the art sits at
  `(-426.031, 13.969)` for the isolated placement at `(-426, 9)` (statue foot at about `y = 9.06`).
  The teleporter's DECO addition was moved to `DonorLoader` for the same reason; its donors share
  one root position, so its offset `(-0.0625, 4.875)` is unchanged. The ship keeps its offset because
  both of its donors are `DonorLoader`s from one scene. The control requested after the failed
  second review is a copy of `verify-meaculpa-altar-solo` at `D01Z02S03` `(-463, 10)` (fixture
  `D01Z02S03.json`), deployed with the fifth-round build. Live review confirmed the result: the
  altar art appeared at both the `D01Z02S05` placement `(-426, 9)` and the `D01Z02S03` control
  `(-463, 10)`, and the reviewer reported the round as passed.

### `interactable-teleporter`

- **Was:** `D01Z02S07_DECO` / `MIDDLEGROUND/AfterPlayer/Gameplay/teleport-spritesheet_5` — the
  decoration sprite, again with no component beyond `Transform` and `SpriteRenderer`.
- **Now loads:** a `CompositeLoader` whose base is `D01Z02S07_LOGIC` / `LOGIC/INTERACTABLES/ACT_Teleport`
  through `DonorLoader` — the object carrying `CustomInteraction`, `UniqueId` and three `PlayMakerFSM` —
  and whose addition is the DECO sprite. The teleport FSM's actions reference objects inside its own
  subtree (`Waypoint`, the two animators, the sensor) and drive the game-wide teleport UI, so the clone
  does not depend on another scene root.
- **Placement offset:** `CompositeLoader(preserveOffset: true)` keeps the addition at its donor offset.
  In `D01Z02S07` the LOGIC root stands at `(-520, -3)` and the DECO sprite at `(-520.062, 1.875)`, so the
  sprite sits about five units above the interaction root and the hitbox lands at the portal opening.
  Both halves are `DonorLoader`s: after the base moved to donor world space, the framework
  `SceneLoader` addition would have kept local coordinates and broken this offset (as it did for the
  altar), so the DECO sprite is loaded by name too. The path's `AfterPlayer` segment resolves to the
  first child of that name, the same choice the framework `SceneLoader` made when this sprite rendered
  in the first three reviews.
- **Residual risk:** the teleport UI needs a destination the host level provides; the scene root
  `LOGIC/TELEPORT_Mountain` is not cloned, so the menu can open without a destination marker.

### `interactable-swordHeartAltar`

- **Was and still is:** `D01Z03S07_LOGIC` / `LOGIC/{0}/{0}`, which reaches
  `LOGIC/INTERACTABLES/ACT_SwordHeart_Statue` — `Transform` and `SpriteRenderer` only. The same
  sprite-only statue exists in eight scenes, and this scene contains no `CustomInteraction` and no
  `PlayMakerFSM` at all, so the statue is a shared prop and never the interactable. The path is now
  spelled with the object's name rather than two indices, which changes nothing about what it loads.
- **Verdict: correct, as a decoration.** The id names the altar statue and the statue is what it loads;
  there is nothing in the scene to re-point at. The nearest functional object,
  `LOGIC/INTERACTABLES/ACT_Collectible` one unit up and right, is `CollectibleItem` +
  `InteractableInvAdd` with `itemType: 5`, `item: HE02` — a heart pickup, not an altar, and pointing the
  id at it would change what the id means.
- **If the id is meant to be an interactable:** that is a naming decision, not a path fix — the pickup
  would give every placement the same `HE02` and the same `UniqueId`, so collecting one clears the flag
  for all of them.


## Unresolved (5)

These five have no object in the loader scene, and in most cases none anywhere in the export, that
matches what the id names. Each row records what was searched so the boundary of the evidence is
visible; none of them can be repaired from static data.

### `trap-electricBall`

- **Loader:** `D20Z01S04_LOGIC` / `TRAPS`.
- **Reaches:** the `TRAPS` root, which is empty in that scene — the clone would be an empty object.
- **Searched:** the loader scene's class inventory has no trap script at all. Every one of the 1970
  `.unity` files was name-scanned: no object name contains `lectric` or `Ball` except
  `RedBallController`, `BlueBallController` and `HomingBalls`, none of which is a trap, and the complete
  `TRAP_*` name set in the export contains no ball. No class in `Assembly-CSharp` is an electric ball.
- **What would settle it:** an in-game identification. If the id means the shock family,
  `D03Z02S06_LOGIC` / `TRAPS/TRAP_SHOCK_ENEMY` is the existing donor; no ball-shaped trap donor exists.

### `trap-trunk`

- **Loader:** `D01Z03S01_LOGIC` / `LOGIC/{0}/{0}/{0}`.
- **Reaches:** `LOGIC/INTERACTABLES/ACT_TwistedCorpse2_breakable (1)/Body` — a static damaging box with
  `BreakableDamageArea`, `BoxCollider2D` (trigger on) and an `Animator`. Its parent carries
  `BreakableObject`, which is not cloned.
- **Searched:** no object name in the export contains `runk` or `Tronco`. The loader scene's `TRAPS`
  root holds one `DeathTrap_Spikes` with no spike script, and the scene's class inventory contains
  breakables but no trap class at all.
- **What would settle it:** an in-game identification of which vanilla trap "trunk" names. No donor can
  be named from static data.

### `trap-book`

- **Loader:** `D05Z01S09_DECO` / `MIDDLEGROUND/AfterPlayer/Props/RiddleBooks`.
- **Reaches:** the `RiddleBooks` grouping transform, whose six children are book and station sprites
  only. The DECO scene's whole class inventory is `Transform`, `SpriteRenderer` and
  `ParallaxController`.
- **Searched:** `D05Z01S09_LOGIC` holds `ACT_RotulaBook`, `ACT_TibiaBook` and `ACT_FemurBook`, each
  `CustomInteraction` with `UniqueId` and `PlayMakerFSM`; those three are the only interactables in the
  scene. The DECO and LOGIC books are the same elements by world position, but the name-to-position
  pairing is crossed — `book_rotula` sits where `ACT_TibiaBook` does — so a donor must be chosen by
  position, not by suffix.
- **What would settle it:** which book the single id means. There are three objects and one id, so one
  path cannot load all of them; after that decision, move the donor to the chosen `D05Z01S09_LOGIC`
  object.

### `interactable-donationBox`

- **Loader:** `D01BZ02S01_LOGIC` / `LOGIC/INTERACTABLES/{0}`.
- **Reaches:** `merchantTent_pennant`, a tent flag with `Animator` and `SpriteRenderer` and nothing
  interactive in its subtree.
- **Searched:** the eight `LOGIC/INTERACTABLES` children are three pennants, a lamp, a censer and
  `Object_01`–`Object_03`. The scene's four `CustomInteraction` components sit on the three
  `Object_0x/ACT_Interaction` nodes and on Candelaria; the `Object_0x` FSMs are the shop purchase
  machines, not a box. Export-wide, no object name contains `onat`, `imosna`, `epillo`, `ffering`,
  `Charity` or `Box`, no scene file contains `onation` even inside an FSM state, and `Assembly-CSharp`
  has no donation class.
- **What would settle it:** an in-game identification of the object the id means. The tent props and the
  shop `Object_0x` nodes are the nearest neighbours, and neither is a donation box.

### `interactable-turnedThrone`

- **Loader:** `D24Z01S01_LOGIC` / `LOGIC/SCRIPTS/StartingConditionsTrigger/ACT_Platform/Body`.
- **Reaches:** an empty `Body` whose only descendant is `Deco/throne-statues`, a sprite.
- **Searched:** the parent `ACT_Platform` is the throne lift — `StraightMovingPlatform`
  (`Speed: 0.75`) with its destination as its own child, plus `BoxCollider2D`, `UniqueId` and
  `NoSafePosition`; its own `SpriteRenderer` draws nothing, so the throne art is the child inside
  `Body`. The scene has no `CustomInteraction` and no NPC, so an interactive throne does not exist
  there. The same construction appears at `D07Z01S03_LOGIC` / `LOGIC/INTERACTABLES/ThroneElevator`.
- **What would settle it:** whether the id means the rideable throne lift, in which case the same-scene
  repair is `LOGIC/SCRIPTS/StartingConditionsTrigger/ACT_Platform` (and `ThroneElevator` is an
  equivalent donor), or an actually interactive throne, which no scene in the export provides.

## Correct (23)

The loader reaches the element the id names, and the component that makes it work is inside the subtree
the clone carries.

| id | loader | object reached | what makes it work |
| --- | --- | --- | --- |
| `interactable-atonementStatue` | `D01Z04S17_LOGIC` / `LOGIC/{0}/{0}` | `ACT_Confessor` | `Transform` only; the children `ACT_Confessor_Altar`, `ACT_ConfessorPortal` and `ACT_ConfessorStatue` carry `CustomInteraction` and `PersistentBreakableObject`. |
| `interactable-buyableItemDisplay-1` | `D01BZ02S01_DECO` / `MIDDLEGROUND/AfterPlayer/Props/Shelfs/Shelf01` | `Shelf01` | `SpriteRenderer`; the id names the display prop and the shelf is that prop. |
| `interactable-buyableItemDisplay-2` | `D01BZ02S01_DECO` / `MIDDLEGROUND/AfterPlayer/Props/Shelfs/Shelf02` | `Shelf02` | `SpriteRenderer`, as above. |
| `interactable-buyableItemDisplay-3` | `D01BZ02S01_DECO` / `MIDDLEGROUND/AfterPlayer/Props/Shelfs/Shelf03` | `Shelf03` | `SpriteRenderer`, as above. |
| `interactable-chest-cistern-gold` | `D01Z05S06_LOGIC` / `LOGIC/INTERACTABLES/ACT_Wooden Chest` | `ACT_Wooden Chest` | `Chest`, `InteractableInvAdd`, `UniqueId`, `LayoutElement`; the framework modifier reads the entry's `id` field as an item id. |
| `interactable-swordHeartAltar` | `D01Z03S07_LOGIC` / `LOGIC/INTERACTABLES/ACT_SwordHeart_Statue` | the sword-heart statue | `SpriteRenderer`; the id names the statue and the statue is the decoration the scene places. The scene holds no `CustomInteraction` and no `PlayMakerFSM`, so there is no interactable to load — see the decoration note above. |
| `npc-candelaria` | `D01BZ02S01_LOGIC` / `CHARACTERS/NPCs/{0}` | `Candelaria` | `NPC`, `BoxCollider2D`, two `PlayMakerFSM`. |
| `npc-nacimiento` | `D01Z05S27_LOGIC` / `CHARACTERS/NPCs/{0}` | `Nacimiento` | `NPC`, `BoxCollider2D`, two `PlayMakerFSM`. |
| `npc-viridiana` | `D01Z04S12_LOGIC` / `CHARACTERS/NPCs/{0}` | `Viridiana` | `NPC`, `BoxCollider2D`, two `PlayMakerFSM`. |
| `trap-bell-face` | `D03Z02S06_LOGIC` / `TRAPS/TRAP_SHOCK_ENEMY` | `TRAP_SHOCK_ENEMY` | `TriggerBasedTrap`, `TriggerTrapManagerAutogenerator`, `BoxCollider2D`, `Rigidbody2D`. |
| `trap-bell-iron` | `D03Z02S06_LOGIC` / `TRAPS/TRAP_SHOCK_CHAIN_REACTION` | `TRAP_SHOCK_CHAIN_REACTION` | `TriggerBasedTrap`, `BoxCollider2D`. |
| `trap-censer-cathedral` | `D04Z02S01_LOGIC` / `TRAPS/{0}` | `TRAP_Botafumeiro (3)`, the first of seven identical censers | `BasicTrap`, `LayoutElement` on the root the path reaches. |
| `trap-ghost` | `D05Z01S04_LOGIC` / `TRAPS/GhostTrap` | `GhostTrap` | `OscillatingProjectile`, `Rigidbody2D`, `PlayMakerFSM`. |
| `trap-lantern-saltEchoes` | `D20Z01S04_LOGIC` / `LOGIC/INTERACTABLES/{0}` | `Chain Hook`, the first of four | `ChainHook`, `Rigidbody2D`; the subtree is chain links and a `SlashReceiver`. |
| `trap-movable-platform` | `D05Z01S04_LOGIC` / `LOGIC/INTERACTABLES/GEO_BlockOWD_Moving (128x32) (1)` | the moving platform root | `StraightMovingPlatform`, `NoSafePosition`, `BoxCollider2D`, `UniqueId`. |
| `trap-mud-holyLine` | `D01Z01S02_LOGIC` / `TRAPS/MudAreaEffect (2)`, plus the matching DECO sprite | `MudAreaEffect (2)` | `MudAreaEffect`, `BoxCollider2D`; the DECO half contributes the sprite only. |
| `trap-oilPot` | `D02Z03S06_LOGIC` / `TRAPS/{0}` | `TRAP_OilCauldron`, the first of three identical cauldrons | `CauldronTrap`. |
| `trap-sewage` | `D01Z05S01_LOGIC` / `TRAP_Sewage (32x32)` | `TRAP_Sewage (32x32)` | `BasicTurret`, `BoxCollider2D`, `Animator`; the root-level sewer turret matches the id's role even though it reuses the turret class. |
| `trap-spear` | `D01Z04S05_LOGIC` / `TRAPS/TRAP_Spikes` | `TRAP_Spikes` | `BasicTrap`. |
| `trap-turret` | `D01Z04S06_LOGIC` / `TRAPS/TRAP_Turret (32x32)` | `TRAP_Turret (32x32)` | `BasicTurret`, `BoxCollider2D`, `Animator`. |
| `trap-water-cistern` | `D01Z05S03_LOGIC` / `TRAPS/MudAreaEffect (1)`, plus the DECO `PoolPiece` | `MudAreaEffect (1)` | `MudAreaEffect`, `BoxCollider2D`; the DECO half contributes a transform-only pool piece. |
| `trap-ziplineElevator` | `D09Z01S06_LOGIC` / `LOGIC/GEO_ElevatorWalls` | `GEO_ElevatorWalls` | `StraightMovingPlatform`, `NoSafePosition`, `BoxCollider2D`, `UniqueId`. |
| `trap-ziplineElevator-monochrome` | `D02Z03S10_LOGIC` / `LOGIC/SCRIPTS/GEO_ElevatorConvent` | `GEO_ElevatorConvent` | `StraightMovingPlatform`, `NoSafePosition`, `BoxCollider2D`, `UniqueId`. |
