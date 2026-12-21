# Poison Mist Area Effect Verification

Scope: #166, giving `trap-poisonMist` the vanilla poison area effect after #163 established that the creator only cloned a decorative fog sprite with no collider and no damage script.

This is a non-normative verification record. It states what was read from the game data, how the modifier wires those values, and which corrections were confirmed by live review. The static reading came before any game run; the live-review sections below record what was later seen in game.

## Vanilla evidence

The creator keeps its unchanged registration:

```text
D01Z05S08_LOGIC · TRAPS/PoisonAreaEffect/{0}
```

`TRAPS/PoisonAreaEffect` is the root at local position `(14, -1.53125)` in `D01Z05S08_LOGIC`. Its child index `0` is `VFX_VENOM_FOG_01 (3)`, the fog sprite the creator has always cloned. The vanilla effect lives on the root, so the clone must rebuild it.

The values were read from the root's serialized components in the exported Unity scene `Assets/#Design/#CVSTODIA/D01 - Feudal District/D01Z05 - Sewers/D01Z05S08 - Sewers/D01Z05S08_LOGIC.unity`:

- `BoxCollider2D` (`fileID: 235`): `m_IsTrigger: 1`, `m_Size: {x: 28, y: 4}`, `m_Offset: {x: 0, y: 0}`.
- `PoisonAreaEffect` (`fileID: 451`): `AffectedEntities.m_Bits: 262144`, `EffectLapse: 1`, `IsDisabled: 0`, `DamageAmount: 28`, `DamageAudioEffect: event:/SFX/Penitent/Damage/PenitentMagicDamage`, `DamageEffectMaterial: {fileID: 2100000, guid: b2667c1619432524d9e8fc327e6d85f2, type: 2}`.

The material guid resolves to `Assets/Material/AcidDamage.mat.meta` (`guid: b2667c1619432524d9e8fc327e6d85f2`, `m_Name: AcidDamage`).

The bit value `262144` is `1 << 18`. `ProjectSettings/TagManager.asset` lists `Penitent` at layer 18 (0-based; tag list entry 19). That matches the ticket's "layer 18 (Penitent)".

The decompiled types are `Gameplay.GameControllers.Environment.AreaEffects.PoisonAreaEffect` and its base `AreaEffect` (the same assembly already referenced by `Blasphemous.LevelFrameworkExtended`). The fields written by the modifier are all public:

- `AreaEffect.AffectedEntities` (`LayerMask`)
- `AreaEffect.EffectLapse` (`float`)
- `AreaEffect.IsDisabled` (`bool`)
- `PoisonAreaEffect.DamageAmount` (`float`)
- `PoisonAreaEffect.DamageAudioEffect` (`string`)
- `PoisonAreaEffect.DamageEffectMaterial` (`Material`)

`PoisonAreaEffect.OnAwake` builds the `Hit` with `DamageElement = Toxic`, `DamageType = Simple` and `Unnavoidable = true`. `PoisonEntity` re-reads `DamageAmount` into that `Hit` before each damage call, so assigning the field after `AddComponent` still ticks for 28. No private field or Harmony patch is needed.

## What the modifier wires

`ObjectModifiers/PoisonAreaEffectModifier.cs` runs on the cloned fog sprite and, in order:

1. Adds a `BoxCollider2D` with `isTrigger = true` and sizes it to `SpriteRenderer.bounds`, converted into the object's local space with `transform.lossyScale` so the placement scale is applied once. The offset is the sprite bounds center converted with `InverseTransformPoint`.
2. Adds `PoisonAreaEffect` after the collider, because `AreaEffect.Awake` caches `GetComponent<Collider2D>()` as soon as it runs.
3. Writes `AffectedEntities = 1 << 18`, `EffectLapse = 1`, `IsDisabled = false`, `DamageAmount = 28`, `DamageAudioEffect = event:/SFX/Penitent/Damage/PenitentMagicDamage`, and the `AcidDamage` material.

The trigger only damages while the player stands inside: `AreaEffect.OnTriggerEnter2D` adds the player to its population, `OnUpdate` calls `OnStayAreaEffect` once per `EffectLapse`, and `OnTriggerExit2D` removes the player, clears the population and resets the lapse. There is no lingering status and no permanent damage-over-time.

The placement name is derived from the edit id (`obj.name = data.id`), matching the other modifiers.

## In-game status

No game run was performed for this ticket, and this record does not claim an in-game result.

- The collider size, component presence, and damage ticks are not observed here. The xUnit suite asserts only the configuration constants (damage 28, lapse 1, mask `1 << 18`/262144, audio event, material name, trigger flag) and does not run Unity.
- The level-ready gate is reasoned about statically, not observed. `AreaEffect.Awake` sets `levelReady = false` and subscribes to `LevelManager.OnLevelLoaded`; the framework applies additions in `OnLevelPreloaded`, which runs before that event, so the subscription should be in place before the event raises the gate. This is a source-code reading, not evidence that ticks occurred.
- Because there is no in-game evidence that the cloned effect fails to tick, **no fallback activation step was added**. The fallback decision stays open as the ticket requires.
- `AcidDamage.mat` is a project asset the mod does not ship. The modifier looks it up with `Resources.FindObjectsOfTypeAll<Material>()` by the name `AcidDamage`, which finds it when the running game has a scene or prefab using it loaded. In a level where no such asset is loaded, the lookup logs a warning and leaves `DamageEffectMaterial` null; the vanilla `PoisonAreaEffect` then skips only the visual blink, and the damage tick is unaffected. Whether the material is present in every placement level is unverified in game.
- The vanilla root collider is `28 × 4` because it covers a cluster of fog sprites. The placed object is one fog sprite, so this modifier sizes its trigger to that sprite's rendered bounds rather than reusing the root rectangle; the effective in-game area therefore differs from the vanilla room and is not confirmed against gameplay.

## Build and test result

```text
dotnet build Blasphemous.LevelFrameworkExtended.sln -p:DeployToGame=false
Build succeeded. 0 Warning(s), 0 Error(s)

dotnet test Blasphemous.LevelFrameworkExtended.Tests --nologo -v q --output %TEMP%\lfx-verify-166
Passed! - Failed: 0, Passed: 178, Skipped: 0, Total: 178
```

The test run uses the `--output` workaround recorded in the ticket because the checkout's default VSTest run hits a pre-existing `FileLoadException` unrelated to this change. The baseline was 172 passing; this change adds six configuration assertions.

## Live-review follow-up: the trimmed fog rectangle

The original sizing above is superseded. Live hitbox views showed a square outline around the fog,
and measuring that view against the `GEO_Block (128x64)` colliders of `D08Z01S01_LAYOUT` (4 x 2
units at 96 px per unit) gave a trigger of exactly `4.6875 x 4.6875` units centred on the placed
object. That is the `150 x 150 px` sheet cell of `PoisonFog.png` at 32 PPU, which is what both
`Renderer.bounds` and `Sprite.bounds` describe for these trimmed sprites: the untrimmed frame.

The exported sprites say what the visible part is. `Assets/Sprite/PoisonFog_0.asset` has `m_Rect`
width `145.92194`, height `65.86415`, `m_PixelsToUnits: 32`, and its 30 serialized mesh vertex
positions (`m_VertexData._typelessdata`) span `-2.25 .. 2.3125` by `-0.90625 .. 1.15625` units,
`4.5625 x 2.0625` with centre `(0.03125, 0.125)`. The other eleven frames referenced by
`pontiffOldman_fogToIdle.anim` are trimmed in the same way (widths 144.92-147.99 px, heights
63.87-65.90 px). A second static attempt that read `Sprite.bounds` produced the same untrimmed
square: that property also reports the original frame of a trimmed sprite, not its mesh.

The modifier therefore takes the assigned sprite's `Sprite.vertices` (the tight mesh in
sprite-local units relative to the pivot) and uses their minimum and maximum as the rectangle;
the four corners are still converted from the renderer's space into the placement root's local
space, and the dimensions remain the vanilla damage values. `PoisonAreaEffectModifierTests` now
pins the first frame's mesh rectangle from its 30 exported vertices. The in-game result of this
third correction was the blue rectangle shown in the next live-review screenshot: it matched the
trimmed mesh, but the reviewer wanted a smaller area. That finding led to the contact rectangle
below.

## Live-review follow-up: the reviewed contact rectangle

The mesh-bounds trigger above is superseded in turn. The 12/21 hitbox screenshot (572 x 347 px)
shows the blue trigger exactly on the trimmed `4.5625 x 2.0625` mesh (438 x 198 px at 96 px per
unit, sprite pivot at pixel (333.5, 196.5)), and the reviewer drew the wanted area in red inside
it. The red stroke centre lines at x 158 and 481.5 and y 105.5 and 262.5 map to sprite-local
x `-1.828 .. 1.542` and y `-0.688 .. 0.948`: `3.37 x 1.64` units at centre `(-0.143, 0.130)`.
The fog's faint outer alpha reaches the mesh bounds; the reviewer wants the hazard to cover only
the dense core.

`PoisonAreaEffectModifier` keeps reading `Sprite.vertices`, then calls `TryGetContactRect`, which
insets the mesh bounds by `ContactInsetLeft = 0.422`, `ContactInsetRight = 0.771`,
`ContactInsetBottom = 0.219` and `ContactInsetTop = 0.208` sprite units. For `PoisonFog_0` that
gives x `-1.828 .. 1.5415` and y `-0.68725 .. 0.94825`; at placement scale 1 the trigger is
`3.37 x 1.64` units centred at placement + `(-0.143, 0.130)`. A mesh too small for the insets logs
a warning and keeps its mesh bounds. `PoisonAreaEffectModifierTests` pins the resulting box against
the pixel measurement.

## Live confirmation

The fifth-round build was deployed to the test profile and reviewed in game. The F2 trigger box
matched the red rectangle drawn in the 12/21 screenshot, and standing outside that rectangle no
longer took poison damage. The reviewer reported the round as passed.
