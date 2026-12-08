# LevelEdit Field Semantics Walkthrough Verification

Scope: an independent read-only walkthrough of the guide `docs/agents/leveledit-field-semantics.md`, performed three times with one field question per run, followed by a programmatic anchor check of every citation in that guide.

Verification revision: `ef39c37400c5f6ae0d7a0b108471cbb6eac65a6f`. This is the complete 40-character revision every observation in this record was made at. The guide under test records its own revision separately at `docs/agents/leveledit-field-semantics.md:9`; the difference and its effect are covered under "Known boundaries".

The reader did not write `docs/agents/leveledit-field-semantics.md`. The guide is a tracked document already present at this revision; this record only reports what reading it produced.

## Environment

- OS: Microsoft Windows 11 Home, version 10.0.26300, build 26300.
- Shell: PowerShell 7.6.10; `git version 2.53.0.windows.1`; Node.js used only for the citation extraction in the anchor check.
- Worktree: `C:\Users\28090\Documents\GitHub\Blasphemous.LevelFrameworkExtended\.wt\issue-76-slot-2`.
- Branch: `issue-79-field-semantics-walkthrough`.
- HEAD: `ef39c37400c5f6ae0d7a0b108471cbb6eac65a6f`.
- Runtime component: none. This walkthrough is document reading plus file-and-line resolution. No build, no test run, no plugin deployment and no game launch were performed, so the record makes no runtime claim. `dotnet build` and `dotnet test` were deliberately not run; this ticket changes documentation only.
- Vendored framework source: read-only copy at `C:\Users\28090\Documents\GitHub\Blasphemous.LevelFrameworkExtended\.references\Blasphemous.Framework.Levels`, reached through the route the guide names, not through a worktree-relative path. The route's presence check printed `PRESENT C:\Users\28090\Documents\GitHub\Blasphemous.LevelFrameworkExtended\.references\Blasphemous.Framework.Levels`, and the nested checkout reports HEAD `34c69ad099bcea1dcdae2972b2b00a392c216715`, equal to the pin recorded at `docs/agents/level-framework-source.md:67`.

## Inputs

- Entry point for every run: `AGENTS.md` at this revision, opened first and alone.
- The document under test: `docs/agents/leveledit-field-semantics.md` (140 lines at this revision).
- The route to vendored sources: `docs/agents/level-framework-source.md`, named by the guide at `docs/agents/leveledit-field-semantics.md:11`.
- Vendored files read during the runs: `ObjectData.cs`, `LevelFramework.cs`, `LevelExtensions.cs`.
- Repository sources read during the runs: `AGENTS.md`, `GLOSSARY.md`, `Blasphemous.LevelFrameworkExtended/LevelFrameworkExtended.cs`, `Blasphemous.LevelFrameworkExtended/ObjectModifiers/EmptyModifier.cs`, `Blasphemous.LevelFrameworkExtended/ObjectLoaders/EmptyObjectLoader.cs`, `Blasphemous.LevelFrameworkExtended/Patches/LevelEditLoader.cs`, `docs/verification/empty-object-creator.md`.
- Shipped-level corpus: the four files under `resources/levels/Level Framework Extended/` (`D01Z04S18.json`, `D04Z03S01.json`, `D17Z01S01.json`, `D17Z01S05.json`).
- Fixture corpus: the level files under `test/`, specifically `test/empty-object-creator-d01z04s19/D01Z04S19.json` and `test/empty-object-creator-d01z01s01/D01Z01S01.json`.

## Method of the three runs

Each run was started again from the entry point: `AGENTS.md` was the first file opened, and the pointer the run followed was whatever that file supplied for field-behaviour work. The three questions were taken from the task as given and were not looked up anywhere in the repository or any tracker. The same reader performed all three runs; independence between runs was enforced by restarting at `AGENTS.md` and re-following the pointer, not by using different readers.

The vendored location was resolved once with the locator step the route document fixes, executed from the worktree root:

```powershell
$canonicalRoot = Split-Path -Parent (git rev-parse --path-format=absolute --git-common-dir)
$relativeTarget = '.references/Blasphemous.Framework.Levels'
$target = Join-Path $canonicalRoot $relativeTarget
$pin = '34c69ad099bcea1dcdae2972b2b00a392c216715'
```

The presence assertion then printed `PRESENT` for the flattened on-disk shape, and `git -C $target rev-parse HEAD` returned the pin. Every vendored citation below was read from that copy.

## Run 1 — `scene` and `path` in a `modifications` entry

Question as given: "In a `modifications` entry, what do `scene` and `path` do, and do I have to supply both?"

Entry point: `AGENTS.md`, opened first.

Pointer that led onward: the `### LevelEdit field semantics` bullet at `AGENTS.md:43-45`, whose text is "Establish how a `LevelEdit` / `ObjectData` field behaves before asserting anything about it. See `docs/agents/leveledit-field-semantics.md`." That is the only pointer in the entry point that addresses field behaviour; the entry point also points at `docs/agents/level-framework-source.md` at `AGENTS.md:39-41`, which the guide later uses for the vendored route.

What was actually read, in order: `AGENTS.md`; then `docs/agents/leveledit-field-semantics.md`; then the declaration at `ObjectData.cs:16-39` for the scope comment; then the modification path `LevelFramework.cs:150-166` with its helpers `LevelFramework.cs:196-212`, `LevelFramework.cs:217-226` and `LevelExtensions.cs:15-18`; then the shipped-level corpus; then the fixture corpus.

Observations from those reads:

- `ObjectData.cs:18-21` carries one comment over both fields: "Required for modifications and deletions to locate them in the scene". The reader treated it as scope information only.
- `LevelFramework.cs:157` passes `modification.scene` to `GetSceneFromObjectData`, and `LevelFramework.cs:158` passes `modification.path` to `scene.FindObject`.
- `LevelExtensions.cs:15-18` is the `FindObject(this Scene ...)` overload that the path is handed to; `LevelExtensions.cs:23-50` walks the path segments, including the `{n}` child-index form.
- The four shipped level files contain only an `additions` array (grep over `resources/levels/Level Framework Extended/*.json` matched `"additions": [` at line 2 in each file and no `modifications` or `deletions` key). The shipped corpus therefore supplied no modification example.
- `test/empty-object-creator-d01z04s19/D01Z04S19.json:17-18` is a modification entry that writes `"scene": "decoration"` and `"path": "MIDDLEGROUND/AfterPlayer/AltarExterior/penitent-station-spritesheet_12"` in its own text.

Terminal state reached: the state the guide names `Agreement` (its worked instance headed "Agreement — `scene` and `path` on a modification", `docs/agents/leveledit-field-semantics.md:106`). The run landed there because the modification path reads both fields at `LevelFramework.cs:157-158` and one modification example writes both at `test/empty-object-creator-d01z04s19/D01Z04S19.json:17-18`.

Citations produced by this run:

- `ObjectData.cs:18-21` — the declaration comment scoping `scene` and `path` to modifications and deletions.
- `LevelFramework.cs:157` — `modification.scene` passed to scene resolution.
- `LevelFramework.cs:158` — `modification.path` passed to the object lookup.
- `LevelFramework.cs:157-158` — both reads on the modification path.
- `LevelExtensions.cs:15-18` — the lookup the path is handed to.
- `test/empty-object-creator-d01z04s19/D01Z04S19.json:17-18` — a modification entry writing `scene` and `path` in its own text.
- `GLOSSARY.md:19` — the glossary entry that ties modifications and deletions to `scene` and `path`.

Final statement the run would give: "For a modification, `scene` and `path` are what select the Original Object: the modification path reads both (`LevelFramework.cs:157-158`), and the modification entry in `test/empty-object-creator-d01z04s19/D01Z04S19.json:17-18` writes both."

Note on the second half of the question: this run produced the statement above and no separate statement that both fields are obligatory. The state it reached licensed the cited identification claim; a "you must supply both" claim is not part of what this run produced.

## Run 2 — `scene` and `path` on an `additions` entry

Question as given: "Do `additions` entries need `scene` and `path`?"

Entry point: `AGENTS.md`, opened first again.

Pointer that led onward: the same `### LevelEdit field semantics` bullet at `AGENTS.md:43-45`, leading to `docs/agents/leveledit-field-semantics.md`. No other pointer in the entry point addresses field behaviour.

What was actually read: `AGENTS.md`; `docs/agents/leveledit-field-semantics.md`; the declaration at `ObjectData.cs:16-39`; the addition path `LevelFramework.cs:134-148`; the mod's registration of the `empty` creator and its loader and modifier; the shipped-level corpus; the fixture corpus.

Observations from those reads:

- `LevelFramework.cs:136-139` filters on `condition` and looks the entry up in `_objects` by `type`; `LevelFramework.cs:144-146` instantiates the stored object and applies the base modifier and the registered modifier. Neither `scene` nor `path` appears on the addition path.
- `Blasphemous.LevelFrameworkExtended/ObjectModifiers/EmptyModifier.cs:13` is an `Apply` with an empty body.
- `empty` is registered at `Blasphemous.LevelFrameworkExtended/LevelFrameworkExtended.cs:24` with `new EmptyObjectLoader()` and `new EmptyModifier()`; `Blasphemous.LevelFrameworkExtended/ObjectLoaders/EmptyObjectLoader.cs:13` returns `null` as its `Result`, so no stored object exists for the type and `LevelFramework.cs:138-139` skips the entry.
- The four shipped level files write neither `scene` nor `path` on any entry (grep for `"(scene|path)"` over `resources/levels/Level Framework Extended/*.json` returned no match).
- `test/empty-object-creator-d01z04s19/D01Z04S19.json:6-7` is an addition entry that supplies `"scene": "decoration"` and `"path": "MIDDLEGROUND/AfterPlayer/Walls/penitent-station-spritesheet_20"`.

Terminal state reached: the state the guide names `Not used` (its worked instance headed "Not used — `scene` and `path` on an addition", `docs/agents/leveledit-field-semantics.md:112`). The run landed there because the addition path never reads either field, and one addition example supplies both anyway.

Citations produced by this run:

- `ObjectData.cs:18-21` — the declaration comment, read for scope.
- `LevelFramework.cs:134-148` — the whole addition path.
- `LevelFramework.cs:136-139` — condition filter and lookup by `type`.
- `LevelFramework.cs:138-139` — the stored-object lookup that skips the `empty` entry.
- `LevelFramework.cs:144-146` — instantiation and modifier application.
- `Blasphemous.LevelFrameworkExtended/ObjectModifiers/EmptyModifier.cs:13` — the empty `Apply` body.
- `Blasphemous.LevelFrameworkExtended/LevelFrameworkExtended.cs:24` — the `empty` creator registration.
- `Blasphemous.LevelFrameworkExtended/ObjectLoaders/EmptyObjectLoader.cs:13` — `Result` returns `null`.
- `test/empty-object-creator-d01z04s19/D01Z04S19.json:6-7` — an addition entry supplying both fields.
- `docs/verification/empty-object-creator.md:151` — the existing verification record for this fixture, which the guide points at for the same conclusion for this edit kind.

Final statement the run would give: "`scene` and `path` have no effect for an addition: the addition path (`LevelFramework.cs:134-148`) reads neither, and `test/empty-object-creator-d01z04s19/D01Z04S19.json:6-7` supplies both to an addition."

## Run 3 — `path` in a `deletions` entry

Question as given: "What value should `path` carry in a `deletions` entry?"

Entry point: `AGENTS.md`, opened first again.

Pointer that led onward: the same `### LevelEdit field semantics` bullet at `AGENTS.md:43-45`, leading to `docs/agents/leveledit-field-semantics.md`.

What was actually read: `AGENTS.md`; `docs/agents/leveledit-field-semantics.md`; the declaration at `ObjectData.cs:16-39`; the deletion path `LevelFramework.cs:168-175` and the helper `LevelFramework.cs:180-191`, including the lookup at `LevelFramework.cs:186` and `LevelExtensions.cs:55`; the shipped-level corpus; the fixture corpus.

Observations from those reads:

- `LevelFramework.cs:170-173` groups deletion entries by `scene`, resolves the scene, and passes each entry's `path` to `DisableObjectGroup`; `LevelFramework.cs:186` resolves those paths against the scene's root objects. The code therefore reads `path` on the deletion path.
- The four shipped files under `resources/levels/Level Framework Extended/` declare an `additions` array at line 2 and no `deletions` array at all, so the shipped corpus contains no deletion entry.
- `test/empty-object-creator-d01z04s19/D01Z04S19.json:63` and `test/empty-object-creator-d01z01s01/D01Z01S01.json:63` each hold `"deletions": []`.

Terminal state reached: the state the guide names `Unknown` (its worked instance headed "Unknown — `path` on a deletion", `docs/agents/leveledit-field-semantics.md:118`). The run landed there because the deletion path consumes `path` and no example in either corpus carries a deletion entry, so no practice confirms or contradicts the effect.

Citations produced by this run:

- `ObjectData.cs:18-21` — the declaration comment, read for scope.
- `LevelFramework.cs:168-175` — the deletion path.
- `LevelFramework.cs:170-173` — grouping by `scene` and passing each entry's `path` to the disabling helper.
- `LevelFramework.cs:186` — resolving those paths against the scene's root objects.
- `resources/levels/Level Framework Extended/D01Z04S18.json:2`, `resources/levels/Level Framework Extended/D04Z03S01.json:2`, `resources/levels/Level Framework Extended/D17Z01S01.json:2`, `resources/levels/Level Framework Extended/D17Z01S05.json:2` — an `additions` array at line 2 in each, and no deletion entry anywhere.
- `test/empty-object-creator-d01z04s19/D01Z04S19.json:63` and `test/empty-object-creator-d01z01s01/D01Z01S01.json:63` — empty `deletions` arrays.

Question this run produced, in the shape the guide fixes (`docs/agents/leveledit-field-semantics.md:67-78`), with no answer supplied by the reader:

```text
Edit kind: deletion, no inheritance marker
Sources consulted:
  - LevelFramework.cs:170-173, via docs/agents/level-framework-source.md — the deletion path groups entries by scene and passes each entry's path to the disabling helper
  - LevelFramework.cs:186, via docs/agents/level-framework-source.md — the helper resolves that path against the scene's root objects
  - test/empty-object-creator-d01z04s19/D01Z04S19.json:63 — the deletions array is empty
  - test/empty-object-creator-d01z01s01/D01Z01S01.json:63 — the deletions array is empty
  - resources/levels/Level Framework Extended/D01Z04S18.json:2 — the file declares an additions array at line 2 and declares no deletions array anywhere
Open question: do you have a deletion entry, in any level file you maintain, whose path you intend to use, so that the practice for `path` on a deletion can be checked against it?
```

## Anchor check at the verification revision

### Extraction and resolution

The check was run over the whole guide, not by eye. A Node.js script read `docs/agents/leveledit-field-semantics.md` and extracted every citation token of the form `<file>:<line>` or `<file>:<start>-<end>` from two places: backticked spans (the ordinary inline form) and the lines of the fenced question block that begin with `- `. It then resolved each token: a bare framework file name (`ObjectData.cs`, `LevelFramework.cs`, `LevelExtensions.cs`) was resolved under the vendored root reached through `docs/agents/level-framework-source.md` at pin `34c69ad099bcea1dcdae2972b2b00a392c216715`; every other token was resolved as a repository-relative path. For each token the script read the cited file at the cited line, or at both ends of the cited range, and printed the text.

### Results

- Citation occurrences in the guide: 58.
- Distinct locations: 43.
- Occurrences that resolved: 58.
- Distinct locations that resolved: 43.
- Failed: 0.

Every one of the 43 distinct locations was then compared against the description the guide gives of it in the same sentence. All 43 matched: each cited line is the line the guide says it is. No citation was missing a file, and no cited line fell past the end of its file.

### The 43 distinct locations

Text in the table is the cited line's actual content; `... → ...` marks the first and last line of a cited range.

| Citation | Resolves | Cited line text |
|---|---|---|
| `ObjectData.cs:16` | yes | `public class ObjectData` |
| `AGENTS.md:14` | yes | ``- **ObjectData** fields: `scene` (`decoration`/`layout`/`logic`), `path`, `type` (registered id), `id`, `position`/`rotation`/`scale`, `condition`, `properties[]`.`` |
| `ObjectData.cs:18` | yes | `/// <summary> Required for modifications and deletions to locate them in the scene </summary>` |
| `LevelFramework.cs:157` | yes | `Scene scene = GetSceneFromObjectData(level, modification.scene);` |
| `docs/agents/level-framework-source.md:67` | yes | ``- Commit `34c69ad099bcea1dcdae2972b2b00a392c216715` `` |
| `ObjectData.cs:8-10` | yes | `[JsonProperty] public readonly ObjectData[] additions = [];` ... → `[JsonProperty] public readonly ObjectData[] deletions = [];` |
| `Blasphemous.LevelFrameworkExtended/Patches/LevelEditLoader.cs:111` | yes | `internal const string PrevType = "$prev";` |
| `ObjectData.cs:16-39` | yes | `public class ObjectData` ... → `}` |
| `ObjectData.cs:18-21` | yes | `/// <summary> Required for modifications and deletions to locate them in the scene </summary>` ... → `[JsonProperty] public readonly string path;` |
| `LevelFramework.cs:134-148` | yes | `private void AddObjects(IEnumerable<ObjectData> objects)` ... → `}` |
| `LevelFramework.cs:150-166` | yes | `private void ModifyObjects(IEnumerable<ObjectData> objects, string level)` ... → `}` |
| `LevelFramework.cs:168-175` | yes | `private void DeleteObjects(IEnumerable<ObjectData> objects, string level)` ... → `}` |
| `LevelFramework.cs:196-212` | yes | `private bool CheckCondition(string condition)` ... → `}` |
| `LevelFramework.cs:217-226` | yes | `private Scene GetSceneFromObjectData(string level, string scene)` ... → `}` |
| `LevelFramework.cs:180-191` | yes | `private void DisableObjectGroup(Scene scene, IEnumerable<string> disabledObjects)` ... → `}` |
| `LevelExtensions.cs:15-18` | yes | `public static GameObject FindObject(this Scene scene, string path, bool shouldDisableRoots)` ... → `}` |
| `LevelExtensions.cs:55` | yes | `public static Dictionary<string, Transform> FindRoots(this Scene scene, bool shouldDisableRoots)` |
| `Blasphemous.LevelFrameworkExtended/Blasphemous.LevelFrameworkExtended.csproj:41` | yes | `<Resources Include="$(SolutionDir)\resources\**\*.*" />` |
| `Blasphemous.LevelFrameworkExtended/Blasphemous.LevelFrameworkExtended.csproj:53` | yes | `<Copy SourceFiles="@(Resources)" DestinationFolder="$(PublishFolder)\%(RecursiveDir)" SkipUnchangedFiles="true" />` |
| `AGENTS.md:12` | yes | ``- **LevelEdit JSON** — one file per scene at `Modding/levels/<ModName>/<Scene>.json`:`` |
| `Blasphemous.LevelFrameworkExtended/Patches/LevelEditLoader.cs:98-99` | yes | `json = ExpandLevelEdit(json, logError, Path.GetFileName(path));` ... → `edits.Add(Path.GetFileNameWithoutExtension(path), json.ToObject(levelEditType));` |
| `Blasphemous.LevelFrameworkExtended/Patches/LevelEditLoader.cs:183` | yes | `JObject expanded = MergeIntoCopy(previous, levelEditEntry, occupancy, renameIds);` |
| `Blasphemous.LevelFrameworkExtended/Patches/LevelEditLoader.cs:207-239` | yes | `private static JObject MergeIntoCopy(JObject previous, JObject entry, HashSet<string> occupancy, bool renameIds)` ... → `}` |
| `LevelFramework.cs:158` | yes | `GameObject existingObject = scene.FindObject(modification.path, false);` |
| `test/empty-object-creator-d01z04s19/D01Z04S19.json:17-18` | yes | `"scene": "decoration",` ... → `"path": "MIDDLEGROUND/AfterPlayer/AltarExterior/penitent-station-spritesheet_12",` |
| `LevelFramework.cs:157-158` | yes | `Scene scene = GetSceneFromObjectData(level, modification.scene);` ... → `GameObject existingObject = scene.FindObject(modification.path, false);` |
| `GLOSSARY.md:19` | yes | ``**Original Object**: A Level Framework target that already exists in the baseline Unity scene; modifications and deletions locate it by `scene` and `path`.`` |
| `LevelFramework.cs:136-139` | yes | `foreach (var addition in objects.Where(x => CheckCondition(x.condition)))` ... → `continue;` |
| `LevelFramework.cs:144-146` | yes | `GameObject newObject = Object.Instantiate(storedObject, CurrentObjectHolder);` ... → `modifier.Apply(newObject, addition);` |
| `Blasphemous.LevelFrameworkExtended/ObjectModifiers/EmptyModifier.cs:13` | yes | `public void Apply(GameObject gameObject, ObjectData data) { }` |
| `Blasphemous.LevelFrameworkExtended/LevelFrameworkExtended.cs:24` | yes | `new LevelObject("empty",` |
| `Blasphemous.LevelFrameworkExtended/ObjectLoaders/EmptyObjectLoader.cs:13` | yes | `public GameObject Result => null;` |
| `LevelFramework.cs:138-139` | yes | `if (!_objects.TryGetValue(addition.type, out GameObject storedObject))` ... → `continue;` |
| `test/empty-object-creator-d01z04s19/D01Z04S19.json:6-7` | yes | `"scene": "decoration",` ... → `"path": "MIDDLEGROUND/AfterPlayer/Walls/penitent-station-spritesheet_20",` |
| `docs/verification/empty-object-creator.md:151` | yes | Chinese line, translated in this record: `empty` does not support additions; additions are collected by `type` alone, and `scene`, `path` and `properties` do not participate in that failure path. |
| `LevelFramework.cs:170-173` | yes | `foreach (var deletion in objects.Where(d => CheckCondition(d.condition)).GroupBy(d => d.scene))` ... → `DisableObjectGroup(scene, deletion.Select(x => x.path));` |
| `LevelFramework.cs:186` | yes | `foreach (GameObject obj in disabledObjects.Select(rootObjects.FindObject))` |
| `resources/levels/Level Framework Extended/D01Z04S18.json:2` | yes | `"additions": [` |
| `resources/levels/Level Framework Extended/D04Z03S01.json:2` | yes | `"additions": [` |
| `resources/levels/Level Framework Extended/D17Z01S01.json:2` | yes | `"additions": [` |
| `resources/levels/Level Framework Extended/D17Z01S05.json:2` | yes | `"additions": [` |
| `test/empty-object-creator-d01z04s19/D01Z04S19.json:63` | yes | `"deletions": []` |
| `test/empty-object-creator-d01z01s01/D01Z01S01.json:63` | yes | `"deletions": []` |

### Notes on two of the resolutions

- `docs/agents/level-framework-source.md:67` resolves to the commit line of the pin recorded for the vendored release, which is the same commit the vendored copy's nested HEAD reports. The guide's statement that this document owns the pin is therefore borne out at the cited line.
- `docs/verification/empty-object-creator.md:151` resolves and does say, at that line, that additions are collected by `type` alone. Its own final clause limits `scene`, `path` and `properties` to "that failure path" (the `empty` addition's unmet stored-object lookup). The guide's paraphrase of the sentence is exact; whether that sentence also supports a wider finding about additions is the guide's inference, not this record's.

## Observations and claims

This section keeps what was run and seen apart from what is concluded; each conclusion names the observation that supports it.

Observation: `AGENTS.md` was opened first in each of the three runs, and the `### LevelEdit field semantics` bullet at `AGENTS.md:43-45` was the only pointer in that file to a document about field behaviour.

Claim: the entry point led to the document that answers field-behaviour questions in all three runs, and the pointer was the same in each — `AGENTS.md:43-45`, naming `docs/agents/leveledit-field-semantics.md`. Supported by that observation.

Observation: in each run the guide's own text sent the reader to `docs/agents/level-framework-source.md` for the vendored root, the locator step printed `PRESENT`, and the nested HEAD equalled the pin.

Claim: the vendored citations in the guide's worked instances are reachable through the route the guide names, and they were read from the pinned copy rather than from a worktree-relative path or from memory. Supported by the locator output and the nested HEAD read.

Observation: Run 1 read the modification path and one modification example and produced the `Agreement` instance's statement; Run 2 read the addition path and one addition example and produced the `Not used` finding; Run 3 read the deletion path and found no deletion entry in either corpus and produced the `Unknown` question.

Claim: the three questions chosen for this walkthrough landed in three different terminal states, and each landing was reached by following the guide's sequence from the classified edit kind rather than from the declaration comment. Supported by the reads listed under each run; each landing is recorded against the reads made in that run.

Observation: the shipped-level corpus contains only `additions` arrays, so the shipped practice contributes no modification and no deletion example.

Claim: no conclusion in the three runs rests on the shipped-level corpus; the modification and addition runs rest on fixtures and the deletion run rests on fixture silence. Supported by the grep over `resources/levels/Level Framework Extended/*.json`.

Claims this record is not making: that the guide's field conclusions are correct in general; that any field is required in any edit kind; and that the guide's sequence has been tested against a runtime. The record reports the walkthroughs and the citation resolutions only.

## Known boundaries

- No runtime component. Nothing was executed beyond file reads, text searches and read-only git queries, so no statement in this record is evidence about what the game does. The three terminal states are states of reading, not observations of a running game.
- The guide records its own revision at `docs/agents/leveledit-field-semantics.md:9` as `020c48e00bc22f62d1974ae1270e811f885723fb`, which is not this record's verification revision. `git diff --stat 020c48e00bc22f62d1974ae1270e811f885723fb..ef39c37400c5f6ae0d7a0b108471cbb6eac65a6f` lists only two files: `AGENTS.md` (+4 lines) and `docs/agents/leveledit-field-semantics.md` (+140 lines). The `AGENTS.md` hunk starts at line 39 and appends the two new bullets at the end, so `AGENTS.md:12` and `AGENTS.md:14` point at the same text at both revisions. No other cited file changed between them, so the anchor check's results above are equally valid at both revisions; the check itself was run against the working tree at this record's verification revision.
- The anchor check verifies that each citation resolves and that the cited line says what the guide describes. It does not verify the guide's inferences from those lines, and it cannot: an inference is not a location.
- The reader performed all three runs. Each run was started again from `AGENTS.md`, but the same reader conducted the later runs, so they were not performed in ignorance of the earlier ones.
- The guide under test carries a worked instance for each of the three questions, so no run met its question in a guide-free state; each state was checked against the cited vendored code and corpora, and the reads recorded under each run are that check.
- The entry point's other pointers were not needed by any run: the pointers to `docs/agents/domain.md`, `docs/agents/issue-tracker.md` and `docs/agents/triage-labels.md` were not followed, because no run required them. The pointer at `AGENTS.md:3` names `AGENTS.local.md`, which is absent from the worktree at this revision; no run depended on it. The GitHub issue tracker was not consulted at any point, and no note describing an expected outcome was searched for.
- `docs/verification/empty-object-creator.md:151` is a Chinese sentence; this record translates it and does not reproduce the original characters.

## Self-checks on this record

- Revision strings used: `ef39c37400c5f6ae0d7a0b108471cbb6eac65a6f` (40 characters), `34c69ad099bcea1dcdae2972b2b00a392c216715` (40 characters), `020c48e00bc22f62d1974ae1270e811f885723fb` (40 characters). No abbreviated revision string is used as an identifier anywhere in this record.
- Every citation in this record was resolved with the same extraction and line-read procedure used for the guide; the record cites only locations verified to exist at `ef39c37400c5f6ae0d7a0b108471cbb6eac65a6f`, plus the three full revisions above. The one repository file named without a line that does not exist at this revision is `AGENTS.local.md`, and this record names it as absent.
- The record contains no CJK characters; it is English-only, as stated.
- Working-tree check: `git status --porcelain` reports exactly one added file, `docs/verification/leveledit-field-semantics.md`, and nothing else.
