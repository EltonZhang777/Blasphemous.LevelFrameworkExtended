# Object registration audit

This page records the audit of the 46 registrations the registration-repair batch (#163) inherited as
unconfirmed. It covers every one of them with a verdict, and the deletions the batch made.

The batch ran last, after the switch-flag-binding root and the lostdreams root were merged, because both
of them move the registry. The count below is measured at that merged tip, not carried over from an
earlier estimate: the registry holds **313 registered ids**, and ticket #169 ran last and owns that
number.

| Verdict | Rows |
| --- | --- |
| correct | 22 |
| corrected | 8 |
| deleted | 5 |
| unresolved | 11 |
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
and no creator registers it again. `unresolved` means neither, and splits into two groups: a real
registration defect where the path misses an object that demonstrably exists, and a row where no
working object could be located at all.

## Where the counts differ from the ticket

#163's Further Notes state 28 correct, 6 corrected, 5 deleted and 7 unresolved. The audit reaches
22 / 8 / 5 / 11, and the difference is not a change of standard:

- Six rows the ticket counted as `correct` are **real defects**, not confirmed rows: the loader path
  reaches a child, a grouping transform or a decoration sprite while the working component stays on
  the parent or in another scene. They are group A below, and each carries the repair it needs.
- Two rows the ticket counted as `unresolved` were repaired by the merged switch-flag-binding root, not
  by this batch: `trap-glassSwitchBulb` and `trap-lever` now load the object that carries the component
  they need. They are `corrected` here, and the table attributes the change to that root.
- That leaves 11 unresolved and 8 corrected, and the per-row verdicts are unchanged in meaning.

The six group A rows are follow-up work for their own ticket: this batch records the defect and the
repair, and does not change the registration.

## Corrected (8)

| id | registration the audit examined | what changed |
| --- | --- | --- |
| `interactable-fervourUpgrade` | `D02Z02S10_LOGIC` / `LOGIC/INTERACTABLES/{0}` | Name-based donor (`ACT_BAPTISMAL_FONT`) replaces the index; `FervourUpgradeModifier` derives its own save flag from the edit id. Delivered by #164. |
| `interactable-healthUpgrade` | `D01Z05S21_LOGIC` / `CHARACTERS/NPCs/{0}` — an empty container | Name-based donor (`D01Z05S22_LOGIC` / `CHARACTERS/NPCs/DaggerLady`) replaces it; `HealthUpgradeModifier` drives the pickup. Delivered by #164. |
| `interactable-prieDieu` | `D01Z04S03_LOGIC` / `LOGIC/INTERACTABLES/{0}/{0}` | Name-based donor (`ACT_PrieDieu`) replaces the indexed path that reached `Interactable Animation_level1`. Delivered by #164. |
| `trap-foldedLadder` | `D20Z02S04_LOGIC` / `LOGIC/INTERACTABLES/{0}` | The Sea Cave `ACT_Ladder` root plus `FoldedLadderModifier`, which unfolds the ladder from a named flag and derives its persistent id from the edit id. Delivered by #167. |
| `trap-poisonMist` | `D01Z05S08_LOGIC` / `TRAPS/PoisonAreaEffect/{0}` | Same scene and path, now paired with `PoisonAreaEffectModifier`, which adds the trigger collider and the `PoisonAreaEffect` script at the vanilla 28-damage values. Delivered by #166. |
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

## Unresolved, group A — the path misses the object the id names (6)

These six are real registration defects: a working object exists in the same scene, but the loader path
reaches a child, a grouping transform or a decoration sprite, and the component stays on a parent or a
sibling that the clone does not include. Each row names the object the path reaches, the object that
carries the component, and the repair. None of the six was changed by this batch.

### `trap-guillotine`

- **Loader:** `D05Z02S11_LOGIC` / `TRAPS/{0}/{0}`.
- **Reaches:** `TRAPS/TRAP_Guillotine/Head` — `PolygonCollider2D`, `SimpleDamageArea`,
  `AreaAttackDummyEntity`, `AttackArea`, and two sprite children `HeadGraphic` and `ChainGraphic`. It
  is the static damaging head.
- **Carries the component:** `D05Z02S11_LOGIC`, `TRAPS/TRAP_Guillotine` — `GuillotineTrap`
  (`oscillationTime: 3`, `oscillationAngle: 80`, `MotionAudioFx: event:/SFX/Level/Pendulum`).
- **Repair:** change the path, same scene — `TRAPS/TRAP_Guillotine`.
- **Residual risk:** `GuillotineTrap` swings the transform it sits on, so the placement origin becomes
  the pivot; a placement whose pivot is not at the vanilla hinge swings about the wrong point, and only
  an in-game test shows whether the arc covers the intended lane.

### `trap-censer-cathedral-huge`

- **Loader:** `D04Z02S16_LOGIC` / `TRAPS/{0}/{0}`.
- **Reaches:** `TRAPS/TRAP_GiantCenserPendulum/Head` — the same damaging-head construction, with three
  `VisualFeedback` children and a `ShakeEffect` child.
- **Carries the component:** `D04Z02S16_LOGIC`, `TRAPS/TRAP_GiantCenserPendulum` — `GuillotineTrap`,
  the same pendulum class as the guillotine.
- **Repair:** change the path, same scene — `TRAPS/TRAP_GiantCenserPendulum`.
- **Residual risk:** the same pivot dependency, and the `ShakeEffect` child drives `PlayMakerFSM` shake
  states, so a clone whose visual scale differs from the vanilla giant censer may shake at the wrong
  amplitude.

### `trap-ship`

- **Loader:** `D20Z02S09_LOGIC` / `LOGIC/INTERACTABLES/{3}/{1}`.
- **Reaches:** `LOGIC/INTERACTABLES/GEO_BlockOWD_Moving (128x32)/Body` — a transform with no
  components, grouping `naval-cave-boat`, `naval-cave-boat-afterplayer`, `naval-cave-boat (1)` and a
  `Trails` object of animated sprites.
- **Carries the component:** the parent `LOGIC/INTERACTABLES/GEO_BlockOWD_Moving (128x32)` —
  `StraightMovingPlatform` (`Speed: 2`), `BoxCollider2D` (8 × 1, trigger off), `UniqueId`,
  `NoSafePosition`. Its destination is its own child `BOAT_Destination`, inside the cloned subtree.
- **Repair:** change the path, same scene — `LOGIC/INTERACTABLES/GEO_BlockOWD_Moving (128x32)`.
- **Boat art is not lost:** the platform root's own `SpriteRenderer` has no sprite and
  `m_SortingOrder: -100`, so it draws nothing; the boat graphics are its children and are cloned with
  it.
- **Residual risk:** the clone moves to its own cloned destination at the vanilla offset, so a
  placement that needs a different route has to move that child; only an in-game ride shows whether the
  ferry docks at a reachable height.

### `interactable-meaCulpaAltar`

- **Loader:** `D01Z02S06_DECO` / `MIDDLEGROUND/{0}/Gameplay/altar`.
- **Reaches:** `MIDDLEGROUND/AfterPlayer/Gameplay/altar` — `Transform` and `SpriteRenderer` only. The
  DECO scene contains nothing interaction-capable at all.
- **Carries the component:** `D01Z02S06_LOGIC`, `LOGIC/INTERACTABLES/ACT_MeaCulpaAltar` —
  `CustomInteraction`, `UniqueId`, `PlayMakerFSM`, with its sensor, animator and cutscene children. Its
  own sprite is empty (`m_Sprite: {fileID: 0}`), so the visible altar is the DECO sprite; the two sit at
  the same x in world space.
- **Repair:** change the donor and combine the two same-scene objects with the existing
  `CompositeLoader` — base `SceneLoader("D01Z02S06_LOGIC", "LOGIC/INTERACTABLES/ACT_MeaCulpaAltar")`,
  addition `SceneLoader("D01Z02S06_DECO", "MIDDLEGROUND/{0}/Gameplay/altar")`.
- **Residual risk:** `CompositeLoader` forces the addition's local position to zero, and the vanilla
  pair is about five units apart vertically, so the sprite will sit at the interaction root until a
  placement is checked in game.

### `interactable-teleporter`

- **Loader:** `D01Z02S07_DECO` / `MIDDLEGROUND/{0}/Gameplay/teleport-spritesheet_5`.
- **Reaches:** the teleporter decoration sprite, again with no component beyond `Transform` and
  `SpriteRenderer`.
- **Carries the component:** `D01Z02S07_LOGIC`, `LOGIC/INTERACTABLES/ACT_Teleport` —
  `CustomInteraction`, `UniqueId` and three `PlayMakerFSM`; the large FSM only references objects inside
  its own subtree, so the clone is self-contained.
- **Repair:** change the donor and combine, as with the altar — base
  `SceneLoader("D01Z02S07_LOGIC", "LOGIC/INTERACTABLES/ACT_Teleport")`, addition the current DECO path.
- **Residual risk:** the destination is a separate scene root, `LOGIC/TELEPORT_Mountain`, which is not
  part of the clone; a host scene without that marker leaves the interaction with nowhere to send the
  player, and the same sprite-offset problem applies.

### `interactable-swordHeartAltar`

- **Loader:** `D01Z03S07_LOGIC` / `LOGIC/{0}/{0}`.
- **Reaches:** `LOGIC/INTERACTABLES/ACT_SwordHeart_Statue` — `Transform` and `SpriteRenderer` only.
  The same sprite-only statue exists in eight scenes, and this scene contains no `CustomInteraction` and
  no `PlayMakerFSM` at all, so the statue is a shared prop and never the interactable.
- **Nearest functional object:** `LOGIC/INTERACTABLES/ACT_Collectible` one unit up and right of the
  statue — `CollectibleItem`, `InteractableInvAdd` with `itemType: 5`, `item: HE02`, plus its sensor and
  animator children. `HE` is the game's sword-heart item family, so this is a heart pickup, not an
  altar.
- **Repair:** the id names an altar this scene does not contain. Two readings are possible, and the
  choice is a naming decision rather than a path fix: either the id means the heart pickup — then change
  the donor to `D01Z03S07_LOGIC` / `LOGIC/INTERACTABLES/ACT_Collectible` and accept that it grants
  `HE02` — or it means an altar, which no scene in the export provides, and the id should be handled as
  a sprite (`sprite-*`) or deleted.
- **Residual risk:** the pickup bakes `HE02` and one `UniqueId` into the component, so every placement
  grants the same heart and shares one persistence record; collecting one placement can clear the flag
  for all of them.

## Unresolved, group B — no working object could be located (5)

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

## Correct (22)

The loader reaches the element the id names, and the component that makes it work is inside the subtree
the clone carries.

| id | loader | object reached | what makes it work |
| --- | --- | --- | --- |
| `interactable-atonementStatue` | `D01Z04S17_LOGIC` / `LOGIC/{0}/{0}` | `ACT_Confessor` | `Transform` only; the children `ACT_Confessor_Altar`, `ACT_ConfessorPortal` and `ACT_ConfessorStatue` carry `CustomInteraction` and `PersistentBreakableObject`. |
| `interactable-buyableItemDisplay-1` | `D01BZ02S01_DECO` / `MIDDLEGROUND/AfterPlayer/Props/Shelfs/Shelf01` | `Shelf01` | `SpriteRenderer`; the id names the display prop and the shelf is that prop. |
| `interactable-buyableItemDisplay-2` | `D01BZ02S01_DECO` / `MIDDLEGROUND/AfterPlayer/Props/Shelfs/Shelf02` | `Shelf02` | `SpriteRenderer`, as above. |
| `interactable-buyableItemDisplay-3` | `D01BZ02S01_DECO` / `MIDDLEGROUND/AfterPlayer/Props/Shelfs/Shelf03` | `Shelf03` | `SpriteRenderer`, as above. |
| `interactable-chest-cistern-gold` | `D01Z05S06_LOGIC` / `LOGIC/INTERACTABLES/ACT_Wooden Chest` | `ACT_Wooden Chest` | `Chest`, `InteractableInvAdd`, `UniqueId`, `LayoutElement`; the framework modifier reads the entry's `id` field as an item id. |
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