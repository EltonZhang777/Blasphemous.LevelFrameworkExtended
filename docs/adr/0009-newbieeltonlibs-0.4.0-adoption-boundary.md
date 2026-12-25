# ADR 0009: Adopt NewbieEltonLibs 0.4.0 at a recorded API boundary

- Status: Accepted
- Date: 2026-12-11

## Context

The mod compiled and shipped against `Blasphemous.NewbieEltonLibs` `0.2.1` while the library's current release is `0.4.0`. The build therefore could not use APIs added since `0.2.1`, the packaged `data` DLL was the older artifact, and several hand-written helpers duplicated library functionality. Without a record, a maintainer could not tell which library APIs the mod relies on, which it deliberately avoids, or whether the packaged DLL matches the package reference.

The `0.4.0` release also changes the dependency graph: it declares `Blasphemous.Framework.Levels` `0.1.4` and adds `Blasphemous.Framework.UI` `0.2.0`, while the mod directly pins `Framework.Levels` `0.2.0`. Upgrading without an explicit decision would have left the resolved graph, the shipped package, and the runtime prerequisites implicit.

## Decision

- **Single version source.** `NewbieEltonLibsVersion` is the only library version literal in the build and packaging path. Both the package reference and the data-DLL copy in `PackageMod.targets` consume it, and it is now `0.4.0`.
- **Dependency graph.** Keep the direct `Framework.Levels` `0.2.0` reference. Do not add a direct `Framework.UI` reference; `0.4.0` supplies `Framework.UI` `0.2.0` transitively. `Framework.Levels` `0.1.4` in the library's nuspec is a minimum, not a downgrade: nearest-wins keeps `0.2.0`, and a member-by-member comparison of the two framework API documents found no public-member difference, including the `Vector` type the library uses.
- **Package payload.** The package still contains only the plugin DLL, the `Blasphemous.NewbieEltonLibs.dll` data DLL, and the four existing level JSON files. `UIFramework` and `CheatConsole` remain environment-provided. The library is not a BepInEx plugin, so no `BepInDependency` is added.
- **Adoption standard.** Adopt a public API only when it replaces hand-written code with the same component lookup or validation contract. The collider modifier previously used a reference-null check while the library uses Unity's overloaded equality; under `GetComponent`'s contract those are semantically equivalent, and this record states that nuance rather than claiming a byte-identical replacement. The liquid modifier is a literal equivalent.
- **Adoption and deferral record.**

  | API group | Decision | Reason |
  | --- | --- | --- |
  | `UnityExtensions.GetOrElseAddComponent<T>` | Adopt at the two get-or-add component sites | Removes duplicated lookup with the same component contract |
  | `UnityExtensions.StartCoroutineSafe` / `TryStartCoroutine` | Defer | Not equivalent: inactive objects would silently skip instead of letting Unity report the failure; one call site |
  | `UnityExtensions.ChangeAlphaTo` / `GetHierarchy` | Defer | No equivalent call site in the mod |
  | `ValidationUtils.Validate<T>` | Do not adopt; the unused local `Validate<T>` is removed | The local method was unreferenced and differs in return type, logging, and exception type |
  | `ModLog` `Info`/`Warn`/`Error`/`Fatal`/`Debug`/`Display` `IfDebugBuild` | Do not adopt | No DIAG-style statement exists; the only `Info` call is a runtime success trace whose Release loss would hurt diagnosability |
  | `FileHandlerExtensions` (JSON, data paths, asset bundles) | Defer | The mod's LevelEdit loader has its own JSON pipeline and does not use `FileHandler` |
  | `ConfigHandlerExtensions` | Defer | No mod configuration handler exists |
  | `InputHandlerExtensions` | Defer | No custom input handling exists |
  | `LocalizationHandlerExtensions` | Defer | Localization is an explicit non-goal |
  | `ModCommandExtensions` and CheatConsole APIs | Defer | CheatConsole is an explicit non-goal |
  | `TraverseUtils` | Defer | The mod uses no Harmony `Traverse` access |
  | `SystemExtensions` (`Move`, `GetNextEnumValue`, `ReplaceWords`) | Defer | No call site or equivalent helper |
  | Inventory and UI extensions | Defer | Inventory and UI are explicit non-goals |
  | `ModFlagsManager`, `ModFlagAdapter`, `ModFlagRegistry` | Defer | The flags API is an explicit non-goal |
  | `ItemCollection`, `ModAnimator`, `UIObjectPoolManager` | Defer | Storage and UI pooling are explicit non-goals |
  | Sprite, animation, and audio storage; FMOD import/playback | Defer | Storage and FMOD are explicit non-goals |
  | Serialization helpers | Defer | The mod's serialization path is different and has no equivalent |
  | CheatConsole logging and command attributes | Defer | Explicit non-goal |

- **Unchanged contracts.** Registered type ids, LevelEdit field semantics, object-creator registration, and the package file list do not change. No new level objects or gameplay are introduced.
- **Evidence standard.** Acceptance compares the packaged data DLL's SHA-256 with the `0.4.0` NuGet cache copy (`79F362EA4DD2402C99F06401CF80C800985E90E5EBA46F22BB709F27AE7C2761`) and checks that its file version is `0.4.0.0`. Restore must show `Framework.Levels` `0.2.0` and `Framework.UI` `0.2.0` with no downgrade error, the Release package must keep the unchanged file list, and both the `net48` tests and the format gate must stay green.
- **Runtime boundary.** In-game verification, `UIFramework` resolution, and CheatConsole paths are not covered by this adoption. The two migrated component-lookup sites have no automated behavioural coverage; their equivalence evidence is the decompiled library method body, compilation against `0.4.0`, and the unchanged surrounding code.
- **Assumption.** Whether ModdingAPI forces `UIFramework` to load when it loads assemblies from the `data` folder was not verified statically. This is recorded as an assumption, not a proven runtime guarantee.

## Consequences

- The mod compiles and ships the same library version, so the package reference and the packaged data DLL cannot drift apart.
- The duplicated component lookup is gone from the two exact get-or-add sites; unconditional component adds in new-object paths are untouched.
- The unused local `Validate<T>` and the unused numeric regex fields no longer imply a validation or parsing surface the mod does not have.
- Most of the library remains deliberately unused, and the table above is the record that keeps future work from re-litigating those decisions.
- Revisit triggers: a future mod need for UI, FMOD, flags, storage, inventory, or localization; a further library upgrade; any framework-version change that breaks the audited public surface.
