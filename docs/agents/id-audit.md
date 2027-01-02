# Object creator id audit

`Blasphemous.LevelFrameworkExtended.Tests/TypeIdConventionTests.cs` is an **advisory** audit of the type ids this mod registers. It reads source text only, adds no reference, and its convention checks evaluate nothing in a normal test run: they are gated on the environment variable `BFLE_ID_AUDIT`, and they do not fail anything unless that gate is deliberately opened. The same class also contains ungated normal-run checks for shipped climbable-wall associations and a synthetic parser regression for accepted registration forms; see [Ungated normal-run checks](#ungated-normal-run-checks).

The convention it checks is recorded in [Object Creator type ids](../level-object-type-ids.md) and [ADR 0006](../adr/0006-object-creator-type-id-naming.md). The audit does not decide a rename. It reports what it sees, and a human decides.

## Why it is advisory

The registry does not yet exhaust the object kinds the mod will grow, and the family and region vocabularies are deliberately open. A build gate would therefore stop work on a new family or a new region before the table could record it. An unknown family is information, not a failure of the tree, so these convention checks are not wired into CI.

The audit also cannot make the decision a rename needs. It can detect that two ids are equal under a case-insensitive comparison, but it cannot know whether a name is the one the game uses, or whether a region segment describes the right place. Those are judgements about content. Renaming an id changes a public level-edit identifier, so the decision stays with a human even when the audit reports a violation.

## Ungated normal-run checks

Several checks in the same file do not depend on `BFLE_ID_AUDIT`:

- `EveryClimbableWallRegistrationUsesWallClimbModifier` asserts that each of the nine `climbableWall` registrations is built with a `WallClimbModifier`, parameterless or configured with its own size and offset. That association is a shipped contract rather than an open spelling convention, so reverting one registration to the pass-through modifier must fail a normal test run.
- `OnlyTheHorizontalClimbableWallTilesRotateTheirArt` and its synthetic `[Fact]`/`[Theory]` companions assert the measured source-tile expectations and art rotations: the three horizontal tiles must rotate 90 degrees, the six upright tiles must not rotate, and malformed or contradictory source associations are rejected. These are normal-run source checks for shipped climbable-wall behavior.
- `RegistrationAuditReadsDirectAndOptInWrappedCreatorIds` runs the registration parser on synthetic source to verify that both direct and opt-in wrapped registrations contribute their literal id and original line while whole-line comments are skipped. It is an ungated regression for the audit parser itself; it does not assert registry naming conventions and does not require the environment gate.

These checks read source or synthetic text and add no assembly reference. They are deliberate exceptions to ADR 0007's statement that the audit does not run in CI and does not fail a build. The wall-climb spec requires the association checks to gate normal tests, while ADR 0007's advisory stance still governs every convention check above.

## How to run it

Run the suite from the repository root. The `net48` test host runs in place; the net8-era copy workaround is no longer needed.

```powershell
dotnet test Blasphemous.LevelFrameworkExtended.Tests --nologo -v q

$env:BFLE_ID_AUDIT = '1'
dotnet test Blasphemous.LevelFrameworkExtended.Tests --nologo -v q
Remove-Item Env:BFLE_ID_AUDIT
```

With the variable unset the convention checks return without asserting and pass; the ungated climbable-wall association and art checks and the synthetic registration-parser regression still run. With `BFLE_ID_AUDIT=1` the convention checks collect every violation and fail once, with one `id: rule: detail` line per violation, so a single run shows all of them. On the tree this page was written against the audit reports:

```text
id-audit: 312 registered ids across 12 families; 0 violation(s).
```

Those numbers are a snapshot, not an assertion.

> The files under `docs/verification/` predate the migration. Their paths and commands are historical records; use the paths on this page for current runs.

The audit finds the repository root by walking up from `AppContext.BaseDirectory` until a directory contains `Blasphemous.LevelFrameworkExtended/LevelFrameworkExtended.cs`. It never uses a hardcoded absolute path. If no ancestor contains that file, it fails with a message saying the audit only works inside a checkout.

## What it reads

| Source | Registration form |
| --- | --- |
| `Blasphemous.LevelFrameworkExtended/LevelFrameworkExtended.cs` | `new LevelObject("<id>"` or `LedgeGrabPlatformRegistration.Create("<id>"` |
| `Blasphemous.LevelFrameworkExtended/Components/EnemySpawnObjects.cs` | `new LevelObject("<id>"` |
| `Blasphemous.LevelFrameworkExtended/Components/ElderBrotherObjects.cs` | `internal const string ObjectId = "<id>"` |

All three lists reach the registry through the same `OnRegisterServices` loop, so all three are governed by the convention. The main source is read for both direct `new LevelObject` registrations and the explicit opt-in `LedgeGrabPlatformRegistration.Create` wrapper, which returns a `LevelObject` for the same list. Both forms contribute their literal id to the same registry set and the same convention checks. A line whose trimmed start is `//` is a comment and is skipped. That is deliberate: whole-line comments are not counted as active registrations, and removing the comment prefix makes a disabled registration visible to the audit again.

## What it checks

1. **Pattern.** Every id matches `^[a-z][a-zA-Z]*(-([a-z][a-zA-Z]*|[0-9]+))*$`.
2. **Family.** The leading segment is reported, and an unknown family is printed as information. It is never a failure: the family list is open.
3. **Casing.** No two registered ids are equal when compared case-insensitively. Level Framework resolves types with an ordinal dictionary, so `Foo` and `foo` are two ids and a case mismatch resolves nothing, silently.
4. **Framework collision.** No id equals one of the ids Level Framework registers itself: `item-ground`, `item-shrine`, `chest-iron`, `chest-gold`, `chest-relic`, `platform-wood`, `platform-blood`, `spikes-wasteland`, `lantern`, `bell-iron`. The list is copied from the framework's `RegisterObjectCreator` calls (around lines 279-314 of the vendored `LevelFramework.cs`) and can drift: a stale copy can miss a newly added framework id or flag an id the framework has since removed, and it cannot distinguish the two.
5. **Fixtures resolve.** Every `"type"` value in every `*.json` file under `test/` names a registered id or one of the ten framework ids, and every registered id is named by at least one fixture. The fixtures are read from the checkout, not from `bin/`. The test project also copies the properties fixture and the ledge-grab fixture JSON files to its own output for tests that consume them, but the audit does not read those copies and the non-packable test output is not deployed.
6. **Display name equals id.** For each `new NoModifier("…")`, `new CenteredColliderModifier("…")`, `new StaticMovingPlatformModifier("…")`, `new LeverModifier("…", …)` and `new GlassSwitchModifier("…")` whose name is a literal, the name equals the id of the nearest preceding non-comment recognized registration line listed under [What it reads](#what-it-reads). This is the check that would have caught the 70 registrations the naming spec corrects.
7. **Deleted ids stay deleted.** Seven ids are a fixed removal-or-retirement set, and the check prints the reason each one went. A creator that registers one again fails with the id, the reason and its source line; a fixture `"type"` that names one fails with the fixture path, the id and the reason, without also reporting the generic unresolved-type line.
   - Ticket #165 deleted `collectible`, `sprite-albero-stone`, `enemy-EN10`, `enemy-EN18` and `enemy-EV05` because the audit proved each could not work as a distinct creator. The per-id evidence is in [the registration audit](../registration-audit.md).
   - The lostdreams live review deleted `platform-droppable-wasteland-rock` for a different reason: it is not a broken registration but an art duplicate, loading the same `churches-field-spritesheet-improved_0` sub-sprite as `platform-solid-wasteland-floor`, and the product owner dropped it for that. The guard treats it like the other six — it may not come back silently — but the message says which cleanup removed it, so a future reader does not go looking for a #165 audit row that does not exist.
   - Ticket #219 retired `enemy-chimeRinger` for a third reason: the name was a misnomer. That registration actually loads the EV14 Cauldron Nun donor, so it is renamed to the truthful id `enemy-cauldronNun`; the authentic Chime Ringer stays registered only as `enemy-brassRinger`. There is no runtime alias or compatibility shim and the registry count is unchanged. A registration or fixture that names the retired id again is reported with this reason; the corrected fixture id must resolve and be covered like any other registered id.
8. **Climbable-wall association.** Each of the nine `climbableWall` registrations constructs a `WallClimbModifier`, parameterless or configured with its own size and offset. Unlike the checks above, this one is not gated on `BFLE_ID_AUDIT`; see [Ungated normal-run checks](#ungated-normal-run-checks).

The region vocabulary is deliberately **not** a hard check. A region token is only knowable from the scene a creator loads, which is a judgement about where a family lives, so the audit does not infer one.

## What it cannot see

- It cannot know whether a name is the one the game uses. It checks spelling against the convention, not against the game's own scene objects, characters or map labels.
- It cannot know whether a region segment was chosen well. It has no scene-to-region table and does not read the loader's scene path.
- It cannot see the framework's live registrations. The ten framework ids are a copied list, and the copy will drift when the framework adds or removes one.
- It cannot see registrations elsewhere. It reads the three source files and only the registration forms named above; a new registration path is invisible until this audit learns to read it.
- It deliberately ignores commented-out registrations. A parked creator is not audited, so re-enabling one is the moment its id becomes visible to the audit again.
- It cannot check the shipped level edits outside `test/`. Check 5 covers fixtures only; the `Modding/levels` files are outside this audit.
- It cannot see a deletion or retirement that is not on its list. The set is a fixed list of seven ids — five from #165, one from the lostdreams live review, and one retired by #219 — not a live registry census: an id removed by a later change stays unguarded until it is added to the list, and the check says nothing about ids other specs add or remove. For #219 it only guards the old id in the creator sources and fixtures; the absence of a runtime alias is enforced by the registry itself, not by this text audit.
- It cannot judge semantics. An id can satisfy the pattern and still name the wrong family, the wrong place, or a discriminator that means nothing.

The audit is a spelling and consistency check, not a correctness check. A clean run says the current text follows the stated rules; it does not say the names are the right names.
