# Blasphemous Level Framework Extended

## Introduction

A BepInEx 5 mod for [Blasphemous](https://store.steampowered.com/app/774361/Blasphemous/) 1 that extends the game's [Level Framework](https://github.com/BrandenEK/Blasphemous.Framework.Levels) with additional Level Objects and Object Creators that level editors can place. It adds 286 Object Creators, including solid platforms, ladders, traps, doors, background sprites, and enemy spawners, and ships example level edits in `resources/`. See the [type-id reference](docs/level-object-type-ids.md) for the full list.

## Getting the code

`main` is the release branch and is far behind `dev`, the development branch. A default clone checks out `main`, so switch to `dev` before you build:

```powershell
git clone https://github.com/EltonZhang777/Blasphemous.LevelFrameworkExtended.git
cd Blasphemous.LevelFrameworkExtended
git switch dev
```

Prefer a short local path without spaces or special characters, for example `C:\Dev\Blasphemous.LevelFrameworkExtended`. This keeps MSBuild property values and command lines simple.

The checkout shape is:

- `Blasphemous.LevelFrameworkExtended/` — the Mod project.
- `Blasphemous.LevelFrameworkExtended.Tests/` — the xUnit test project at the repository root.
- `PackageMod.targets` — the package and opt-in deployment target.
- `resources/` — the level edits shipped in the Mod Package.
- `docs/` — the type-id reference, migration notice, ADRs, agent notes, and verification records.
- `scripts/` — repository checks, including `check-crlf.ps1`.
- `.github/workflows/` — CI and release workflows.
- `AGENTS.md`, `GLOSSARY.md`, `LICENSE`, and `README.md` — repository conventions, domain vocabulary, license, and this file.
- `test/properties-contract-d08z01s01/` — contract fixtures. Other level-edit fixtures are also under `test/`, but the test project is not.
- `.references/` — local-only vendored Level Framework source. It is not in a fresh clone.
- `publish/` — build output. Git ignores it.

## Prerequisites

- Windows 10 or 11 (64-bit). The game and BepInEx are Windows-only.
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0). Run `dotnet --list-sdks`; the output must include a `10.x` line. The repository has no `global.json` pin, so there is no repository-specific SDK version to install.
- NuGet access to nuget.org and the BepInEx package feed. The repository's `NuGet.Config` adds `https://nuget.bepinex.dev/v3/index.json`, so restore needs no extra setup.
- [Git for Windows](https://git-scm.com/download/win). Run `git --version` to confirm it is installed.
- PowerShell. Windows 10 and 11 include it, and every command block in this README uses it.
- Optional: Visual Studio 2022 or Visual Studio Code with C# support. The command-line tools are enough.
- The game is not required to build or test. You need it only for opt-in deployment and in-game verification.

## Getting started

You can install a release without the .NET SDK, or build the mod from source.

### Install a release

1. Install BepInEx 5 (x64) into the game folder. Follow the [BepInEx installation guide](https://docs.bepinex.dev/articles/user_guide/installation/index.html).
2. Install the two mods this mod depends on: [Blasphemous ModdingAPI](https://github.com/BrandenEK/Blasphemous.ModdingAPI/releases) 3.0.1 or newer and [Blasphemous Framework.Levels](https://github.com/BrandenEK/Blasphemous.Framework.Levels/releases) 0.2.0 or newer. The [Blasphemous Mod Installer](https://github.com/BrandenEK/Blasphemous.Modding.Installer) installs both; if you install manually, follow each release page.
3. Download `LevelFrameworkExtended.zip` from the [Releases page](https://github.com/EltonZhang777/Blasphemous.LevelFrameworkExtended/releases).
4. Extract the zip into `<game>\Modding\`. The zip contains `plugins/LevelFrameworkExtended.dll`, `data/Blasphemous.NewbieEltonLibs.dll`, and `levels/Level Framework Extended/*.json`.
5. Launch the game.
6. Open `<game>\BepInEx\LogOutput.log` and check for `Loading [Level Framework Extended <version>]` and `Registering mod: Blasphemous.LevelFrameworkExtended (<version>)`. The version may differ. Also check that there are no `Failed to load` errors.

### Build and run from source

1. Restore the solution: `dotnet restore Blasphemous.LevelFrameworkExtended.sln`.
2. Build the default package: `dotnet build Blasphemous.LevelFrameworkExtended.sln --configuration Release --no-restore -p:DeployToGame=false`.
3. Run the solution-level tests after the Release build: `dotnet test Blasphemous.LevelFrameworkExtended.sln --configuration Release --no-build`.
4. Check the success signals: the build exits 0, `publish\LevelFrameworkExtended.zip` exists, the test summary reports **0 failed**. Check that it also reports a **non-zero total**; a total of 0 means the adapter did not discover the tests. The default build does not write to the game.

CI runs the same solution-level test gate after its Release build.

> [!NOTE]
> Game deployment is opt-in. The default build uses `DeployToGame=false`, creates the Mod Package under `publish\`, and does not touch the game.

See [Build, test, and deploy](#build-test-and-deploy) for package inspection, formatting, and opt-in deployment.

## Build, test, and deploy

Run every command from the repository root. The build commands target the solution, not the Mod project alone, because the packaging target reads solution-relative resources.

### Build and test

```powershell
dotnet restore Blasphemous.LevelFrameworkExtended.sln
dotnet build Blasphemous.LevelFrameworkExtended.sln --configuration Release --no-restore -p:DeployToGame=false
dotnet test Blasphemous.LevelFrameworkExtended.sln --configuration Release --no-build
```

Restore once, then use `--no-restore` for later builds. The solution-level test command is the gate CI runs. For a faster inner loop, `AGENTS.md` names the project-level `dotnet test Blasphemous.LevelFrameworkExtended.Tests --nologo -v q`; it rebuilds the test project in Debug, so it does not exercise the Release gate or the Release package.

### Inspect the Mod Package

```powershell
tar -tf .\publish\LevelFrameworkExtended.zip
```

The archive contains:

- `plugins/LevelFrameworkExtended.dll`
- `data/Blasphemous.NewbieEltonLibs.dll`
- `levels/Level Framework Extended/*.json` (four level edits)

If `tar` is not available, extract the zip to a temporary folder and list the files:

```powershell
$temp = Join-Path $env:TEMP "LevelFrameworkExtended-package"
Expand-Archive -Path .\publish\LevelFrameworkExtended.zip -DestinationPath $temp -Force
Get-ChildItem $temp -Recurse -File
```

### Format

```powershell
dotnet format Blasphemous.LevelFrameworkExtended.sln whitespace --verify-no-changes
dotnet format Blasphemous.LevelFrameworkExtended.sln style --severity warn --verify-no-changes
```

CI runs both commands, and both must exit 0. `dotnet_format.bat` is a local convenience wrapper; it is not the CI gate.

### Deploy to the game (opt-in)

```powershell
dotnet build Blasphemous.LevelFrameworkExtended.sln --configuration Release -p:DeployToGame=true -p:DevFolder="C:\Program Files (x86)\Steam\steamapps\common\Blasphemous\Modding\" --no-restore
```

`DevFolder` must point at the game's `Modding\` directory. The default Steam path above is only an example. The trailing backslash inside the quotes is intentional. The default `DeployToGame=false` never touches the game.

### Continuous integration

CI runs on Windows with the .NET 10 SDK. It builds and tests every push to `main` and every pull request, and checks CRLF line endings and formatting. See [`.github/workflows/`](.github/workflows/).

## Object creator ids (for level editors)

> [!WARNING]
> Type ids are resolved case-sensitively, and a mismatch is silent. A level edit whose `type` differs from the registration only in casing is skipped without an error or a log line.

If an update breaks an existing level edit, the old-to-new id mapping is in [`docs/type-id-migration.md`](docs/type-id-migration.md).

The full reference is [`docs/level-object-type-ids.md`](docs/level-object-type-ids.md). The decision and its trade-offs are in [ADR 0007](docs/adr/0007-object-creator-id-convention.md).

## Repository layout

| Path | Contents |
| --- | --- |
| `Blasphemous.LevelFrameworkExtended.sln` | The solution that contains the Mod and test projects. |
| `Blasphemous.LevelFrameworkExtended/` | The Mod source, including object registrations. |
| `Blasphemous.LevelFrameworkExtended.Tests/` | The xUnit tests that reference the Mod. |
| `PackageMod.targets` | The package and opt-in deployment target. |
| `resources/` | The level edits shipped in the Mod Package. |
| `docs/` | The type-id reference, migration notice, ADRs, agent notes, and verification records. |
| `scripts/` | Repository checks, including `check-crlf.ps1`. |
| `.github/workflows/` | CI and release workflows. |
| `AGENTS.md` | Repository conventions for contributors and agents. |
| `GLOSSARY.md` | Domain vocabulary. |
| `LICENSE` | MIT. |
| `test/properties-contract-d08z01s01/` | Contract fixtures; the test project is no longer under `test/`. |
| `.references/` | Local-only vendored Level Framework source; not in a fresh clone. |
| `publish/` | Build output; ignored by Git. |

## Contributing

Report bugs and request features through [GitHub Issues](https://github.com/EltonZhang777/Blasphemous.LevelFrameworkExtended/issues). Search existing issues first, and open an issue before non-trivial work.

Read [`AGENTS.md`](AGENTS.md) for the repository conventions. This section covers only the contribution flow.

Fork the repository, clone your fork, and add the upstream remote:

```powershell
git clone https://github.com/<your-user>/Blasphemous.LevelFrameworkExtended.git
cd Blasphemous.LevelFrameworkExtended
git remote add upstream https://github.com/EltonZhang777/Blasphemous.LevelFrameworkExtended.git
```

Create a branch from `dev` and open a pull request against `dev`:

```powershell
git switch dev
git switch -c <branch> origin/dev
```

`main` is release-only. Maintainers may chain pull requests to feature branches. CI validates every pull request with the Windows/.NET 10 build, tests, CRLF check, and both formatting gates.

## License

MIT. See [`LICENSE`](LICENSE).
