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

The step also binds `$pin` to the commit of the vendored release and `$relativeTarget` to the vendored path. Each such binding is the only place its value appears as an operative value: the version anchor below records the same release, and the recovery step rebuilds the expected target from the canonical root joined with `$relativeTarget` rather than repeating either literal, so the two cannot drift apart.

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

Run this acquisition step only when the assertion reported `MISSING`. It decides what to do from the target itself rather than from the assertion's result: it reports reuse only for a directory it just found to hold the sources, reports the target as occupied only for a directory that exists and fails that same check, and otherwise performs the one fixed fetch that populates the canonical checkout. It writes only inside the canonical checkout and authorizes no other network request.

It reads `$canonicalRoot`, `$relativeTarget`, `$target`, and `$pin` from the resolution step, so those blocks must run in one PowerShell session, not merely from one directory. The opening lines re-read those variables by name rather than assuming they exist, so a new console reports a stale session instead of failing partway; that read also keeps the block working under `Set-StrictMode`. Paste this fence whole. The fetch is a plain statement inside the block, not a gate, so pasting that line on its own runs it unguarded and clones into the working directory.

```powershell
$canonicalRoot = Get-Variable -Name canonicalRoot -ValueOnly -ErrorAction SilentlyContinue
$relativeTarget = Get-Variable -Name relativeTarget -ValueOnly -ErrorAction SilentlyContinue
$target = Get-Variable -Name target -ValueOnly -ErrorAction SilentlyContinue
$pin = Get-Variable -Name pin -ValueOnly -ErrorAction SilentlyContinue
if (-not $canonicalRoot -or -not $relativeTarget -or -not $target -or -not $pin) {
  Write-Output 'STALE SESSION: rerun the resolution step in this shell, then rerun this step.'
} else {
  $liveRoot = Split-Path -Parent (git rev-parse --path-format=absolute --git-common-dir)
  $expected = Join-Path $liveRoot $relativeTarget
  if ($canonicalRoot -match '[/\\]\.references[/\\]') {
    Write-Output "WRONG CWD $canonicalRoot"
  } elseif ($target -ne $expected) {
    Write-Output "REFUSED $target"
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
    if ($sourceRoot) {
      Write-Output "REUSED $sourceRoot"
    } elseif (Test-Path -LiteralPath $target) {
      Write-Output "OCCUPIED $target"
      Write-Output 'The target exists but neither accepted shape is there: either an interrupted acquisition left it, or something else is. Do not clone over it and do not repair it in place. Report the blocker, and have a human remove the target before the next acquisition attempt.'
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
}
```

The probe is the same two-file test the assertion uses, evaluated here against the target this step resolved. Reusing that result instead would make an empty value indistinguishable from a failed assertion, and an empty value is the normal way to enter this step — so the step would report a directory it never examined. Running the probe here is what makes `REUSED` and `OCCUPIED` statements about a directory this step observed.

The clone uses `--no-checkout` deliberately. A plain `git clone` checks out the default branch first, so a failed `checkout --detach` would leave a full working tree at the upstream default-branch `HEAD` sitting at the target — and because the assertion tests file presence only, it would bless that unpinned tree as the pinned source, and every later session would read it. With `--no-checkout` the default branch never lands in the working tree, so the only way an acquisition can fail without the target being empty is a checkout that did not run, which leaves the target holding `.git` alone and still failing the assertion.

`WRONG CWD` matches a canonical root that itself sits under a `.references` directory, which is what a locator run from inside the vendored copy produces; it is checked first because the derived target in that case would otherwise be self-consistent and pass the next test. `REFUSED` then recomputes the canonical root from the live git context in this step and compares `$target` against that root joined with `$relativeTarget`, rejecting any target that is not exactly that path. The two checks do not cover everything their names suggest. `REFUSED` catches a `$target` rebound away from `$relativeTarget`. It does not catch the reverse case: `$expected` is built from the `$relativeTarget` this step re-reads at the top, and `$target` was derived from that same variable in the resolution step, so a session that rebinds both consistently moves the two sides of the comparison together and nothing refuses. `WRONG CWD` does not cover it either, because it tests the session's `$canonicalRoot` rather than a value recomputed from git. Together the refusals are the containment guarantee for a `$target` rebound on its own: no path reaches the clone except the one where the target does not yet exist. They do not defend against a session whose variables were all rebound as a consistent set, and nothing in this guide's documented path does that.

This step is not part of routine orientation and must not be run when the assertion already passed. The exception is the case this step exists for: when the presence probe above finds the copy, the step reports `REUSED` and writes nothing. A fresh clone produces the second accepted shape, so rerun the assertion afterwards.

`CLONE FAILED` and `CHECKOUT FAILED` are the same stop-and-report blocker as a failed assertion: the copy is not the pinned source, so do not read it as one. `STALE SESSION`, `WRONG CWD`, and `REFUSED` mean the block declined to run; fix the working directory or rerun the earlier steps in the same session, and report the blocker if the condition persists.

On `CHECKOUT FAILED` the target holds a `.git` alone with no checked-out files, because the clone above ran with `--no-checkout`. The presence assertion still reports `MISSING` for it, so the state cannot be mistaken for the pinned source: the next run reports it as `OCCUPIED` rather than silently accepting it. A failed clone leaves no target at all, so retrying is the whole response to `CLONE FAILED`. `CHECKOUT FAILED` and `OCCUPIED` both require a human to remove the leftover target before the next acquisition attempt; the guide authorizes no in-place repair and no automatic cleanup of the vendored path.

The checkout's exit code is the sole revision check. A `git checkout --detach <commit>` that exits zero has moved `HEAD` to that commit, so a separate `git rev-parse HEAD` read-back would add a branch that cannot fail. The successful path `ACQUIRED` therefore prints only after the checkout returned zero, and it is the one output that means the target is on `$pin`.

## Offline reading surface

When the vendored source is unreadable or reported missing, the restored NuGet package at `%USERPROFILE%\.nuget\packages\blasphemous.framework.levels\0.2.0\` is the secondary reading surface. It needs no network access and carries `lib/net35/LevelFramework.xml`, which documents the public API's members, and `lib/net35/LevelFramework.dll`, the compiled assembly. It carries member documentation and compiled metadata only, not the full source; it cannot substitute for reading the implementation.

## Read-only boundary

Everything under the resolved target is read-only vendored source. Read it; never modify, move, delete, or repair anything there, including its nested git metadata. No file in this guide's path is a place to record edits. The acquisition step above writes the copy once when it is missing and is the only write this guide authorizes; nothing else justifies writing under `.references/`. This document is the locator only; it does not own the vendored source and does not reproduce its content.
