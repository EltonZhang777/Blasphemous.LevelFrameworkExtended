# Type id migration

A level edit names an Object Creator by its `type` id. One release of this mod changed 258 of those
ids — 252 in the first pass and six more whose spelling already satisfied the pattern but was
corrected in a second — and took five registrations out of the registry, with no alias table, no
compatibility shim and no deprecation window, so a level edit written against an old id stops
placing objects. This page is the lookup needed to repair one.

Every id this page ends at is a **post-rename** id, but the rename came in two passes. If an edit still
names an old id, find that old id in the mapping table and replace it with the id in the right-hand
column; some of those right-hand ids were renamed a second time, so look the result up in
[Corrections after the first rename](#corrections-after-the-first-rename) before writing it. A release
cut from the head commit registers only the ids that second section ends at.

A later batch deleted five further registrations, so the [deleted table](#deleted) lists seven in
total. A level edit naming any of them has no rename to apply; the table names the id to use instead,
or says that there is none.

## First release: the 258 ids changed before this one

The tables in this section cover the previous release: 252 ids in the main mapping and six in the
correction tables, 258 in all. This section is a historical record — the main table landed in commit
`8c26947a7a59147328bd24f6d4c1018abb7aa474` and the correction tables in the `#87` pass. The "head
commit" it mentions is the head at that release, not this repository's current head. The next section
covers the 133 ids changed by the second release and can be read on its own.

## Which release carries the break

The break ships in the first release after `v0.1.0`, which was the last release published before the
naming convention was applied. That release registers the ids listed on this page and no others.

The rename landed as commit `8c26947a7a59147328bd24f6d4c1018abb7aa474`. Every release cut from that
commit or a later one registers the new ids. A release cut before it registers the old ones, so an
edit that works on an older release and breaks on a newer one is this change.

## What you will see when you hit it

Level Framework resolves a `type` id with a case-sensitive lookup, and a miss is not reported where
it happens. Three things can go wrong, and only one of them is loud:

- **An addition with an unknown `type` is skipped in silence.** The level loads, the rest of the
  edit applies, and the object you placed is simply not there. There is no error and no log line, so
  a scene with objects missing is the signature of this cause rather than of a broken install.
- **A modification with an unknown `type` is skipped in silence too.** It is dropped the same way,
  so a platform that should have moved does not.
- **A modification whose target path does not exist is worse.** Level Framework stops applying that
  level edit at that point, so the modifications after it are dropped as well. One stale entry can
  hide several later ones.

The one loud path is the main-menu preload, which reports each type it cannot resolve:

```text
There is no creator to handle {type} objects
```

A reader who sees that line has the diagnosis already: `{type}` is a `type` id that the loaded mod
version does not register. Check the spelling against the table below, including its casing.

## The complete mapping

252 ids were renamed. Replace the left column with the right column, then check that result in the
correction section below — it is the first pass's output, not necessarily the id a current release
registers.

Two rows carry a second change beyond the name. `Golden-Chest` and the deleted `Iron-Chest` both
become chests that actually work, and the framework's chest modifier reads that entry's `id` field as
an **item id**, not an object id. An edit that repairs only the `type` must also supply a valid item
id — one whose prefix is `RB`, `PR`, `RE`, `HE`, `QI` or `CO` — because any other value throws at
load. See [the chest verification record](verification/chest-gold-cistern.md).

| Old id | New id |
| --- | --- |
| `Background-石头背景` | `background-albero-stone` |
| `background-roofts-spritesheet-1` | `background-rooftops-spritesheet-1` |
| `Background-Store` | `background-store` |
| `Bell That can be broken and open some other doors or traps` | `bell-that-can-be-broken-and-open-some-other-doors-or-traps` |
| `Golden-Chest` | `chest-gold-cistern` |
| `Collectible` | `collectible` |
| `Door-aerbeiluo` | `door-aerbeiluo` |
| `Door-aerbeiluo2` | `door-aerbeiluo-2` |
| `Door-地下` | `door-albero-underground` |
| `Door-brotherhood` | `door-brotherhood` |
| `Door-Church` | `door-church` |
| `Door-inner-aerbeiluo` | `door-inner-aerbeiluo` |
| `Door-stone` | `door-stone` |
| `Door-wallhole` | `door-wallhole` |
| `捐钱处` | `interactable-albero-donationBox` |
| `祭坛` | `interactable-albero-meaCulpaAltar` |
| `赎罪雕像` | `interactable-atonementStatue` |
| `加蓝` | `interactable-fervourUpgrade` |
| `Traps-翻转王座` | `interactable-turnedThrone` |
| `ladder-Aenbeieluos2` | `ladder-aenbeieluos-2` |
| `ladder-Aerbeiluos1` | `ladder-aerbeiluos-1` |
| `ladder-Aerbeiluos3` | `ladder-aerbeiluos-3` |
| `ladder-Border` | `ladder-border` |
| `ladder-Border-1` | `ladder-border-1` |
| `ladder-Cemetery` | `ladder-cemetery` |
| `ladder-Cistern` | `ladder-cistern` |
| `ladder-Convent` | `ladder-convent` |
| `ladder-Garden` | `ladder-garden` |
| `ladder-Library` | `ladder-library` |
| `ladder-MercyDreams1` | `ladder-mercyDreams-1` |
| `ladder-MercyDreams2` | `ladder-mercyDreams-2` |
| `ladder-Verdical-Graveryard` | `ladder-verdical-graveryard` |
| `ladder-WasteLand-inside-house` | `ladder-wasteland-inside-house` |
| `Liquid-Mud of TheHolyLand` | `liquid-mud-of-theholyland` |
| `Liquid-Water of Cistern` | `liquid-water-of-cistern` |
| `加血` | `npc-healthUpgrade` |
| `水银哥` | `npc-nacimiento` |
| `boss战帮手` | `npc-viridiana` |
| `platform-Amanecidas1` | `platform-amanecidas-1` |
| `platform-Amanecidas2` | `platform-amanecidas-2` |
| `platform-Amanecidas3` | `platform-amanecidas-3` |
| `platform-Amanecidas4` | `platform-amanecidas-4` |
| `platform-Archcathedral` | `platform-archcathedral` |
| `platform-竞技场1` | `platform-arena` |
| `platform-竞技场1-1` | `platform-arena-1` |
| `platform-Ash Mount` | `platform-ash-mount` |
| `platform-boss-Ending2` | `platform-boss-ending-2` |
| `platform-boss-SisterBridge` | `platform-boss-sisterbridge` |
| `platform-三结` | `platform-cathedral-knotOfThreeWords` |
| `platform-Archcathedral Boss-掘墓大主教` | `platform-cathedral-melquiades` |
| `platform-不知道是啥玩意` | `platform-cathedral-miscFloor` |
| `platform-Cemetery` | `platform-cemetery` |
| `platform-Cemetery2` | `platform-cemetery-2` |
| `platform-Convent` | `platform-convent` |
| `platform-Convent-wooden1` | `platform-convent-wooden-1` |
| `platform-Convent-wooden2` | `platform-convent-wooden-2` |
| `platform-Dawn Room` | `platform-dawn-room` |
| `platform-Dawn Room-1` | `platform-dawn-room-1` |
| `platform-Dreamsea` | `platform-dreamsea` |
| `platform-solid-brotherhood2` | `platform-droppable-brotherhood-2` |
| `platform-solid-Cristern1(附件)` | `platform-droppable-cistern-1` |
| `platform-solid-Cristern1` | `platform-droppable-cristern-1` |
| `platform-droppable-Garden` | `platform-droppable-garden` |
| `platform-droppable-Garden-1` | `platform-droppable-garden-1` |
| `platform-droppable-Garden2` | `platform-droppable-garden-2` |
| `platform-solid-MercyDreams-Boss` | `platform-droppable-mercyDreams-boss` |
| `platform-solid-MercyDreams-Stairs-2` | `platform-droppable-mercyDreams-stairs-2` |
| `platform-solid-Mountain1-Wooden1` | `platform-droppable-mountain-1-wooden-1` |
| `platform-solid-Mountain1-Wooden1-1` | `platform-droppable-mountain-1-wooden-1-1` |
| `platform-droppable-Theborder` | `platform-droppable-theborder` |
| `platform-droppable-Theborder2` | `platform-droppable-theborder-2` |
| `platform-solid-TheHolyLand4` | `platform-droppable-theholyland-4` |
| `platform-droppable-Verdical-Graveryard` | `platform-droppable-verdical-graveryard` |
| `platform-solid-village-woodenfloor` | `platform-droppable-village-woodenfloor` |
| `platform-solid-wasteLand-floor4` | `platform-droppable-wasteland-floor-4` |
| `platform-solid-wasteLand-floor-inside-house` | `platform-droppable-wasteland-floor-inside-house` |
| `platform-solid-wasteLand-floor-inside-house-1` | `platform-droppable-wasteland-floor-inside-house-1` |
| `platform-Ending Boss` | `platform-ending-boss` |
| `platform-Garden` | `platform-garden` |
| `platform-Garden-1` | `platform-garden-1` |
| `platform-Garden-2` | `platform-garden-2` |
| `platform-三结秘舌-横置` | `platform-gnarledTongue-horizontal` |
| `platform-三结秘舌-纵置` | `platform-gnarledTongue-vertical` |
| `platform-Library-stone` | `platform-library-stone` |
| `platform-Library-wooden1` | `platform-library-wooden-1` |
| `platform-Library-wooden2` | `platform-library-wooden-2` |
| `platform-Maze of the sleeper1` | `platform-maze-of-the-sleeper-1` |
| `platform-Maze of the sleeper2` | `platform-maze-of-the-sleeper-2` |
| `platform-Maze of the sleeper3` | `platform-maze-of-the-sleeper-3` |
| `platform-跑酷DLC` | `platform-miriam` |
| `platform-跑酷DLC-1` | `platform-miriam-1` |
| `platform-Mountain-Underground` | `platform-mountain-underground` |
| `platform-Mountain-Underground2` | `platform-mountain-underground-2` |
| `platform-blood-graph` | `platform-mourningHavoc-bloodGraph` |
| `platform-Moveable in TheBorder` | `platform-moveable-in-theborder` |
| `platform-Prison1` | `platform-prison-1` |
| `platform-Prison2` | `platform-prison-2` |
| `platform-Prison3` | `platform-prison-3` |
| `platform-Prison4` | `platform-prison-4` |
| `platform-Prison5` | `platform-prison-5` |
| `platform-Prison5-1` | `platform-prison-5-1` |
| `platform-Prison5-2` | `platform-prison-5-2` |
| `platform-Prison-boss` | `platform-prison-boss` |
| `platform-Rooftop1` | `platform-rooftop-1` |
| `platform-Rooftop2` | `platform-rooftop-2` |
| `platform-Rooftop3` | `platform-rooftop-3` |
| `platform-Rooftop3-2` | `platform-rooftop-3-2` |
| `platform-Rooftop4-up` | `platform-rooftop-4-up` |
| `platform-Rooftop-大电梯` | `platform-rooftops-elevator` |
| `platform-sea-cave1` | `platform-sea-cave-1` |
| `platform-sea-cave2` | `platform-sea-cave-2` |
| `platform-sea-cave3` | `platform-sea-cave-3` |
| `platform-sea-cave4` | `platform-sea-cave-4` |
| `platform-sea-cave5` | `platform-sea-cave-5` |
| `platform-sea-cave-ship1-1` | `platform-sea-cave-ship-1-1` |
| `platform-sea-cave-wooden1` | `platform-sea-cave-wooden-1` |
| `platform-sea-cave-wooden2` | `platform-sea-cave-wooden-2` |
| `platform-solid-Boss Ossary` | `platform-solid-boss-ossary` |
| `platform-solid-brotherhood1` | `platform-solid-brotherhood-1` |
| `platform-solid-brotherhood3` | `platform-solid-brotherhood-3` |
| `platform-solid-brotherhood4` | `platform-solid-brotherhood-4` |
| `platform-solid-brotherhood5` | `platform-solid-brotherhood-5` |
| `platform-solid-brotherhood6` | `platform-solid-brotherhood-6` |
| `platform-solid-Church3-withcarpet` | `platform-solid-church-3-withcarpet` |
| `platform-solid-电梯井` | `platform-solid-cistern-elevatorShaft` |
| `platform-solid-水银提交处` | `platform-solid-cistern-nacimiento` |
| `platform-solid-Cristern2` | `platform-solid-cristern-2` |
| `platform-solid-Jibrael's-Cave` | `platform-solid-jibraels-cave` |
| `platform-solid-MercyDreams-Stairs` | `platform-solid-mercyDreams-stairs` |
| `platform-solid-MercyDreams-Stairs-1` | `platform-solid-mercyDreams-stairs-1` |
| `platform-solid-Mountain1` | `platform-solid-mountain-1` |
| `platform-solid-Santos` | `platform-solid-santos` |
| `platform-solid-Santos-1` | `platform-solid-santos-1` |
| `platform-solid-SewerpuzzleReward` | `platform-solid-sewerpuzzlereward` |
| `platform-solid-Sheng-Rong` | `platform-solid-sheng-rong` |
| `platform-solid-TheHolyLand` | `platform-solid-theholyland` |
| `platform-solid-TheHolyLand2` | `platform-solid-theholyland-2` |
| `platform-solid-TheHolyLand3` | `platform-solid-theholyland-3` |
| `platform-solid-Village` | `platform-solid-village` |
| `platform-solid-wasteLand-floor2` | `platform-solid-wasteland-floor-2` |
| `platform-solid-wasteLand-floor3` | `platform-solid-wasteland-floor-3` |
| `platform-TheBorder` | `platform-theborder` |
| `platform-TheBorder-1` | `platform-theborder-1` |
| `platform-TheBorder2` | `platform-theborder-2` |
| `platform-TheBorder3` | `platform-theborder-3` |
| `platform-Tree1` | `platform-tree-1` |
| `platform-Tree2` | `platform-tree-2` |
| `platform-Tree2-1` | `platform-tree-2-1` |
| `platform-Vertical Graveryard` | `platform-vertical-graveryard` |
| `platform-Vertical Graveryard2` | `platform-vertical-graveryard-2` |
| `platform-Vertical Graveryard3` | `platform-vertical-graveryard-3` |
| `platform-Vertical Graveryard-elevator` | `platform-vertical-graveryard-elevator` |
| `platform-Vertical Graveryard-elevator-1` | `platform-vertical-graveryard-elevator-1` |
| `platform-Vertical Graveryard-elevator-2` | `platform-vertical-graveryard-elevator-2` |
| `platform-Vertical Graveryard-Wodden` | `platform-vertical-graveryard-wodden` |
| `Props-Church1` | `props-church-1` |
| `Props-Church2` | `props-church-2` |
| `Props-Church2-1` | `props-church-2-1` |
| `蜡烛后面的石像` | `props-mercyDreams-candleVirgin` |
| `shelf01` | `shelf-01` |
| `shelf02` | `shelf-02` |
| `shelf03` | `shelf-03` |
| `Shopkeeper` | `shopkeeper` |
| `spikes-Cemetery` | `spikes-cemetery` |
| `spikes-Garden` | `spikes-garden` |
| `spikes-Mountain` | `spikes-mountain` |
| `spikes-Tower` | `spikes-tower` |
| `spikes-Tower-1` | `spikes-tower-1` |
| `Traps-book` | `traps-book` |
| `Traps-香炉` | `traps-censer-cathedral` |
| `Traps-超级无敌巨大香炉` | `traps-censer-cathedral-huge` |
| `Traps-ElectBall` | `traps-electball` |
| `Traps-Ghost` | `traps-ghost` |
| `Traps-Guillotine` | `traps-guillotine` |
| `Traps-ladder` | `traps-ladder` |
| `Traps-ladder OPENER` | `traps-ladder-opener` |
| `Traps-Light in maze` | `traps-light-in-maze` |
| `Traps-Movable Platform` | `traps-movable-platform` |
| `Traps OilPot` | `traps-oilpot` |
| `Traps Poison Mist` | `traps-poison-mist` |
| `Trap Sewage` | `traps-sewage` |
| `Traps-Ship` | `traps-ship` |
| `Traps Spike` | `traps-spike` |
| `Traps 开关-golden` | `traps-switch-convent-golden` |
| `Traps 滑索电梯（黑白）` | `traps-ziplineElevator-convent-monochrome` |
| `Traps 滑索电梯` | `traps-ziplineElevator-prison` |
| `Trunk in the Wasteland` | `trunk-in-the-wasteland` |
| `Turret` | `turret` |
| `Wall-Church1` | `wall-church-1` |
| `Wall-Church2` | `wall-church-2` |
| `Wall-Church3` | `wall-church-3` |
| `WallClimber-Archcathedral` | `wallClimber-archcathedral` |
| `WallClimber-竞技场` | `wallClimber-arena` |
| `WallClimber-Border  ` | `wallClimber-border` |
| `WallClimber-Border2` | `wallClimber-border-2` |
| `WallClimber-Mountain1` | `wallClimber-mountain-1` |
| `WallClimber-Mountain2` | `wallClimber-mountain-2` |
| `WallClimber-Prison` | `wallClimber-prison` |
| `WallClimber-tree` | `wallClimber-tree` |
| `WallClimber-VerticalGraveryard` | `wallClimber-verticalgraveryard` |
| `enemy-EN01` | `enemy-newFlagellant` |
| `enemy-EN02` | `enemy-acolyte` |
| `enemy-EN03` | `enemy-bellCarrier` |
| `enemy-EN04` | `enemy-bellGhost` |
| `enemy-EN05` | `enemy-stoners` |
| `enemy-EN07` | `enemy-ghostKnight` |
| `enemy-EN08` | `enemy-reekLeader` |
| `enemy-EN09` | `enemy-headThrower` |
| `enemy-EN11` | `enemy-rangedWallEnemy` |
| `enemy-EN12` | `enemy-nun` |
| `enemy-EN13` | `enemy-crossCrawler` |
| `enemy-EN14` | `enemy-bishop` |
| `enemy-EN15` | `enemy-menina` |
| `enemy-EN16` | `enemy-shooterProcessioner` |
| `enemy-EN17` | `enemy-rangedBoomerang` |
| `enemy-EN20` | `enemy-roller` |
| `enemy-EN201` | `enemy-axeRoller` |
| `enemy-EN202` | `enemy-homingTurret` |
| `enemy-EN203` | `enemy-drownedCorpse` |
| `enemy-EN21` | `enemy-firethrower` |
| `enemy-EN22` | `enemy-jumper` |
| `enemy-EN23` | `enemy-flyingPortrait` |
| `enemy-EN24` | `enemy-shieldMaiden` |
| `enemy-EN26` | `enemy-viciousDasher` |
| `enemy-EN27` | `enemy-meltedLady` |
| `enemy-EN28` | `enemy-undergroundCaveSwimmer` |
| `enemy-EN29` | `enemy-cowardTrapper` |
| `enemy-EN31` | `enemy-lanceAngel` |
| `enemy-EN32` | `enemy-jarThrower` |
| `enemy-EN33` | `enemy-runner` |
| `enemy-EV01` | `enemy-flagellantVariantB` |
| `enemy-EV02` | `enemy-acolyteVariantB` |
| `enemy-EV03` | `enemy-bellGhostVariantB` |
| `enemy-EV08` | `enemy-mudCrawler` |
| `enemy-EV10` | `enemy-wheelCarrier` |
| `enemy-EV11` | `enemy-fool` |
| `enemy-EV12` | `enemy-sewerCrawler` |
| `enemy-EV13` | `enemy-brassRinger` |
| `enemy-EV14` | `enemy-chimeRinger` |
| `enemy-EV15` | `enemy-wallEnemySnow` |
| `enemy-EV17` | `enemy-patrollingFlyingEnemy` |
| `enemy-EV18` | `enemy-inkLady` |
| `enemy-EV19` | `enemy-lionHead` |
| `enemy-EV20` | `enemy-goldenCorpse` |
| `enemy-EV21` | `enemy-walkingTombKing` |
| `enemy-EV22` | `enemy-rangedBoomerangVar` |
| `enemy-EV23` | `enemy-shooterProcessionerAngel` |
| `enemy-EV24` | `enemy-jumperVariant` |
| `enemy-EV26` | `enemy-isabel` |
| `enemy-EV27` | `enemy-chainedAngel` |
| `enemy-EV29` | `enemy-patrollingFlyingEnemyCannon` |
| `boss-elder-brother` | `boss-warden` |

## Ids that are gone, not renamed

These are not renames, and the two cases are not the same kind of loss: a deleted id has no
replacement, a parked id was withdrawn pending repair.

### Deleted

Seven ids are gone. Only one of them has a framework-provided replacement. The first two were deleted
by the naming passes; the last five by the registration-repair batch (#163), whose
[audit page](registration-audit.md) carries the per-row evidence.

| Deleted id | Use instead | Why |
| --- | --- | --- |
| `Iron-Chest` | `chest-iron` | The mod loaded the same scene and path as the framework id with a no-op modifier, so the framework chest provides the same object and also works as one. |
| `platform-Blood` | nothing | Its name borrows the blood platform's, but it loaded a Floor collider from another scene and had no consumer: the blood platform this mod's graph uses is the framework's `platform-blood`, whose scene, path and modifier are the correct definition. There is no replacement, because the mod's entry was the wrong object under a misleading name. |
| `collectible` | `item-ground` | The framework already registers `item-ground` with an explicit `ACT_Collectible` loader and `GroundItemModifier`; this entry advertised the same capability under a second id and a placeholder path. |
| `sprite-albero-stone` | nothing | The path re-cloned `MIDDLEGROUND/AfterPlayer/Props/Shelfs`, an element the shop scene already places as part of its own decoration, so the creator added a duplicate of what the scene contains rather than a distinct object. |
| `enemy-EN10` | `enemy-headThrower` | The arguments resolve to the same spawner as the live entry — same scene, path and lift — so two registrations described one spawner and the registry would drop one silently. |
| `enemy-EN18` | `enemy-reekLeader` | The same case as `enemy-EN10`, against `enemy-reekLeader`. |
| `enemy-EV05` | `enemy-headThrower` | The source spawner is the exploding variant of the same `HeadThrower` entity and the registration named it `HeadThrower` at the same lift, so no distinct enemy identity was proven. |

### Parked

No registration is parked in this release. The three ids this page used to list as parked —
`enemy-EN10`, `enemy-EN18` and `enemy-EV05` — went with the deletions above instead of being
re-enabled: the first two duplicated live spawners exactly and the third was the exploding variant of
one of them at the same lift. A level edit that names one of the three should use the live id in the
table above.

## What did not change

The four level edits shipped with the mod use eight ids, and all eight are preserved by this change:

`bell-face`, `ladder-brotherhood`, `ladder-jondo`, `platform-droppable-brotherhood`,
`platform-droppable-library`, `platform-wood`, `spikes-brotherhood` and `spikes-jondo`.

Installing the update therefore does not break the mod's own content, and `platform-wood` is
provided by the framework rather than by this mod.

## Corrections after the first rename

The first rename brought every id to the published pattern, but the pattern is a regular expression
and the convention is prose, so a second pass corrected **46 ids**. Like the first, it has no alias
table and no deprecation window: a level edit written against one of the ids in the left column below
stops placing that object. No id was deleted in this pass, and the four level edits shipped with the
mod name none of the 46, so installing this update does not break the mod's own content.

The left column is the **post-`#87`** id — the right column of the table above. An edit that still
carries a pre-`#87` id needs that table first, then this one.

Six rows are the exception: `ladder-prisonwall`, `platform-solid-aerbeiluo`,
`platform-solid-village-cavestone`, `platform-solid-wasteLand-floor`,
`platform-solid-wasteLand-floor-1` and `platform-solid-wasteLand-trunkfloor` already satisfied the
pattern before the first pass, so they have no row in the table above and an edit carrying one of
them starts here.

### Glued multi-word segments

A segment that is several words now uses camelCase, as the convention requires.

| Old id | New id |
| --- | --- |
| `platform-solid-theholyland` | `platform-solid-theHolyLand` |
| `platform-solid-theholyland-2` | `platform-solid-theHolyLand-2` |
| `platform-solid-theholyland-3` | `platform-solid-theHolyLand-3` |
| `platform-droppable-theholyland-4` | `platform-droppable-theHolyLand-4` |
| `liquid-mud-of-theholyland` | `liquid-mud-of-theHolyLand` |
| `platform-theborder` | `platform-theBorder` |
| `platform-theborder-1` | `platform-theBorder-1` |
| `platform-theborder-2` | `platform-theBorder-2` |
| `platform-theborder-3` | `platform-theBorder-3` |
| `platform-moveable-in-theborder` | `platform-moveable-in-theBorder` |
| `platform-droppable-theborder` | `platform-droppable-theBorder` |
| `platform-droppable-theborder-2` | `platform-droppable-theBorder-2` |
| `platform-boss-sisterbridge` | `platform-boss-sisterBridge` |
| `platform-solid-sewerpuzzlereward` | `platform-solid-sewerPuzzleReward` |
| `platform-solid-church-3-withcarpet` | `platform-solid-church-3-withCarpet` |
| `wallClimber-verticalgraveryard` | `wallClimber-verticalGraveyard` |
| `traps-oilpot` | `traps-oilPot` |
| `traps-electball` | `traps-electBall` |
| `ladder-prisonwall` | `ladder-prisonWall` |
| `platform-solid-wasteLand-trunkfloor` | `platform-solid-wasteland-trunkFloor` |
| `door-wallhole` | `door-wallHole` |
| `platform-droppable-village-woodenfloor` | `platform-droppable-village-woodenFloor` |

### Corrected spellings

`graveryard` is a misspelling of `graveyard` that predates the first rename; every id that carried it
is corrected here, together with `verdical` (`vertical`) and `wodden` (`wooden`) in the same family.

| Old id | New id |
| --- | --- |
| `ladder-verdical-graveryard` | `ladder-vertical-graveyard` |
| `platform-vertical-graveryard` | `platform-vertical-graveyard` |
| `platform-vertical-graveryard-2` | `platform-vertical-graveyard-2` |
| `platform-vertical-graveryard-3` | `platform-vertical-graveyard-3` |
| `platform-vertical-graveryard-elevator` | `platform-vertical-graveyard-elevator` |
| `platform-vertical-graveryard-elevator-1` | `platform-vertical-graveyard-elevator-1` |
| `platform-vertical-graveryard-elevator-2` | `platform-vertical-graveyard-elevator-2` |
| `platform-vertical-graveryard-wodden` | `platform-vertical-graveyard-wooden` |
| `platform-droppable-verdical-graveryard` | `platform-droppable-vertical-graveyard` |

### One place, one spelling

The region token is the one the convention page publishes: `cistern`, `albero` and `wasteland`.

| Old id | New id |
| --- | --- |
| `platform-droppable-cristern-1` | `platform-droppable-cistern-2` |
| `platform-solid-cristern-2` | `platform-solid-cistern-2` |
| `platform-solid-aerbeiluo` | `platform-solid-albero` |
| `door-aerbeiluo` | `door-albero` |
| `door-aerbeiluo-2` | `door-albero-2` |
| `door-inner-aerbeiluo` | `door-inner-albero` |
| `ladder-aerbeiluos-1` | `ladder-albero-1` |
| `ladder-aenbeieluos-2` | `ladder-albero-2` |
| `ladder-aerbeiluos-3` | `ladder-albero-3` |
| `platform-solid-wasteLand-floor` | `platform-solid-wasteland-floor` |
| `platform-solid-wasteLand-floor-1` | `platform-solid-wasteland-floor-1` |

`platform-droppable-cristern-1` becomes `-cistern-2` rather than `-cistern-1` because
`platform-droppable-cistern-1` was already registered for a different object; ADR 0001 keeps an
existing suffix and gives the later distinct configuration the next number.

### Family and word corrections

| Old id | New id | Why |
| --- | --- | --- |
| `npc-healthUpgrade` | `interactable-healthUpgrade` | Both permanent-upgrade pickups are interaction points, not scripted characters. |
| `platform-solid-boss-ossary` | `platform-solid-boss-ossuary` | `ossary` is a misspelling; the sibling `platform-solid-ossuary` keeps its name. |
| `platform-solid-village-cavestone` | `platform-solid-village-caveStone` | `cave` + `stone` are two words, so the segment is camelCase. |
| `enemy-firethrower` | `enemy-fireThrower` | `fire` + `thrower`, matching the `enemy-headThrower`/`enemy-jarThrower` siblings. |

### Ordinals this pass did not renumber

Two droppable ids carry an ordinal inherited from the family they were moved out of, and this pass
kept it: `platform-droppable-brotherhood-2` (its `-1` is `platform-solid-brotherhood-1`) and
`platform-droppable-theHolyLand-4` (its `-1`…`-3` are the `solid` platforms). ADR 0001 forbids
recalculating an existing duplicate suffix, so the numbers stay out of sequence by design. A family
renamed again would keep them too.

## Second release: the 133-id rename

This release changes **133 ids** and deletes **2**, with no compatibility alias, no compatibility shim
and no deprecation window. There is no save migration either: there is no evidence the game persists a
type string. A level edit written against one of the old ids below stops placing or modifying that
object, and repairing it means replacing the left column with the right column.

This section is self-contained: the tables below cover all 133 ids this release changes. The first
section's 252-row table — 258 ids including its six correction-only rows — covers the previous
release; do not look there for a row that only exists here. If an edit still carries a pre-`#87` id,
use the first section's table first and this one second, because some ids that section published are
renamed again below.

The first section's correction tables had just published `platform-droppable-theBorder`,
`platform-droppable-theBorder-2`, `platform-moveable-in-theBorder`,
`platform-droppable-theHolyLand-4` and `wallClimber-verticalGraveyard`; this release re-bases them on
the region token of the family's first registration — `duskMountains`, `duskMountains`,
`duskMountains`, `holyLine` and `peaks` respectively. Five further renames drop a region segment that
section had published:
`trunk-in-the-wasteland` → `trap-trunk`, `traps-ziplineElevator-prison` → `trap-ziplineElevator`,
`traps-ziplineElevator-convent-monochrome` → `trap-ziplineElevator-monochrome`,
`interactable-albero-donationBox` → `interactable-donationBox` and
`interactable-albero-meaCulpaAltar` → `interactable-meaCulpaAltar`. One more replaces a region token:
`door-brotherhood` → `door-holyLine`, because a door is named after the room it stands in.

### `platform` — 64 ids

| Old id | New id |
| --- | --- |
| `platform-cemetery` | `platform-canvases` |
| `platform-cemetery-2` | `platform-canvases-2` |
| `platform-archcathedral` | `platform-cathedral` |
| `platform-dawn-room` | `platform-dawning` |
| `platform-dawn-room-1` | `platform-dawning-1` |
| `platform-droppable-village-woodenFloor` | `platform-droppable-albero-woodenFloor` |
| `platform-droppable-theBorder` | `platform-droppable-duskMountains` |
| `platform-droppable-theBorder-2` | `platform-droppable-duskMountains-2` |
| `platform-droppable-theHolyLand-4` | `platform-droppable-holyLine-4` |
| `platform-droppable-mountain-1-wooden-1` | `platform-droppable-oliveWither-wooden-1` |
| `platform-droppable-mountain-1-wooden-1-1` | `platform-droppable-oliveWither-wooden-2` |
| `platform-droppable-garden` | `platform-droppable-patio` |
| `platform-droppable-garden-1` | `platform-droppable-patio-1` |
| `platform-droppable-garden-2` | `platform-droppable-patio-2` |
| `platform-droppable-vertical-graveyard` | `platform-droppable-peaks` |
| `platform-theBorder` | `platform-duskMountains` |
| `platform-theBorder-1` | `platform-duskMountains-1` |
| `platform-theBorder-2` | `platform-duskMountains-2` |
| `platform-theBorder-3` | `platform-duskMountains-3` |
| `platform-tree-1` | `platform-ferrousTree-1` |
| `platform-tree-2` | `platform-ferrousTree-2` |
| `platform-tree-2-1` | `platform-ferrousTree-3` |
| `platform-descent` | `platform-grievanceAscends` |
| `platform-descent-1` | `platform-grievanceAscends-1` |
| `platform-sea-cave-1` | `platform-mourningHavoc-1` |
| `platform-sea-cave-2` | `platform-mourningHavoc-2` |
| `platform-sea-cave-3` | `platform-mourningHavoc-3` |
| `platform-sea-cave-4` | `platform-mourningHavoc-4` |
| `platform-sea-cave-5` | `platform-mourningHavoc-5` |
| `platform-sea-cave-ship-1-1` | `platform-mourningHavoc-ship-2` |
| `platform-sea-cave-wooden` | `platform-mourningHavoc-wooden` |
| `platform-sea-cave-wooden-1` | `platform-mourningHavoc-wooden-1` |
| `platform-sea-cave-wooden-2` | `platform-mourningHavoc-wooden-2` |
| `platform-moveable-in-theBorder` | `platform-moveable-duskMountains` |
| `platform-ash-mount` | `platform-oliveWither-ashMount` |
| `platform-ice-cave` | `platform-oliveWither-iceCave` |
| `platform-mountain-underground` | `platform-oliveWither-underground` |
| `platform-mountain-underground-2` | `platform-oliveWither-underground-2` |
| `platform-garden` | `platform-patio` |
| `platform-garden-1` | `platform-patio-1` |
| `platform-garden-2` | `platform-patio-2` |
| `platform-vertical-graveyard` | `platform-peaks` |
| `platform-vertical-graveyard-2` | `platform-peaks-2` |
| `platform-vertical-graveyard-3` | `platform-peaks-3` |
| `platform-vertical-graveyard-elevator` | `platform-peaks-elevator` |
| `platform-vertical-graveyard-elevator-1` | `platform-peaks-elevator-1` |
| `platform-vertical-graveyard-elevator-2` | `platform-peaks-elevator-2` |
| `platform-vertical-graveyard-wooden` | `platform-peaks-wooden` |
| `platform-rooftop-1` | `platform-rooftops-1` |
| `platform-rooftop-2` | `platform-rooftops-2` |
| `platform-rooftop-3` | `platform-rooftops-3` |
| `platform-rooftop-3-2` | `platform-rooftops-4` |
| `platform-rooftop-4-up` | `platform-rooftops-4-up` |
| `platform-maze-of-the-sleeper-1` | `platform-saltEchoes-1` |
| `platform-maze-of-the-sleeper-2` | `platform-saltEchoes-2` |
| `platform-maze-of-the-sleeper-3` | `platform-saltEchoes-3` |
| `platform-solid-village` | `platform-solid-albero-1` |
| `platform-solid-village-caveStone` | `platform-solid-albero-caveStone` |
| `platform-solid-church-3-withCarpet` | `platform-solid-albero-withCarpet-3` |
| `platform-solid-theHolyLand` | `platform-solid-holyLine` |
| `platform-solid-theHolyLand-2` | `platform-solid-holyLine-2` |
| `platform-solid-theHolyLand-3` | `platform-solid-holyLine-3` |
| `platform-solid-jibraels-cave` | `platform-solid-holyLine-jibraelsCave` |
| `platform-solid-mountain-1` | `platform-solid-oliveWither-1` |

### `trap` — 25 ids

Every row below is a rename. The ten glass-cover and lever ids added after this release —
`trap-glassSwitchBulb-actionable`, `trap-lever-multiple`, `trap-lever-top`, `trap-lever-top-elevator`,
`trap-lever-top-2`, `trap-lever-bottom`, `trap-lever-bottom-elevator`, `trap-lever-down`,
`trap-lever-up` and `trap-switch-convent-golden-multiple` — are **new registrations, not renames**: no
earlier release registered them, so there is no retired spelling to map and a reader should not look
for one. The three preserved trap ids below keep their rows: `bell-that-can-be-broken-and-open-some-other-doors-or-traps`
is still `trap-glassSwitchBulb`, `traps-ladder-opener` is still `trap-lever`, and
`traps-switch-convent-golden` is still `trap-switch-convent-golden`.

| Old id | New id |
| --- | --- |
| `bell-face` | `trap-bell-face` |
| `bell-face-1` | `trap-bell-iron` |
| `traps-book` | `trap-book` |
| `traps-censer-cathedral` | `trap-censer-cathedral` |
| `traps-censer-cathedral-huge` | `trap-censer-cathedral-huge` |
| `traps-electBall` | `trap-electricBall` |
| `traps-ladder` | `trap-foldedLadder` |
| `traps-ghost` | `trap-ghost` |
| `bell-that-can-be-broken-and-open-some-other-doors-or-traps` | `trap-glassSwitchBulb` |
| `traps-guillotine` | `trap-guillotine` |
| `traps-light-in-maze` | `trap-lantern-saltEchoes` |
| `traps-ladder-opener` | `trap-lever` |
| `traps-movable-platform` | `trap-movable-platform` |
| `liquid-mud-of-theHolyLand` | `trap-mud-holyLine` |
| `traps-oilPot` | `trap-oilPot` |
| `traps-poison-mist` | `trap-poisonMist` |
| `traps-sewage` | `trap-sewage` |
| `traps-ship` | `trap-ship` |
| `traps-spike` | `trap-spear` |
| `traps-switch-convent-golden` | `trap-switch-convent-golden` |
| `trunk-in-the-wasteland` | `trap-trunk` |
| `turret` | `trap-turret` |
| `liquid-water-of-cistern` | `trap-water-cistern` |
| `traps-ziplineElevator-prison` | `trap-ziplineElevator` |
| `traps-ziplineElevator-convent-monochrome` | `trap-ziplineElevator-monochrome` |

### `sprite` — 10 ids

| Old id | New id |
| --- | --- |
| `props-church-2` | `sprite-albero-arch` |
| `props-church-2-1` | `sprite-albero-halfArch` |
| `props-church-1` | `sprite-albero-pillar` |
| `background-albero-stone` | `sprite-albero-stone` |
| `wall-church-1` | `sprite-albero-wall-1` |
| `wall-church-2` | `sprite-albero-wall-2` |
| `wall-church-3` | `sprite-albero-wall-3` |
| `props-mercyDreams-candleVirgin` | `sprite-mercyDreams-candleVirgin` |
| `background-rooftops-spritesheet-1` | `sprite-rooftops-1` |
| `background-store` | `sprite-shopBackground` |

### `climbableWall` — 9 ids

| Old id | New id |
| --- | --- |
| `wallClimber-arena` | `climbableWall-arena` |
| `wallClimber-archcathedral` | `climbableWall-cathedral` |
| `wallClimber-tree` | `climbableWall-dawning` |
| `wallClimber-border` | `climbableWall-duskMountains` |
| `wallClimber-border-2` | `climbableWall-duskMountains-2` |
| `wallClimber-mountain-1` | `climbableWall-oliveWither-1` |
| `wallClimber-mountain-2` | `climbableWall-oliveWither-2` |
| `wallClimber-verticalGraveyard` | `climbableWall-peaks` |
| `wallClimber-prison` | `climbableWall-prison` |

### `interactable` — 9 ids

| Old id | New id |
| --- | --- |
| `shelf-01` | `interactable-buyableItemDisplay-1` |
| `shelf-02` | `interactable-buyableItemDisplay-2` |
| `shelf-03` | `interactable-buyableItemDisplay-3` |
| `chest-gold-cistern` | `interactable-chest-cistern-gold` |
| `interactable-albero-donationBox` | `interactable-donationBox` |
| `interactable-albero-meaCulpaAltar` | `interactable-meaCulpaAltar` |
| `predieu` | `interactable-prieDieu` |
| `teleport-1` | `interactable-swordHeartAltar` |
| `teleport` | `interactable-teleporter` |

### `ladder` — 8 ids

| Old id | New id |
| --- | --- |
| `ladder-cemetery` | `ladder-canvases` |
| `ladder-border` | `ladder-duskMountains` |
| `ladder-border-1` | `ladder-duskMountains-1` |
| `ladder-sea-cave` | `ladder-mourningHavoc` |
| `ladder-garden` | `ladder-patio` |
| `ladder-vertical-graveyard` | `ladder-peaks` |
| `ladder-prisonWall` | `ladder-prison-1` |
| `ladder-maze` | `ladder-saltEchoes` |

### `door` — 4 ids

| Old id | New id |
| --- | --- |
| `door-church` | `door-albero-church` |
| `door-stone` | `door-albero-stone` |
| `door-wallHole` | `door-albero-wallHole` |
| `door-brotherhood` | `door-holyLine` |

### `spikes` — 3 ids

| Old id | New id |
| --- | --- |
| `spikes-tower-1` | `spikes-arena` |
| `spikes-mountain` | `spikes-oliveWither` |
| `spikes-garden` | `spikes-patio-1` |

### `npc` — 1 id

| Old id | New id |
| --- | --- |
| `shopkeeper` | `npc-candelaria` |

### The ids deleted by the naming passes

| Deleted id | Why |
| --- | --- |
| `spikes-cemetery` | It shared the loader scene `D05Z02S01_DECO` and the path `MIDDLEGROUND/AfterPlayer/Gameplay/Spikes/{0}` with `spikes-canvases`, but it passed the untuned `SpikeModifier()` — hitbox 1.8 × 0.8 — where the survivor carries `SpikeModifier(new Vector2(3f, 0.8f))`, hitbox 3.0 × 0.8. It was reinstated under a new id and then withdrawn; see *Considered and withdrawn* below. |
| `spikes-tower` | Byte-for-byte the same creator as `spikes-rooftops`: same scene loader `D06Z01S04_DECO`, same path, same `SpikeModifier()`, differing only in the id. |

Nothing else was deleted by the naming passes. The five ids the registration-repair batch removed are
in the [deleted table](#deleted) above.

**Considered and withdrawn.** `#125` registered `spikes-cemetery`'s narrower hitbox again as
`spikes-canvases-2`, on the argument that two hitbox widths of one object are two creators — the shape
the `spikes` family uses elsewhere (`spikes-jondo-tiny` 0.9, `spikes-patio` 2.6, `spikes-jondo-long`
4.0). An in-game test placed both creators in the same room and confirmed that they instantiate the
same prefab, so the author withdrew the second registration before any release carried it: one object
does not need two ids. `spikes-canvases` is the creator to use, and an edit written against
`spikes-cemetery` should accept its 3.0-wide hitbox.

### The 70 display names

Seventy registrations pass a display name to their modifier, and every one of the 70 now passes the
same string as its own id. A level edit names a creator by its `type`; a display name is not part of
the level-edit format, so there is nothing for an editor to act on here. The change is visible only in
`LevelFrameworkExtended.cs`, where `new LevelObject("x", …, new NoModifier("x"))` now shows the same
string twice. The 70 are the registrations whose modifier takes a name (`NoModifier`,
`CenteredColliderModifier`, `StaticMovingPlatformModifier`); modifiers that derive a name from the
placed instance are untouched.

The registry holds 286 ids after this release, and the family table on the convention page describes
the result.

The registry holds **312** ids once the registration-repair batch (#163) closes, which ran last: it
deleted `collectible` and `sprite-albero-stone` and kept every other id, while the switch-flag-binding
root added ten ids and the lostdreams root added nineteen before the batch closed — one of those
nineteen, `platform-droppable-wasteland-rock`, the in-game review then dropped because it loads the same
`churches-field-spritesheet-improved_0` sub-sprite as `platform-solid-wasteland-floor`. The
[registration audit](registration-audit.md) records what the batch found, row by row, including the five
registrations the audit could not confirm.


### Renamed after this release

`platform-mourningHavoc-bloodGraph` is `platform-blood-groupRegister` after this release. It is the blood-platform graph creator — the
registration that pairs `BloodPlatformGraphTemplate` with `BloodPlatformGraphModifier`. The old spelling
is also the prefix of the three messages that creator writes to the log, so a console log captured before
the rename shows the old id; the messages themselves now say the new one. The first table above keeps the
row that produced the old name, because that row records what the first pass did.

`enemy-chimeRinger` is `enemy-cauldronNun` after this release. It is the EV14 Cauldron Nun registration,
whose donor `D02Z03S02_LOGIC` / `CHARACTERS/ENEMIES/SPAWN` serializes `CauldronNun.prefab` (`EntityName:
NOVICE_OF_THE_CHARRED_VISAGE`), not the Chime Ringer. The first pass gave it the id
`enemy-chimeRinger`, taken from the `"Chime Ringer"` display label its donor row already carried; that
name was a misnomer for this EV14 object. The first table above keeps its historical row
`enemy-EV14` -> `enemy-chimeRinger`, because that row records what the first pass did. Ticket #219
corrects the public type id to `enemy-cauldronNun` and the display label to `"Cauldron Nun"`, leaving
the donor, lift and behavior unchanged. `enemy-EV13` -> `enemy-brassRinger` is unchanged, and
`enemy-brassRinger` remains the sole registered id for the authentic ChimeRinger prefab, EV13
`BRASS_RINGER`. There is no runtime alias or compatibility shim for `enemy-chimeRinger`: an edit that
still names it places nothing and must be rewritten to `enemy-cauldronNun`. The durable evidence is in
[the #219 implementation record](implementation-records/issue-219-cauldron-nun-identity.md).

## Related

- The convention itself, the family and region vocabulary, and the current registry:
  [level-object-type-ids.md](level-object-type-ids.md)
- The row-by-row audit of every registration this batch settled, and the ones it could not:
  [registration-audit.md](registration-audit.md)
- The decision and its trade-offs:
  [ADR 0007](adr/0007-object-creator-id-convention.md), which supersedes
  [ADR 0006](adr/0006-object-creator-type-id-naming.md) on the family vocabulary
