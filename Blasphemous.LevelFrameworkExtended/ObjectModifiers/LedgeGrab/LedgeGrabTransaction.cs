#nullable enable
using System;
using System.Collections.Generic;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers.LedgeGrab;

/// <summary>
/// Owns only the side resources created by one install attempt. Aborting rolls the owned sides
/// back in reverse creation order. Repeated aborts are safe and return the original result
/// without touching any side again; a committed transaction can never be aborted.
/// </summary>
/// <typeparam name="TSideResource">The resource handle representing one complete side subtree.</typeparam>
internal sealed class LedgeGrabTransaction<TSideResource>
    where TSideResource : class
{
    private readonly ILedgeGrabResourceOperations<TSideResource> _resources;
    private readonly List<OwnedSide> _owned = [];
    private bool _committed;
    private LedgeGrabInstallResult? _abortedResult;

    internal LedgeGrabTransaction(ILedgeGrabResourceOperations<TSideResource> resources)
    {
        _resources = resources ?? throw new ArgumentNullException(nameof(resources));
    }

    internal void Own(LedgeGrabSidePlan side, TSideResource resource)
    {
        if (side == null)
        {
            throw new ArgumentNullException(nameof(side));
        }
        if (resource == null)
        {
            throw new ArgumentNullException(nameof(resource));
        }
        if (_committed || _abortedResult != null)
        {
            throw new InvalidOperationException("A finished ledge-grab transaction cannot own more resources.");
        }
        _owned.Add(new OwnedSide(side, resource));
    }

    internal IList<TSideResource> OwnedResources()
    {
        List<TSideResource> result = new(_owned.Count);
        foreach (OwnedSide owned in _owned)
        {
            result.Add(owned.Resource);
        }
        return result;
    }

    internal void MarkCommitted()
    {
        if (_abortedResult != null)
        {
            throw new InvalidOperationException("An aborted ledge-grab transaction cannot be committed.");
        }
        if (_committed)
        {
            return;
        }
        _committed = true;
        _owned.Clear();
    }

    internal LedgeGrabInstallResult Abort(
        LedgeGrabInstallStage stage,
        LedgeGrabSidePlan? failedSide,
        Exception primary)
    {
        if (_committed)
        {
            throw new InvalidOperationException("A committed ledge-grab transaction cannot be aborted.");
        }
        if (_abortedResult != null)
        {
            return _abortedResult;
        }

        List<LedgeGrabDiagnostic> cleanupFailures = [];
        for (int index = _owned.Count - 1; index >= 0; index--)
        {
            OwnedSide owned = _owned[index];
            try
            {
                _resources.RollbackSide(owned.Side, owned.Resource);
            }
            catch (Exception cleanupException)
            {
                cleanupFailures.Add(LedgeGrabDiagnostic.CleanupFailure(owned.Side.Side, cleanupException));
            }
        }
        _owned.Clear();

        LedgeGrabDiagnostic failure = LedgeGrabDiagnostic.InstallFailure(
            stage,
            failedSide?.Side,
            primary);
        _abortedResult = LedgeGrabInstallResult.Failed(failure, cleanupFailures);
        return _abortedResult;
    }

    private readonly struct OwnedSide
    {
        internal OwnedSide(LedgeGrabSidePlan side, TSideResource resource)
        {
            Side = side;
            Resource = resource;
        }

        internal LedgeGrabSidePlan Side { get; }
        internal TSideResource Resource { get; }
    }
}
