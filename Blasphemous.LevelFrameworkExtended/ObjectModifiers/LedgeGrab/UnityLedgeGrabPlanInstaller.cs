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

    /// <summary>Maps one side's final local anchor onto the native child's local position.</summary>
    internal static Vector3 RootTargetLocalPosition(LedgeGrabSidePlan side)
    {
        if (side == null)
        {
            throw new ArgumentNullException(nameof(side));
        }
        return new Vector3
        {
            x = side.AnchorX,
            y = side.AnchorY,
            z = 0f,
        };
    }

    public GameObject CreateSide(LedgeGrabSidePlan side)
    {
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
            rootTarget.transform.localPosition = RootTargetLocalPosition(side);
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
}
