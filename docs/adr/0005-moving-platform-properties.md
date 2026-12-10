# ADR 0005: Express a moving platform's destination and motion gate as properties

- Status: Accepted
- Date: 2026-12-06

## Context

A moving platform's travel destination lives in a `MovingPlatformDestination` marker child of the cloned scene, and the component that consumes it reads that marker once in `Start()`. The registration therefore cannot choose where a platform travels: every addition that reuses the same source object reuses the same destination. The same holds for motion: the platform creator starts motion unconditionally, so no registration can decide that a platform should stay still until the level's logic asks for it.

Two things are already in place and constrain the answer. `ObjectData.properties` is the framework's per-registration configuration surface, and ADR 0004 established a single parsing contract for it, reached through a marker interface plus a decorator at registration time. Separately, the three creators that use `StaticMovingPlatformModifier` were deliberately made to keep the movement component uninitialised, because the transplanted movement dependencies have not been proven safe to initialise there.

## Decision

**`destination` is expressed as two flat scalar keys, `destination_x` and `destination_y`, holding an absolute world position.** Absolute coordinates match `ObjectData.position`, the base modifier, and the blood-platform graph, and they stay well defined when the platform root carries rotation or scale. A relative offset would need inverse-transform arithmetic that the Unity-free test harness cannot exercise. The marker's z is inherited from the clone and never zeroed.

**`active_flag` names a flag that permits motion while true.** The platform is allowed to move only when that flag is true; while it is false the platform holds its current position and resumes from there. Suppression is not a load-time condition: the existing `condition` field is evaluated once and cannot express "moving while this flag is true".

**An absent `active_flag` means no gate at all.** The creator attaches no gating component, so the object graph of an ungated platform is identical to today's and the already-verified `platform-droppable-duskMountains-2` behaviour is unchanged. This is deliberately not implemented as "a gate that happens to be open".

**Property keys are snake_case**, matching `object_method`, `y_boundary` and `x_adjust`. Keys match case-insensitively but underscore is significant, so `activeFlag` and `active_flag` are different keys; the former is only reported as an unknown name.

**The gate is a small `MonoBehaviour` attached to the platform root by the creator's modifier.** It is not a Harmony patch, which would also affect platforms in unmodified scenes, and not a mod-level manager, which could not be rolled back per platform. It subscribes to the framework's flag-changed event and unsubscribes on disable, with destruction as a fallback, because level unload deactivates rather than necessarily destroys.

**The gate applies its first state from its own start or enable, not from `Apply`.** When a modifier adds a component, the component wakes immediately, before the platform component has run its own start and before the serialised start flag has taken effect; Unity does not order two components' starts on the same object. Applying state at that moment would read state that does not exist yet.

**Freezing and resuming both go through the platform's own toggle.** Freezing calls it, which kills the motion tween in place and closes the movement loop sound; resuming calls it again, and the platform's update loop restarts the tween from the current position. A single intended-state boolean is the only source of truth, so a repeated broadcast cannot toggle twice. Pausing the tween directly was rejected because it leaves the component's own running state true and leaves the loop sound playing.

**The gate re-asserts after persistence restore.** A freeze records "not running" in saved data, so a platform restored from a save would otherwise stay still even when its flag is true. This is an explicit, deliberate exception to "do not change persistence behaviour": it is required for the gate to mean anything across level reloads, and it overrides only what the gate itself wrote.

**Diagnostics stay split as ADR 0004 requires.** A half-supplied destination pair is a business decision, so the consumer logs one error and keeps the cloned marker position; unknown names remain the binder's warning. This group ships no parser and no second entry point.

**`StaticMovingPlatformModifier` survives unchanged, and its three registrations stay as they are.** Its purpose is to keep the movement component from ever initialising, which no flag value can express; `active_flag` says "initialised but not permitted to move yet", which is a different state. Deleting it would reintroduce the initialisation hazard it was written to avoid, for three registrations that no shipped level edit uses.

Only the moving-platform creator adopts the contract's marker interface. The three static creators neither parse nor report, so properties written on them are silently ignored — a real authoring hazard, and the reason this ADR states it explicitly.

## Consequences

Two platforms in the same level can now travel to different destinations and be gated by different flags purely through `properties`. Until the group-1 parser and binder tickets land, the two properties are unobservable.

A gated platform is not free: it carries one extra component, one event subscription for its lifetime, and a persistence interaction that overrides saved running state. Those costs are absent from every platform that omits `active_flag`.

Out of scope: validating that a destination lies inside the level, migrating the other object registrations, renaming any type id, and changing the string array format of `ObjectData.properties`.
