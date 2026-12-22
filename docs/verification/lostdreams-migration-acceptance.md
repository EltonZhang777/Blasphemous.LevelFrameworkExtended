# LostDreams migration acceptance record (#154 - #158)

This record is the closing citation for the in-game acceptance of tickets #154 - #158. The batch
authorisation for the LostDreams root (#145) allows status changes only, so the closing records
live here instead of in issue comments. Every commit below is resolved from the integration
branch `issue-145-lostdreams-migration`; the integration HEAD at which the automated checks in
this record were run is `60f17f12740f9db65dea53fe0856459de76f8038`.

## Automated evidence at HEAD 60f17f12740f9db65dea53fe0856459de76f8038

- Release build without deployment: 0 warnings, 0 errors.
- Test suite: 219 passed, 0 failed (`Blasphemous.LevelFrameworkExtended.Tests`, net48, xUnit adapter
  2.4.1 from the NuGet cache).
- Id audit with `BFLE_ID_AUDIT=1`: 304 registered ids across 13 families, 0 violations. The audit
  names every registered id in a `test/**/*.json` fixture and requires every NoModifier display
  name to equal its id.
- `dotnet format whitespace --verify-no-changes` and `dotnet format style --severity warn
  --verify-no-changes`: both clean. `./scripts/check-crlf.ps1`: all tracked C# files use CRLF.

The plan originally assumed 305 ids. `platform-droppable-wasteland-rock` was later removed as a
duplicate (see #157 below), so this branch carries 304 ids: platform 134, interactable 14,
sprite 24, and 252 ids in the inline list of `docs/level-object-type-ids.md`. The batch-final
count is owned by #169.

## The 2026-12-14 in-game session (fixture after the y = 20 move)

The fixture describes the shared `D08Z01S01` run: the LostDreams additions plus three wallclimb
walls owned by another ticket. Its layout, revisions, backups and SHA-256 values are recorded in
`docs/verification/door-teleport-anchor.md` under "In-game fixture". After the product owner
moved every LostDreams test object to y = 20, the rows relevant to #155 - #158 were: the two
invisible colliders at x = -92 and -88; the two patio props at x = -84 and -80; eight wasteland
field decorations from x = -76 to -48 (the grass prop at -56 and the moving grass at -48 are the
two animated ones); the solid wasteland wall at x = -40; the four interior decorations from
x = -36 to -24.

The product owner's verdict for that session (2026-12-14 18:34) reported three things: the
x = -44 rock platform looked like a duplicate of an older registration, the two teleport doors
at -108 and -100 were broken, and **"其他元件无误"** - every other element was correct. That
covers the rows listed above. No crash or fall out of the level was reported.

## #155 - feat(level-objects): add invisible collider primitives

- Ticket commit: `dbbe9261ce247540ac8d3f29015d5706cc37aa42`.
- Delivered: `platform-solid-invisible` and `platform-droppable-invisible`, both with the
  internal `EmptyGameObjectLoader` and `ColliderModifer` (Floor / OneWayDown, 1x1, offset 0,0).
- In-game verdict: pass. The owner's "其他元件无误" covers the invisible collider at x = -92
  (blocks the player, stands on it, nothing rendered) and the droppable one at x = -88
  (standable, drops through with the down input, nothing rendered). The two rows carried no art,
  shadow or prompt in the fixture. `empty-creator` stayed excluded; the registry assertion covers
  both ids.

## #156 - feat(level-objects): add the patio decoration props

- Ticket commit: `17311c4d0bcb214b7b93e87e4e8612051417bac6`.
- Delivered: `sprite-patio-column` and `sprite-patio-bricks`, source scene `D04Z01S01_DECO`,
  paths `MIDDLEGROUND/AfterPlayer/Arcs/garden-spritesheet_31 (3)` and
  `MIDDLEGROUND/AfterPlayer/Arcs/garden-spritesheet_41 (6)`, no modifier.
- In-game verdict: pass. The owner's "其他元件无误" covers both props at x = -84 and -80: they
  render with the source sprite and sorting against the patio background, and carry no collision
  or interaction prompt.

## #157 - feat(level-objects): add the wasteland field props

- Ticket commit: `b7ab8c40537b59d512e10a056d750fca5bf4b49a`.
- Delivered: the wasteland field ids from `D01Z03S06_DECO`, with `platform-solid-wasteland-wall`
  as the only collidable one (`Floor`, 2 x 2, offset 0,0, `platform` family).
- Duplicate removal: `eb46d9ab7d2ca8fa9db4940561af088236591333` removed
  `platform-droppable-wasteland-rock` (the x = -44 rock platform) from the registry, the ticket
  test rows, the audit fixture and the migration fixture, after the product owner identified it
  as loading the same `churches-field-spritesheet-improved_0` sub-sprite as the pre-existing
  `platform-solid-wasteland-floor` from `D01Z03S01_DECO`. The ticket body records this
  correction: the ticket delivers nine ids, and the branch-local registry total fell 305 -> 304.
- In-game verdict: pass for the nine delivered ids, covered by "其他元件无误": the eight
  decorations (the two grass props animate) render with the source sprite and sorting with no
  collision, and the solid wall at x = -40 blocks the player from both sides. The removed tenth
  row was the only item the owner flagged, and its removal does not alter the nine accepted rows.

## #158 - feat(level-objects): add the wasteland interior props

- Ticket commit: `1e237c67f4209090d45f01bb85df2ad40218ef23`.
- Delivered: `sprite-wasteland-shadowWall`, `sprite-wasteland-interiorDoor-1`,
  `sprite-wasteland-interiorDoor-2` and `sprite-wasteland-doorLighting` from
  `D01Z03S04_DECO`, all in the `sprite` family with no modifier.
- In-game verdict: pass. The owner's "其他元件无误" covers the four rows at x = -36 to -24: they
  render at the expected position and sorting inside the interior; the two interior doors carry
  no collider and no door behaviour.

## #154 - feat(level-objects): add the door teleport anchor

- Ticket commit: `6d67acb7aed15773b8ca68bffc839ef271a43c2c`; same-level arrival fixes
  `f8aca94ce254fba679b1077ff2794b7e85668da9` (finish the arrival in the active level) and
  `c705fca0f28484042f525f443aa332d740d2dcfd` (release the door that was entered).
- Automated evidence: `DoorTeleportAnchorTests` (10 cases) plus the registry assertion and the
  fixture `test/all-levelobjects-lostdreams-door/D08Z01S01.json`; the suite and audit numbers are
  under "Automated evidence" above.
- In-game verdict: pass for the same-level round trip run on 2026-12-15 with the deployed
  146432-byte build containing `c705fca` (SHA-256
  `49AF70000E60031CD46015CFDC1CDC1BAB3014B60273AF98B1A91BC4C6764DFB`) and the two doors at
  x = -70 and x = -50, y = 8. The owner confirmed "-50 -> -68; -70 -> -52" is correct (17:31)
  and repeated the confirmation at 18:12: entering -70 lands about -52 facing left and entering
  -50 lands about -68 facing right, the fade returns with the penitent movable, and each source
  door accepted another entry in the same room. The log evidence and line numbers are in
  `docs/verification/door-teleport-anchor.md` under "Final retest: accepted in game".
- Earlier rounds also showed the door art sorting and the inert fallback: `verify-door-inert`,
  missing `exit_orientation`, stayed non-interactive and logged the diagnostic naming the type
  and instance without breaking the level.
- PARTIAL scope: cross-scene arrival remains unverified by design. No vanilla door in
  `D01Z02S01` has a non-empty `identificativeName`, and a single level edit cannot create a
  destination door in another scene, so the run proves name resolution, teleport, facing and
  offset but not loading a different scene. This is the only unverified acceptance item in the
  ticket.

## Remediation #173 / #174 - unresolvable door targets stay inert

- Spec #173, fix ticket #174; deferred P2 tickets #175-#180. Commit `0dcf686aed7a65934e0696f68476dfa2cc790b7f` adds the use-time destination guard (`DoorDestinationGuardPatch`, `DoorDestinationRule`, `DoorAnchorCatalog`, `DoorTeleportAnchorRegistry`) and documentation under "Unresolvable destinations" in `docs/door-teleport-anchor.md`.
- Automated evidence at that commit: Release build 0 warnings / 0 errors, 247 tests passed, ID audit `304 registered ids across 13 families; 0 violation(s).`, whitespace and style format checks and the CRLF check passed.
- In-game verdict: pass. The user ran the verification build (merge `a4ea3c6` of `verify/batch-1` `bbca2aa` with `0dcf686`, 150016 bytes, SHA-256 `9600888A20073C0BF2E279FBA7E59F01B95CC412CE4113EC25F16124DFAD5B42`) with a fixture adding `verify-door-bad-scene` (x = -60) and `verify-door-bad-door` (x = -40) to the accepted pair, and reported "全部通过，游戏内无可见异常" at 20:41 on 2026-12-15. The run log records an error naming the type and placement id for each bad door without a fade or a level load, and 21 + 13 arrivals of the valid pair. The full evidence, hashes and log line numbers are in `docs/verification/door-teleport-anchor.md` under "P1 retest: unresolvable destinations stay inert (#174)".
