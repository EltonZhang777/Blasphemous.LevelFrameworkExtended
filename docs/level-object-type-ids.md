# Object Creator type ids

This page states the naming convention for the `type` ids registered by this mod, and records the
registry as it stands at the commit this page was written against. The convention is a community
guideline, not an enforced grammar: the opt-in audit reports naming deviations, while separate
ungated normal-run checks cover the shipped climbable-wall associations and the audit's accepted
registration forms.

The registry holds **312 registered creators**, and all 312 satisfy the pattern below. The number is
final for this batch: the registration-repair batch (#163) ran last and deleted the redundant entries,
the LostDreams migration review dropped one duplicate afterwards, and the
[registration audit](registration-audit.md) records what #163 found. The page is a snapshot, not a
permanent record: it describes the registry it has, and it is regenerated when the registry moves.

The decision record is [ADR 0007](adr/0007-object-creator-id-convention.md), which settles the family
and region rules. It supersedes two claims of the earlier family vocabulary and ADR 0006's rejection of
a source-scanning test; ADR 0006's conclusion that conformance is not enforced stands, because the
audit is opt-in and advisory. The behaviour of an individual creator is out of scope here; this page is
about its name.

## The convention

A type id has the shape

```text
<family>-<category(optional)>-<region>-<discriminator(optional)>
```

- `-` separates **functional segments**. It does not separate words.
- A multi-word segment is written in **camelCase**: `meaCulpa`, `mercyDreams`.
- The **family** segment leads and is written in lower case. It names the scene role of the object,
  not its Unity component. The family table below is the spelling authority.
- A **pure-digit segment** is a trailing ordinal only: `platform-droppable-cistern-2`. Digits glued
  onto a word are not allowed; `platform-droppable-cistern2` is not an id.
- An id that needs no region and no discriminator may be a single segment: `empty`.
- Person and character names are allowed as a segment. There is no proper-noun registry; use the
  name the game already uses.
- An existing ordinal is never recalculated. Renaming a sibling does not renumber the survivors; a
  family left with `-2` and no `-1` keeps `-2` (ADR 0001 and rule 7 of ADR 0007).

Expressed as a regular expression, for readers who want to check an id by eye:

```regex
^[a-z][a-zA-Z]*(-([a-z][a-zA-Z]*|[0-9]+))*$
```

This pattern is descriptive. It is not wired into the build, and no test or tool enforces it. The
opt-in advisory audit at [docs/agents/id-audit.md](agents/id-audit.md) (`BFLE_ID_AUDIT=1`) reports ids
that break the convention, but it is not a gate: it does not run in CI and it does not fail a build.
The same file also contains ungated normal-run checks: the nine `climbableWall` registrations must
construct a `WallClimbModifier`, parameterless or configured with its own size and offset, and the
climbable-wall art expectations and accepted registration forms have source-based tests. Those
shipped associations do fail a normal test run when broken; they do not turn the naming convention
itself into a build gate.

### Casing is significant at runtime

Level Framework resolves a type id with an **ordinal, case-sensitive** dictionary
(`LevelRegister.cs:11`, `LevelFramework.cs:24`). A case mismatch does not throw and does not log: the
addition is skipped silently (`LevelFramework.cs:138-142`) and a modification can abandon the
remaining entries of its level edit (`LevelFramework.cs:154-155`). The only loud path is the
main-menu preload, which reports an unknown type at `LevelFramework.cs:232`.

Two consequences follow, and both are recommendations rather than rules:

- Do not register two ids that differ only in casing.
- A `type` of `climbableWall-dawning` resolves. Spelling it `climbablewalldawning` resolves nothing:
  that id does not exist, the addition is skipped without a log line, and the scene loads with the
  object missing.

After the second naming pass, no two of the 312 ids differ only in casing.

### The display name equals the id

A registration may pass a display name to its modifier (`NoModifier`, `CenteredColliderModifier`,
`StaticMovingPlatformModifier`, `LeverModifier`, `GlassSwitchModifier`). Rule 6 of ADR 0007 requires
that name to equal the id the creator is registered under, so a registration reads as the same string
twice:

```csharp
new LevelObject("trap-bell-face", …, new NoModifier("trap-bell-face"))
```

Modifiers that derive a name from the placed instance (`ColliderModifer`, `LadderModifier`,
`LiquidModifier`, `MovingPlatformModifier`) are untouched: their name identifies the placement, not the
creator. A level edit names a creator by its `type`, never by its display name, so a display-name
change is not something an editor has to act on.

## Family vocabulary

The family segment is open. The values below are the ones this mod uses, with the population of each
measured on the registry at this commit; they sum to 312. A new family is allowed when it is genuinely
a new scene role, and it is added to this table when it is introduced.

| Family | Count | Scene role |
| --- | --- | --- |
| `platform` | 133 | A standable surface, solid or droppable |
| `enemy` | 51 | A spawner: one living enemy instantiated from a cloned vanilla spawn point |
| `trap` | 35 | A level-logic hazard, trigger or damaging effect |
| `sprite` | 23 | A decorative object with no collision and no interaction |
| `ladder` | 20 | A climbable surface |
| `interactable` | 14 | A point the player interacts with, granting or changing something |
| `spikes` | 13 | A damaging surface |
| `climbableWall` | 9 | A wall the player climbs |
| `door` | 8 | A passage |
| `npc` | 3 | A scripted character placed as a scene object |
| `empty` | 1 | A reserved literal, not a scene-role family (see below) |
| `boss` | 1 | A boss encounter, spawned with its own fight trigger |
| **total** | **312** | |

**The family table is the spelling authority.** There is no rule deriving a token from grammar, and no
rule that a family token is plural or singular as a class. `trap` is singular; `spikes` stays plural
because the framework already registers `spikes-wasteland`; `props` is no longer a family token. A new
family is added to the table when it is genuinely a new scene role, and the table then records the
spelling.

### Retired family tokens

These tokens no longer lead a registered id. A reader who meets one in an old level edit can find every
old id in the [migration notice](type-id-migration.md).

| Retired token | What it became |
| --- | --- |
| `wall` | folded into `sprite` |
| `props` | folded into `sprite` |
| `background` | folded into `sprite` |
| `bell` | folded into `trap` |
| `shelf` | folded into `interactable` |
| `liquid` | folded into `trap` |
| `teleport` | folded into `interactable` |
| `predieu` | folded into `interactable` |
| `shopkeeper` | folded into `npc` |
| `turret` | folded into `trap` |
| `trunk` | folded into `trap` |
| `chest` | folded into `interactable` |
| `traps` | renamed to `trap` |
| `wallClimber` | renamed to `climbableWall` |
| `collectible` | removed from the registry; Level Framework's `item-ground` provides the same object |

Five families put something into the level and are easy to confuse:

- `enemy` spawns a living enemy from a cloned vanilla spawn point; it does not place a scene object
  of its own, and the enemy is created a frame after the level loads.
- `npc` places a scripted character as a scene object, which the level edit positions directly.
- `interactable` places a point the player interacts with, which grants or changes something rather
  than walking around.
- `spikes` is a damaging surface.
- `trap` is a level-logic hazard or trigger, which may also damage.

The family table, not the object's behaviour, decides which one an id belongs to.

The count is informational. It is not a gate, and nothing fails when it changes.

### `empty` is a contract, not a name

`empty` is the exact type id that means "preserve the original object's name and apply only the base
modifier". It is a behavioural contract recorded in `GLOSSARY.md`, not a scene-role family, and it must
not be renamed. It is listed in the family table only so the counts sum to the registry.

## Region vocabulary

Region tokens follow the game's own map names. The token is a recognisable part of the English region
name, written in camelCase, not a translation of the Chinese name.

Three rules decide the segment:

1. **A region segment names the region of the family's first registration.** The token is the region
   that holds the family's base id and variant stem, and every variant shares it even when its own
   loader is a scene in another region. If the derived token is already taken by another id in the
   same family and stem, the new id takes the next free ordinal rather than reusing the spelling;
   `platform-droppable-cistern-2` is the precedent.
2. **A reusable object carries a region segment; a unique landmark carries a semantic discriminator
   instead.** An object that can be placed in more than one place, or that exists in several variants,
   carries a region. A one-off landmark does not: it names the thing (`platform-gnarledTongue-horizontal`,
   `platform-solid-ossuary`). `enemy`, `boss`, `empty`, `interactable-teleporter` and
   `interactable-prieDieu` are deliberately region-free.
3. **A door is named after the room it stands in, not the room it leads to.** The level edit positions
   the door in that room; a door that leads elsewhere does not take the destination's token.

The table maps a scene prefix to the token of the region that scene belongs to. It is what a reader
uses to derive a new id.

| Scene prefix | Region (English) | Token |
| --- | --- | --- |
| `D01Z01` | The Holy Line | `holyLine` |
| `D01Z02` | Albero | `albero` |
| `D01Z03` | Wasteland of the Buried Churches | `wasteland` |
| `D01Z04` | Mercy Dreams | `mercyDreams` |
| `D01Z05` | Desecrated Cistern | `cistern` |
| `D01Z06` | Petrous | `holyLine` |
| `D02Z01` | Where Olive Trees Wither | `oliveWither` |
| `D02Z02`, `D02Z05` | Graveyard of the Peaks | `peaks` |
| `D02Z03`, `D02Z04` | Convent of Our Lady of the Charred Visage | `convent` |
| `D03Z01` | Mountains of The Endless Dusk | `duskMountains` |
| `D03Z02` | Jondo | `jondo` |
| `D03Z03`, `D03Z04`, `D03Z05` | Grievance Ascends | `grievanceAscends` |
| `D04Z01` | Patio of the Silent Steps | `patio` |
| `D04Z02` | Mother of Mothers | `cathedral` |
| `D04Z03` | Knot of the Three Words | `cathedral` |
| `D04Z04` | All the Tears of the Sea | `miriam` |
| `D05Z01` | Library of the Negated Words | `library` |
| `D05Z02`, `D05Z03`, `D05Z04` | The Sleeping Canvases | `canvases` |
| `D06Z01` | Archcathedral Rooftops | `rooftops` |
| `D07Z01` | Deambulatory of His Holiness | `deambulatory` |
| `D08Z01` | Bridge of the Three Calvaries | `bridge` |
| `D08Z02` | Ferrous Tree | `ferrousTree` |
| `D08Z03` | Hall of the Dawning | `dawning` |
| `D09Z01` | Wall of the Holy Prohibitions | `prison` |
| `D17Z01` | Brotherhood of the Silent Sorrow | `brotherhood` |
| `D20Z01`, `D20Z03` | Echoes of Salt | `saltEchoes` |
| `D20Z02` | Mourning and Havoc | `mourningHavoc` |
| `D21Z01` | (The Stir of Dawn) | `amanecidas` |
| `D19Z01` | (arena) | `arena` |
| `D23Z01` | (Miriam's area) | `miriam` |
| `D24Z01` | (Turned Throne) | `turnedThrone` |
| `D14Z01` | (Dreamsea) | `dreamsea` |

The token list is non-normative, like the family list: it records the tokens in use rather than
closing the vocabulary. Not every token is used by a creator today, and an area with no creator yet
simply has no id carrying its token.

Three pairs deliberately share a token because the smaller place is a room inside the larger one:
`cathedral` covers both Mother of Mothers and Knot of the Three Words, `saltEchoes` covers both
Echoes of Salt and The Resting Place of the Sister, and `convent` covers both the Enclosed Convent
and the Convent of Our Lady of the Charred Visage.

The meta-regions `Suburbs` (`D01`), `Enclosed Convent` (`D02`), `The Bronze Frontier` (`D03`) and
`Low Creeds` (`D05`) group several regions and are never displayed in game, so they get no token. An
id in a scene under one of them uses the token of its own region.

`miriam` for All the Tears of the Sea is a deliberate exception: the region is named after Miriam, and
the mod's other assets in that area already use that name. It is not a translation.

### Back-zone scenes

A scene whose code contains `BZ` is an interior scene the map does not display. It borrows the token
of its parent region, and the room is named by the discriminator segment instead:

| Scene prefix | Parent token | Example id |
| --- | --- | --- |
| `D01BZ02` | `albero` | `sprite-shopBackground` |
| `D01BZ04` | `albero` | `door-albero-church` |
| `D01BZ05` | `albero` | `platform-solid-sewerPuzzleReward` |
| `D01BZ06` | `albero` | `platform-solid-ossuary` |
| `D01BZ07` | `albero` | `platform-solid-santos` |
| `D01BZ09` | `albero` | `door-albero-stone` |
| `D04BZ03` | `cathedral` | `platform-cathedral-miscFloor` |
| `D09BZ01` | `prison` | `platform-prison-1` |
| `D17BZ02` | `brotherhood` | `spikes-brotherhood` |

Every example is a current registration whose own loader names that scene. `D09BZ01` is also named by
`platform-prison-2`, `platform-prison-3` and `climbableWall-prison`.

### Ids with no region segment

An id may omit the region segment entirely when the object is a unique landmark or exists only once
for the whole game. Where a creator belongs to an area the id can name it, and where it does not the
id stays silent rather than inventing a place.

The `enemy` and `boss` families in particular carry **no region segment**, and that is deliberate. A
spawner can be placed in any level, so the scene in its loader is only where the template was cloned
from, not the object's identity; recording it would claim an area the object does not belong to. The
same reasoning leaves `empty`, `interactable-teleporter` and `interactable-prieDieu`
region-free, and gives `platform-gnarledTongue-horizontal` its semantic discriminator instead of a
region.

The same reasoning covers a reusable generic mechanism, which has no home area by construction. The
invisible colliders `platform-solid-invisible` and `platform-droppable-invisible` provide a collider
with no art, and `interactable-doorTeleportAnchor` turns a placed door into a teleport anchor. A region
in those ids would name a place the object does not belong to, so they stay region-free.

## Glass-cover switches and levers

The registry carries thirteen glass-cover and lever ids. Three predate this batch and keep their
spellings; the other ten extend those stems. Each row records the scene and object its loader names,
the lever mode it forces, and the flag family it belongs to.

| id | Source scene | Source object | Lever mode | Flag family |
| --- | --- | --- | --- | --- |
| `trap-glassSwitchBulb` (preserved) | `D01Z04S01_LOGIC` | `LOGIC/INTERACTABLES/ACT_SHOCK_RECEIVER` | — | one-shot glass |
| `trap-glassSwitchBulb-actionable` (new) | `D05Z02S11_LOGIC` | `LOGIC/INTERACTABLES/ACT_SHOCK_RECEIVER` | — | one-shot glass |
| `trap-lever` (preserved) | `D01Z05S02_LOGIC` | `LOGIC/INTERACTABLES/ACT_Lever` | `OneActivation` | one-shot lever |
| `trap-lever-multiple` (new) | `D01Z05S02_LOGIC` | `LOGIC/INTERACTABLES/ACT_Lever` | `MultipleActivation` | multiple-activation lever |
| `trap-lever-top` (new) | `D09Z01S02_LOGIC` | `LOGIC/INTERACTABLES/ACT_LeverTop` | `MultipleActivation` | multiple-activation lever |
| `trap-lever-top-elevator` (new) | `D01Z05S25_LOGIC` | `LOGIC/INTERACTABLES/ACT_LeverTop` | `Elevator` | elevator lever |
| `trap-lever-top-2` (new) | `D09Z01S10_LOGIC` | `LOGIC/INTERACTABLES/ACT_LeverTop2` | `MultipleActivation` | multiple-activation lever |
| `trap-lever-bottom` (new) | `D09Z01S02_LOGIC` | `LOGIC/INTERACTABLES/ACT_LeverBottom` | `MultipleActivation` | multiple-activation lever |
| `trap-lever-bottom-elevator` (new) | `D09Z01S02_LOGIC` | `LOGIC/INTERACTABLES/ACT_LeverBottom` | `Elevator` | elevator lever |
| `trap-lever-down` (new) | `D06Z01S19_LOGIC` | `LOGIC/INTERACTABLES/ACT_BridgeElevator/ACT_LeverDown` | `MultipleActivation` | multiple-activation lever |
| `trap-lever-up` (new) | `D06Z01S01_LOGIC` | `LOGIC/ACT_BridgeElevator/ACT_LeverUp` | `Elevator` | elevator lever |
| `trap-switch-convent-golden` (preserved) | `D02Z03S02_LOGIC` | `LOGIC/INTERACTABLES/ACT_Lever_Golden` | `OneActivation` | one-shot lever |
| `trap-switch-convent-golden-multiple` (new) | `D02Z03S02_LOGIC` | `LOGIC/INTERACTABLES/ACT_Lever_Golden` | `MultipleActivation` | multiple-activation lever |

A placement that declares `flag_changed_on_trigger` must also carry an `ObjectData.id`: the flag
writer's persistent identity is derived from the type, the id and the position, so a placement without
an id gets no identity, no writer and no write, and it does not log either. The id is therefore
required for the property to do anything, and a level edit that omits it fails silently.

`trap-glassSwitchBulb`, `trap-lever` and `trap-switch-convent-golden` are preserved spellings and the
other ten are new registrations, not renames. The new lever ids extend the region-free `trap-lever`
stem **on purpose**, even though rule 2 of ADR 0007 would give a reusable object a region segment: the
stem already exists, and introducing a second spelling for the same reusable object would be worse than
one recorded exception. The same applies to `trap-glassSwitchBulb`: its actionable variant extends the
preserved region-free stem. This is an exception, not a new rule — it grants no region-free stem to any
other trap family, and a later glass-cover or lever object that does not extend one of these stems
takes the region segment rule 2 requires. The `trap-switch-convent-golden` stem carries the `convent`
token, and its `-multiple` variant keeps it.

The **Lever mode** column is what the creator sets, and the id decides the behaviour. `LeverModifier`
assigns `Lever.mode` after the clone is loaded; a placement never inherits the mode of whichever scene
its loader points at. The exported source scenes show the serialised value as well, and the table
follows it where it can: a row whose id promises `MultipleActivation` loads an instance that serialises
that mode (for example `trap-lever-top` loads `D09Z01S02_LOGIC`'s `ACT_LeverTop`, not the elevator
instance of the same name in `D01Z05S25_LOGIC`). `trap-lever-multiple`, `trap-lever-bottom-elevator`
and `trap-switch-convent-golden-multiple` take a mode other than their source's and are forced.
Nothing in the game caches the field at initialisation — `Interactable.Awake`
wires sensors and animation events, `Lever.Start` subscribes to the animator event, and `mode` is read
only by `CanBeConsumed` when the player interacts — so assigning it at placement time is early enough.
The `AddObjects` ordering — `Instantiate`, then the base modifier that activates the clone, then the
creator's own modifier — was read directly from
`.references/Blasphemous.Framework.Levels/LevelFramework.cs`, and the three member behaviours were read
directly from the decompiled `Tools.Level.Interactable` and `Tools.Level.Interactables.Lever` in the
game assembly. Both sources sit outside the reviewed tree, so this paragraph reports what was read
there rather than a fact verified inside this repository.
`LeverVariantTableTests` reads this table and the registry and fails if any of the eleven rows disagrees
on scene, object, mode or flag family.

**Inherited automation.** `trap-lever-top-elevator` loads `D01Z05S25_LOGIC`'s `ACT_LeverTop`, which
serialises `IgnorePersistence = true` and carries two PlayMaker FSMs ("Lever availability depending on
elevator position" and "Lever autocontrol"). The FSMs read that room's elevator flags and call
`SetLeverDownInstantly` or `SetLeverUpInstantly` on the lever at level load; the same scene's
`ACT_LeverBottom` does the same. A clone that keeps them is held down by a room that is not loaded: it
cannot be pulled and writes no flag, and with the persistence suppression in place it has no saved
record either. After the mode is forced, `LeverModifier` therefore clears the inherited suppression
(the protected `PersistentObject.IgnorePersistence` field) and destroys the inherited PlayMaker FSMs on
the clone (the shipped `PlayMaker.dll` declares `PlayMakerFSM` in the global namespace, with no
`HutongGames.PlayMaker` prefix). The vanilla lever animation, sound and animators stay. The `Elevator`
variants keep the mode value the table names; their source room's elevator wiring points outside the
cloned tree and is not reproduced.

The two bridge-elevator rows point at differently shaped paths: `trap-lever-down` loads
`LOGIC/INTERACTABLES/ACT_BridgeElevator/ACT_LeverDown` from `D06Z01S19_LOGIC`, while `trap-lever-up`
loads `LOGIC/ACT_BridgeElevator/ACT_LeverUp` from `D06Z01S01_LOGIC`. The missing `INTERACTABLES`
segment in the second path is the scene's real structure, not a transcription slip: each row was read
back from the scene export of the scene it names, and the two levers were exported from different
scenes, so the same group does not sit under the same parent twice. Neither path uses a positional
child index, and both name the object that carries the `Lever` component rather than the
`ACT_BridgeElevator` group above it.

## Conformance

At this commit, **312 of 312 registered ids satisfy the pattern above.** The count is informational: it
is not a gate, and nothing fails when it changes.

The registry is fed from three places, all through the same `OnRegisterServices` loop, so all three
are governed by this convention:

- 260 ids from the inline creator list in `LevelFrameworkExtended.cs`
- 51 `enemy-*` spawners from `Components/EnemySpawnObjects.cs`
- 1 `boss` id from `Components/ElderBrotherObjects.cs`

The second naming pass deleted two ids and both came from the inline list, so it fell from 236 to 234
while the two component sources did not move. The registry therefore fell from 288 to 286 ids:
236 → 234 inline, with the 51 `enemy` spawners and the 1 `boss` unchanged.

The trap batch then added ten inline ids and deleted none: `trap-glassSwitchBulb-actionable`, the eight
new `trap-lever-*` variants and `trap-switch-convent-golden-multiple`. The inline list moved from 234
to 244 and the registry from 286 to 296, with the two component sources again unchanged.

The LostDreams migration (#145) then added nineteen inline ids — one door teleport anchor, two invisible
colliders, two patio props, ten wasteland field props and four wasteland interior props — while the
registration-repair batch (#163) deleted two inline ids, `collectible` and `sprite-albero-stone`. The
review pass after the in-game run dropped one of the migrated ids, `platform-droppable-wasteland-rock`,
because it loads the same `churches-field-spritesheet-improved_0` sub-sprite as the pre-existing
`platform-solid-wasteland-floor`. The migration therefore leaves eighteen inline ids, the inline list
is 260, the `enemy` and `boss` sources are unchanged, and the registry holds **312** ids. Ticket #169
audited the #163 rows one by one; the [registration audit](registration-audit.md) is that record.

Before the first convention pass (commit `8c26947a7a59147328bd24f6d4c1018abb7aa474`), the inline list
held 238 ids and 41 of them already satisfied the pattern. The other 197 failed for reasons a reader of
the name can see but the pattern alone cannot rank: a glued digit, a capital inside a segment, a space,
a CJK character, or a family token written in capitals. That split describes the registry before the
rename; it is not a claim about the registry now.

## History: renamed, deleted and parked

The first convention pass (commit `8c26947a7a59147328bd24f6d4c1018abb7aa474`) renamed 252 ids, deleted
2 registrations and parked 3 more. The `#87` correction pass renamed 46 more. The second naming pass
(#121, commit `b4f8fb82a35a75aedfac7ea1ea53cc415293101a`) renamed 133 ids and deleted
`spikes-cemetery` and `spikes-tower`. The complete old-to-new mapping is carried by the
[migration notice](type-id-migration.md); this page records only what a reader of the current table
needs.

Level Framework registers a handful of type ids of its own alongside this mod's, so an id that does
not appear among the 312 can still be valid. Those framework ids are outside what this page counts,
and two of them are named below because they are the reason two of this mod's registrations went away.

**Deleted by the first pass.** `Iron-Chest` duplicated the framework's own `chest-iron`, which has the
same scene and loader path. `platform-Blood` is a different case: it loaded a Floor collider from
`D01Z03S05_LOGIC` under a name borrowed from a blood platform, while the blood platform this mod's
graph actually consumes is the framework's `platform-blood` — `BloodPlatformGraphTemplate` loads that
exact scene and path. The mod's entry therefore had no consumer, and its Floor collider was the wrong
behaviour under a misleading name, so it is deleted rather than renamed. Level Framework compares type
ids ordinally, so these two ids never collided: the registry's silent drop applies only to an exact
duplicate id.

**Deleted by the second pass.** `spikes-tower` was byte-for-byte the same creator as `spikes-rooftops`
— same scene loader `D06Z01S04_DECO`, same asset path and same `SpikeModifier()` — so one name of the
pair was dead weight. `spikes-cemetery` shared the loader scene `D05Z02S01_DECO` and the path
`MIDDLEGROUND/AfterPlayer/Gameplay/Spikes/{0}` with `spikes-canvases`, but it passed the untuned
`SpikeModifier()` — hitbox 1.8 × 0.8 — where the survivor passes `SpikeModifier(new Vector2(3f, 0.8f))`,
hitbox 3.0 × 0.8, so the pair differed in hitbox width rather than in name. `#125` registered the
narrower one again as `spikes-canvases-2`; an in-game test then placed both creators in one room and
confirmed they instantiate the same prefab, so the author withdrew the second registration before any
release carried it. One object does not need two ids: `spikes-canvases` is the only creator for that
surface, and a level edit written against `spikes-cemetery` should use it and accept the 3.0-wide
hitbox.

**Deleted by the registration-repair batch.** `collectible` duplicated Level Framework's `item-ground`,
which loads an explicit `ACT_Collectible` under `GroundItemModifier`, while the mod's entry pointed at a
placeholder child path; `sprite-albero-stone` cloned `MIDDLEGROUND/AfterPlayer/Props/Shelfs`, an element
the shop scene already places itself. The same batch deleted the three parked enemy ids below. All five
rows and their evidence are in the [registration audit](registration-audit.md).

**Parked: none.** Three registrations were parked in the previous release — `enemy-EN10`,
`enemy-EN18` and `enemy-EV05`, kept as commented-out lines under those spellings because they had been
parked rather than renamed. The registration-repair batch deleted them instead of re-enabling them: the
first two duplicate the live `enemy-headThrower` and `enemy-reekLeader` down to source scene, path and
height, and the third is the exploding variant of `enemy-headThrower` at the same lift, so no distinct
entity was proven. No registration is parked now.

## History: corrections after the first convention

The `#87` pass corrected ids that satisfy the pattern but not the prose rule. It renamed **46 ids** and
changed nothing else about the registrations. Every id quoted in this section is a historical record of
the `#87` registry; the second naming pass renamed many of them again, and the current ids are in the
family table above and in the [migration notice](type-id-migration.md).

- **Glued multi-word segments restored to camelCase** — 22 ids, the largest group: `theHolyLand`
  (`platform-solid-…`, `-2`, `-3`, `platform-droppable-…-4`, `liquid-mud-of-…`), `theBorder`
  (`platform-theBorder`, `-1`, `-2`, `-3`, `platform-moveable-in-…`, `platform-droppable-…` and
  `platform-droppable-…-2`),
  `sisterBridge`, `sewerPuzzleReward`, `withCarpet`, `verticalGraveyard`, `oilPot`, `electBall`,
  `prisonWall`, `trunkFloor`, `wallHole` and `woodenFloor`.
- **One place, one spelling** — 11 ids. The Cistern ids now say `cistern`: the later of the two
  typo-spelled objects became `platform-droppable-cistern-2`, because `platform-droppable-cistern-1`
  was already registered and ADR 0001 forbids recalculating an existing ordinal. The seven pinyin
  Albero ids now say `albero`, the published region token. The two remaining `wasteLand` ids now say
  `wasteland`.
- **Further spelling corrections** — 9 ids that still carried `graveryard`, `verdical` or `wodden`:
  all ten `graveryard` ids in the registry now say `graveyard` (one of them is counted in the first
  group, because it needed the segmentation fix as well), the two `verdical` ids say `vertical`, and
  `wodden` says `wooden`.
- **Family and word corrections** — 2 ids in the per-item group: `npc-healthUpgrade` became
  `interactable-healthUpgrade`, because the object is a pickup point rather than a scripted character,
  the same role as `interactable-fervourUpgrade`; and `platform-solid-boss-ossary` became
  `platform-solid-boss-ossuary`, matching the preserved `platform-solid-ossuary`.
- **Two-word segments split** — 2 ids the first pass could not ground: `platform-solid-village-caveStone`
  and `enemy-fireThrower`. Both were kept by the naming proposal pending the author's confirmation of
  the intended words, which the correction pass received.

## Recorded follow-up, now done

The `#87` pass recorded seven id families that named a room where the region table publishes the parent
token. The second naming pass (#121) acted on all seven:

| Follow-up family | Old token | Current token |
| --- | --- | --- |
| `theHolyLand` ids, `D01Z01` | `theHolyLand` | `holyLine` |
| `platform-theBorder*`, `D03Z01` | `theBorder` | `duskMountains` |
| `archcathedral` ids, `D04Z02` | `archcathedral` | `cathedral` |
| `platform-rooftop-*`, `D06Z01` | `rooftop` | `rooftops` |
| `platform-sea-cave-*`, `D20Z02` | `sea-cave` | `mourningHavoc` |
| `platform-maze-of-the-sleeper-*`, `D20Z01` | `maze-of-the-sleeper` | `saltEchoes` |
| `platform-vertical-graveyard*`, `D02Z02` | `vertical-graveyard` | `peaks` |

No row remains outstanding, and the complete old-to-new mapping is in the
[migration notice](type-id-migration.md) rather than repeated here.

## Kept deviations

These are deliberate, and a future pass should not treat them as unfinished work.

- The lever `mode` is assigned by the creator from the type id, not read from the source object. The
  registry entry is the single source of that decision; the source scenes happen to serialise the same
  value where the table follows them, but an id whose mode differs from its source is still forced by
  the creator.

- `platform-moveable-duskMountains` keeps `moveable` while `trap-movable-platform` uses `movable`.
  Both are accepted variants of one word and the pre-rename ids used both, so the difference is
  spelling variation rather than one place named twice.
- Ordinals inherited from a family rename stay as they are. `platform-droppable-brotherhood-2` has no
  `-1` of its own (that is `platform-solid-brotherhood-1`), and `platform-droppable-holyLine-4` keeps
  `-4` although its `-1`…`-3` live in the `solid` family. ADR 0001 forbids recalculating an existing
  suffix, so a re-based family may leave its inherited ordinals out of sequence.
- A doubled ordinal is not decoration. `platform-prison-5-1` and `platform-prison-5-2` still carry the
  shape: the earlier `-5` belongs to the name inherited from the loader path, and the trailing `-1`
  or `-2` is ADR 0001's duplicate suffix for a later distinct configuration of the same object. The
  other doubled ordinals this page used to list were rebased by the second pass —
  `platform-sea-cave-ship-1-1` became `platform-mourningHavoc-ship-2`, `platform-tree-2-1` became
  `platform-ferrousTree-3`, `platform-rooftop-3-2` became `platform-rooftops-4`,
  `platform-droppable-mountain-1-wooden-1-1` became `platform-droppable-oliveWither-wooden-2`, and
  `props-church-2-1` became `sprite-albero-halfArch` — so only the two `prison` ids keep the shape.

Two deviations this page used to list are resolved and no longer deviations: `archcathedral` is now
`cathedral` in every id (`platform-cathedral`, `climbableWall-cathedral`), and the zero-padded
`shelf-*` ids are now `interactable-buyableItemDisplay-1`, `-2` and `-3`.
