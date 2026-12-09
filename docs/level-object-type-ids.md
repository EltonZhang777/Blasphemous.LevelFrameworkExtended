# Object Creator type ids

This page states the naming convention for the `type` ids registered by this mod, and records the
registry as it stands at the commit this page was written against. The convention is a community
guideline, not an enforced grammar: nothing in this repository validates a type id.

The registry holds **288 registered creators** at commit `8c26947`, and all 288 satisfy the pattern
below. The page is a snapshot, not a permanent record: it describes the registry it has, and it is
regenerated when the registry moves.

The decision record is [ADR 0006](adr/0006-object-creator-type-id-naming.md). The behaviour of an
individual creator is out of scope here; this page is about its name.

## The convention

A type id has the shape

```text
<family>-<category(optional)>-<region>-<discriminator(optional)>
```

- `-` separates **functional segments**. It does not separate words.
- A multi-word segment is written in **camelCase**: `meaCulpa`, `mercyDreams`.
- The **family** segment leads and is written in lower case. It names the scene role of the object,
  not its Unity component.
- A **pure-digit segment** is a trailing ordinal only: `-1`, `-2`. Digits glued onto a word are not
  allowed; `shelf01` became `shelf-01` when this convention was applied.
- An id that needs no region and no discriminator may be a single segment: `empty`, `teleport`.
- Person and character names are allowed as a segment. There is no proper-noun registry; use the
  name the game already uses.

Expressed as a regular expression, for readers who want to check an id by eye:

```regex
^[a-z][a-zA-Z]*(-([a-z][a-zA-Z]*|[0-9]+))*$
```

This pattern is descriptive. It is not wired into the build, and no test or tool enforces it.

### Casing is significant at runtime

Level Framework resolves a type id with an **ordinal, case-sensitive** dictionary
(`LevelRegister.cs:11`, `LevelFramework.cs:24`). A case mismatch does not throw and does not log: the
addition is skipped silently (`LevelFramework.cs:138-142`) and a modification can abandon the
remaining entries of its level edit (`LevelFramework.cs:154-155`). The only loud path is the
main-menu preload, which reports an unknown type at `LevelFramework.cs:232`.

Two consequences follow, and both are recommendations rather than rules:

- Do not register two ids that differ only in casing.
- A `type` of `wallClimber-tree` resolves. Spelling it `wallclimber-tree` resolves nothing: that id
  does not exist, the addition is skipped without a log line, and the scene loads with the object
  missing.

As of commit `8c26947`, no two of the 288 ids differ only in casing.

## Family vocabulary

The family segment is open. The values below are the ones this mod uses, with the population of each
measured on the registry at `8c26947`; a new family is allowed when it is genuinely a new scene role.

| Family | Count | Scene role |
| --- | --- | --- |
| `platform` | 131 | A standable surface |
| `enemy` | 51 | A spawner: one living enemy instantiated from a cloned vanilla spawn point |
| `ladder` | 20 | A climbable surface |
| `traps` | 18 | A level-logic hazard or trigger |
| `spikes` | 15 | A damaging surface |
| `wallClimber` | 9 | A climbable wall |
| `door` | 8 | A passage |
| `interactable` | 5 | A point the player interacts with |
| `props` | 4 | A decorative object that still occupies space |
| `wall` | 3 | A blocking surface without climb behaviour |
| `bell` | 3 | A bell |
| `npc` | 3 | A scripted character placed as a scene object |
| `background` | 3 | A decorative sprite layer with no collision |
| `shelf` | 3 | A background shelf |
| `liquid` | 2 | A liquid volume |
| `teleport` | 2 | A teleport anchor |
| `predieu` | 1 | A proper noun |
| `boss` | 1 | A boss encounter, spawned with its own fight trigger |
| `shopkeeper` | 1 | A vendor the player buys from |
| `turret` | 1 | A turret |
| `trunk` | 1 | A tree trunk |
| `empty` | 1 | A reserved literal, not a name (see below) |
| `collectible` | 1 | A collectible |
| `chest` | 1 | A chest |
| `sprite` | — | A standalone decorative sprite (proposed, not yet used) |

The plural forms `traps`, `spikes` and `props` are the canonical family tokens; the singular of each
is not a family token.

Three families need their boundary stated, because all three put something into the level and all
three are easy to confuse:

- `enemy` spawns a living enemy from a cloned vanilla spawn point; it does not place a scene object
  of its own, and the enemy is created a frame after the level loads.
- `npc` places a scripted character as a scene object, which the level edit positions directly.
- `interactable` places a point the player interacts with, which grants or changes something rather
  than walking around.

The count is informational. It is not a gate, and nothing fails when it changes.

`interactable` is in use and no longer hypothetical. `sprite` is introduced by the convention but
still unused: no registered id leads with it, and the row above records the proposal rather than a
population.

### `empty` is a contract, not a name

`empty` is the exact type id that means "preserve the original object's name and apply only the base
modifier". It is a behavioural contract recorded in `GLOSSARY.md`, not a member of the family
vocabulary, and it must not be renamed.

## Region vocabulary

Region tokens follow the game's own map names. The token is a recognisable part of the English
region name, written in camelCase, not a translation of the Chinese name.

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
| `D01BZ02` | `albero` | `background-store` |
| `D01BZ04` | `albero` | `door-church` |
| `D01BZ05` | `albero` | — |
| `D01BZ06` | `albero` | `platform-solid-ossuary` |
| `D01BZ07` | `albero` | `platform-solid-santos` |
| `D01BZ09` | `albero` | `door-stone` |
| `D04BZ03` | `cathedral` | — |
| `D09BZ01` | `prison` | — |
| `D17BZ02` | `brotherhood` | — |

The `D01BZ05` row has no example because no registered id names that room: the convention permits a
discriminator there, it does not require one.

### Ids with no region segment

An id may omit the region segment entirely. Where a creator belongs to an area the id can name it,
and where it does not the id stays silent rather than inventing a place.

The `enemy` and `boss` families in particular carry **no region segment**, and that is deliberate. A
spawner can be placed in any level, so the scene in its loader is only where the template was cloned
from, not the object's identity; recording it would claim an area the object does not belong to. The
same reasoning leaves `empty`, `teleport` and `predieu` region-free.

## Conformance

At commit `8c26947`, **288 of 288 registered ids satisfy the pattern above.** The count is
informational: it is not a gate, and nothing fails when it changes.

The registry is fed from three places, all through the same `OnRegisterServices` loop, so all three
are governed by this convention:

- 236 ids from the inline creator list in `LevelFrameworkExtended.cs`
- 51 `enemy-*` spawners from `Components/EnemySpawnObjects.cs`
- 1 `boss` id from `Components/ElderBrotherObjects.cs`

Before the commit that applied this convention, the inline list held 238 ids and 41 of them already
satisfied the pattern. The other 197 failed for reasons a reader of the name can see but the pattern
alone cannot rank: a glued digit, a capital inside a segment, a space, a CJK character, or a family
token written in capitals. That split describes the registry before the rename; it is not a claim
about the registry now.

## Renamed, deleted and parked

The commit that applied the convention renamed 252 ids, deleted 2 registrations and parked 3 more.
The complete old-to-new mapping is carried by the migration notice ADR 0006 designates as the carrier
of the break; it is not repeated here.

Level Framework registers a handful of type ids of its own alongside this mod's, so an id that does
not appear among the 288 can still be valid. Those framework ids are outside what this page counts,
and two of them are named below because they are the reason two of this mod's registrations went away.

**Deleted.** `Iron-Chest` duplicated the framework's own `chest-iron`, which has the same scene and
loader path. `platform-Blood` is a different case: it loaded a Floor collider from `D01Z03S05_LOGIC`
under a name borrowed from a blood platform, while the blood platform this mod's graph actually
consumes is the framework's `platform-blood` — `BloodPlatformGraphTemplate` loads that exact scene and
path. The mod's entry therefore had no consumer, and its Floor collider was the wrong behaviour under
a misleading name, so it is deleted rather than renamed. Level Framework compares type ids ordinally,
so these two ids never collided: the registry's silent drop applies only to an exact duplicate id.

**Parked.** `enemy-EN10`, `enemy-EN18` and `enemy-EV05` are **commented out, not registered**, and
they keep those spellings because they were parked rather than renamed. The first two duplicate the
live registrations `enemy-headThrower` and `enemy-reekLeader` exactly, down to source scene, path and
height; the third is the same entity as `enemy-headThrower`, cloned from a different room. Each waits
for its scene and path to be checked and corrected before it is re-enabled, and none of them appears
in the family counts above.
