# ADR 0006: Name Object Creator type ids after scene role and region

- Status: Accepted
- Date: 2026-12-06

> **Superseded by** [ADR 0007](0007-object-creator-id-convention.md) in part: the family vocabulary
> that the [family page](../level-object-type-ids.md) carried before ADR 0007 — its plural tokens
> `traps`, `spikes` and `props` and its 24-token list — is replaced by that page's 13-family table,
> and the rejection of a source-scanning test is superseded by an opt-in advisory audit. The id shape,
> camelCase, ordinal stability, casing, the no-alias decision and the conclusion that conformance is
> not enforced stand as written, because this record describes what the previous release did.

## Context

The mod registers 238 Object Creators, each identified by a string `type` id. Those ids grew
opportunistically: 32 contain spaces, 30 contain Chinese characters, 169 contain a capital letter,
and one contains a parenthesis. A reader cannot tell from an id alone what kind of object it creates
or where the object belongs.

ADR 0001 established that a type id is a public level-edit identifier whose numeric suffix is a
stable source literal, and that changing a suffix later requires reviewing saved level edits. That
rule solved a duplicate-id problem. It did not say anything about the shape of an id, so two ids may
both be stable, distinct, and unreadable at the same time — which is the state the mod is in.

This ADR settles the shape. It deliberately does not settle the rename, which is planned separately.

## Decision

**A type id has the shape `<family>-<category(optional)>-<region>-<discriminator(optional)>`.**

**`-` separates functional segments, not words.** A multi-word segment is camelCase:
`grievanceAscends`, `meaCulpa`. This keeps `-` available to mark the segment boundary, which is the
only position that carries meaning.

**The family segment is the object's scene role**, not its Unity component. `platform` is a standable
surface even when its modifier is `NoModifier`; `traps` is a level-logic hazard even when nothing
damages the player. Naming by component was rejected because half the registrations would then
disagree with their own behaviour: 12 ids that say `platform-solid` sit on a one-way-down collider,
and 4 ids that say `platform-droppable` carry no collider at all.

**A pure-digit segment is a trailing ordinal only.** `brotherhood-1` is allowed; `brotherhood1` is
not. Digits glued to a word were rejected because the boundary of the number is then a guess, and
because such an id cannot be decomposed without knowing where the word ends.

**Both vocabularies are open.** There is no closed family list, no closed region list, and no
proper-noun registry. This is a community guideline for authors of other mods as much as a rule for
this repository; a closed list would reject a new scene role or a new area for no reason. Person and
character names are allowed as segments, using the name the game already uses.

**Conformance is not enforced.** No test, build step or runtime check validates a type id against this
convention. The pattern is published for a reader to check an id by eye. A source-scanning test was
considered and rejected: it can only see this mod's own source, while the convention is meant to
guide other mods, so it would spend its cost policing the one place that already has a reviewer. The
238-row classification is informational.

**Casing is significant, and a case error is silent.** Level Framework resolves a type id with an
ordinal dictionary (`LevelRegister.cs:11`, `LevelFramework.cs:24`). A mismatch skips the addition
without logging (`LevelFramework.cs:138-142`) and can abandon the rest of a modification's level edit
(`LevelFramework.cs:154-155`); only the main-menu preload reports an unknown type
(`LevelFramework.cs:232`). Because camelCase makes casing part of the name, this ADR states the
hazard rather than hiding it: two ids that differ only in casing are different objects, and no two
registered ids may differ only in casing.

**A type id that also exists in the framework is a collision, not a version.** The registry keeps one
creator per type id and silently drops the second (`LevelRegister.cs:34-35`). This ADR therefore
requires a rename plan to check every proposed id against the framework's registrations before it is
applied, and to state what happens to any id that would collide.

## Consequences

The convention gives a reader three facts from an id: what the object is for, where it is, and which
of several similar objects it is. It costs words — `platform-solid-wasteLand-floor-inside-house`
becomes `platform-solid-wasteland-floor-inside-house` plus an ordinal — and it makes casing
load-bearing, which the runtime does not forgive.

It also supersedes part of ADR 0001's premise. ADR 0001 treats an id's suffix as a stable literal
that must not be recalculated when a declaration moves. That still holds for the ordinal that
distinguishes two objects of the same kind in the same place: `-1` and `-2` are not recomputed. It
does not hold for the rest of the name, and this ADR accepts that renaming invalidates saved level
edits that use the old id. The alternative — keeping 197 unreadable ids stable forever — was rejected
because the ids are the mod's public interface and the mod is early enough that a break is cheaper
now than later.

No alias table, no compatibility shim and no deprecation window is part of this decision. A level
edit written against an old id stops working when the id changes; the rename plan states this
explicitly and names the release note that carries it.

Out of scope: the behaviour of any creator, the `string[]` format of `ObjectData.properties`, the
description and motion properties of moving platforms, and the rename itself.
