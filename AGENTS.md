## local instructions

See [AGENTS.local.md](AGENTS.local.md)

## Project

`Blasphemous.LevelFrameworkExtended` — a Blasphemous 1 mod built on the ModdingAPI framework that **extends** the _Level Framework_.

## Repository boundary

- `Blasphemous.LevelFrameworkExtended/` is the `net35` Mod project and the only project that ships.
- `Blasphemous.LevelFrameworkExtended.Tests/` is the adjacent `net48` xUnit project. It references the Mod through `ProjectReference`, is non-packable, and its output must never enter the package.
- `resources/` holds the files copied beside the plugin. `PackageMod.targets` owns the publish folder, the zip, and the opt-in game deployment.

## Mandatory constraints

- Game deployment is opt-in: `DeployToGame` is unset by default; set it to `true` with an existing `DevFolder` only when you intend to write to a game installation.
- `README.md` is the authority for install and usage. It is stale in the known ways recorded in ADR 0008; the separate README-repair specification owns the fix.
- Run the tests from the repository root: `dotnet test Blasphemous.LevelFrameworkExtended.Tests --nologo -v q`. The CI baseline is `windows-latest` with the .NET 10 SDK and the `net48` test project.
- The package contains only `plugins/LevelFrameworkExtended.dll`, `data/Blasphemous.NewbieEltonLibs.dll`, and the four `levels/Level Framework Extended/*.json` entries. No test assembly or test dependency may enter it.

## Stack & Dependencies

- Source of `Blasphemous.Framework.Levels` is vendored read-only at `.references/Blasphemous.Framework.Levels/` — read it before touching framework-dependent code.
- **LevelEdit JSON** — one file per scene at `Modding/levels/<ModName>/<Scene>.json`:
  `{ "additions": ObjectData[], "modifications": ObjectData[], "deletions": ObjectData[] }`.
- **ObjectData** fields: `scene` (`decoration`/`layout`/`logic`), `path`, `type` (registered id), `id`, `position`/`rotation`/`scale`, `condition`, `properties[]`.
- **condition** gates an edit: `flag:<id>` · `penitence:<id>` · `gamemode:<id>`; empty string = always apply.
- Scene types map to real scenes: `<level>_DECO` / `<level>_LAYOUT` / `<level>_LOGIC`.
- An `ObjectCreator` = `ILoader` (coroutine `Apply()` → `Result`) + `IModifier` (`Apply(GameObject, ObjectData)`); registered by `ModServiceProvider.RegisterObjectCreator(type, creator)` (see `LevelRegister`).
- Scene paths support `{n}` child-index syntax in `LevelExtensions.FindObject`, `n` being 0-based.

## Build & Deploy

- `ModInfo` (MOD_ID / MOD_NAME / MOD_AUTHOR / MOD_VERSION) is generated at build time from the csproj — do not hand-edit it.


## Agent skills

### Issue tracker

Issues are tracked in GitHub Issues. See `docs/agents/issue-tracker.md`.

### Triage labels

Use the default five canonical triage labels. See `docs/agents/triage-labels.md`.

### Domain docs

Single-context layout with root `GLOSSARY.md` and `docs/adr/`. See `docs/agents/domain.md`.

### Level Framework source

Locate the Level Framework source from a worktree. See `docs/agents/level-framework-source.md`.

### LevelEdit field semantics

Establish how a `LevelEdit` / `ObjectData` field behaves before asserting anything about it. See `docs/agents/leveledit-field-semantics.md`.

### Donor loading

Objects cloned from another scene are addressed by literal name through a dedicated donor loader. See `docs/agents/donor-loading.md`.
