using Blasphemous.LevelFrameworkExtended.ObjectModifiers.LedgeGrab;
using Blasphemous.LevelFrameworkExtended.ObjectModifiers.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace Blasphemous.LevelFrameworkExtended.LedgeGrabInstallerTests;

/// <summary>
/// Pure-C# lifecycle tests for the single-left-side grab transaction. The in-memory resources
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
        public string? FailAt { get; set; }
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
            if (FailAt == "create")
            {
                throw new InvalidOperationException("create failed in fake");
            }
            if (ReturnNullOnCreate)
            {
                return null!;
            }
            Created++;
            Resource = new FakeSideResource();
            return Resource;
        }

        public void BindSide(LedgeGrabSidePlan side, FakeSideResource resource)
        {
            Events.Add("bind");
            LastSide = side;
            BindCalls++;
            resource.State = "partially-bound";
            if (FailAt == "bind")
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
            resource.StateBeforeCleanup = resource.State;
            resource.State = "cleanup-attempted";
            if (ThrowDuringCleanup)
            {
                throw new InvalidOperationException("cleanup failed in fake");
            }
            resource.State = "removed";
        }
    }

    private static LedgeGrabPlan DefaultLeftPlan()
    {
        PropertiesParseResult parsed = PropertiesParser.Parse(["ledge_grab = left"]);
        LedgeGrabDecision decision = LedgeGrabConfiguration.Decide(["ledge_grab = left"], parsed);
        Assert.Equal(LedgeGrabDecisionStatus.Planned, decision.Status);
        return Assert.IsType<LedgeGrabPlan>(decision.Plan);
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
}
