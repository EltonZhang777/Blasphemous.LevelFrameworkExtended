# Level Framework Source Locator

The source of `Blasphemous.Framework.Levels` is vendored read-only, but it lives only in the canonical checkout, not in this repository's tracked tree: `.references/` is ignored by the root `.gitignore`. A task worktree created from this repository therefore does not contain it, and a relative path from the worktree cannot resolve it. This guide defines the one fixed step that resolves the authoritative location, the assertion that decides whether it is present, and the defined recovery path when it is absent.

## Resolve the source location

Run this step from a worktree root. It derives the canonical checkout root from the worktree's common git directory, so it needs no hardcoded absolute path and never reads a repository-relative path.

```powershell
$canonicalRoot = Split-Path -Parent (git rev-parse --path-format=absolute --git-common-dir)
$relativeTarget = '.references/Blasphemous.Framework.Levels'
$target = Join-Path $canonicalRoot $relativeTarget
$pin = '34c69ad099bcea1dcdae2972b2b00a392c216715'
```

In a linked worktree, `--git-common-dir` reports the canonical checkout's `.git`, so its parent is the canonical checkout root. The result is the same whether the command runs from the root of the main checkout or from the root of any worktree under `.wt/`. `--path-format=absolute` requires Git 2.31 or newer.

The step also binds `$pin` to the commit of the vendored release. That one binding is the only place the commit appears as an operative value: the version anchor below records the same release, and the recovery checkout reads `$pin` rather than repeating the literal.

`$relativeTarget` is bound once here and is the only place the vendored path appears as an operative value. The target below is the canonical root joined with that binding, and the recovery step rebuilds the expected target from the same two values instead of repeating the literal, so the two cannot drift apart.

## Assert that the source is present

Run this assertion from the same worktree root, after the resolution step. It accepts the two approved shapes and prints `PRESENT <dir>` with the directory that actually holds the sources, or `MISSING <target>` when neither shape qualifies. It re-reads `$target` by name first, the same way the recovery step does, so running it in a fresh console reports a stale session instead of emitting a blank `MISSING` line or a binding error.

```powershell
$target = Get-Variable -Name target -ValueOnly -ErrorAction SilentlyContinue
if (-not $target) {
  Write-Output 'STALE SESSION: rerun the resolution step in this shell, then rerun this step.'
} else {
  $probe = 'LevelFramework.cs', 'ObjectData.cs'
  $sourceRoot = $null
  foreach ($base in @($target, (Join-Path $target 'Blasphemous.Framework.Levels'))) {
    if (-not (Test-Path -LiteralPath $base -PathType Container)) { continue }
    if (@($probe | Where-Object { -not (Test-Path -LiteralPath (Join-Path $base $_) -PathType Leaf) }).Count -eq 0) {
      $sourceRoot = $base
      break
    }
  }
  if ($sourceRoot) { Write-Output "PRESENT $sourceRoot" } else { Write-Output "MISSING $target" }
}
```

The assertion tests file presence only. Do not add file counts, byte counts, `HEAD`, or tags to it: those describe the copy that happens to be on disk today and belong in the known-state section below, not in the pass condition.

## Run only from a worktree root

Both the resolution step and the assertion must run from a worktree root. The vendored directory is itself a nested git checkout, so a locator executed from inside it resolves to the nested `.git` rather than the canonical checkout's `.git`, and the derived target appends `.references/Blasphemous.Framework.Levels` below the vendored directory itself — a path that does not exist. The same mistake propagates to every subdirectory of the vendored copy. If a locator run reports a target nested under the vendored directory, the working directory was wrong; return to the worktree root and rerun. Do not "fix" the target path by hand.

## Accepted shapes and the known state

The assertion accepts two shapes, and the shape that is present is also the discriminator for how much to trust the nested git metadata.

- **Files directly under the target** — the historical flattened copy. The repository's tracked paths sit one level down (`Blasphemous.Framework.Levels/<path>`), while the files on disk were flattened to the target root. In this shape the nested git metadata is expected noise: `git status --porcelain` inside the target reports 15 deletions for the tracked `Blasphemous.Framework.Levels/<path>` entries plus 8 untracked paths for their flattened counterparts. Do not repair it, do not move files back, and do not commit anything there.
- **A `Blasphemous.Framework.Levels/` subdirectory** — a fresh clone, whose nested git metadata is trustworthy. Upstream tracks the project one level down and ships the `.csproj` there, so this is the layout a clean checkout produces.

The current copy is the flattened shape. It holds 20 files totalling 40,979 bytes excluding `.git`, and `Blasphemous.Framework.Levels.csproj` is absent from disk even though the pinned commit tracks it. All 20 on-disk blobs match the pinned commit, so the readable source content matches the pinned release even though the copy's git metadata looks damaged. These numbers are descriptive facts about today's copy; a future fresh clone will differ and the assertion still passes.

## If the assertion fails

A `MISSING` line means the source is not reachable from this worktree. The one permitted remedy is the acquisition step in the recovery section below; run it, then rerun the assertion. If acquisition is unavailable, fails, or the rerun still reports `MISSING`, stop and report the blocker: report the resolved target path, the working directory it was resolved from, and the fact that the framework source could not be located; then hand the decision back rather than working around it.

No relative-path fallback follows. Do not fall back to `.references/Blasphemous.Framework.Levels` relative to the worktree, do not guess another absolute path, do not scan other worktrees or checkouts for a copy, and do not proceed with framework-dependent work from memory. A failed assertion is a blocker, not a puzzle to solve by searching.

## Authoritative version anchor

The copy is pinned to the `0.2.0` release of the upstream project:

- Commit `34c69ad099bcea1dcdae2972b2b00a392c216715`
- Tag `0.2.0` (an annotated tag resolving to that commit)
- Upstream `https://github.com/BrandenEK/Blasphemous.Framework.Levels.git`

This is the same release the project compiles against. `Blasphemous.LevelFrameworkExtended/Blasphemous.LevelFrameworkExtended.csproj` declares `<PackageReference Include="Blasphemous.Framework.Levels" Version="0.2.0" />`, and the restored package's `blasphemous.framework.levels.nuspec` records `commit="34c69ad099bcea1dcdae2972b2b00a392c216715"` for the same upstream URL. The vendored commit, the tag, and the compiled package version therefore all name one release: reading the vendored source is reading the source of the assembly the mod actually loads.

## Recovery: acquiring a missing copy

Run this acquisition step only when the assertion reported `MISSING`. It reuses an existing copy when the assertion already found one, refuses to clone over a directory that exists but did not satisfy the assertion, and otherwise performs the one fixed fetch that populates the canonical checkout. It writes only inside the canonical checkout and authorizes no other network request.

It reads `$canonicalRoot`, `$relativeTarget`, `$target`, and `$pin` from the resolution step and `$sourceRoot` from the assertion step, so all three blocks must run in one PowerShell session, not merely from one directory. The opening lines re-read those variables by name rather than assuming they exist, so a new console reports a stale session instead of failing partway; that read also keeps the block working under `Set-StrictMode`. The whole step is one `if`/`elseif`/`else` chain with no `return` statements, so every refusal path is also the end of the block: the fetch cannot be reached by pasting the guards and the fetch separately, or by running the block one statement at a time.

```powershell
$canonicalRoot = Get-Variable -Name canonicalRoot -ValueOnly -ErrorAction SilentlyContinue
$relativeTarget = Get-Variable -Name relativeTarget -ValueOnly -ErrorAction SilentlyContinue
$target = Get-Variable -Name target -ValueOnly -ErrorAction SilentlyContinue
$pin = Get-Variable -Name pin -ValueOnly -ErrorAction SilentlyContinue
$sourceRoot = Get-Variable -Name sourceRoot -ValueOnly -ErrorAction SilentlyContinue
if (-not $canonicalRoot -or -not $relativeTarget -or -not $target -or -not $pin) {
  Write-Output 'STALE SESSION: rerun the resolution and assertion steps in this shell, then rerun this step.'
} else {
  $liveRoot = Split-Path -Parent (git rev-parse --path-format=absolute --git-common-dir)
  $expected = Join-Path $liveRoot $relativeTarget
  if ($canonicalRoot -match '[/\\]\.references[/\\]') {
    Write-Output "WRONG CWD $canonicalRoot"
  } elseif ($target -ne $expected) {
    Write-Output "REFUSED $target"
  } elseif ($sourceRoot -and $sourceRoot -ne $target -and $sourceRoot -ne (Join-Path $target 'Blasphemous.Framework.Levels')) {
    Write-Output "REFUSED $sourceRoot"
  } elseif ($sourceRoot) {
    Write-Output "REUSED $sourceRoot"
  } elseif (Test-Path -LiteralPath $target) {
    Write-Output "OCCUPIED $target"
    Write-Output 'The target exists but the presence assertion did not pass: either an interrupted acquisition left it, or something else is there. Do not clone over it and do not repair it in place. Report the blocker, and have a human remove the target before the next acquisition attempt.'
  } else {
    git clone --no-checkout https://github.com/BrandenEK/Blasphemous.Framework.Levels.git $target
    if ($LASTEXITCODE -ne 0) {
      Write-Output "CLONE FAILED $target"
    } else {
      git -C $target checkout --detach $pin
      if ($LASTEXITCODE -ne 0) {
        Write-Output "CHECKOUT FAILED $target"
      } else {
        Write-Output "ACQUIRED $target"
      }
    }
  }
}
```

The clone uses `--no-checkout` deliberately. A plain `git clone` checks out the default branch first, so a failed `checkout --detach` would leave a full working tree at the upstream default-branch `HEAD` sitting at the target — and because the assertion tests file presence only, it would bless that unpinned tree as the pinned source, and every later session would read it. With `--no-checkout` the default branch never lands in the working tree, so the only outcome of a failed acquisition is a target that holds `.git` alone and still fails the assertion.

Two refusals carry the containment guarantee. `WRONG CWD` matches a canonical root that itself sits under a `.references` directory, which is what a locator run from inside the vendored copy produces; it is checked first because the derived target in that case would otherwise be self-consistent and pass the next test. `REFUSED` then re-derives the canonical root and the target from the live git context and rejects any `$target` that is not exactly the expected path, and any `$sourceRoot` that is not one of the two accepted shapes under the target. Both compare against values recomputed from git in this step, not against a copy of the resolution step's own expression, so a stale binding or a rebound variable is caught rather than echoed back.

This step is not part of routine orientation and must not be run when the assertion already passed: reacquiring over a present copy would disturb a read-only boundary. A fresh clone produces the second accepted shape, so rerun the assertion afterwards.

`CLONE FAILED` and `CHECKOUT FAILED` are the same stop-and-report blocker as a failed assertion: the copy is not the pinned source, so do not read it as one. `STALE SESSION`, `WRONG CWD`, and `REFUSED` mean the block declined to run; fix the working directory or rerun the earlier steps in the same session, and report the blocker if the condition persists.

On `CHECKOUT FAILED` the target holds a `.git` alone with no checked-out files, because the clone above ran with `--no-checkout`. The presence assertion still reports `MISSING` for it, so the state cannot be mistaken for the pinned source and the next run reports it as `OCCUPIED` rather than silently accepting it. Both `CLONE FAILED` and `CHECKOUT FAILED` require a human to remove the leftover target before the next acquisition attempt; the guide authorizes no in-place repair and no automatic cleanup of the vendored path.

The checkout's exit code is the sole revision check. A `git checkout --detach <commit>` that exits zero has moved `HEAD` to that commit, so a separate `git rev-parse HEAD` read-back would add a branch that cannot fail. The successful path `ACQUIRED` therefore prints only after the checkout returned zero, and it is the one output that means the target is on `$pin`.

## Offline reading surface

When the vendored source is unreadable or reported missing, the restored NuGet package at `%USERPROFILE%\.nuget\packages\blasphemous.framework.levels\0.2.0\` is the secondary reading surface. It needs no network access and carries `lib/net35/LevelFramework.xml`, which documents the public API's members, and `lib/net35/LevelFramework.dll`, the compiled assembly. It carries member documentation and compiled metadata only, not the full source; it cannot substitute for reading the implementation.

## Read-only boundary

Everything under the resolved target is read-only vendored source. Read it; never modify, move, delete, or repair anything there, including its nested git metadata. No file in this guide's path is a place to record edits, and no workaround justifies writing into `.references/`. This document is the locator only; it does not own the vendored source and does not reproduce its content.
