# ADR 0007: Settle the family and region rules for Object Creator type ids

- Status: Accepted
- Date: 2026-12-10

## Context

ADR 0006 fixed the shape of a type id — a family segment, an optional region segment, an optional
discriminator, camelCase inside a segment and pure digits only as a trailing ordinal — and it left both
vocabularies open. The registry then applied that shape, and the application exposed four questions
the shape alone could not answer:

- Which place a region segment names. Two rules were in use at once: one id named the room its own
  loader pointed at, while another named the region the family's first registration belonged to, even
  when its loader was a scene elsewhere.
- Whether a region segment is required at all. One platform had none and one door had one, with no
  recorded distinction.
- What a family token means. Several tokens named a Unity component or an accident of history, and
  `sprite` was declared but unused.
- Whether the display name a creator passes has any relation to its id. For 68 of the 70 registrations
  it did not; the other two already matched, and their names changed only because their ids changed.

The registry now holds 286 ids after the second naming pass. This ADR records the convention that
answers those four questions, so the next rename does not have to argue them again.

## Decision

### 1. A region segment names the region of the family's first registration

The token is the region that holds the family's first registration — the base id and variant stem —
and every variant shares it, even when that variant's own loader is a scene in another region.

*Why:* two rules were in use at once, so a reader could not tell which place an id named. The loader
scene records where a template was cloned from, not where the object belongs.

*Check:* a variant's region token equals its base id's token even when the loader is another region's
scene. If the derived token is already taken by another id in the same family and stem, the new id
takes the next free ordinal rather than reusing the spelling; `platform-droppable-cistern-2` is the
precedent.

### 2. A region segment is required for a reusable object; a unique landmark carries a semantic discriminator

An object that can be placed in more than one place, or that exists in several variants across the
game, carries a region segment. An object that is one landmark, or that exists once for the whole game,
does not: it names the thing instead.

*Why:* a reusable object has no single place to name, and a landmark that claims a region claims a
place it does not have. Region-free ids therefore stay silent instead of inventing one.

*Check:* `enemy`, `boss`, `empty`, `collectible`, `interactable-teleporter` and `interactable-prieDieu`
carry no region segment; `platform-gnarledTongue-horizontal` and `platform-solid-ossuary` carry a
semantic discriminator.

### 3. A door is named after the room it stands in, not the room it leads to

A door is a scene object that the level edit positions. Its region segment and discriminator describe
the room where it is placed. A door that leads elsewhere keeps that fact in its own name only when the
room it stands in cannot distinguish it.

*Why:* the same door prefab can lead to different destinations, while the room it stands in is fixed
by the placement. Naming the destination would make the id claim something the level edit can change.

*Check:* `door-albero-church` is the church door standing in Albero; a door leading out of that room
does not take the destination's token.

### 4. The family table is the spelling authority

There is no rule deriving a family token from grammar, and no rule that a family token is plural or
singular as a class. The published family table is the list of spellings. `trap` is singular, `spikes`
stays plural because the framework already registers `spikes-wasteland`, and `props` is no longer a
family token. A new family is added to the table when it is a genuinely new scene role, and the table
then records the spelling.

*Why:* the first convention derived tokens from a mix of grammar and history, which left `traps`
plural beside a singular `wallClimber` and made a spelling look like a rule. A table is the only place
where a convention can be checked.

*Check:* read the family table in [docs/level-object-type-ids.md](../level-object-type-ids.md); an id
whose leading segment is absent from that table does not have a family.

### 5. `sprite` is the family for decoration and absorbs `wall`, `props` and `background`

`sprite` absorbs every registered object with no collision and no interaction: background layers,
wall-mounted decoration and props alike. `wall`, `props` and `background` are retired as family tokens.
`collectible` stays a separate family and is not absorbed, because a collectible is picked up.

*Why:* the three absorbed tokens named a rendering technique or an accident of the asset rather than a
scene role, so a reader could not tell whether two decoration ids belonged together.

*Check:* the family table records 10 `sprite` ids and no live id begins with `wall-`, `props-` or
`background-`. The retired tokens are listed on the same page so an old id can still be traced.

### 6. The display name a creator passes equals its type id

A registration that passes a name to its modifier passes the id it is registered under. Modifiers that
derive a name from the placed instance — `ColliderModifer`, `LadderModifier`, `LiquidModifier`,
`MovingPlatformModifier` — are untouched, because their name identifies the placement, not the creator.

*Why:* a creator with two names gives a reader two strings that can drift apart, and neither is
authoritative. The id is the public interface; the display name is the same fact in another place.

*Check:* `new LevelObject("trap-bell-face", …, new NoModifier("trap-bell-face"))` shows the same
string twice, and all 70 registrations whose modifier takes a name follow it.

### 7. An existing ordinal is never recalculated

Removing, renaming or merging a sibling does not renumber the survivors. A family left with `-2` and
no `-1` keeps `-2`. This restates ADR 0001 for the rename case.

*Why:* the ordinal records identity. Renumbering it would break an unrelated level edit, and a
sequence that looks tidy is not worth a second break.

*Check:* ids with gaps remain — `platform-droppable-holyLine-4` has no `-1`…`-3` in its own stem, and
`platform-prison-5-1` and `platform-prison-5-2` keep a doubled ordinal. An ordinal may change only as a
deliberate decision about the object's identity, recorded in the migration notice.

## What this supersedes

ADR 0006's id shape, camelCase rule, ordinal-stability rule, casing warning and no-alias decision all
stand. The one textual claim of ADR 0006 that this record supersedes is its rejection of a
source-scanning test:

- **"A source-scanning test was considered and rejected."** A source-scanning audit now exists at
  `Blasphemous.LevelFrameworkExtended.Tests/TypeIdConventionTests.cs`. It is gated behind the environment variable
  `BFLE_ID_AUDIT=1`, documented in `docs/agents/id-audit.md`, and advisory: it does not run in CI, is
  not part of a build, and does not fail one. ADR 0006's conclusion that conformance is not enforced
  therefore stands; only the rejection of scanning is superseded.

Two claims of the earlier family vocabulary are also superseded. They are recorded in the family table
this record replaces — `docs/level-object-type-ids.md` before this change — rather than in ADR 0006's
text:

- **The plural forms are canonical.** The earlier family table treated `traps`, `spikes` and `props`
  as the canonical family tokens and said the singular of each was not a family token. Rule 4 replaces
  that with the table as the spelling authority: `trap` is singular, `spikes` stays plural for the
  framework reason above, and `props` is retired.
- **The family vocabulary is the 24-token list.** Rule 5 and the merged families leave 13 family
  tokens in the table, not 24.

ADR 0006 carries a `Superseded by` pointer naming this record. It is not rewritten, because it records
what the previous release did.

## Consequences

A type id now answers three questions from its own segments: what the object is for, where its family
lives, and which variant it is. The cost is that a region token can disagree with the region of the
individual loader scene; rule 1 makes that disagreement deliberate rather than a second convention.

The second naming pass renamed 133 ids and deleted 2, with no compatibility alias, no compatibility
shim and no deprecation window. There is no save migration: there is no evidence the game persists a
type string. `docs/type-id-migration.md` carries the complete old-to-new mapping and is the notice a
level editor reads.

Both vocabularies stay open. The family and region tables record what is in use; a new scene role or a
new area adds a row when it is needed. The advisory audit named in `docs/agents/id-audit.md` reports
ids that break the convention, but it is not a gate: nothing in the build or the runtime validates a
type id.
