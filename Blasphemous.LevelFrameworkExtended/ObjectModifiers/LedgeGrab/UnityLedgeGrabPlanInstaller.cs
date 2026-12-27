#nullable enable
using Gameplay.GameControllers.Environment;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers.LedgeGrab;

/// <summary>Installs or rejects a final grab plan for one already-configured platform object.</summary>
internal interface ILedgeGrabPlanInstaller
{
    /// <summary>Attempts to install all sides of the plan as one ownership transaction.</summary>
    LedgeGrabInstallResult Install(GameObject platformObject, string objectId, LedgeGrabPlan plan);
}

/// <summary>
/// Production adapter that turns each planned native grab side into its own child subtree of the
/// platform root. The transaction core owns rollback; this adapter supplies the Unity resource operations.
/// </summary>
internal sealed class UnityLedgeGrabPlanInstaller : ILedgeGrabPlanInstaller
{
    public LedgeGrabInstallResult Install(GameObject platformObject, string objectId, LedgeGrabPlan plan)
    {
        if (platformObject == null)
        {
            throw new ArgumentNullException(nameof(platformObject));
        }
        if (objectId == null)
        {
            throw new ArgumentNullException(nameof(objectId));
        }

        return LedgeGrabInstaller.Install(plan, new UnityLedgeGrabResources(platformObject, objectId));
    }
}

/// <summary>
/// Native resource operations for one attempt. Every created object lives under the grab side's
/// own root, which stays inactive while its components are bound and is parented as a separate
/// child of the already-configured platform. Rollback destroys only that owned subtree. The
/// original platform's components, artwork, layer, name and any original rotated child are never
/// changed here.
/// </summary>
internal sealed class UnityLedgeGrabResources : ILedgeGrabResourceOperations<GameObject>
{
    private const string ClimbingLayerName = "Climbing";
    private readonly GameObject _platformObject;
    private readonly string _objectId;
    private readonly HashSet<GameObject> _rolledBack = [];

    internal UnityLedgeGrabResources(GameObject platformObject, string objectId)
    {
        _platformObject = platformObject ?? throw new ArgumentNullException(nameof(platformObject));
        _objectId = objectId ?? throw new ArgumentNullException(nameof(objectId));
    }

    /// <summary>Maps a planned side onto the native CliffLede side enum, never guessing by name or index.</summary>
    internal static CliffLede.CliffLedeSide MapNativeSide(LedgeGrabSide side)
    {
        switch (side)
        {
            case LedgeGrabSide.Left:
                return CliffLede.CliffLedeSide.Left;
            case LedgeGrabSide.Right:
                return CliffLede.CliffLedeSide.Right;
            default:
                throw new NotSupportedException($"No native CliffLede side mapping exists for {side}.");
        }
    }

    /// <summary>Returns the distinct child root name for one side of one platform object.</summary>
    internal static string SideRootName(string objectId, LedgeGrabSide side)
    {
        if (objectId == null)
        {
            throw new ArgumentNullException(nameof(objectId));
        }
        switch (side)
        {
            case LedgeGrabSide.Left:
                return objectId + "_LedgeGrab_Left";
            case LedgeGrabSide.Right:
                return objectId + "_LedgeGrab_Right";
            default:
                throw new NotSupportedException($"No native grab resource mapping exists for side {side}.");
        }
    }

    /// <summary>Returns the anchor child name belonging to one side root.</summary>
    internal static string RootTargetName(string sideRootName)
    {
        if (sideRootName == null)
        {
            throw new ArgumentNullException(nameof(sideRootName));
        }
        return sideRootName + "_RootTarget";
    }

    /// <summary>
    /// Maps one side's anchor onto the native child's position relative to its side root. Automatic
    /// axes are already relative to that root; explicit axes are final platform-root coordinates.
    /// </summary>
    internal static Vector3 RootTargetLocalPosition(LedgeGrabSidePlan side, Vector3 sideOrigin)
    {
        if (side == null)
        {
            throw new ArgumentNullException(nameof(side));
        }
        if (!IsFinite(sideOrigin.x) || !IsFinite(sideOrigin.y))
        {
            throw new InvalidOperationException("A ledge-grab side must have a finite side-root origin.");
        }

        float localX = ResolveLocalAnchor(side.AnchorX, sideOrigin.x, side.AnchorXIsExplicit, "x", side.Side);
        float localY = ResolveLocalAnchor(side.AnchorY, sideOrigin.y, side.AnchorYIsExplicit, "y", side.Side);
        return new Vector3
        {
            x = localX,
            y = localY,
            z = 0f,
        };
    }

    /// <summary>
    /// Selects the native side root from the configured solid collider's actual vertices in
    /// platform-root local space. Native Left uses the rightmost vertex and native Right the
    /// leftmost; equal lateral extents prefer the higher vertex, so the top corners of an upright
    /// box are selected too. Rotated solids therefore use their oriented vertices rather than
    /// combining separate world-AABB extrema into a point outside the solid.
    /// </summary>
    internal static Vector3 SelectSideOrigin(
        IList<Vector3> solidCornersLocal,
        LedgeGrabSide side)
    {
        if (solidCornersLocal == null)
        {
            throw new ArgumentNullException(nameof(solidCornersLocal));
        }
        if (solidCornersLocal.Count == 0)
        {
            throw new ArgumentException("A solid collider must provide at least one corner.", nameof(solidCornersLocal));
        }
        bool preferRight;
        switch (side)
        {
            case LedgeGrabSide.Left:
                preferRight = true;
                break;
            case LedgeGrabSide.Right:
                preferRight = false;
                break;
            default:
                throw new NotSupportedException($"No native grab-side origin exists for {side}.");
        }

        Vector3 selected = solidCornersLocal[0];
        if (!IsFinite(selected.x) || !IsFinite(selected.y))
        {
            throw new InvalidOperationException($"The {side} ledge-grab side has no finite platform boundary.");
        }
        for (int index = 1; index < solidCornersLocal.Count; index++)
        {
            Vector3 candidate = solidCornersLocal[index];
            if (!IsFinite(candidate.x) || !IsFinite(candidate.y))
            {
                throw new InvalidOperationException($"The {side} ledge-grab side has no finite platform boundary.");
            }
            if (IsPreferredSideCorner(candidate, selected, preferRight))
            {
                selected = candidate;
            }
        }

        return new Vector3
        {
            x = selected.x,
            y = selected.y,
            z = 0f,
        };
    }

    private static bool IsPreferredSideCorner(Vector3 candidate, Vector3 selected, bool preferRight)
    {
        float deltaX = candidate.x - selected.x;
        float lateralTolerance = 1e-5f * Math.Max(1f, Math.Max(Math.Abs(candidate.x), Math.Abs(selected.x)));
        if (preferRight)
        {
            if (deltaX > lateralTolerance)
            {
                return true;
            }
            if (deltaX < -lateralTolerance)
            {
                return false;
            }
        }
        else
        {
            if (deltaX < -lateralTolerance)
            {
                return true;
            }
            if (deltaX > lateralTolerance)
            {
                return false;
            }
        }
        return candidate.y > selected.y;
    }

    private static float ResolveLocalAnchor(
        float anchor,
        float sideOrigin,
        bool isExplicit,
        string axis,
        LedgeGrabSide side)
    {
        if (!isExplicit)
        {
            return anchor;
        }

        float local = anchor - sideOrigin;
        if (!IsFinite(local))
        {
            throw new InvalidOperationException(
                $"The explicit {side} anchor_{axis} cannot be represented relative to the side root.");
        }

        return local;
    }

    private static bool IsFinite(float value)
    {
        return !float.IsNaN(value) && !float.IsInfinity(value);
    }

    public GameObject CreateSide(LedgeGrabSidePlan side)
    {
        if (side == null)
        {
            throw new ArgumentNullException(nameof(side));
        }

        Vector3 sideOrigin = ResolveSideOrigin(side.Side);
        GameObject root = new(SideRootName(_objectId, side.Side));
        try
        {
            root.SetActive(false);
            int layer = LayerMask.NameToLayer(ClimbingLayerName);
            if (layer < 0)
            {
                throw new InvalidOperationException($"The Unity layer '{ClimbingLayerName}' does not exist.");
            }
            root.layer = layer;
            root.transform.SetParent(_platformObject.transform, false);
            root.transform.localPosition = sideOrigin;
            return root;
        }
        catch
        {
            UnityEngine.Object.Destroy(root);
            throw;
        }
    }

    public void BindSide(LedgeGrabSidePlan side, GameObject resource)
    {
        if (resource == null)
        {
            throw new ArgumentNullException(nameof(resource));
        }

        BoxCollider2D trigger = resource.AddComponent<BoxCollider2D>();
        trigger.isTrigger = true;
        trigger.size = new Vector2(side.SizeX, side.SizeY);
        trigger.offset = new Vector2(side.OffsetX, side.OffsetY);

        CliffLede ledge = resource.AddComponent<CliffLede>();
        ledge.cliffLedeSide = MapNativeSide(side.Side);
        ledge.isClimbable = true;

        GameObject rootTarget = new(RootTargetName(resource.name));
        bool parented = false;
        try
        {
            // Keep the anchor activeSelf=true. Its parent root is still inactive while binding,
            // so the anchor is not active in the hierarchy yet and cannot run Awake or Start
            // early. Commit activates the root, which also makes this child active for
            // CliffLede.Start's GetComponentInChildren<CliffLedeRootTarget>() lookup.
            rootTarget.layer = resource.layer;
            rootTarget.transform.SetParent(resource.transform, false);
            parented = true;
            rootTarget.transform.localPosition = RootTargetLocalPosition(side, resource.transform.localPosition);
            rootTarget.AddComponent<CliffLedeRootTarget>();
        }
        catch
        {
            // Once parented, rollback of the owning side root also destroys this child. Before
            // that point it is not reachable from the owned root and must clean itself up.
            if (!parented)
            {
                UnityEngine.Object.Destroy(rootTarget);
            }
            throw;
        }
    }

    public void Commit(IList<GameObject> sideResources)
    {
        foreach (GameObject resource in sideResources)
        {
            if (resource != null)
            {
                resource.SetActive(true);
            }
        }
    }

    public void RollbackSide(LedgeGrabSidePlan side, GameObject resource)
    {
        if (resource == null || !_rolledBack.Add(resource))
        {
            return;
        }

        try
        {
            resource.SetActive(false);
        }
        finally
        {
            UnityEngine.Object.Destroy(resource);
        }
    }

    private Vector3 ResolveSideOrigin(LedgeGrabSide side)
    {
        BoxCollider2D? solid = _platformObject.GetComponent<BoxCollider2D>();
        if (solid == null || !solid.enabled)
        {
            Transform rotated = _platformObject.transform.Find(_platformObject.name + "_Collider");
            solid = rotated != null ? rotated.GetComponent<BoxCollider2D>() : null;
        }
        if (solid == null || !solid.enabled)
        {
            throw new InvalidOperationException(
                $"Platform '{_objectId}' has no enabled solid BoxCollider2D to locate its grab sides.");
        }

        Transform platformTransform = _platformObject.transform;
        Transform solidTransform = solid.transform;
        Vector2 center = solid.offset;
        Vector2 halfExtents = solid.size * 0.5f;
        Vector3[] cornersLocal = new Vector3[4];
        int cornerIndex = 0;
        for (int xSign = -1; xSign <= 1; xSign += 2)
        {
            for (int ySign = -1; ySign <= 1; ySign += 2)
            {
                Vector3 solidLocal = new Vector3(
                    center.x + xSign * halfExtents.x,
                    center.y + ySign * halfExtents.y,
                    0f);
                cornersLocal[cornerIndex++] = platformTransform.InverseTransformPoint(
                    solidTransform.TransformPoint(solidLocal));
            }
        }
        return SelectSideOrigin(cornersLocal, side);
    }
}
