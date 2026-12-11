# ADR 0008: Adopt the net48 test project and Windows CI baseline

- Status: Accepted
- Date: 2026-12-11

## Context

The repository previously tested the Mod through a `net8.0` project that compiled selected production source files directly and restored the net35 Unity and framework packages with `PackageDownload` and HintPaths. ADR 0003 records that design and its limits. The template baseline requires an adjacent `net48` test project that references the real Mod, a Windows/.NET 10 CI baseline, a release workflow split from the build workflow, and package ownership by a root targets file. The repository owner approved moving the test project to the repository root instead of keeping it under `test/`.

## Decision

- The test project lives at `Blasphemous.LevelFrameworkExtended.Tests/Blasphemous.LevelFrameworkExtended.Tests.csproj`. It targets `net48`, references `Blasphemous.LevelFrameworkExtended/Blasphemous.LevelFrameworkExtended.csproj` through `ProjectReference`, uses xUnit 2.4.1 with the .NET Framework reference assemblies, and is non-packable.
- The Mod project exposes internals to the test assembly through `InternalsVisibleTo` so the liquid modifier configuration tests do not need a source link.
- The Mod remains `net35`. Packaging and deployment move to the root `PackageMod.targets`: a build writes `publish/<TargetName>/` and `publish/<TargetName>.zip`, and game deployment only happens when `DeployToGame=true` and an existing `DevFolder` is supplied.
- CI runs on `windows-latest` with the .NET 10 SDK. `build.yml` validates pushes to `main` with the CRLF gate, both `dotnet format` gates, a Release build, and the tests. `validate-pr.yml` runs independent read-only build and formatting jobs on pull requests. `release.yml` validates a SemVer tag, requires the tagged commit to be contained in `origin/main`, builds with a tag-derived version, creates or updates a draft release, and publishes to NuGet through OIDC login when `NUGET_USERNAME` is configured. `discord.yml` announces published, non-draft, non-prerelease releases and skips a missing webhook.
- `AGENTS.md` records the repository boundary and the mandatory constraints. `docs/agents/id-audit.md` uses the new test path and command. The files under `docs/verification/` keep their original paths and commands and are historical records, not current instructions.
- `NuGet.Config` moves from the Mod project directory to the repository root, with its content unchanged, so a solution-level restore resolves the BepInEx feed for the test project's `ProjectReference` graph. The original spec listed `NuGet.Config` as out of scope; the repository owner approved this relocation at apply time because hosted CI cannot restore the BepInEx packages without it.

## Consequences

- ADR 0003 is superseded. The net8 source-link and `PackageDownload` model is gone, and `LiquidModifier.cs` no longer has to stay compatible with a net8 stub harness. The move also retires the `BloodPlatformGraph.Tests` naming debt recorded in ADR 0003.
- The `net48` tests need two compatibility aids that the Mod does not: `System.Text.Json` is referenced explicitly because .NET Framework has no inbox copy, and `IsExternalInit` is polyfilled for record structs. `MathF`, `Path.GetRelativePath`, and range-operator uses were replaced with .NET Framework equivalents without changing behavior.
- The `net48` test host was re-tested in place; it no longer aborts with the net8-era `Win32Exception (5)`, so the copy workaround was removed.
- Hosted CI, the `origin/main` ancestry check, the GitHub release, NuGet OIDC publishing, and Discord delivery are not exercised locally. The first tag release must confirm the hosted paths; Discord only fires after the draft is manually published.
- `README.md` still names the old test path and `net8` and still contains the `origin/main`-era automatic-deploy sentence. Fixing it is a known gap owned by the separate README-repair specification; this migration does not edit it.
