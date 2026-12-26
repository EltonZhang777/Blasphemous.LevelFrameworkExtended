#nullable enable
using System;
using System.Collections.Generic;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers.LedgeGrab;

/// <summary>
/// Native resource operations used by the grab transaction. Implementations own only the grab
/// resources they create for the current attempt; the original platform modifier is never part
/// of this interface.
/// </summary>
/// <typeparam name="TSideResource">The resource handle representing one complete side subtree.</typeparam>
internal interface ILedgeGrabResourceOperations<TSideResource>
    where TSideResource : class
{
    /// <summary>Creates the side's isolated resources. Any partial creation cleans itself before throwing.</summary>
    TSideResource CreateSide(LedgeGrabSidePlan side);

    /// <summary>Binds the native trigger, CliffLede and anchor on the created side resources.</summary>
    void BindSide(LedgeGrabSidePlan side, TSideResource resource);

    /// <summary>Commits the fully bound sides and lists only the resources owned by this attempt.</summary>
    void Commit(IList<TSideResource> sideResources);

    /// <summary>Removes everything owned by one side of this attempt.</summary>
    void RollbackSide(LedgeGrabSidePlan side, TSideResource resource);
}

/// <summary>The outcome of installing one grab plan; committed and cleaned-up are never conflated.</summary>
internal sealed class LedgeGrabInstallResult
{
    private LedgeGrabInstallResult(
        bool committed,
        LedgeGrabDiagnostic? failure,
        IList<LedgeGrabDiagnostic> cleanupFailures)
    {
        Committed = committed;
        Failure = failure;
        CleanupFailures = cleanupFailures;
    }

    internal bool Committed { get; }
    internal LedgeGrabDiagnostic? Failure { get; }
    internal IList<LedgeGrabDiagnostic> CleanupFailures { get; }
    internal bool CleanupIncomplete => CleanupFailures.Count > 0;

    internal static LedgeGrabInstallResult Succeeded()
    {
        return new(true, null, new LedgeGrabDiagnostic[0]);
    }

    internal static LedgeGrabInstallResult Failed(
        LedgeGrabDiagnostic failure,
        IList<LedgeGrabDiagnostic> cleanupFailures)
    {
        return new(false, failure, cleanupFailures);
    }
}

/// <summary>
/// Pure-C# lifecycle for creating, binding, committing and, on any failure, cleaning up only the
/// grab resources of one install attempt. The first slice has one left side; the loop already
/// handles the sides a plan contains, which later slices can extend without changing rollback.
/// </summary>
internal static class LedgeGrabInstaller
{
    internal static LedgeGrabInstallResult Install<TSideResource>(
        LedgeGrabPlan plan,
        ILedgeGrabResourceOperations<TSideResource> resources)
        where TSideResource : class
    {
        if (plan == null)
        {
            throw new ArgumentNullException(nameof(plan));
        }
        if (resources == null)
        {
            throw new ArgumentNullException(nameof(resources));
        }

        Transaction<TSideResource> transaction = new(resources);
        foreach (LedgeGrabSidePlan side in plan.Sides)
        {
            TSideResource resource;
            try
            {
                resource = resources.CreateSide(side);
                if (resource == null)
                {
                    throw new InvalidOperationException($"Creating the {side.Side} grab side returned no resource.");
                }
            }
            catch (Exception exception)
            {
                return transaction.Abort(LedgeGrabInstallStage.CreateSide, side, exception);
            }

            transaction.Own(side, resource);
            try
            {
                resources.BindSide(side, resource);
            }
            catch (Exception exception)
            {
                return transaction.Abort(LedgeGrabInstallStage.BindSide, side, exception);
            }
        }

        try
        {
            resources.Commit(transaction.OwnedResources());
            transaction.MarkCommitted();
            return LedgeGrabInstallResult.Succeeded();
        }
        catch (Exception exception)
        {
            return transaction.Abort(LedgeGrabInstallStage.Commit, null, exception);
        }
    }

    private sealed class Transaction<TSideResource>
        where TSideResource : class
    {
        private readonly ILedgeGrabResourceOperations<TSideResource> _resources;
        private readonly List<OwnedSide> _owned = [];
        private bool _finished;

        internal Transaction(ILedgeGrabResourceOperations<TSideResource> resources)
        {
            _resources = resources;
        }

        internal void Own(LedgeGrabSidePlan side, TSideResource resource)
        {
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
            _finished = true;
            _owned.Clear();
        }

        internal LedgeGrabInstallResult Abort(
            LedgeGrabInstallStage stage,
            LedgeGrabSidePlan? failedSide,
            Exception primary)
        {
            if (_finished)
            {
                throw new InvalidOperationException("A finished ledge-grab transaction cannot be aborted.");
            }
            _finished = true;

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
            return LedgeGrabInstallResult.Failed(failure, cleanupFailures);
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
}
