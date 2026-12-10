# Object creator id audit

`test/BloodPlatformGraph.Tests/TypeIdConventionTests.cs` is an **advisory** audit of the type ids this mod registers. It reads source text only, adds no reference, and evaluates nothing in a normal test run: it is gated on the environment variable `BFLE_ID_AUDIT`, and it does not fail anything unless that gate is deliberately opened.

The convention it checks is recorded in [Object Creator type ids](../level-object-type-ids.md) and [ADR 0006](../adr/0006-object-creator-type-id-naming.md). The audit does not decide a rename. It reports what it sees, and a human decides.

## Why it is advisory

The registry does not yet exhaust the object kinds the mod will grow, and the family and region vocabularies are deliberately open. A build gate would therefore stop work on a new family or a new region before the table could record it. An unknown family is information, not a failure of the tree, and the audit is not wired into CI.

The audit also cannot make the decision a rename needs. It can detect that two ids are equal under a case-insensitive comparison, but it cannot know whether a name is the one the game uses, or whether a region segment describes the right place. Those are judgements about content. Renaming an id changes a public level-edit identifier, so the decision stays with a human even when the audit reports a violation.

## How to run it

The test host aborts when it runs inside the repository directory, with `Win32Exception (5): Access is denied`. Run the audit from a copy of the working tree outside the repository. Exclude `.git`, `bin` and `obj` so the copy has a checkout and no stale build output:

```powershell
robocopy <worktree> <copy> /E /XD .git bin obj /XF .git
```

`/XF .git` is needed because a linked worktree stores `.git` as a file rather than a directory.

Then run the normal suite from the copy with the variable unset, followed by the audit:

```powershell
cd <copy>
dotnet test test\BloodPlatformGraph.Tests --nologo -v q

$env:BFLE_ID_AUDIT = '1'
dotnet test test\BloodPlatformGraph.Tests --nologo -v q
Remove-Item Env:BFLE_ID_AUDIT
```

With the variable unset the test returns without asserting and passes. With `BFLE_ID_AUDIT=1` it collects every violation and fails once, with one `id: rule: detail` line per violation, so a single run shows all of them. On the tree this page was written against the audit reports 286 registered ids across 13 families and 0 violations; those numbers are a snapshot, not an assertion.

The audit finds the repository root by walking up from `AppContext.BaseDirectory` until a directory contains `Blasphemous.LevelFrameworkExtended/LevelFrameworkExtended.cs`. It never uses a hardcoded absolute path. If no ancestor contains that file, it fails with a message saying the audit only works inside a checkout.

## What it reads

| Source | Registration form |
| --- | --- |
| `Blasphemous.LevelFrameworkExtended/LevelFrameworkExtended.cs` | `new LevelObject("<id>"` |
| `Blasphemous.LevelFrameworkExtended/Components/EnemySpawnObjects.cs` | `new LevelObject("<id>"` |
| `Blasphemous.LevelFrameworkExtended/Components/ElderBrotherObjects.cs` | `internal const string ObjectId = "<id>"` |

All three lists reach the registry through the same `OnRegisterServices` loop, so all three are governed by the convention. A line whose trimmed start is `//` is a comment and is skipped. That is deliberate: the three parked `enemy-*` registrations are commented out on purpose, and counting them as registered would report a violation that is not one.

## What it checks

1. **Pattern.** Every id matches `^[a-z][a-zA-Z]*(-([a-z][a-zA-Z]*|[0-9]+))*$`.
2. **Family.** The leading segment is reported, and an unknown family is printed as information. It is never a failure: the family list is open.
3. **Casing.** No two registered ids are equal when compared case-insensitively. Level Framework resolves types with an ordinal dictionary, so `Foo` and `foo` are two ids and a case mismatch resolves nothing, silently.
4. **Framework collision.** No id equals one of the ids Level Framework registers itself: `item-ground`, `item-shrine`, `chest-iron`, `chest-gold`, `chest-relic`, `platform-wood`, `platform-blood`, `spikes-wasteland`, `lantern`, `bell-iron`. The list is copied from the framework's `RegisterObjectCreator` calls (around lines 279-314 of the vendored `LevelFramework.cs`) and can drift: a stale copy can miss a newly added framework id or flag an id the framework has since removed, and it cannot distinguish the two.
5. **Fixtures resolve.** Every `"type"` value in every `*.json` file under `test/` names a registered id or one of the ten framework ids, and every registered id is named by at least one fixture. The fixtures are read from the checkout, not from `bin/`: only one fixture is copied to the output directory.
6. **Display name equals id.** For each `new NoModifier("…")`, `new CenteredColliderModifier("…")` and `new StaticMovingPlatformModifier("…")` whose name is a literal, the name equals the id of the nearest preceding non-comment `new LevelObject("<id>"` line. This is the check that would have caught the 70 registrations the naming spec corrects.

The region vocabulary is deliberately **not** a hard check. A region token is only knowable from the scene a creator loads, which is a judgement about where a family lives, so the audit does not infer one.

## What it cannot see

- It cannot know whether a name is the one the game uses. It checks spelling against the convention, not against the game's own scene objects, characters or map labels.
- It cannot know whether a region segment was chosen well. It has no scene-to-region table and does not read the loader's scene path.
- It cannot see the framework's live registrations. The ten framework ids are a copied list, and the copy will drift when the framework adds or removes one.
- It cannot see registrations elsewhere. It reads the three source files named above; a new registration path is invisible until this audit learns to read it.
- It deliberately ignores commented-out registrations. A parked creator is not audited, so re-enabling one is the moment its id becomes visible to the audit again.
- It cannot check the shipped level edits outside `test/`. Check 5 covers fixtures only; the `Modding/levels` files are outside this audit.
- It cannot judge semantics. An id can satisfy the pattern and still name the wrong family, the wrong place, or a discriminator that means nothing.

The audit is a spelling and consistency check, not a correctness check. A clean run says the current text follows the stated rules; it does not say the names are the right names.
