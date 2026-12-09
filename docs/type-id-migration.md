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

These are not renames, and the two cases are not the same kind of loss.

### Deleted

Both ids are gone. Only one of them has a framework-provided replacement.

| Deleted id | Use instead | Why |
| --- | --- | --- |
| `Iron-Chest` | `chest-iron` | The mod loaded the same scene and path as the framework id with a no-op modifier, so the framework chest provides the same object and also works as one. |
| `platform-Blood` | nothing | Its name borrows the blood platform's, but it loaded a Floor collider from another scene and had no consumer: the blood platform this mod's graph uses is the framework's `platform-blood`, whose scene, path and modifier are the correct definition. There is no replacement, because the mod's entry was the wrong object under a misleading name. |

### Parked

These three registrations are commented out in this release. They have no replacement, and they are
expected to return once their scene and path are corrected, so treat them as unavailable for now
rather than as permanently removed.

| Parked id | In-game entity | Why |
| --- | --- | --- |
| `enemy-EN10` | `HeadThrower` | The same entity as `enemy-headThrower`, with the same source scene, path and lift, so the two registrations were interchangeable. |
| `enemy-EN18` | `ReekLeader` | The same entity as `enemy-reekLeader`, with the same source scene, path and lift. |
| `enemy-EV05` | `HeadThrower` | The same entity as `enemy-headThrower`, cloned from a different source room. |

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

## Related

- The convention itself, the family and region vocabulary, and the current registry:
  [level-object-type-ids.md](level-object-type-ids.md)
- The decision and its trade-offs:
  [ADR 0006](adr/0006-object-creator-type-id-naming.md)
