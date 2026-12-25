# ADR 0002: Rotate angled colliders on a child object

- Status: Accepted
- Date: 2026-12-03

## Context

Some level sprites show a slope or staircase but keep their `Transform` unrotated.
A `BoxCollider2D` on the root cannot be rotated independently from that sprite,
so applying the calibrated surface angle would also rotate the visible artwork.

## Decision

When `ColliderModifer` receives a non-zero angle, disable any root `Collider2D`
components and create or reuse a child named `<object-id>_Collider`. Put the
rotated `BoxCollider2D` on that child. Keep the root transform and renderer
unrotated so the sprite stays aligned with the source scene.

This is the explicit exception to the default rule that a collider modifier
must reuse an existing root `BoxCollider2D`.

## Consequences

Angled platforms need one extra child object, while straight platforms continue
to use the root collider. Reapplying the modifier reuses the same named child,
so repeated application does not accumulate colliders. Scene authors must keep
the visual rotation in the source sprite rather than rotating the root object.
