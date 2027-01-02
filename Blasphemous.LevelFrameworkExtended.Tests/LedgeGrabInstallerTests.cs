using Blasphemous.LevelFrameworkExtended.ObjectModifiers.LedgeGrab;
using Blasphemous.LevelFrameworkExtended.ObjectModifiers.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace Blasphemous.LevelFrameworkExtended.LedgeGrabInstallerTests;

/// <summary>
/// Pure-C# lifecycle tests for the multi-side grab transaction. The in-memory resources
/// stand in for native GameObjects, colliders and CliffLede components; no Unity code is run.
/// </summary>
public class LedgeGrabInstallerTests
{
    private sealed class FakeSideResource
    {
        public string State { get; set; } = "fresh";
        public string? StateBeforeCleanup { get; set; }
    }

    private sealed class FakeResources : ILedgeGrabResourceOperations<FakeSideResource>
    {
        public List<string> Events { get; } = [];
        public List<(LedgeGrabSide Side, FakeSideResource Resource)> CreatedSides { get; } = [];
        public List<LedgeGrabSide> BoundSides { get; } = [];
        public List<LedgeGrabSide> RolledBackSides { get; } = [];
        public List<FakeSideResource> CommittedResources { get; } = [];
        public string? FailAt { get; set; }
        public LedgeGrabSide? FailCreateSide { get; set; }
        public LedgeGrabSide? FailBindSide { get; set; }
        public LedgeGrabSide? ThrowDuringCleanupSide { get; set; }
        public bool ReturnNullOnCreate { get; set; }
        public bool ThrowDuringCleanup { get; set; }
        public int Created { get; private set; }
        public int BindCalls { get; private set; }
        public int CommitCalls { get; private set; }
        public int RollbackCalls { get; private set; }
        public int CommittedResourceCount { get; private set; }
        public LedgeGrabSidePlan? LastSide { get; private set; }
        public FakeSideResource? Resource { get; private set; }

        public FakeSideResource CreateSide(LedgeGrabSidePlan side)
        {
            Events.Add("create");
            LastSide = side;
            if (FailAt == "create" || FailCreateSide == side.Side)
            {
                throw new InvalidOperationException("create failed in fake");
            }
            if (ReturnNullOnCreate)
            {
                return null!;
            }
            Created++;
            Resource = new FakeSideResource();
            CreatedSides.Add((side.Side, Resource));
            return Resource;
        }

        public void BindSide(LedgeGrabSidePlan side, FakeSideResource resource)
        {
            Events.Add("bind");
            LastSide = side;
            BoundSides.Add(side.Side);
            BindCalls++;
            resource.State = "partially-bound";
            if (FailAt == "bind" || FailBindSide == side.Side)
            {
                throw new InvalidOperationException("bind failed in fake");
            }
            resource.State = "bound";
        }

        public void Commit(IList<FakeSideResource> sideResources)
        {
            Events.Add("commit");
            CommitCalls++;
            if (FailAt == "commit")
            {
                throw new InvalidOperationException("commit failed in fake");
            }
            CommittedResourceCount = sideResources.Count;
            CommittedResources.AddRange(sideResources);
            foreach (FakeSideResource resource in sideResources)
            {
                resource.State = "committed";
            }
        }

        public void RollbackSide(LedgeGrabSidePlan side, FakeSideResource resource)
        {
            Events.Add("rollback:" + side.Side);
            LastSide = side;
            RollbackCalls++;
            RolledBackSides.Add(side.Side);
            resource.StateBeforeCleanup = resource.State;
            resource.State = "cleanup-attempted";
            if (ThrowDuringCleanup || ThrowDuringCleanupSide == side.Side)
            {
                throw new InvalidOperationException("cleanup failed in fake");
            }
            resource.State = "removed";
        }
    }

    private static LedgeGrabPlan PlanFor(string selector)
    {
        string row = "ledge_grab = " + selector;
        string?[] raw = [row];
        PropertiesParseResult parsed = PropertiesParser.Parse(raw);
        LedgeGrabDecision decision = LedgeGrabConfiguration.Decide(raw, parsed);
        Assert.Equal(LedgeGrabDecisionStatus.Planned, decision.Status);
        return Assert.IsType<LedgeGrabPlan>(decision.Plan);
    }

    private static LedgeGrabPlan DefaultLeftPlan()
    {
        return PlanFor("left");
    }

    private static LedgeGrabPlan DefaultRightPlan()
    {
        return PlanFor("right");
    }

    private static LedgeGrabPlan DefaultBothPlan()
    {
        return PlanFor("both");
    }

    [Fact]
    public void SuccessfulSingleSideIsCreatedBoundAndCommittedOnce()
    {
        FakeResources resources = new();
        LedgeGrabPlan plan = DefaultLeftPlan();

        LedgeGrabInstallResult result = LedgeGrabInstaller.Install(plan, resources);

        Assert.Equal(new[] { "create", "bind", "commit" }, resources.Events);
        Assert.True(result.Committed);
        Assert.Null(result.Failure);
        Assert.Empty(result.CleanupFailures);
        Assert.False(result.CleanupIncomplete);
        Assert.Equal(1, resources.Created);
        Assert.Equal(1, resources.BindCalls);
        Assert.Equal(1, resources.CommitCalls);
        Assert.Equal(1, resources.CommittedResourceCount);
        Assert.Equal(0, resources.RollbackCalls);
        Assert.NotNull(resources.Resource);
        Assert.Equal("committed", resources.Resource!.State);
        Assert.Same(plan.Sides[0], resources.LastSide);
    }

    [Fact]
    public void SuccessfulRightSideIsCreatedBoundAndCommittedOnce()
    {
        FakeResources resources = new();
        LedgeGrabPlan plan = DefaultRightPlan();
        LedgeGrabSidePlan side = Assert.Single(plan.Sides);
        Assert.Equal(LedgeGrabSide.Right, side.Side);
        Assert.Equal(-0.15625f, side.AnchorX);
        Assert.Equal(-2.09375f, side.AnchorY);

        LedgeGrabInstallResult result = LedgeGrabInstaller.Install(plan, resources);

        Assert.Equal(new[] { "create", "bind", "commit" }, resources.Events);
        Assert.True(result.Committed);
        Assert.Null(result.Failure);
        Assert.Empty(result.CleanupFailures);
        Assert.False(result.CleanupIncomplete);
        Assert.Equal(1, resources.Created);
        Assert.Equal(1, resources.BindCalls);
        Assert.Equal(1, resources.CommitCalls);
        Assert.Equal(1, resources.CommittedResourceCount);
        Assert.Equal(0, resources.RollbackCalls);
        Assert.Empty(resources.RolledBackSides);
        Assert.Equal(new[] { LedgeGrabSide.Right }, resources.BoundSides);
        Assert.Equal(new[] { LedgeGrabSide.Right }, resources.CreatedSides.Select(entry => entry.Side));
        FakeSideResource resource = Assert.Single(resources.CommittedResources);
        Assert.Same(resource, resources.Resource);
        Assert.Equal("committed", resource.State);
        Assert.Same(side, resources.LastSide);
    }

    [Fact]
    public void SuccessfulBothPlanCreatesBindsAndCommitsTwoIndependentSides()
    {
        FakeResources resources = new();
        LedgeGrabPlan plan = DefaultBothPlan();
        Assert.Equal(2, plan.Sides.Count);
        LedgeGrabSidePlan left = plan.Sides[0];
        LedgeGrabSidePlan right = plan.Sides[1];

        LedgeGrabInstallResult result = LedgeGrabInstaller.Install(plan, resources);

        Assert.Equal(new[] { "create", "bind", "create", "bind", "commit" }, resources.Events);
        Assert.True(result.Committed);
        Assert.Null(result.Failure);
        Assert.Empty(result.CleanupFailures);
        Assert.False(result.CleanupIncomplete);
        Assert.Equal(2, resources.Created);
        Assert.Equal(2, resources.BindCalls);
        Assert.Equal(1, resources.CommitCalls);
        Assert.Equal(2, resources.CommittedResourceCount);
        Assert.Equal(0, resources.RollbackCalls);
        Assert.Empty(resources.RolledBackSides);
        Assert.Equal(new[] { LedgeGrabSide.Left, LedgeGrabSide.Right }, resources.BoundSides);
        Assert.Equal(
            new[] { LedgeGrabSide.Left, LedgeGrabSide.Right },
            resources.CreatedSides.Select(entry => entry.Side));
        FakeSideResource leftResource = resources.CreatedSides[0].Resource;
        FakeSideResource rightResource = resources.CreatedSides[1].Resource;
        Assert.NotSame(leftResource, rightResource);
        Assert.Equal("committed", leftResource.State);
        Assert.Equal("committed", rightResource.State);
        Assert.Equal(2, resources.CommittedResources.Count);
        Assert.Same(leftResource, resources.CommittedResources[0]);
        Assert.Same(rightResource, resources.CommittedResources[1]);
        Assert.Same(right, resources.LastSide);
        Assert.Equal(LedgeGrabSide.Left, left.Side);
        Assert.Equal(LedgeGrabSide.Right, right.Side);
        Assert.Equal(0.15625f, left.AnchorX);
        Assert.Equal(-0.15625f, right.AnchorX);
        Assert.Equal(-2.09375f, left.AnchorY);
        Assert.Equal(-2.09375f, right.AnchorY);
    }

    [Fact]
    public void CreateFailureReportsTheStageAndDoesNotTouchUnownedOrLaterOperations()
    {
        FakeResources resources = new() { FailAt = "create" };

        LedgeGrabInstallResult result = LedgeGrabInstaller.Install(DefaultLeftPlan(), resources);

        Assert.Equal(new[] { "create" }, resources.Events);
        Assert.False(result.Committed);
        Assert.Empty(result.CleanupFailures);
        Assert.False(result.CleanupIncomplete);
        LedgeGrabDiagnostic failure = Assert.IsType<LedgeGrabDiagnostic>(result.Failure);
        Assert.Equal(LedgeGrabDiagnosticKind.InstallFailed, failure.Kind);
        Assert.Equal(LedgeGrabInstallStage.CreateSide, failure.Stage);
        Assert.Equal(LedgeGrabSide.Left, failure.Side);
        Assert.Equal("create failed in fake", failure.Exception!.Message);
        Assert.Equal(-1, failure.PropertyIndex);
        Assert.Null(failure.RawRow);
        Assert.Equal(0, resources.Created);
        Assert.Equal(0, resources.BindCalls);
        Assert.Equal(0, resources.CommitCalls);
        Assert.Equal(0, resources.RollbackCalls);
    }

    [Fact]
    public void CreateReturningNoResourceIsAFailureWithNothingToRollBack()
    {
        FakeResources resources = new() { ReturnNullOnCreate = true };

        LedgeGrabInstallResult result = LedgeGrabInstaller.Install(DefaultLeftPlan(), resources);

        Assert.Equal(new[] { "create" }, resources.Events);
        Assert.False(result.Committed);
        Assert.Equal(LedgeGrabDiagnosticKind.InstallFailed, result.Failure!.Kind);
        Assert.Equal(LedgeGrabInstallStage.CreateSide, result.Failure.Stage);
        Assert.Equal(LedgeGrabSide.Left, result.Failure.Side);
        Assert.NotNull(result.Failure.Exception);
        Assert.Equal(0, resources.RollbackCalls);
        Assert.Equal(0, resources.CommitCalls);
    }

    [Fact]
    public void BindFailureRollsBackThePartiallyChangedSideAndNeverCommits()
    {
        FakeResources resources = new() { FailAt = "bind" };

        LedgeGrabInstallResult result = LedgeGrabInstaller.Install(DefaultLeftPlan(), resources);

        Assert.Equal(new[] { "create", "bind", "rollback:Left" }, resources.Events);
        Assert.False(result.Committed);
        Assert.Empty(result.CleanupFailures);
        Assert.NotNull(resources.Resource);
        Assert.Equal(1, resources.RollbackCalls);
        Assert.Equal("partially-bound", resources.Resource!.StateBeforeCleanup);
        Assert.Equal("removed", resources.Resource.State);
        Assert.Equal(0, resources.CommitCalls);
        Assert.Equal(0, resources.CommittedResourceCount);
        LedgeGrabDiagnostic failure = Assert.IsType<LedgeGrabDiagnostic>(result.Failure);
        Assert.Equal(LedgeGrabDiagnosticKind.InstallFailed, failure.Kind);
        Assert.Equal(LedgeGrabInstallStage.BindSide, failure.Stage);
        Assert.Equal(LedgeGrabSide.Left, failure.Side);
        Assert.Equal("bind failed in fake", failure.Exception!.Message);
    }

    [Fact]
    public void SecondSideCreateFailureRollsBackTheFirstSideAndNeverCommits()
    {
        FakeResources resources = new() { FailCreateSide = LedgeGrabSide.Right };

        LedgeGrabInstallResult result = LedgeGrabInstaller.Install(DefaultBothPlan(), resources);

        Assert.Equal(new[] { "create", "bind", "create", "rollback:Left" }, resources.Events);
        Assert.False(result.Committed);
        Assert.Empty(result.CleanupFailures);
        Assert.False(result.CleanupIncomplete);
        Assert.Equal(1, resources.Created);
        Assert.Equal(1, resources.BindCalls);
        Assert.Equal(0, resources.CommitCalls);
        Assert.Equal(0, resources.CommittedResourceCount);
        Assert.Equal(1, resources.RollbackCalls);
        Assert.Equal(new[] { LedgeGrabSide.Left }, resources.RolledBackSides);
        Assert.Equal(new[] { LedgeGrabSide.Left }, resources.BoundSides);
        FakeSideResource leftResource = resources.CreatedSides[0].Resource;
        Assert.Equal("bound", leftResource.StateBeforeCleanup);
        Assert.Equal("removed", leftResource.State);
        Assert.Empty(resources.CommittedResources);
        LedgeGrabDiagnostic failure = Assert.IsType<LedgeGrabDiagnostic>(result.Failure);
        Assert.Equal(LedgeGrabDiagnosticKind.InstallFailed, failure.Kind);
        Assert.Equal(LedgeGrabInstallStage.CreateSide, failure.Stage);
        Assert.Equal(LedgeGrabSide.Right, failure.Side);
        Assert.Equal("create failed in fake", failure.Exception!.Message);
        Assert.Equal(1, resources.RollbackCalls);
    }

    [Fact]
    public void SecondSideBindFailureRollsBackBothSidesInReverseOrderAndNeverCommits()
    {
        FakeResources resources = new() { FailBindSide = LedgeGrabSide.Right };

        LedgeGrabInstallResult result = LedgeGrabInstaller.Install(DefaultBothPlan(), resources);

        Assert.Equal(
            new[] { "create", "bind", "create", "bind", "rollback:Right", "rollback:Left" },
            resources.Events);
        Assert.False(result.Committed);
        Assert.Empty(result.CleanupFailures);
        Assert.False(result.CleanupIncomplete);
        Assert.Equal(2, resources.Created);
        Assert.Equal(2, resources.BindCalls);
        Assert.Equal(0, resources.CommitCalls);
        Assert.Equal(0, resources.CommittedResourceCount);
        Assert.Equal(2, resources.RollbackCalls);
        Assert.Equal(new[] { LedgeGrabSide.Right, LedgeGrabSide.Left }, resources.RolledBackSides);
        FakeSideResource leftResource = resources.CreatedSides[0].Resource;
        FakeSideResource rightResource = resources.CreatedSides[1].Resource;
        Assert.NotSame(leftResource, rightResource);
        Assert.Equal("bound", leftResource.StateBeforeCleanup);
        Assert.Equal("partially-bound", rightResource.StateBeforeCleanup);
        Assert.Equal("removed", leftResource.State);
        Assert.Equal("removed", rightResource.State);
        Assert.Empty(resources.CommittedResources);
        LedgeGrabDiagnostic failure = Assert.IsType<LedgeGrabDiagnostic>(result.Failure);
        Assert.Equal(LedgeGrabDiagnosticKind.InstallFailed, failure.Kind);
        Assert.Equal(LedgeGrabInstallStage.BindSide, failure.Stage);
        Assert.Equal(LedgeGrabSide.Right, failure.Side);
        Assert.Equal("bind failed in fake", failure.Exception!.Message);
        Assert.Contains("Right side", failure.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void CommitFailureWithBothSidesRollsBackBothSidesInReverseOrderAndNeverReportsCommitted()
    {
        FakeResources resources = new() { FailAt = "commit" };

        LedgeGrabInstallResult result = LedgeGrabInstaller.Install(DefaultBothPlan(), resources);

        Assert.Equal(
            new[] { "create", "bind", "create", "bind", "commit", "rollback:Right", "rollback:Left" },
            resources.Events);
        Assert.False(result.Committed);
        Assert.Empty(result.CleanupFailures);
        Assert.Equal(2, resources.Created);
        Assert.Equal(1, resources.CommitCalls);
        Assert.Equal(0, resources.CommittedResourceCount);
        Assert.Equal(2, resources.RollbackCalls);
        Assert.Equal(new[] { LedgeGrabSide.Right, LedgeGrabSide.Left }, resources.RolledBackSides);
        FakeSideResource leftResource = resources.CreatedSides[0].Resource;
        FakeSideResource rightResource = resources.CreatedSides[1].Resource;
        Assert.Equal("bound", leftResource.StateBeforeCleanup);
        Assert.Equal("bound", rightResource.StateBeforeCleanup);
        Assert.Equal("removed", leftResource.State);
        Assert.Equal("removed", rightResource.State);
        Assert.Empty(resources.CommittedResources);
        LedgeGrabDiagnostic failure = Assert.IsType<LedgeGrabDiagnostic>(result.Failure);
        Assert.Equal(LedgeGrabDiagnosticKind.InstallFailed, failure.Kind);
        Assert.Equal(LedgeGrabInstallStage.Commit, failure.Stage);
        Assert.Null(failure.Side);
        Assert.Equal("commit failed in fake", failure.Exception!.Message);
    }

    [Fact]
    public void CleanupFailureOnOneSideStillRollsBackTheOtherAndPreservesTheOriginalFailure()
    {
        FakeResources resources = new()
        {
            FailBindSide = LedgeGrabSide.Right,
            ThrowDuringCleanupSide = LedgeGrabSide.Right,
        };

        LedgeGrabInstallResult result = LedgeGrabInstaller.Install(DefaultBothPlan(), resources);

        Assert.Equal(
            new[] { "create", "bind", "create", "bind", "rollback:Right", "rollback:Left" },
            resources.Events);
        Assert.False(result.Committed);
        Assert.True(result.CleanupIncomplete);
        Assert.Equal(2, resources.RollbackCalls);
        Assert.Equal(new[] { LedgeGrabSide.Right, LedgeGrabSide.Left }, resources.RolledBackSides);
        FakeSideResource leftResource = resources.CreatedSides[0].Resource;
        FakeSideResource rightResource = resources.CreatedSides[1].Resource;
        Assert.Equal("removed", leftResource.State);
        Assert.Equal("cleanup-attempted", rightResource.State);
        Assert.Equal(0, resources.CommitCalls);
        LedgeGrabDiagnostic failure = Assert.IsType<LedgeGrabDiagnostic>(result.Failure);
        Assert.Equal(LedgeGrabDiagnosticKind.InstallFailed, failure.Kind);
        Assert.Equal(LedgeGrabInstallStage.BindSide, failure.Stage);
        Assert.Equal(LedgeGrabSide.Right, failure.Side);
        Assert.Equal("bind failed in fake", failure.Exception!.Message);
        LedgeGrabDiagnostic cleanup = Assert.Single(result.CleanupFailures);
        Assert.NotSame(failure, cleanup);
        Assert.Equal(LedgeGrabDiagnosticKind.CleanupFailed, cleanup.Kind);
        Assert.Equal(LedgeGrabSide.Right, cleanup.Side);
        Assert.Equal("cleanup failed in fake", cleanup.Exception!.Message);
    }

    [Fact]
    public void CommitFailureRollsBackTheFullyBoundSideAndNeverReportsCommitted()
    {
        FakeResources resources = new() { FailAt = "commit" };

        LedgeGrabInstallResult result = LedgeGrabInstaller.Install(DefaultLeftPlan(), resources);

        Assert.Equal(new[] { "create", "bind", "commit", "rollback:Left" }, resources.Events);
        Assert.False(result.Committed);
        Assert.Empty(result.CleanupFailures);
        Assert.NotNull(resources.Resource);
        Assert.Equal(1, resources.RollbackCalls);
        Assert.Equal("bound", resources.Resource!.StateBeforeCleanup);
        Assert.Equal("removed", resources.Resource.State);
        Assert.Equal(1, resources.CommitCalls);
        Assert.Equal(0, resources.CommittedResourceCount);
        LedgeGrabDiagnostic failure = Assert.IsType<LedgeGrabDiagnostic>(result.Failure);
        Assert.Equal(LedgeGrabDiagnosticKind.InstallFailed, failure.Kind);
        Assert.Equal(LedgeGrabInstallStage.Commit, failure.Stage);
        Assert.Null(failure.Side);
        Assert.Equal("commit failed in fake", failure.Exception!.Message);
    }

    [Fact]
    public void CleanupFailureIsCollectedSeparatelyWhileTheOriginalInstallFailureIsPreserved()
    {
        FakeResources resources = new() { FailAt = "bind", ThrowDuringCleanup = true };

        LedgeGrabInstallResult result = LedgeGrabInstaller.Install(DefaultLeftPlan(), resources);

        Assert.Equal(new[] { "create", "bind", "rollback:Left" }, resources.Events);
        Assert.False(result.Committed);
        Assert.True(result.CleanupIncomplete);
        Assert.Equal(1, resources.RollbackCalls);
        Assert.NotNull(resources.Resource);
        Assert.Equal("cleanup-attempted", resources.Resource!.State);
        Assert.Equal(0, resources.CommitCalls);
        LedgeGrabDiagnostic failure = Assert.IsType<LedgeGrabDiagnostic>(result.Failure);
        Assert.Equal(LedgeGrabDiagnosticKind.InstallFailed, failure.Kind);
        Assert.Equal(LedgeGrabInstallStage.BindSide, failure.Stage);
        Assert.Equal(LedgeGrabSide.Left, failure.Side);
        Assert.Equal("bind failed in fake", failure.Exception!.Message);
        LedgeGrabDiagnostic cleanup = Assert.Single(result.CleanupFailures);
        Assert.NotSame(failure, cleanup);
        Assert.Equal(LedgeGrabDiagnosticKind.CleanupFailed, cleanup.Kind);
        Assert.Null(cleanup.Stage);
        Assert.Equal(LedgeGrabSide.Left, cleanup.Side);
        Assert.Equal("cleanup failed in fake", cleanup.Exception!.Message);
        Assert.Contains("Left", cleanup.Message, StringComparison.Ordinal);
        Assert.Contains("cleanup", cleanup.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(-1, cleanup.PropertyIndex);
        Assert.Null(cleanup.RawRow);
    }

    [Fact]
    public void RepeatedAbortReturnsTheOriginalResultWithoutRollingBackEitherSideAgain()
    {
        FakeResources resources = new();
        LedgeGrabPlan plan = DefaultBothPlan();
        LedgeGrabTransaction<FakeSideResource> transaction = new(resources);
        FakeSideResource left = resources.CreateSide(plan.Sides[0]);
        transaction.Own(plan.Sides[0], left);
        resources.BindSide(plan.Sides[0], left);
        FakeSideResource right = resources.CreateSide(plan.Sides[1]);
        transaction.Own(plan.Sides[1], right);
        resources.BindSide(plan.Sides[1], right);
        InvalidOperationException primary = new("native bind failed");

        LedgeGrabInstallResult first = transaction.Abort(LedgeGrabInstallStage.BindSide, plan.Sides[1], primary);
        string[] eventsAfterFirstAbort = resources.Events.ToArray();
        LedgeGrabInstallResult second = transaction.Abort(
            LedgeGrabInstallStage.Commit,
            null,
            new InvalidOperationException("a later abort must not replace the first failure"));

        Assert.Equal(
            new[] { "create", "bind", "create", "bind", "rollback:Right", "rollback:Left" },
            eventsAfterFirstAbort);
        Assert.Equal(eventsAfterFirstAbort, resources.Events);
        Assert.Same(first, second);
        Assert.False(second.Committed);
        Assert.Empty(second.CleanupFailures);
        Assert.False(second.CleanupIncomplete);
        Assert.Equal(2, resources.Created);
        Assert.Equal(2, resources.RollbackCalls);
        Assert.Equal(new[] { LedgeGrabSide.Right, LedgeGrabSide.Left }, resources.RolledBackSides);
        Assert.Equal("removed", right.State);
        Assert.Equal("removed", left.State);
        LedgeGrabDiagnostic failure = Assert.IsType<LedgeGrabDiagnostic>(second.Failure);
        Assert.Same(primary, failure.Exception);
        Assert.Equal(LedgeGrabDiagnosticKind.InstallFailed, failure.Kind);
        Assert.Equal(LedgeGrabInstallStage.BindSide, failure.Stage);
        Assert.Equal(LedgeGrabSide.Right, failure.Side);
        Assert.Equal(0, resources.CommitCalls);
        Assert.Empty(resources.CommittedResources);
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(
            () => transaction.MarkCommitted());
        Assert.Contains("aborted", exception.Message, StringComparison.Ordinal);
        Assert.Empty(transaction.OwnedResources());
    }

    [Fact]
    public void RepeatedAbortWhenCleanupFailedKeepsTheOriginalCleanupDiagnosticWithoutRetrying()
    {
        FakeResources resources = new() { ThrowDuringCleanupSide = LedgeGrabSide.Right };
        LedgeGrabPlan plan = DefaultBothPlan();
        LedgeGrabTransaction<FakeSideResource> transaction = new(resources);
        FakeSideResource left = resources.CreateSide(plan.Sides[0]);
        transaction.Own(plan.Sides[0], left);
        resources.BindSide(plan.Sides[0], left);
        FakeSideResource right = resources.CreateSide(plan.Sides[1]);
        transaction.Own(plan.Sides[1], right);
        resources.BindSide(plan.Sides[1], right);
        InvalidOperationException primary = new("native bind failed");

        LedgeGrabInstallResult first = transaction.Abort(LedgeGrabInstallStage.BindSide, plan.Sides[1], primary);
        string[] eventsAfterFirstAbort = resources.Events.ToArray();
        LedgeGrabInstallResult second = transaction.Abort(LedgeGrabInstallStage.BindSide, plan.Sides[1], primary);

        Assert.Equal(
            new[] { "create", "bind", "create", "bind", "rollback:Right", "rollback:Left" },
            eventsAfterFirstAbort);
        Assert.Equal(eventsAfterFirstAbort, resources.Events);
        Assert.Same(first, second);
        Assert.False(second.Committed);
        Assert.True(second.CleanupIncomplete);
        Assert.Equal(2, resources.RollbackCalls);
        Assert.Equal(new[] { LedgeGrabSide.Right, LedgeGrabSide.Left }, resources.RolledBackSides);
        Assert.Equal("cleanup-attempted", right.State);
        Assert.Equal("removed", left.State);
        Assert.Same(first.Failure, second.Failure);
        LedgeGrabDiagnostic cleanup = Assert.Single(second.CleanupFailures);
        Assert.Same(first.CleanupFailures[0], cleanup);
        Assert.Equal(LedgeGrabDiagnosticKind.CleanupFailed, cleanup.Kind);
        Assert.Equal(LedgeGrabSide.Right, cleanup.Side);
        Assert.Equal("cleanup failed in fake", cleanup.Exception!.Message);
        Assert.Equal("native bind failed", second.Failure!.Exception!.Message);
        Assert.Equal(0, resources.CommitCalls);
    }

    [Fact]
    public void CommittedTransactionCannotBeAbortedOrRollBackASide()
    {
        FakeResources resources = new();
        LedgeGrabPlan plan = DefaultBothPlan();
        LedgeGrabTransaction<FakeSideResource> transaction = new(resources);
        FakeSideResource left = resources.CreateSide(plan.Sides[0]);
        transaction.Own(plan.Sides[0], left);
        resources.BindSide(plan.Sides[0], left);
        FakeSideResource right = resources.CreateSide(plan.Sides[1]);
        transaction.Own(plan.Sides[1], right);
        resources.BindSide(plan.Sides[1], right);
        resources.Commit(transaction.OwnedResources());
        transaction.MarkCommitted();
        transaction.MarkCommitted();

        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(
            () => transaction.Abort(LedgeGrabInstallStage.Commit, null, new InvalidOperationException("too late")));

        Assert.Contains("committed", exception.Message, StringComparison.Ordinal);
        Assert.Equal(new[] { "create", "bind", "create", "bind", "commit" }, resources.Events);
        Assert.Equal(0, resources.RollbackCalls);
        Assert.Empty(resources.RolledBackSides);
        Assert.Equal("committed", left.State);
        Assert.Equal("committed", right.State);
        Assert.Empty(transaction.OwnedResources());
        InvalidOperationException ownException = Assert.Throws<InvalidOperationException>(
            () => transaction.Own(plan.Sides[0], new FakeSideResource()));
        Assert.Contains("finished", ownException.Message, StringComparison.Ordinal);
    }
}
