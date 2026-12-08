# LevelEdit Field Semantics

Every LevelEdit entry is one JSON object, and all three edit kinds deserialize into the same `ObjectData` type (`ObjectData.cs:16`). The file does not say which field a given edit kind reads, and the field list in `AGENTS.md:14` names the fields without saying it either. So "does this field do anything here?" has more than one plausible answer, and which answer an agent reaches depends on which source it opened first. This guide settles that question with one fixed sequence and one fixed set of outcomes.

This guide does not decide any field's behaviour in advance. It fixes how to establish that behaviour when the question arises, and what an established answer is allowed to assert.

## The revision these citations were checked against

Every location cited here was checked against `020c48e00bc22f62d1974ae1270e811f885723fb`, the HEAD of the branch this guide was written on. A citation that no longer resolves means the guide has moved out of date with the code and must be re-checked, not reinterpreted.

Citations written as a bare file name with a line — `ObjectData.cs:18`, `LevelFramework.cs:157` — are paths relative to the vendored framework source root, not repository paths. They do not exist inside this worktree and must not be written as worktree-relative paths. They are reached through `docs/agents/level-framework-source.md`, which owns the one route to that root and is the only place the procedure lives; this guide references that document and does not re-derive it. Vendored citations resolve against the vendored pin `34c69ad099bcea1dcdae2972b2b00a392c216715`, as recorded at `docs/agents/level-framework-source.md:67`.

## The governing sentence

Code is authoritative for effect; examples are authoritative for practice; neither alone establishes a requirement. Every step below and every terminal state below is an application of that one sentence, and the guide states it here rather than repeating it at each use.

## The sequence

The steps are taken in this order. Each step narrows what the next one can say; a step skipped or reordered is not a shortcut, because the step it replaced was the one that would have bounded the conclusion.

### Step 1 — Classify the edit kind and note the inheritance marker

Fix the edit kind first: addition, modification, or deletion, the three arrays the document carries (`ObjectData.cs:8-10`). Every later step is scoped to that one kind, because the three kinds share the entry type and differ only in which code path reads the entry.

Then record whether the entry carries the inheritance marker, the reserved type value `$prev` (`Blasphemous.LevelFrameworkExtended/Patches/LevelEditLoader.cs:111`). A marked entry's own text is a set of overrides, not a full entry, so the fields it appears to have in the expanded document are not all written by it. Note that now, before any source is read, because every later step that counts an example as evidence depends on it.

### Step 2 — Read the vendored declaration as a scope qualifier

Read the declaration `ObjectData.cs:16-39`, and read it for scope only. Its comments say which edit kinds a field is required for; the comment on `scene` and `path` scopes both fields to modifications and deletions and names the scene as where the located object is found (`ObjectData.cs:18-21`). That is a statement about where the field belongs, not about what any code path does with it, and it is not a universal rule in either direction: a field the comment scopes away from an edit kind may still be consumed there, and a field it scopes toward an edit kind is not thereby shown to be consumed there. Use the declaration to decide what to read next. Never use it as the answer.

### Step 3 — Read the consumption path for the classified edit kind only

Read the one path that handles this edit kind, together with the helpers it calls: `AddObjects` (`LevelFramework.cs:134-148`), `ModifyObjects` (`LevelFramework.cs:150-166`) or `DeleteObjects` (`LevelFramework.cs:168-175`), and from there the helpers they reach — `CheckCondition` (`LevelFramework.cs:196-212`), `GetSceneFromObjectData` (`LevelFramework.cs:217-226`), `DisableObjectGroup` (`LevelFramework.cs:180-191`), and the lookups in `LevelExtensions.cs:15-18` and `LevelExtensions.cs:55`. Follow the path to its end: whether the field is read at all, on which branch, and what the value is handed to.

Reading another edit kind's path is the likeliest route to a wrong conclusion. The three paths take the same type, name the same fields, and sit within a few dozen lines of each other, so a read on the modification path looks like a read on the addition path unless the classification from step 1 is kept in hand. One edit kind consuming a field while another ignores it is the normal case in this code, so a sighting in the wrong path reads as a rule that the other kind does not follow.

### Step 4 — Read the shipped levels

Read the level files the mod ships to players before reading any test fixture. This order is fixed rather than preferred, because shipped levels are the practice the game actually runs while a fixture is authored to isolate one behaviour. The shipped levels are tracked under `resources/levels/Level Framework Extended/`; the build declares them from that directory (`Blasphemous.LevelFrameworkExtended/Blasphemous.LevelFrameworkExtended.csproj:41`) and copies them into the publish folder (`Blasphemous.LevelFrameworkExtended/Blasphemous.LevelFrameworkExtended.csproj:53`); at runtime the game reads level edits from `Modding/levels/<ModName>/<Scene>.json` (`AGENTS.md:12`). Read them in a worktree from the tracked `resources/levels/` path: `Modding/levels/` is the deployed location and does not exist in a worktree, so a reader who follows only the runtime path will not find these files.

Read them for the classified edit kind, and count an example only where the field is written in that entry's own text, as defined in "Written values and inherited values" below. A shipped level that omits the field is evidence about that level and nothing more, as defined in "Silence is local in both directions".

### Step 5 — Read the test fixtures

Only after step 4, read the fixtures under `test/`. A fixture follows production practice only where it was copied from it; several are constructed to exercise one creator and carry entries no player file would carry. Where a fixture and a shipped level disagree about whether an example exercises the field, the shipped level is the practice that runs and the fixture is the synthetic case — record the disagreement rather than averaging the two.

### Step 6 — Reconcile

Compare what steps 2 to 5 showed and land in exactly one of the three terminal states below. The comparison is between the effect the code path has and the practice the examples show; it is not a vote, and a majority of sources on one side does not make the other side wrong.

## The three terminal states

Each state licenses one assertion and nothing wider. Every assertion and every question carries an exact location for every source it cites: a repository path with a line, or a vendored path with a line resolved through `docs/agents/level-framework-source.md`. An assertion or a question without such a location is not one of these states — it is an unfinished reading.

### Agreement — the rule

Agreement is reached when the code consumes the field for the classified edit kind and at least one example writes the field in an entry of that same edit kind. It licenses the rule, stated with both sources cited: the code location that reads the field and the example location that writes it. A conclusion resting on only one of the two is not this state, because a code-only conclusion has no practice behind it and an example-only conclusion has no effect behind it.

### Not used — the definite finding

Not used is reached when the code does not read the field on the classified edit kind's path, whether or not some example supplies it there. It licenses a definite finding that the field has no effect for that edit kind, cited to the code path and to the example that supplies it if one exists. That finding is not an unknown and it is not a defect report: the example is not mistaken, and the code is not broken.

### Unknown — the question

Unknown is reached when the code consumes the field for the classified edit kind and no example in either corpus covers that edit kind with that field. It licenses no finding. Because the code establishes an effect that no practice confirms or contradicts, the state ends in a question to the user. It must not be resolved from the declaration read in step 2, from an example belonging to another edit kind read in step 3, or by reading the silence as evidence.

## The fixed shape of an unknown-state question

An unknown-state question has exactly four parts, in this order:

```text
Edit kind: <addition | modification | deletion>, <whether the entry carries the inheritance marker>
Sources consulted:
  - <repository path>:<line> — <what that line shows>
  - <vendored path>:<line>, via docs/agents/level-framework-source.md — <what that line shows>
  - <example path>:<line>, or the statement that no entry of this edit kind carries the field — <what it shows>
Open question: <one question, about this field's practice for this edit kind, that the user can answer>
```

One open question, not a list. A question that bundles the code reading with the request is malformed, because the code reading is already settled and is reported as a cited fact rather than asked about.

## Silence is local in both directions

An example that omits a field is evidence about that example only. It does not show the field is unused, because the field may be consumed on a path the example never reaches, and it does not show the field is required, because that example's own behaviour may not depend on it.

An example that supplies a field to an edit kind that ignores it is a working level file carrying a member nothing reads. It is not a defect in the example, not a defect in the code, and not evidence that the field works there. Both directions are local for the same reason: the entry deserializes into a type that declares the member regardless of which edit kind it sits in, so the file loads either way.

## Written values and inherited values

A value written in an entry's own text and a value that entry inherits at load time are different evidence, and only the written value counts. The inheritance rule is generic: a marked entry's own text supplies overrides, and every field it does not name is copied from the previous entry in the same array before the document is deserialized (`Blasphemous.LevelFrameworkExtended/Patches/LevelEditLoader.cs:98-99`, `Blasphemous.LevelFrameworkExtended/Patches/LevelEditLoader.cs:183`, `Blasphemous.LevelFrameworkExtended/Patches/LevelEditLoader.cs:207-239`). Which fields an override may name is the inheritance syntax's business and is not listed here.

The consequence for evidence is that an inherited value is evidence about the entry it came from — the earlier entry that wrote it — and the marked entry that displays it contributes nothing. An entry whose field arrives by inheritance is not an example of anything writing that field, and must not be counted as one in steps 4, 5 or 6.

## The inheritance syntax is outside this scope

The `$prev` syntax has no owning group. It is defined by `Blasphemous.LevelFrameworkExtended/Patches/LevelEditLoader.cs:111` and by nothing else in this repository: no decision record, no verification record and no other agent document specifies it. Because no group owns it, this guide does not specify it either, and the syntax itself is outside this guide's scope. What this guide takes from it is only the evidence rule above.

## When an example does what the code would reject

An example that does what the code would reject is evidence that the example is unexercised or defective, and it licenses no generalisation in either direction: it does not show the field works, and it does not show the rejection is wrong. No instance of this exists in the current data, so the caveat carries no illustration.

## Worked walkthrough

What follows is an application of the sequence, not a description of any field. Each instance starts from the classification and ends in one terminal state; none of the three is generalised past the location it cites.

### Agreement — `scene` and `path` on a modification

Step 1: the edit kind is a modification, and the entry carries no inheritance marker. Step 2: the declaration scopes both fields to modifications and deletions (`ObjectData.cs:18-21`), which points at the modification path and asserts nothing yet. Step 3: `ModifyObjects` reads both — `modification.scene` is passed to scene resolution (`LevelFramework.cs:157`) and `modification.path` to the lookup (`LevelFramework.cs:158`). Step 4: the shipped levels carry no modification at all, so the corpus says nothing here. Step 5: `test/empty-object-creator-d01z04s19/D01Z04S19.json:17-18` writes both fields in a modification entry.

The state is agreement, and the rule it licenses is that for a modification the two fields are what select the Original Object, cited to `LevelFramework.cs:157-158` for the effect and to `test/empty-object-creator-d01z04s19/D01Z04S19.json:17-18` for the practice. The glossary's `Original Object` entry (`GLOSSARY.md:19`) already states the relationship this instance confirms, and this guide uses that statement as given rather than restating it.

### Not used — `scene` and `path` on an addition

Step 1: the edit kind is an addition, and the entry carries no inheritance marker. Step 2: the declaration scopes both fields away from additions (`ObjectData.cs:18-21`), which is why this path has to be read before anything is concluded. Step 3: `AddObjects` filters on `condition` and looks the entry up by `type` (`LevelFramework.cs:136-139`), and, where a stored object exists for that type, instantiates it and applies the modifiers (`LevelFramework.cs:144-146`); neither field is read anywhere on that path, and the modifier registered for this entry type is empty (`Blasphemous.LevelFrameworkExtended/ObjectModifiers/EmptyModifier.cs:13`). This entry never reaches instantiation: `empty` is registered with a loader whose `Result` is `null` (`Blasphemous.LevelFrameworkExtended/LevelFrameworkExtended.cs:24`, `Blasphemous.LevelFrameworkExtended/ObjectLoaders/EmptyObjectLoader.cs:13`), so no stored object exists for its type and `AddObjects` skips it at the stored-object lookup (`LevelFramework.cs:138-139`); that does not change the finding, because neither field is read on that path whether or not a stored object exists. Step 4: the shipped levels write neither field on any addition, and their absence there is not evidence either way. Step 5: `test/empty-object-creator-d01z04s19/D01Z04S19.json:6-7` supplies both fields to an addition.

The state is not used, and the finding it licenses is that the two fields have no effect for an addition, cited to `LevelFramework.cs:134-148` for the effect and to `test/empty-object-creator-d01z04s19/D01Z04S19.json:6-7` for the example that supplies them. The verification record for that fixture already states the same conclusion for this edit kind (`docs/verification/empty-object-creator.md:151`), and this guide cites it rather than restating it. The fixture is not defective: it supplies a member nothing reads to a kind that ignores it, which is the ordinary case described under "Silence is local in both directions".

### Unknown — `path` on a deletion

Step 1: the edit kind is a deletion, and the entry carries no inheritance marker. Step 2: the declaration scopes the field to modifications and deletions (`ObjectData.cs:18-21`), so it does not settle a deletion on its own. Step 3: `DeleteObjects` groups entries by `scene` and passes each entry's `path` to the disabling helper (`LevelFramework.cs:170-173`), which resolves it against the scene's root objects (`LevelFramework.cs:186`); the code therefore does consume the field for this edit kind. Step 4: all four shipped level files carry an additions array only — `resources/levels/Level Framework Extended/D01Z04S18.json:2`, `resources/levels/Level Framework Extended/D04Z03S01.json:2`, `resources/levels/Level Framework Extended/D17Z01S01.json:2` and `resources/levels/Level Framework Extended/D17Z01S05.json:2` — so no shipped deletion exists at all. Step 5: every fixture declares an empty deletions array, for instance `test/empty-object-creator-d01z04s19/D01Z04S19.json:63` and `test/empty-object-creator-d01z01s01/D01Z01S01.json:63`.

The state is unknown, and the assertion it licenses is a question rather than a finding:

```text
Edit kind: deletion, no inheritance marker
Sources consulted:
  - LevelFramework.cs:170-173, via docs/agents/level-framework-source.md — the deletion path groups by scene and passes each entry's path to the disabling helper
  - LevelFramework.cs:186, via docs/agents/level-framework-source.md — the helper resolves that path against the scene's root objects
  - test/empty-object-creator-d01z04s19/D01Z04S19.json:63 — the deletions array is empty
  - resources/levels/Level Framework Extended/D01Z04S18.json:2 — the file declares an additions array at line 2 and declares no deletions array anywhere
Open question: do you have a deletion entry anywhere that you intend to work, so that the practice for `path` on a deletion can be checked against it?
```

`scene` on a deletion sits in the same state for the same reason, and a second instance of it would not make either answerable.

## Ground this guide relies on

Three statements already exist and are cited here rather than repeated. The glossary's `Original Object` entry (`GLOSSARY.md:19`) ties `scene` and `path` to modifications and deletions. The verification record for the empty object creator (`docs/verification/empty-object-creator.md:151`) states that additions are collected by type alone. The framework-source route is owned by `docs/agents/level-framework-source.md`, which this guide references and does not re-derive.

The field list at `AGENTS.md:14` is not authority for any of this: it names fields without saying which edit kind consumes them, which is the gap this guide exists to close. This guide neither restates that list nor corrects it, and it changes no document other than itself.
