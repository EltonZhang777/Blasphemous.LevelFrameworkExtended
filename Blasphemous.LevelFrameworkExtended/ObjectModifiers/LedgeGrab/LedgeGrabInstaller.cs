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
/// grab resources of one install attempt. Every side in the plan owns independent resources;
/// a failure on any side, including a later side, aborts only this attempt's grab transaction.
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

        LedgeGrabTransaction<TSideResource> transaction = new(resources);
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
}
