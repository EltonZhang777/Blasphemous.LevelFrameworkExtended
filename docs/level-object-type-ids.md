# Object Creator type ids

This page states the naming convention for the `type` ids registered by this mod, and records how
each of the 238 registered creators stands against it. The convention is a community guideline, not
an enforced grammar: nothing in this repository validates a type id.

The decision record is [ADR 0006](adr/0006-object-creator-type-id-naming.md). The behaviour of an
individual creator is out of scope here; this page is about its name.

## The convention

A type id has the shape

```text
<family>-<category(optional)>-<region>-<discriminator(optional)>
```

- `-` separates **functional segments**. It does not separate words.
- A multi-word segment is written in **camelCase**: `grievanceAscends`, `meaCulpa`.
- The **family** segment leads and is written in lower case. It names the scene role of the object,
  not its Unity component.
- A **pure-digit segment** is a trailing ordinal only: `-1`, `-2`. Digits glued onto a word are not
  allowed (`brotherhood1` → `brotherhood-1`).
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
- Treat `wallClimber-jondo` and `wallclimber-jondo` as different objects, because they are.

As of the commit this page was written against, no two of the 238 ids differ only in casing.

## Family vocabulary

The family segment is open. The values below are the ones this mod uses; a new family is allowed
when it is genuinely a new scene role.

| Family | Count | Scene role |
| --- | --- | --- |
| `platform` | 132 | A standable surface |
| `ladder` | 20 | A climbable surface |
| `traps` | 18 | A level-logic hazard or trigger |
| `spikes` | 15 | A damaging surface |
| `wallclimber` | 9 | A climbable wall (written `wallClimber` after renaming) |
| `door` | 8 | A passage |
| `background` | 3 | A decorative sprite layer with no collision |
| `bell` | 3 | A bell |
| `wall` | 3 | A blocking surface without climb behaviour |
| `props` | 3 | A decorative object that still occupies space |
| `shelf` | 3 | A background shelf |
| `liquid` | 2 | A liquid volume |
| `teleport` | 2 | A teleport anchor |
| `chest` | 2 | A chest |
| `trap` | 1 | A hazard; `traps` is the canonical plural form |
| `collectible` | 1 | A collectible |
| `empty` | 1 | A reserved literal, not a name (see below) |
| `predieu` | 1 | A proper noun; see below |
| `shopkeeper` | 1 | An NPC |
| `turret` | 1 | A turret |
| `trunk` | 1 | A tree trunk |
| `interactable` | — | A point the player interacts with |
| `sprite` | — | A standalone decorative sprite |

Eight further ids carry no family segment at all; their first segment is a Chinese noun. They are
listed in the rename plan rather than here.

`interactable` and `sprite` are introduced by this convention. They do not yet appear among the 238
ids; they are the recommended families for the two groups currently named after a Chinese noun.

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

| Scene prefix | Parent token | Example room words |
| --- | --- | --- |
| `D01BZ02` | `albero` | `store`, `shelf`, `shopkeeper` |
| `D01BZ04` | `albero` | `church` |
| `D01BZ05` | `albero` | `sewer` |
| `D01BZ06` | `albero` | `ossuary` |
| `D01BZ07` | `albero` | `santos` |
| `D01BZ09` | `albero` | `stone` |
| `D04BZ03` | `cathedral` | — |
| `D09BZ01` | `prison` | — |
| `D17BZ02` | `brotherhood` | — |

## Conformance of the 238 registered ids

Judged by the pattern above at commit `669a4be`: **41 ids conform, 197 do not.** The count is
informational — it is not a gate, and nothing fails when it changes.

The non-conforming ids fail for these reasons, counted by the first defect that applies:

| Defect | Count |
| --- | --- |
| Digits glued onto a word (`brotherhood1`, `sea-cave2`) | 74 |
| A non-family segment starts with a capital (`platform-Garden`, `ladder-Cistern`) | 42 |
| Contains CJK characters | 30 |
| Contains a space | 28 |
| Family segment starts with a capital (`Traps`, `WallClimber`, `Door`) | 22 |
| Contains an apostrophe or parenthesis | 1 |

Note that 17 ids satisfy a lowercase-kebab reading but fail this convention, because their digits are
glued: `platform-solid-brotherhood1`…`6`, `platform-sea-cave1`…`5`,
`platform-sea-cave-wooden1`, `platform-sea-cave-wooden2`, `platform-sea-cave-ship1-1`, and
`shelf01`, `shelf02`, `shelf03`. This is intended; the digit rule is part of the convention.

### Conforming ids

These 41 ids already satisfy the convention and are not renamed.

| Type id | Region | Note |
| --- | --- | --- |
| `background-roofts-spritesheet-1` | `rooftops` | Token is misspelled; see below |
| `bell-face` | — | No region segment |
| `bell-face-1` | — | No region segment |
| `empty` | — | Reserved contract literal |
| `ladder-brotherhood` | `brotherhood` | |
| `ladder-jondo` | `jondo` | |
| `ladder-maze` | — | Sub-location, not a region |
| `ladder-prison` | `prison` | |
| `ladder-prisonwall` | `prison` | |
| `ladder-sea-cave` | — | Sub-location, not a region |
| `platform-blood-graph` | — | No region segment |
| `platform-descent` | — | Sub-location, not a region |
| `platform-descent-1` | — | Sub-location, not a region |
| `platform-droppable-brotherhood` | `brotherhood` | |
| `platform-droppable-library` | `library` | |
| `platform-ice-cave` | — | Sub-location, not a region |
| `platform-sea-cave-wooden` | — | Sub-location, not a region |
| `platform-solid-aerbeiluo` | `albero` | Token is pinyin; see below |
| `platform-solid-brotherhood-slope` | `brotherhood` | |
| `platform-solid-floor-in-teleport` | — | No region segment |
| `platform-solid-ossuary` | `albero` | |
| `platform-solid-village-cavestone` | `albero` | `village` is not the region token |
| `platform-solid-village-woodenfloor` | `albero` | `village` is not the region token |
| `platform-solid-wasteLand-floor` | `wasteland` | |
| `platform-solid-wasteLand-floor-1` | `wasteland` | |
| `platform-solid-wasteLand-floor-inside-house` | `wasteland` | |
| `platform-solid-wasteLand-floor-inside-house-1` | `wasteland` | |
| `platform-solid-wasteLand-trunkfloor` | `wasteland` | |
| `predieu` | — | Proper noun, no region segment |
| `spikes-brotherhood` | `brotherhood` | |
| `spikes-canvases` | `canvases` | |
| `spikes-jondo` | `jondo` | |
| `spikes-jondo-1` | `jondo` | |
| `spikes-jondo-long` | `jondo` | |
| `spikes-jondo-tiny` | `jondo` | |
| `spikes-miriam` | `miriam` | |
| `spikes-patio` | `patio` | |
| `spikes-rooftops` | `rooftops` | |
| `spikes-wasteland-inside-house` | `wasteland` | |
| `teleport` | — | No region segment |
| `teleport-1` | — | No region segment |

Six of these carry a segment that is a place inside a region rather than the region itself
(`maze`, `sea-cave`, `descent`, `ice-cave`). They conform because the convention permits a
discriminator in that position; renaming them is optional.

Four carry a token that disagrees with the region table: `aerbeiluo` is pinyin for `albero`, `village`
is used where the table says `albero`, and `roofts` is a misspelling of `rooftops`. Correcting them
is a readability improvement, not a conformance fix.

### Non-conforming ids

All 197 are listed in the rename plan. They are not repeated here.
