# Blasphemous Level Framework Extended

An extension for [Blasphemous](https://store.steampowered.com/app/774361/Blasphemous/) 1 that adds
Level Objects to the Level Framework, so level editors can place surfaces, hazards, props and
interactables the base framework does not provide. It registers 286 Object Creators, from solid
platforms and ladders to traps, doors, background sprites and enemy spawners.

## How object creators are named

Every Object Creator is registered under a string `type` id, and that id is what a level edit refers
to. The mod uses one naming convention for these ids:

```text
<family>-<category(optional)>-<region>-<discriminator(optional)>
```

`-` separates functional segments and a multi-word segment is camelCase, so
`platform-droppable-cistern-2` reads as the second droppable platform in the Desecrated Cistern.
The family names the object's scene role rather than its Unity component, and the region token comes
from the game's own English map name.

The convention is a community guideline, not an enforced grammar: nothing validates a type id at
build time or at runtime, and the vocabularies are open so other mods can extend them.

> [!WARNING]
> Type ids are resolved case-sensitively and a mismatch is silent. A level edit whose `type` differs
> from the registration only in casing is skipped without an error or a log line. No two registered
> ids may differ only in casing.

- If a level edit stopped placing objects after the latest update, the old-to-new id
  mapping: [docs/type-id-migration.md](docs/type-id-migration.md)
- Full convention, family and region vocabulary, and the classification of all 286 ids:
  [docs/level-object-type-ids.md](docs/level-object-type-ids.md)
- The decision and its trade-offs:
  [ADR 0007](docs/adr/0007-object-creator-id-convention.md), which supersedes ADR 0006 on the family
  vocabulary

## Repository layout

| Path | Contents |
| --- | --- |
| `Blasphemous.LevelFrameworkExtended/` | The mod's source, including all object registrations in `LevelFrameworkExtended.cs` |
| `test/` | xUnit tests and level-edit fixtures |
| `resources/` | Level edits shipped with the mod |
| `docs/adr/` | Accepted decisions |
| `docs/agents/` | Repository workflow notes |
| `docs/verification/` | Manual verification records |
| `GLOSSARY.md` | Domain vocabulary |
| `.references/` | Vendored dependencies, read-only |

## Building

The mod targets `net35` and consumes the game's assemblies through NuGet, so a build needs no local
game installation:

```powershell
dotnet restore
dotnet build --configuration Release --no-restore
```

The test project under `test/BloodPlatformGraph.Tests` targets `net8.0` and compiles production
source directly rather than referencing the mod assembly:

```powershell
dotnet test test\BloodPlatformGraph.Tests
```

A successful build copies the plugin and `resources/` into a local `publish/` folder and, when the
game is installed at the conventional Steam path, into the game's `Modding/` directory.

## Formatting

`dotnet_format.bat` restores the solution and applies `dotnet format` across whitespace, style and
info-level diagnostics. Pass a solution or project path to override the auto-detected target:

```powershell
.\dotnet_format.bat
```

## Contributing

Report bugs and request features through
[GitHub issues](https://github.com/EltonZhang777/Blasphemous.LevelFrameworkExtended/issues).
`AGENTS.md` describes the conventions this repository expects for changes and for level-edit work.

## License

[MIT](LICENSE) © 2026 Elton Zhang
