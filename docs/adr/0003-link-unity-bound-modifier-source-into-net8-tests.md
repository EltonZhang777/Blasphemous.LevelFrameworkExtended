# Link Unity-bound modifier source into the net8 test project

- Status: Accepted
- Date: 2026-12-06

## Context

The repository's only automated test project runs on net8 xUnit and compiles production source directly through `<Compile Include>`. The `UnityEngine` assemblies shipped by `Blasphemous.GameLibs` are reference-assembly stubs: at run time `new Vector2(x, y)` throws `NullReferenceException` and `new GameObject(...)` throws `SecurityException`. No test that executes `Apply`, `GameObject`, or collider code can exist.

`LiquidModifier` needs to prove that two instances with different size and offset each hold their own configuration. The repository offers no injectable seam, and `Apply` itself can never run inside the harness.

## Decision

Compile the `ObjectModifiers/LiquidModifier.cs` source file into the existing net8 test project, construct two instances there, and assert their configuration without executing `Apply`. To keep that possible, `LiquidModifier` stays stub-compatible: its constructors perform field assignment only, they never call `new Vector2(x, y)`, and the class carries no `static readonly Vector2 ... = new Vector2(...)` initializer.

## Consequences

`LiquidModifier.cs` is now a dual-target file, and every future edit must satisfy both the net35 production build and the net8 stub environment. If any code reads a static field initialized with `new Vector2(...)`, the resulting `TypeInitializationException` is cached for the AppDomain and every later instance creation in that test run fails permanently.

The collider write in `Apply` remains verifiable only in game. The automated test covers configuration plumbing and does not prove cross-instance isolation of the collider values. The test project name `BloodPlatformGraph.Tests` is no longer accurate now that it holds an unrelated case; this decision accepts that debt rather than renaming the project or adding a new one.

## Considered Options

- Manual verification only: avoids the dual-target constraint but leaves configuration plumbing entirely uncovered.
- Extract a Unity-free settings type for `Apply` to delegate to: still cannot reach `Apply`, and introduces a seam with no other consumer in this repository.
