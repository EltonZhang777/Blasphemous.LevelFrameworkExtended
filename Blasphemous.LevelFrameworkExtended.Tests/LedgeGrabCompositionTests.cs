using Blasphemous.Framework.Levels;
using Blasphemous.Framework.Levels.Modifiers;
using Blasphemous.LevelFrameworkExtended.LedgeGrabRejectionTests;
using Blasphemous.LevelFrameworkExtended.ObjectModifiers.LedgeGrab;
using Blasphemous.LevelFrameworkExtended.ObjectModifiers.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;
using Xunit;
using static Blasphemous.LevelFrameworkExtended.LedgeGrabRejectionTests.GrabRejectionMatrix;

namespace Blasphemous.LevelFrameworkExtended.LedgeGrabCompositionTests;

/// <summary>
/// Composition tests use the real modifier, configuration and transaction core with in-memory
/// doubles for the original platform modifier, the native Unity installer and the log. They say
/// nothing about real Unity component behaviour.
/// </summary>
public class LedgeGrabCompositionTests
{
    private sealed class RecordingPlatform : IPropertiesContract
    {
        private readonly List<string> _events;
        private readonly Action<string, List<PropertiesDiagnostic>>? _report;

        public RecordingPlatform(
            List<string> events,
            Action<string, List<PropertiesDiagnostic>>? report = null)
        {
            _events = events;
            _report = report;
        }
        public int Calls { get; private set; }
        public PropertiesParseResult? LastParsed { get; private set; }
        public PropertiesBindResult<FillableProperties>? LastBound { get; private set; }
        public bool Configured { get; private set; }

        public void Apply(GameObject obj, ObjectData data, PropertiesParseResult parsed)
        {
            Calls++;
            LastParsed = parsed;
            _events.Add("platform");
            PropertiesBindResult<FillableProperties> bound =
                PropertiesBinder.Bind<FillableProperties>(parsed);
            LastBound = bound;
            Configured = bound.Value != null;
            _report?.Invoke(data.id, bound.Diagnostics);
        }
    }

    private sealed class RecordingInstaller : ILedgeGrabPlanInstaller
    {
        private readonly List<string> _events;
        private readonly ILedgeGrabResourceOperations<FakeSide>? _resources;
        public RecordingInstaller(List<string> events, ILedgeGrabResourceOperations<FakeSide>? resources = null)
        {
            _events = events;
            _resources = resources;
        }

        public int Calls { get; private set; }
        public string? ObjectId { get; private set; }
        public LedgeGrabPlan? Plan { get; private set; }
        public List<(string ObjectId, LedgeGrabPlan Plan)> Installations { get; } = [];
        public List<SuccessfulResources> AttemptResources { get; } = [];

        public LedgeGrabInstallResult Install(GameObject platformObject, string objectId, LedgeGrabPlan plan)
        {
            Calls++;
            ObjectId = objectId;
            Plan = plan;
            Installations.Add((objectId, plan));
            _events.Add("install");
            if (_resources != null)
            {
                return LedgeGrabInstaller.Install(plan, _resources);
            }
            SuccessfulResources attemptResources = new(_events);
            AttemptResources.Add(attemptResources);
            return LedgeGrabInstaller.Install(plan, attemptResources);
        }
    }

    private sealed class FakeSide
    {
        public bool PartialChange { get; set; }
        public bool CleanupAttempted { get; set; }
    }

    private class SuccessfulResources : ILedgeGrabResourceOperations<FakeSide>
    {
        protected readonly List<string> Events;
        public SuccessfulResources(List<string> events)
        {
            Events = events;
        }
        public bool RolledBack { get; protected set; }
        public bool CleanupFailed { get; protected set; }
        public bool Committed { get; protected set; }
        public List<FakeSide> CreatedSides { get; } = [];
        public List<LedgeGrabSidePlan> BoundSides { get; } = [];
        public List<LedgeGrabSidePlan> RolledBackSides { get; } = [];
        public List<FakeSide>? CommittedSides { get; private set; }

        public virtual FakeSide CreateSide(LedgeGrabSidePlan side)
        {
            Events.Add("create");
            FakeSide resource = new();
            CreatedSides.Add(resource);
            return resource;
        }

        public virtual void BindSide(LedgeGrabSidePlan side, FakeSide resource)
        {
            Events.Add("bind");
            BoundSides.Add(side);
            resource.PartialChange = true;
        }

        public virtual void Commit(IList<FakeSide> sideResources)
        {
            Events.Add("commit");
            CommittedSides = new List<FakeSide>(sideResources);
            Committed = true;
        }

        public virtual void RollbackSide(LedgeGrabSidePlan side, FakeSide resource)
        {
            Events.Add("rollback");
            RolledBackSides.Add(side);
            resource.CleanupAttempted = true;
            resource.PartialChange = false;
            RolledBack = true;
        }
    }

    private sealed class BindFailResources : SuccessfulResources
    {
        public BindFailResources(List<string> events) : base(events) { }

        public override void BindSide(LedgeGrabSidePlan side, FakeSide resource)
        {
            base.BindSide(side, resource);
            throw new InvalidOperationException("bind failed in fake");
        }
    }

    private sealed class SecondSideBindFailResources : SuccessfulResources
    {
        public SecondSideBindFailResources(List<string> events) : base(events) { }

        public override void BindSide(LedgeGrabSidePlan side, FakeSide resource)
        {
            base.BindSide(side, resource);
            if (side.Side == LedgeGrabSide.Right)
            {
                throw new InvalidOperationException("right bind failed in fake");
            }
        }
    }

    private sealed class BindAndCleanupFailResources : SuccessfulResources
    {
        public BindAndCleanupFailResources(List<string> events) : base(events) { }

        public override void BindSide(LedgeGrabSidePlan side, FakeSide resource)
        {
            base.BindSide(side, resource);
            throw new InvalidOperationException("bind failed in fake");
        }

        public override void RollbackSide(LedgeGrabSidePlan side, FakeSide resource)
        {
            Events.Add("rollback");
            resource.CleanupAttempted = true;
            CleanupFailed = true;
            RolledBack = true;
            throw new InvalidOperationException("cleanup failed in fake");
        }
    }

    private sealed class PlainPropertiesConsumer : IPropertiesContract
    {
        private readonly List<PropertiesParseResult> _received = [];

        public int Calls => _received.Count;
        public PropertiesParseResult Last => _received[_received.Count - 1];

        public void Apply(GameObject obj, ObjectData data, PropertiesParseResult parsed)
        {
            _received.Add(parsed);
        }
    }

    private static ObjectData CreateData(string id, params string?[] properties)
    {
        ObjectData data = new ObjectData();
        SetField(data, "type", "platform-solid-santos");
        SetField(data, "id", id);
        SetField(data, "properties", properties);
        return data;
    }

    private static void SetField<T>(ObjectData data, string name, T value)
    {
        FieldInfo field = typeof(ObjectData).GetField(
            name,
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)!;
        field.SetValue(data, value);
    }

    private static (LedgeGrabPlatformModifier Composition, RecordingPlatform Platform, RecordingInstaller Installer,
        List<LedgeGrabDiagnostic> Reported, List<string> ReportedIds, List<string> Events)
        Create(
            ILedgeGrabResourceOperations<FakeSide>? resources = null,
            List<string>? sharedEvents = null,
            Action<string, List<PropertiesDiagnostic>>? platformReport = null,
            Action<LedgeGrabDiagnostic>? observeReport = null)
    {
        List<string> events = sharedEvents ?? [];
        RecordingPlatform platform = new(events, platformReport);
        RecordingInstaller installer = new(events, resources);
        List<LedgeGrabDiagnostic> reported = [];
        List<string> reportedIds = [];
        LedgeGrabPlatformModifier composition = new(
            platform,
            installer,
            (id, diagnostic) =>
            {
                reportedIds.Add(id);
                reported.Add(diagnostic);
                observeReport?.Invoke(diagnostic);
            });
        return (composition, platform, installer, reported, reportedIds, events);
    }

    private static Action<string, List<PropertiesDiagnostic>> CaptureSharedLogs(
        List<(string Id, PropertiesDiagnosticSeverity Severity, string Message)> logs)
    {
        return (id, diagnostics) =>
        {
            PropertiesDiagnosticLog.Report(id, diagnostics, (reportedId, severity, message) =>
            {
                logs.Add((reportedId, severity, message));
            });
        };
    }

    private static LedgeGrabDiagnostic AssertFillCombinationDiagnostic(
        LedgeGrabDiagnostic diagnostic,
        int expectedIndex,
        string expectedKey,
        string expectedRawRow,
        string expectedValue)
    {
        Assert.Equal(LedgeGrabDiagnosticKind.UnsupportedFillCombination, diagnostic.Kind);
        Assert.Equal(PropertiesDiagnosticSeverity.Error, diagnostic.Severity);
        Assert.Equal(expectedIndex, diagnostic.PropertyIndex);
        Assert.Equal(expectedKey, diagnostic.Key);
        Assert.Equal(expectedRawRow, diagnostic.RawRow);
        Assert.Contains($"properties[{expectedIndex}]", diagnostic.Message, StringComparison.Ordinal);
        Assert.Contains("object_method=fill", diagnostic.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("ledge-grab", diagnostic.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Contains(expectedKey, diagnostic.Message, StringComparison.Ordinal);
        Assert.Contains(expectedValue, diagnostic.Message, StringComparison.Ordinal);
        Assert.Null(diagnostic.Stage);
        Assert.Null(diagnostic.Side);
        Assert.Null(diagnostic.Exception);
        return diagnostic;
    }

    private static void AssertDefaultSide(
        LedgeGrabSidePlan side,
        LedgeGrabSide expectedSide,
        float expectedAnchorX)
    {
        Assert.Equal(expectedSide, side.Side);
        Assert.Equal(1f, side.SizeX);
        Assert.Equal(1f, side.SizeY);
        Assert.Equal(0f, side.OffsetX);
        Assert.Equal(-0.5f, side.OffsetY);
        Assert.Equal(expectedAnchorX, side.AnchorX);
        Assert.Equal(-2.09375f, side.AnchorY);
    }

    private static void AssertGeometrySide(
        LedgeGrabSidePlan side,
        LedgeGrabSide expectedSide,
        float sizeX,
        float sizeY,
        float offsetX,
        float offsetY,
        float anchorX,
        float anchorY)
    {
        Assert.Equal(expectedSide, side.Side);
        Assert.Equal(sizeX, side.SizeX);
        Assert.Equal(sizeY, side.SizeY);
        Assert.Equal(offsetX, side.OffsetX);
        Assert.Equal(offsetY, side.OffsetY);
        Assert.Equal(anchorX, side.AnchorX);
        Assert.Equal(anchorY, side.AnchorY);
    }

    [Fact]
    public void AbsentSelectorRunsOnlyTheOriginalModifierOnTheOriginalParsedResult()
    {
        List<string> events = [];
        RecordingPlatform platform = new(events);
        RecordingInstaller installer = new(events);
        List<LedgeGrabDiagnostic> reported = [];
        LedgeGrabPlatformModifier composition = new(platform, installer, (_, d) => reported.Add(d));
        ObjectData data = CreateData("platform-solid-santos", "object_method = single", "ledge_grab_typo = 2");
        PropertiesParseResult parsed = PropertiesParser.Parse(data.properties);

        composition.Apply(null!, data, parsed);

        Assert.Equal(new[] { "platform" }, events);
        Assert.Equal(1, platform.Calls);
        Assert.Same(parsed, platform.LastParsed);
        Assert.True(platform.Configured);
        Assert.Equal(0, installer.Calls);
        Assert.Empty(reported);
    }

    [Fact]
    public void ValidLeftConfiguresOriginalFirstWithNonGrabRowsThenInstallsOneDefaultPlan()
    {
        List<string> events = [];
        RecordingPlatform platform = new(events);
        RecordingInstaller installer = new(events);
        List<LedgeGrabDiagnostic> reported = [];
        LedgeGrabPlatformModifier composition = new(platform, installer, (_, d) => reported.Add(d));
        ObjectData data = CreateData(
            "platform-solid-santos",
            "object_method = single",
            "ledge_grab = LeFt",
            "x_boundary = outer");
        PropertiesParseResult parsed = PropertiesParser.Parse(data.properties);

        composition.Apply(null!, data, parsed);

        Assert.Equal(new[] { "platform", "install", "create", "bind", "commit" }, events);
        Assert.Equal(1, platform.Calls);
        Assert.True(platform.Configured);
        Assert.NotNull(platform.LastParsed);
        Assert.NotSame(parsed, platform.LastParsed);
        Assert.Equal(new[] { "object_method", "x_boundary" }, platform.LastParsed!.Entries.Select(e => e.Name));
        Assert.DoesNotContain(platform.LastParsed.Entries, e => e.Name.IndexOf("ledge_grab", StringComparison.OrdinalIgnoreCase) >= 0);
        Assert.Equal(1, installer.Calls);
        Assert.Equal("platform-solid-santos", installer.ObjectId);
        LedgeGrabSidePlan side = Assert.Single(installer.Plan!.Sides);
        Assert.Equal(LedgeGrabSide.Left, side.Side);
        Assert.Equal(1f, side.SizeX);
        Assert.Equal(1f, side.SizeY);
        Assert.Equal(0f, side.OffsetX);
        Assert.Equal(-0.5f, side.OffsetY);
        Assert.Equal(0.15625f, side.AnchorX);
        Assert.Equal(-2.09375f, side.AnchorY);
        Assert.Empty(reported);
    }

    [Fact]
    public void ValidRightConfiguresOriginalFirstWithNonGrabRowsThenInstallsOnlyOneDefaultRightSide()
    {
        List<string> events = [];
        RecordingPlatform platform = new(events);
        RecordingInstaller installer = new(events);
        List<LedgeGrabDiagnostic> reported = [];
        LedgeGrabPlatformModifier composition = new(platform, installer, (_, d) => reported.Add(d));
        ObjectData data = CreateData(
            "platform-solid-santos",
            "object_method = single",
            "ledge_grab = RiGhT",
            "x_boundary = outer");
        PropertiesParseResult parsed = PropertiesParser.Parse(data.properties);

        composition.Apply(null!, data, parsed);

        Assert.Equal(new[] { "platform", "install", "create", "bind", "commit" }, events);
        Assert.Equal(1, platform.Calls);
        Assert.True(platform.Configured);
        Assert.NotNull(platform.LastParsed);
        Assert.NotSame(parsed, platform.LastParsed);
        Assert.Equal(new[] { "object_method", "x_boundary" }, platform.LastParsed!.Entries.Select(e => e.Name));
        Assert.Equal(new[] { "single", "outer" }, platform.LastParsed.Entries.Select(e => e.Value));
        Assert.Equal(new[] { 0, 2 }, platform.LastParsed.Entries.Select(e => e.Index));
        Assert.Equal(1, installer.Calls);
        Assert.Equal("platform-solid-santos", installer.ObjectId);
        LedgeGrabPlan plan = Assert.IsType<LedgeGrabPlan>(installer.Plan);
        LedgeGrabSidePlan side = Assert.Single(plan.Sides);
        AssertDefaultSide(side, LedgeGrabSide.Right, -0.15625f);
        Assert.DoesNotContain(plan.Sides, candidate => candidate.Side == LedgeGrabSide.Left);
        SuccessfulResources attempt = Assert.Single(installer.AttemptResources);
        FakeSide created = Assert.Single(attempt.CreatedSides);
        Assert.Equal(new[] { LedgeGrabSide.Right }, attempt.BoundSides.Select(candidate => candidate.Side));
        Assert.NotNull(attempt.CommittedSides);
        Assert.Same(created, Assert.Single(attempt.CommittedSides!));
        Assert.True(attempt.Committed);
        Assert.False(attempt.RolledBack);
        Assert.Empty(attempt.RolledBackSides);
        Assert.Empty(reported);
    }

    [Fact]
    public void ValidBothConfiguresOriginalFirstThenInstallsTwoIndependentDefaultSides()
    {
        List<string> events = [];
        RecordingPlatform platform = new(events);
        RecordingInstaller installer = new(events);
        List<LedgeGrabDiagnostic> reported = [];
        LedgeGrabPlatformModifier composition = new(platform, installer, (_, d) => reported.Add(d));
        ObjectData data = CreateData(
            "platform-solid-santos",
            "object_method = single",
            "  LeDgE_gRaB = BoTh  ",
            "x_boundary = outer");
        PropertiesParseResult parsed = PropertiesParser.Parse(data.properties);

        composition.Apply(null!, data, parsed);

        Assert.Equal(new[] { "platform", "install", "create", "bind", "create", "bind", "commit" }, events);
        Assert.Equal(1, platform.Calls);
        Assert.True(platform.Configured);
        Assert.NotNull(platform.LastParsed);
        Assert.Equal(new[] { "object_method", "x_boundary" }, platform.LastParsed!.Entries.Select(e => e.Name));
        Assert.Equal(new[] { "single", "outer" }, platform.LastParsed.Entries.Select(e => e.Value));
        Assert.Equal(new[] { 0, 2 }, platform.LastParsed.Entries.Select(e => e.Index));
        Assert.Equal(1, installer.Calls);
        Assert.Equal("platform-solid-santos", installer.ObjectId);
        LedgeGrabPlan plan = Assert.IsType<LedgeGrabPlan>(installer.Plan);
        Assert.Equal(2, plan.Sides.Count);
        LedgeGrabSidePlan left = plan.Sides[0];
        LedgeGrabSidePlan right = plan.Sides[1];
        Assert.NotSame(left, right);
        AssertDefaultSide(left, LedgeGrabSide.Left, 0.15625f);
        AssertDefaultSide(right, LedgeGrabSide.Right, -0.15625f);
        SuccessfulResources attempt = Assert.Single(installer.AttemptResources);
        Assert.Equal(2, attempt.CreatedSides.Count);
        FakeSide leftResource = attempt.CreatedSides[0];
        FakeSide rightResource = attempt.CreatedSides[1];
        Assert.NotSame(leftResource, rightResource);
        Assert.True(leftResource.PartialChange);
        Assert.True(rightResource.PartialChange);
        Assert.NotNull(attempt.CommittedSides);
        Assert.Equal(2, attempt.CommittedSides!.Count);
        Assert.Same(leftResource, attempt.CommittedSides[0]);
        Assert.Same(rightResource, attempt.CommittedSides[1]);
        Assert.Equal(new[] { LedgeGrabSide.Left, LedgeGrabSide.Right }, attempt.BoundSides.Select(candidate => candidate.Side));
        Assert.True(attempt.Committed);
        Assert.False(attempt.RolledBack);
        Assert.Empty(attempt.RolledBackSides);
        Assert.Empty(reported);
    }

    [Theory]
    [InlineData("ledge_grab = off", (int)LedgeGrabDiagnosticKind.UnsupportedSelector, 1)]
    [InlineData("ledge_grab =", (int)LedgeGrabDiagnosticKind.EmptySelector, 1)]
    [InlineData("ledge_grab = left|LEDGE_GRAB = left", (int)LedgeGrabDiagnosticKind.DuplicateSelector, 2)]
    public void RejectedPlanStillConfiguresOriginalButCreatesNoGrabAndReportsOnlyItsOwnError(
        string encodedRows,
        int expectedKind,
        int expectedIndex)
    {
        List<string> events = [];
        RecordingPlatform platform = new(events);
        RecordingInstaller installer = new(events);
        List<(string Id, LedgeGrabDiagnostic Diagnostic)> reported = [];
        LedgeGrabPlatformModifier composition = new(platform, installer, (id, d) => reported.Add((id, d)));
        ObjectData data = CreateData(
            "platform-solid-santos",
            new[] { "object_method = single" }.Concat(encodedRows.Split('|')).ToArray());
        PropertiesParseResult parsed = PropertiesParser.Parse(data.properties);

        composition.Apply(null!, data, parsed);

        Assert.Equal(new[] { "platform" }, events);
        Assert.Equal(1, platform.Calls);
        Assert.True(platform.Configured);
        Assert.NotNull(platform.LastParsed);
        Assert.Equal(new[] { "object_method" }, platform.LastParsed!.Entries.Select(e => e.Name));
        Assert.Equal(0, installer.Calls);
        (string id, LedgeGrabDiagnostic diagnostic) = Assert.Single(reported);
        Assert.Equal("platform-solid-santos", id);
        Assert.Equal((LedgeGrabDiagnosticKind)expectedKind, diagnostic.Kind);
        Assert.Equal(expectedIndex, diagnostic.PropertyIndex);
        Assert.Contains($"properties[{expectedIndex}]", diagnostic.Message, StringComparison.Ordinal);
        Assert.Null(diagnostic.Stage);
    }

    [Fact]
    public void BindFailureRollsBackOnlyGrabChangesAndLeavesOriginalConfigurationInPlace()
    {
        List<string> events = [];
        BindFailResources resources = new(events);
        (LedgeGrabPlatformModifier composition, RecordingPlatform platform, _, List<LedgeGrabDiagnostic> reported,
            List<string> reportedIds, _) = Create(resources, events);
        ObjectData data = CreateData("platform-solid-santos", "object_method = single", "ledge_grab = left");
        PropertiesParseResult parsed = PropertiesParser.Parse(data.properties);

        composition.Apply(null!, data, parsed);

        Assert.Equal(new[] { "platform", "install", "create", "bind", "rollback" }, events);
        Assert.True(platform.Configured);
        Assert.True(resources.RolledBack);
        Assert.False(resources.Committed);
        LedgeGrabDiagnostic failure = Assert.Single(reported);
        Assert.Equal(new[] { "platform-solid-santos" }, reportedIds);
        Assert.Equal(LedgeGrabDiagnosticKind.InstallFailed, failure.Kind);
        Assert.Equal(LedgeGrabInstallStage.BindSide, failure.Stage);
        Assert.Equal(LedgeGrabSide.Left, failure.Side);
        Assert.Equal("bind failed in fake", failure.Exception!.Message);
        Assert.Null(failure.RawRow);
    }

    [Fact]
    public void SecondSideBindFailureRollsBackBothSidesAndLeavesOriginalConfigurationInPlace()
    {
        List<string> events = [];
        SecondSideBindFailResources resources = new(events);
        (LedgeGrabPlatformModifier composition, RecordingPlatform platform, _, List<LedgeGrabDiagnostic> reported,
            List<string> reportedIds, _) = Create(resources, events);
        ObjectData data = CreateData(
            "platform-solid-santos",
            "object_method = single",
            "ledge_grab = both",
            "x_boundary = outer");
        PropertiesParseResult parsed = PropertiesParser.Parse(data.properties);

        composition.Apply(null!, data, parsed);

        Assert.Equal(new[] { "platform", "install", "create", "bind", "create", "bind", "rollback", "rollback" }, events);
        Assert.True(platform.Configured);
        Assert.NotNull(platform.LastParsed);
        Assert.Equal(new[] { "object_method", "x_boundary" }, platform.LastParsed!.Entries.Select(e => e.Name));
        Assert.Equal(new[] { "single", "outer" }, platform.LastParsed.Entries.Select(e => e.Value));
        Assert.Equal(2, resources.CreatedSides.Count);
        Assert.NotSame(resources.CreatedSides[0], resources.CreatedSides[1]);
        Assert.Equal(new[] { LedgeGrabSide.Left, LedgeGrabSide.Right }, resources.BoundSides.Select(side => side.Side));
        Assert.Equal(new[] { LedgeGrabSide.Right, LedgeGrabSide.Left }, resources.RolledBackSides.Select(side => side.Side));
        Assert.True(resources.RolledBack);
        Assert.False(resources.Committed);
        Assert.Null(resources.CommittedSides);
        Assert.All(resources.CreatedSides, side => Assert.True(side.CleanupAttempted));
        Assert.All(resources.CreatedSides, side => Assert.False(side.PartialChange));
        LedgeGrabDiagnostic failure = Assert.Single(reported);
        Assert.Equal(new[] { "platform-solid-santos" }, reportedIds);
        Assert.Equal(LedgeGrabDiagnosticKind.InstallFailed, failure.Kind);
        Assert.Equal(LedgeGrabInstallStage.BindSide, failure.Stage);
        Assert.Equal(LedgeGrabSide.Right, failure.Side);
        Assert.Equal("right bind failed in fake", failure.Exception!.Message);
        Assert.Contains("Right side", failure.Message, StringComparison.Ordinal);
        Assert.Null(failure.RawRow);
    }

    [Fact]
    public void SameTypeInstancesWithDifferentSelectionsDoNotSharePlansTransformStateOrResources()
    {
        List<string> events = [];
        RecordingPlatform platform = new(events);
        RecordingInstaller installer = new(events);
        List<LedgeGrabDiagnostic> reported = [];
        LedgeGrabPlatformModifier composition = new(platform, installer, (_, d) => reported.Add(d));
        ObjectData leftInstance = CreateData(
            "platform-solid-santos-left",
            "object_method = single",
            "ledge_grab = left");
        ObjectData rightInstance = CreateData(
            "platform-solid-santos-right",
            "object_method = single",
            "ledge_grab = right");
        ObjectData bothInstance = CreateData(
            "platform-solid-santos-both",
            "object_method = single",
            "ledge_grab = both");

        composition.Apply(null!, leftInstance, PropertiesParser.Parse(leftInstance.properties));
        composition.Apply(null!, rightInstance, PropertiesParser.Parse(rightInstance.properties));
        composition.Apply(null!, bothInstance, PropertiesParser.Parse(bothInstance.properties));

        Assert.Equal(3, platform.Calls);
        Assert.True(platform.Configured);
        Assert.Equal(3, installer.Calls);
        Assert.Equal(
            new[]
            {
                "platform", "install", "create", "bind", "commit",
                "platform", "install", "create", "bind", "commit",
                "platform", "install", "create", "bind", "create", "bind", "commit",
            },
            events);
        Assert.Equal(
            new[] { "platform-solid-santos-left", "platform-solid-santos-right", "platform-solid-santos-both" },
            installer.Installations.Select(call => call.ObjectId));
        LedgeGrabPlan leftPlan = installer.Installations[0].Plan;
        LedgeGrabPlan rightPlan = installer.Installations[1].Plan;
        LedgeGrabPlan bothPlan = installer.Installations[2].Plan;
        Assert.NotSame(leftPlan, rightPlan);
        Assert.NotSame(leftPlan, bothPlan);
        Assert.NotSame(rightPlan, bothPlan);
        LedgeGrabSidePlan leftSide = Assert.Single(leftPlan.Sides);
        LedgeGrabSidePlan rightSide = Assert.Single(rightPlan.Sides);
        AssertDefaultSide(leftSide, LedgeGrabSide.Left, 0.15625f);
        AssertDefaultSide(rightSide, LedgeGrabSide.Right, -0.15625f);
        Assert.Equal(2, bothPlan.Sides.Count);
        AssertDefaultSide(bothPlan.Sides[0], LedgeGrabSide.Left, 0.15625f);
        AssertDefaultSide(bothPlan.Sides[1], LedgeGrabSide.Right, -0.15625f);
        LedgeGrabSidePlan[] allSides =
        [
            leftSide,
            rightSide,
            bothPlan.Sides[0],
            bothPlan.Sides[1],
        ];
        Assert.Equal(allSides.Length, allSides.Distinct().Count());
        Assert.Equal(3, installer.AttemptResources.Count);
        SuccessfulResources leftAttempt = installer.AttemptResources[0];
        SuccessfulResources rightAttempt = installer.AttemptResources[1];
        SuccessfulResources bothAttempt = installer.AttemptResources[2];
        Assert.Single(leftAttempt.CreatedSides);
        Assert.Single(rightAttempt.CreatedSides);
        Assert.Equal(2, bothAttempt.CreatedSides.Count);
        FakeSide[] allResources = leftAttempt.CreatedSides
            .Concat(rightAttempt.CreatedSides)
            .Concat(bothAttempt.CreatedSides)
            .ToArray();
        Assert.Equal(4, allResources.Length);
        Assert.Equal(allResources.Length, allResources.Distinct().Count());
        Assert.All(allResources, resource => Assert.True(resource.PartialChange));
        Assert.All(allResources, resource => Assert.False(resource.CleanupAttempted));
        Assert.Same(leftAttempt.CreatedSides[0], Assert.Single(leftAttempt.CommittedSides!));
        Assert.Same(rightAttempt.CreatedSides[0], Assert.Single(rightAttempt.CommittedSides!));
        Assert.Equal(2, bothAttempt.CommittedSides!.Count);
        Assert.Same(bothAttempt.CreatedSides[0], bothAttempt.CommittedSides[0]);
        Assert.Same(bothAttempt.CreatedSides[1], bothAttempt.CommittedSides[1]);
        Assert.All(installer.AttemptResources, attempt => Assert.True(attempt.Committed));
        Assert.All(installer.AttemptResources, attempt => Assert.False(attempt.RolledBack));
        Assert.Empty(reported);

        // Earlier instances keep their own plans after later instances are configured.
        Assert.Same(leftPlan, installer.Installations[0].Plan);
        Assert.Single(leftPlan.Sides);
        AssertDefaultSide(leftPlan.Sides[0], LedgeGrabSide.Left, 0.15625f);
        Assert.Same(rightPlan, installer.Installations[1].Plan);
        Assert.Single(rightPlan.Sides);
        AssertDefaultSide(rightPlan.Sides[0], LedgeGrabSide.Right, -0.15625f);
    }

    [Fact]
    public void CleanupFailureIsReportedSeparatelyAndNeverTurnsAFailedInstallIntosuccess()
    {
        List<string> events = [];
        BindAndCleanupFailResources resources = new(events);
        (LedgeGrabPlatformModifier composition, RecordingPlatform platform, _, List<LedgeGrabDiagnostic> reported,
            List<string> reportedIds, _) = Create(resources, events);
        ObjectData data = CreateData("platform-solid-santos", "object_method = single", "ledge_grab = left");
        PropertiesParseResult parsed = PropertiesParser.Parse(data.properties);

        composition.Apply(null!, data, parsed);

        Assert.Equal(new[] { "platform", "install", "create", "bind", "rollback" }, events);
        Assert.True(platform.Configured);
        Assert.True(resources.RolledBack);
        Assert.True(resources.CleanupFailed);
        Assert.False(resources.Committed);
        Assert.Equal(2, reported.Count);
        Assert.All(reportedIds, id => Assert.Equal("platform-solid-santos", id));
        Assert.Equal(LedgeGrabDiagnosticKind.InstallFailed, reported[0].Kind);
        Assert.Equal(LedgeGrabInstallStage.BindSide, reported[0].Stage);
        Assert.Equal("bind failed in fake", reported[0].Exception!.Message);
        Assert.Equal(LedgeGrabDiagnosticKind.CleanupFailed, reported[1].Kind);
        Assert.Equal(LedgeGrabSide.Left, reported[1].Side);
        Assert.Equal("cleanup failed in fake", reported[1].Exception!.Message);
        Assert.Contains(reported, d => d.Message.IndexOf("cleanup", StringComparison.OrdinalIgnoreCase) >= 0);
        Assert.DoesNotContain(reported, d => d.Kind == LedgeGrabDiagnosticKind.EmptySelector
            || d.Kind == LedgeGrabDiagnosticKind.UnsupportedSelector
            || d.Kind == LedgeGrabDiagnosticKind.MalformedGrabRow);
    }

    [Fact]
    public void DecoratorReportsAnEmptySelectorOnlyOnceAsTheGrabConsumersFatalError()
    {
        List<string> events = [];
        (LedgeGrabPlatformModifier composition, RecordingPlatform platform, RecordingInstaller installer,
            List<LedgeGrabDiagnostic> reported, List<string> reportedIds, _) = Create(null, events);
        List<(string Id, PropertiesDiagnosticSeverity Severity, string Message)> sharedLogs = [];
        IModifier decorated = new PropertiesContractDecorator(composition, CaptureSharedLogs(sharedLogs));
        ObjectData data = CreateData(
            "platform-solid-santos",
            "object_method = single",
            "  LEDGE_GRAB =   ");

        decorated.Apply(null!, data);

        Assert.Empty(sharedLogs);
        LedgeGrabDiagnostic diagnostic = Assert.Single(reported);
        Assert.Equal("platform-solid-santos", Assert.Single(reportedIds));
        Assert.Equal(LedgeGrabDiagnosticKind.EmptySelector, diagnostic.Kind);
        Assert.Equal(PropertiesDiagnosticSeverity.Error, diagnostic.Severity);
        Assert.Equal(1, diagnostic.PropertyIndex);
        Assert.Equal("  LEDGE_GRAB =   ", diagnostic.RawRow);
        Assert.Contains("properties[1]", diagnostic.Message, StringComparison.Ordinal);
        Assert.Equal(new[] { "platform" }, events);
        Assert.True(platform.Configured);
        Assert.Equal(0, installer.Calls);
    }

    [Fact]
    public void DecoratorReportsADuplicateSelectorOnlyOnceAsTheGrabConsumersFatalError()
    {
        List<string> events = [];
        (LedgeGrabPlatformModifier composition, RecordingPlatform platform, RecordingInstaller installer,
            List<LedgeGrabDiagnostic> reported, _, _) = Create(null, events);
        List<(string Id, PropertiesDiagnosticSeverity Severity, string Message)> sharedLogs = [];
        IModifier decorated = new PropertiesContractDecorator(composition, CaptureSharedLogs(sharedLogs));
        ObjectData data = CreateData(
            "platform-solid-santos",
            "object_method = single",
            "ledge_grab = left",
            "LEDGE_GRAB = LEFT");

        decorated.Apply(null!, data);

        Assert.Empty(sharedLogs);
        LedgeGrabDiagnostic diagnostic = Assert.Single(reported);
        Assert.Equal(LedgeGrabDiagnosticKind.DuplicateSelector, diagnostic.Kind);
        Assert.Equal(PropertiesDiagnosticSeverity.Error, diagnostic.Severity);
        Assert.Equal(2, diagnostic.PropertyIndex);
        Assert.Equal("LEDGE_GRAB = LEFT", diagnostic.RawRow);
        Assert.Contains("properties[2]", diagnostic.Message, StringComparison.Ordinal);
        Assert.Equal(new[] { "platform" }, events);
        Assert.True(platform.Configured);
        Assert.Equal(0, installer.Calls);
    }

    [Fact]
    public void DecoratorReportsAnAttributedMalformedReservedRowOnlyOnceWithoutInstallingASide()
    {
        List<string> events = [];
        (LedgeGrabPlatformModifier composition, RecordingPlatform platform, RecordingInstaller installer,
            List<LedgeGrabDiagnostic> reported, _, _) = Create(null, events);
        List<(string Id, PropertiesDiagnosticSeverity Severity, string Message)> sharedLogs = [];
        IModifier decorated = new PropertiesContractDecorator(composition, CaptureSharedLogs(sharedLogs));
        ObjectData data = CreateData(
            "platform-solid-santos",
            "object_method = single",
            "ledge_grab = left",
            "  LEDGE_GRAB_EXTRA 3 ");

        decorated.Apply(null!, data);

        Assert.Empty(sharedLogs);
        LedgeGrabDiagnostic diagnostic = Assert.Single(reported);
        Assert.Equal(LedgeGrabDiagnosticKind.MalformedGrabRow, diagnostic.Kind);
        Assert.Equal(PropertiesDiagnosticSeverity.Error, diagnostic.Severity);
        Assert.Equal(2, diagnostic.PropertyIndex);
        Assert.Equal("LEDGE_GRAB_EXTRA", diagnostic.Key);
        Assert.Equal("  LEDGE_GRAB_EXTRA 3 ", diagnostic.RawRow);
        Assert.Contains("properties[2]", diagnostic.Message, StringComparison.Ordinal);
        Assert.Equal(new[] { "platform" }, events);
        Assert.True(platform.Configured);
        Assert.Equal(0, installer.Calls);
    }

    [Theory]
    [InlineData("right")]
    [InlineData("both")]
    public void DecoratorReportsAnAttributedMalformedReservedRowOnceForRightAndBoth(string selectorValue)
    {
        List<string> events = [];
        (LedgeGrabPlatformModifier composition, RecordingPlatform platform, RecordingInstaller installer,
            List<LedgeGrabDiagnostic> reported, _, _) = Create(null, events);
        List<(string Id, PropertiesDiagnosticSeverity Severity, string Message)> sharedLogs = [];
        IModifier decorated = new PropertiesContractDecorator(composition, CaptureSharedLogs(sharedLogs));
        ObjectData data = CreateData(
            "platform-solid-santos",
            "object_method = single",
            "ledge_grab = " + selectorValue,
            "  LEDGE_GRAB_EXTRA 3 ");

        decorated.Apply(null!, data);

        Assert.Empty(sharedLogs);
        LedgeGrabDiagnostic diagnostic = Assert.Single(reported);
        Assert.Equal(LedgeGrabDiagnosticKind.MalformedGrabRow, diagnostic.Kind);
        Assert.Equal(PropertiesDiagnosticSeverity.Error, diagnostic.Severity);
        Assert.Equal(2, diagnostic.PropertyIndex);
        Assert.Equal("LEDGE_GRAB_EXTRA", diagnostic.Key);
        Assert.Equal("  LEDGE_GRAB_EXTRA 3 ", diagnostic.RawRow);
        Assert.Contains("properties[2]", diagnostic.Message, StringComparison.Ordinal);
        Assert.Equal(new[] { "platform" }, events);
        Assert.True(platform.Configured);
        Assert.Equal(0, installer.Calls);
    }

    [Theory]
    [InlineData("left")]
    [InlineData("right")]
    [InlineData("both")]
    public void DecoratorKeepsUnrelatedDiagnosticsAtOriginalSeverityAndInstallsTheSelectedSides(
        string selectorValue)
    {
        List<string> events = [];
        (LedgeGrabPlatformModifier composition, RecordingPlatform platform, RecordingInstaller installer,
            List<LedgeGrabDiagnostic> reported, _, _) = Create(null, events);
        List<(string Id, PropertiesDiagnosticSeverity Severity, string Message)> sharedLogs = [];
        IModifier decorated = new PropertiesContractDecorator(composition, CaptureSharedLogs(sharedLogs));
        ObjectData data = CreateData(
            "platform-solid-santos",
            "object_method = single",
            "ledge_grab = " + selectorValue,
            "unrelated_gap",
            "ordinary_empty =",
            "x_boundary = outer",
            "X_BOUNDARY = outer",
            null!);

        decorated.Apply(null!, data);

        Assert.Empty(reported);
        Assert.Equal(4, sharedLogs.Count);
        Assert.All(sharedLogs, log => Assert.Equal("platform-solid-santos", log.Id));
        Assert.Equal(
            new[]
            {
                PropertiesDiagnosticSeverity.Error,
                PropertiesDiagnosticSeverity.Warning,
                PropertiesDiagnosticSeverity.Error,
                PropertiesDiagnosticSeverity.Error,
            },
            sharedLogs.Select(log => log.Severity));
        Assert.Contains("properties[2]", sharedLogs[0].Message, StringComparison.Ordinal);
        Assert.Contains("'ordinary_empty'", sharedLogs[1].Message, StringComparison.Ordinal);
        Assert.Contains("properties[5]", sharedLogs[2].Message, StringComparison.Ordinal);
        Assert.Contains("properties[6]", sharedLogs[3].Message, StringComparison.Ordinal);
        LedgeGrabSide[] expectedSides = selectorValue == "both"
            ? new[] { LedgeGrabSide.Left, LedgeGrabSide.Right }
            : new[] { selectorValue == "left" ? LedgeGrabSide.Left : LedgeGrabSide.Right };
        string[] expectedEvents = new[] { "platform", "install" }
            .Concat(expectedSides.Length == 1
                ? new[] { "create", "bind", "commit" }
                : new[] { "create", "bind", "create", "bind", "commit" })
            .ToArray();
        Assert.Equal(expectedEvents, events);
        Assert.True(platform.Configured);
        Assert.Equal(1, installer.Calls);
        LedgeGrabPlan plan = Assert.IsType<LedgeGrabPlan>(installer.Plan);
        Assert.Equal(expectedSides, plan.Sides.Select(side => side.Side));
        Assert.DoesNotContain(platform.LastParsed!.Entries,
            entry => entry.Name.IndexOf("ledge_grab", StringComparison.OrdinalIgnoreCase) >= 0);
        SuccessfulResources attempt = Assert.Single(installer.AttemptResources);
        Assert.Equal(expectedSides.Length, attempt.CreatedSides.Count);
        Assert.True(attempt.Committed);
        Assert.False(attempt.RolledBack);
        Assert.NotNull(attempt.CommittedSides);
        Assert.Equal(attempt.CreatedSides, attempt.CommittedSides!);
    }

    [Fact]
    public void DecoratorLeavesUnrelatedDiagnosticsWithTheirOriginalSeverityAndStillInstallsValidLeft()
    {
        List<string> events = [];
        (LedgeGrabPlatformModifier composition, RecordingPlatform platform, RecordingInstaller installer,
            List<LedgeGrabDiagnostic> reported, _, _) = Create(null, events);
        List<(string Id, PropertiesDiagnosticSeverity Severity, string Message)> sharedLogs = [];
        IModifier decorated = new PropertiesContractDecorator(composition, CaptureSharedLogs(sharedLogs));
        ObjectData data = CreateData(
            "platform-solid-santos",
            "object_method = single",
            "ledge_grab = left",
            "unrelated_gap",
            "ordinary_empty =",
            "x_boundary = outer",
            "X_BOUNDARY = outer",
            null!);

        decorated.Apply(null!, data);

        Assert.Empty(reported);
        Assert.Equal(4, sharedLogs.Count);
        Assert.All(sharedLogs, log => Assert.Equal("platform-solid-santos", log.Id));
        Assert.Equal(
            new[]
            {
                PropertiesDiagnosticSeverity.Error,
                PropertiesDiagnosticSeverity.Warning,
                PropertiesDiagnosticSeverity.Error,
                PropertiesDiagnosticSeverity.Error,
            },
            sharedLogs.Select(log => log.Severity));
        Assert.Contains("properties[2]", sharedLogs[0].Message, StringComparison.Ordinal);
        Assert.Contains("'ordinary_empty'", sharedLogs[1].Message, StringComparison.Ordinal);
        Assert.Contains("properties[5]", sharedLogs[2].Message, StringComparison.Ordinal);
        Assert.Contains("properties[6]", sharedLogs[3].Message, StringComparison.Ordinal);
        Assert.Equal(new[] { "platform", "install", "create", "bind", "commit" }, events);
        Assert.True(platform.Configured);
        Assert.Equal(1, installer.Calls);
        Assert.Empty(platform.LastParsed!.Entries.Where(e => e.Name.IndexOf("ledge_grab", StringComparison.OrdinalIgnoreCase) >= 0));
    }

    [Fact]
    public void DecoratorKeepsANonAttributedMalformedReservedRowAsOneOriginalSharedError()
    {
        List<string> events = [];
        (LedgeGrabPlatformModifier composition, RecordingPlatform platform, RecordingInstaller installer,
            List<LedgeGrabDiagnostic> reported, _, _) = Create(null, events);
        List<(string Id, PropertiesDiagnosticSeverity Severity, string Message)> sharedLogs = [];
        IModifier decorated = new PropertiesContractDecorator(composition, CaptureSharedLogs(sharedLogs));
        ObjectData data = CreateData(
            "platform-solid-santos",
            "object_method = single",
            "ledge_grab_left_size_x 2");

        decorated.Apply(null!, data);

        Assert.Empty(reported);
        (string id, PropertiesDiagnosticSeverity severity, string message) = Assert.Single(sharedLogs);
        Assert.Equal("platform-solid-santos", id);
        Assert.Equal(PropertiesDiagnosticSeverity.Error, severity);
        Assert.Contains("properties[1]", message, StringComparison.Ordinal);
        Assert.Contains("has no '=' separator", message, StringComparison.Ordinal);
        Assert.Equal(new[] { "platform" }, events);
        Assert.True(platform.Configured);
        Assert.Equal(0, installer.Calls);
    }

    [Fact]
    public void DecoratorStillReportsEveryParsedDiagnosticOnceToAnOrdinaryContractConsumer()
    {
        PlainPropertiesConsumer consumer = new();
        List<(string Id, PropertiesDiagnosticSeverity Severity, string Message)> sharedLogs = [];
        IModifier decorated = new PropertiesContractDecorator(consumer, CaptureSharedLogs(sharedLogs));
        ObjectData data = CreateData(
            "platform-solid-santos",
            "object_method = single",
            "ordinary_empty =",
            "broken_without_equals",
            "x_boundary = outer",
            "X_BOUNDARY = outer");

        decorated.Apply(null!, data);

        Assert.Equal(1, consumer.Calls);
        Assert.Equal(new[] { 1, 2, 4 }, consumer.Last.Diagnostics.Select(d => d.Index));
        Assert.Equal(3, sharedLogs.Count);
        Assert.All(sharedLogs, log => Assert.Equal("platform-solid-santos", log.Id));
        Assert.Equal(
            new[]
            {
                PropertiesDiagnosticSeverity.Warning,
                PropertiesDiagnosticSeverity.Error,
                PropertiesDiagnosticSeverity.Error,
            },
            sharedLogs.Select(log => log.Severity));
        Assert.Contains("'ordinary_empty'", sharedLogs[0].Message, StringComparison.Ordinal);
        Assert.Contains("properties[2]", sharedLogs[1].Message, StringComparison.Ordinal);
        Assert.Contains("properties[4]", sharedLogs[2].Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("left", "fill")]
    [InlineData("LEFT", "FILL")]
    [InlineData("  LeFt  ", " Fill ")]
    [InlineData("right", "fill")]
    [InlineData("RIGHT", "FILL")]
    [InlineData("  RiGhT  ", " Fill ")]
    [InlineData("both", "fill")]
    [InlineData("BOTH", "FILL")]
    [InlineData("  BoTh  ", " Fill ")]
    [InlineData("left", "1")]
    [InlineData("RIGHT", "1")]
    [InlineData("both", "1")]
    public void FillCombinationRejectsAfterOriginalPlatformRunsWithoutInstallingAnyGrab(
        string selectorValue,
        string methodValue)
    {
        List<string> events = [];
        (LedgeGrabPlatformModifier composition, RecordingPlatform platform, RecordingInstaller installer,
            List<LedgeGrabDiagnostic> reported, List<string> reportedIds, _) =
            Create(null, events, observeReport: _ => events.Add("report"));
        string selectorRow = $"  LEDGE_GRAB = {selectorValue}  ";
        string methodRow = $"  OBJECT_METHOD = {methodValue}  ";
        ObjectData data = CreateData(
            "platform-solid-santos-fill-conflict",
            selectorRow,
            "x_boundary = outer",
            methodRow,
            "top = 12.5");
        PropertiesParseResult parsed = PropertiesParser.Parse(data.properties);

        composition.Apply(null!, data, parsed);

        Assert.Equal(new[] { "platform", "report" }, events);
        Assert.Equal(1, platform.Calls);
        Assert.True(platform.Configured);
        Assert.NotNull(platform.LastParsed);
        Assert.NotSame(parsed, platform.LastParsed);
        Assert.Equal(
            new[] { "x_boundary", "OBJECT_METHOD", "top" },
            platform.LastParsed!.Entries.Select(e => e.Name));
        Assert.Equal(
            new[] { "outer", methodValue.Trim(), "12.5" },
            platform.LastParsed.Entries.Select(e => e.Value));
        Assert.Equal(new[] { 1, 2, 3 }, platform.LastParsed.Entries.Select(e => e.Index));
        Assert.NotNull(platform.LastBound);
        Assert.Equal(FillableProperties.ObjectMethod.Fill, platform.LastBound!.Value!.Method);
        Assert.Equal(0, installer.Calls);
        Assert.Empty(installer.Installations);
        Assert.Empty(installer.AttemptResources);
        LedgeGrabDiagnostic diagnostic = Assert.Single(reported);
        Assert.Equal("platform-solid-santos-fill-conflict", Assert.Single(reportedIds));
        AssertFillCombinationDiagnostic(diagnostic, 2, "OBJECT_METHOD", methodRow, methodValue.Trim());
    }

    [Fact]
    public void FillCombinationWithValidCustomGeometryStillRejectsBeforeInstallingAnyGrab()
    {
        List<string> events = [];
        (LedgeGrabPlatformModifier composition, RecordingPlatform platform, RecordingInstaller installer,
            List<LedgeGrabDiagnostic> reported, List<string> reportedIds, _) = Create(null, events);
        ObjectData data = CreateData(
            "platform-solid-santos-fill-custom-geometry",
            "object_method = Fill",
            "ledge_grab = both",
            "ledge_grab_left_size_x = 2",
            "ledge_grab_right_offset_y = 0.5",
            "x_boundary = outer");
        PropertiesParseResult parsed = PropertiesParser.Parse(data.properties);

        composition.Apply(null!, data, parsed);

        Assert.Equal(new[] { "platform" }, events);
        Assert.Equal(1, platform.Calls);
        Assert.True(platform.Configured);
        Assert.NotSame(parsed, platform.LastParsed);
        Assert.Equal(
            new[] { "object_method", "x_boundary" },
            platform.LastParsed!.Entries.Select(e => e.Name));
        Assert.Equal(new[] { "Fill", "outer" }, platform.LastParsed.Entries.Select(e => e.Value));
        Assert.Equal(new[] { 0, 4 }, platform.LastParsed.Entries.Select(e => e.Index));
        Assert.Equal(FillableProperties.ObjectMethod.Fill, platform.LastBound!.Value!.Method);
        Assert.Equal(0, installer.Calls);
        Assert.Empty(installer.Installations);
        Assert.Empty(installer.AttemptResources);
        LedgeGrabDiagnostic diagnostic = Assert.Single(reported);
        Assert.Equal("platform-solid-santos-fill-custom-geometry", Assert.Single(reportedIds));
        AssertFillCombinationDiagnostic(
            diagnostic,
            0,
            "object_method",
            "object_method = Fill",
            "Fill");
    }

    [Fact]
    public void FillWithoutSelectorRunsOnlyOriginalPlatformWithNoGrabDiagnostic()
    {
        List<string> events = [];
        (LedgeGrabPlatformModifier composition, RecordingPlatform platform, RecordingInstaller installer,
            List<LedgeGrabDiagnostic> reported, List<string> reportedIds, _) = Create(null, events);
        ObjectData data = CreateData("platform-solid-santos", "object_method = fill", "x_boundary = outer");
        PropertiesParseResult parsed = PropertiesParser.Parse(data.properties);

        composition.Apply(null!, data, parsed);

        Assert.Equal(new[] { "platform" }, events);
        Assert.Equal(1, platform.Calls);
        Assert.True(platform.Configured);
        Assert.Same(parsed, platform.LastParsed);
        Assert.Equal(FillableProperties.ObjectMethod.Fill, platform.LastBound!.Value!.Method);
        Assert.Equal(0, installer.Calls);
        Assert.Empty(reported);
        Assert.Empty(reportedIds);
    }

    [Theory]
    [InlineData("ledge_grab = off", (int)LedgeGrabDiagnosticKind.UnsupportedSelector)]
    [InlineData("ledge_grab = none", (int)LedgeGrabDiagnosticKind.UnsupportedSelector)]
    [InlineData("ledge_grab =", (int)LedgeGrabDiagnosticKind.EmptySelector)]
    public void FillWithDisabledSelectorReportsOnlySelectorErrorAndRunsOriginalPlatform(
        string selectorRow,
        int expectedKind)
    {
        List<string> events = [];
        (LedgeGrabPlatformModifier composition, RecordingPlatform platform, RecordingInstaller installer,
            List<LedgeGrabDiagnostic> reported, List<string> reportedIds, _) = Create(null, events);
        ObjectData data = CreateData(
            "platform-solid-santos",
            "object_method = fill",
            selectorRow,
            "x_boundary = outer");

        composition.Apply(null!, data, PropertiesParser.Parse(data.properties));

        Assert.Equal(new[] { "platform" }, events);
        Assert.Equal(1, platform.Calls);
        Assert.True(platform.Configured);
        Assert.Equal(
            new[] { "object_method", "x_boundary" },
            platform.LastParsed!.Entries.Select(e => e.Name));
        Assert.Equal(new[] { "fill", "outer" }, platform.LastParsed.Entries.Select(e => e.Value));
        Assert.Equal(FillableProperties.ObjectMethod.Fill, platform.LastBound!.Value!.Method);
        Assert.Equal(0, installer.Calls);
        LedgeGrabDiagnostic diagnostic = Assert.Single(reported);
        Assert.Equal("platform-solid-santos", Assert.Single(reportedIds));
        Assert.Equal((LedgeGrabDiagnosticKind)expectedKind, diagnostic.Kind);
        Assert.NotEqual(LedgeGrabDiagnosticKind.UnsupportedFillCombination, diagnostic.Kind);
    }

    [Fact]
    public void FillRejectionAfterDuplicateObjectMethodKeepsSharedStageOneDiagnosticOnce()
    {
        List<string> events = [];
        List<(string Id, PropertiesDiagnosticSeverity Severity, string Message)> sharedLogs = [];
        List<(string Id, PropertiesDiagnosticSeverity Severity, string Message)> platformLogs = [];
        (LedgeGrabPlatformModifier composition, RecordingPlatform platform, RecordingInstaller installer,
            List<LedgeGrabDiagnostic> reported, List<string> reportedIds, _) =
            Create(null, events, CaptureSharedLogs(platformLogs));
        IModifier decorated = new PropertiesContractDecorator(composition, CaptureSharedLogs(sharedLogs));
        const string duplicateRow = "  OBJECT_METHOD = fill  ";
        ObjectData data = CreateData(
            "fill-duplicate",
            "object_method = single",
            "ledge_grab = both",
            duplicateRow,
            "x_boundary = outer");

        decorated.Apply(null!, data);

        Assert.Equal(new[] { "platform" }, events);
        Assert.Equal(1, platform.Calls);
        Assert.True(platform.Configured);
        Assert.Equal(
            new[] { "OBJECT_METHOD", "x_boundary" },
            platform.LastParsed!.Entries.Select(e => e.Name));
        Assert.Equal(new[] { "fill", "outer" }, platform.LastParsed.Entries.Select(e => e.Value));
        Assert.Equal(new[] { 2, 3 }, platform.LastParsed.Entries.Select(e => e.Index));
        Assert.Equal(FillableProperties.ObjectMethod.Fill, platform.LastBound!.Value!.Method);
        Assert.Equal(0, installer.Calls);
        Assert.Empty(installer.Installations);
        Assert.Empty(platformLogs);
        (string id, PropertiesDiagnosticSeverity severity, string message) = Assert.Single(sharedLogs);
        Assert.Equal("fill-duplicate", id);
        Assert.Equal(PropertiesDiagnosticSeverity.Error, severity);
        Assert.Contains("properties[2]", message, StringComparison.Ordinal);
        Assert.Contains("object_method", message, StringComparison.OrdinalIgnoreCase);
        LedgeGrabDiagnostic diagnostic = Assert.Single(reported);
        Assert.Equal("fill-duplicate", Assert.Single(reportedIds));
        AssertFillCombinationDiagnostic(diagnostic, 2, "OBJECT_METHOD", duplicateRow, "fill");
    }

    [Theory]
    [InlineData("object_method = bogus")]
    [InlineData("object_method = flip")]
    [InlineData("object_method = 42")]
    [InlineData("object_method = -1")]
    public void InvalidObjectMethodKeepsOriginalBinderErrorOnceAndStillInstallsSingleObjectGrab(
        string methodRow)
    {
        List<string> events = [];
        List<(string Id, PropertiesDiagnosticSeverity Severity, string Message)> sharedLogs = [];
        List<(string Id, PropertiesDiagnosticSeverity Severity, string Message)> platformLogs = [];
        (LedgeGrabPlatformModifier composition, RecordingPlatform platform, RecordingInstaller installer,
            List<LedgeGrabDiagnostic> reported, List<string> reportedIds, _) =
            Create(null, events, CaptureSharedLogs(platformLogs));
        IModifier decorated = new PropertiesContractDecorator(composition, CaptureSharedLogs(sharedLogs));
        ObjectData data = CreateData(
            "platform-solid-santos",
            "ledge_grab = left",
            methodRow,
            "x_boundary = outer");

        decorated.Apply(null!, data);

        Assert.Equal(new[] { "platform", "install", "create", "bind", "commit" }, events);
        Assert.Equal(1, platform.Calls);
        Assert.True(platform.Configured);
        Assert.Equal(
            new[] { "object_method", "x_boundary" },
            platform.LastParsed!.Entries.Select(e => e.Name));
        Assert.Equal(new[] { methodRow.Split('=')[1].Trim(), "outer" }, platform.LastParsed.Entries.Select(e => e.Value));
        Assert.Equal(new[] { 1, 2 }, platform.LastParsed.Entries.Select(e => e.Index));
        Assert.NotNull(platform.LastBound);
        Assert.Equal(FillableProperties.ObjectMethod.Single, platform.LastBound!.Value!.Method);
        PropertiesDiagnostic bindError = Assert.Single(platform.LastBound.Diagnostics);
        Assert.Equal(PropertiesDiagnosticKind.FieldBindFailed, bindError.Kind);
        Assert.Equal(PropertiesDiagnosticSeverity.Error, bindError.Severity);
        Assert.Equal("object_method", bindError.Name, ignoreCase: true);
        Assert.Equal(1, bindError.Index);
        Assert.Contains("object_method", bindError.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(1, installer.Calls);
        Assert.Equal("platform-solid-santos", installer.ObjectId);
        LedgeGrabSidePlan side = Assert.Single(installer.Plan!.Sides);
        Assert.Equal(LedgeGrabSide.Left, side.Side);
        Assert.Empty(reported);
        Assert.Empty(reportedIds);
        Assert.Empty(sharedLogs);
        (string id, PropertiesDiagnosticSeverity severity, string message) = Assert.Single(platformLogs);
        Assert.Equal("platform-solid-santos", id);
        Assert.Equal(PropertiesDiagnosticSeverity.Error, severity);
        Assert.Contains("object_method", message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void DuplicateObjectMethodEndingInvalidUsesDefaultSingleWithoutGrabFillError()
    {
        List<string> events = [];
        List<(string Id, PropertiesDiagnosticSeverity Severity, string Message)> sharedLogs = [];
        List<(string Id, PropertiesDiagnosticSeverity Severity, string Message)> platformLogs = [];
        (LedgeGrabPlatformModifier composition, RecordingPlatform platform, RecordingInstaller installer,
            List<LedgeGrabDiagnostic> reported, List<string> reportedIds, _) =
            Create(null, events, CaptureSharedLogs(platformLogs));
        IModifier decorated = new PropertiesContractDecorator(composition, CaptureSharedLogs(sharedLogs));
        const string duplicateRow = "  OBJECT_METHOD = bogus  ";
        ObjectData data = CreateData(
            "platform-solid-santos",
            "object_method = fill",
            "ledge_grab = right",
            duplicateRow);

        decorated.Apply(null!, data);

        Assert.Equal(new[] { "platform", "install", "create", "bind", "commit" }, events);
        Assert.Equal(1, platform.Calls);
        Assert.True(platform.Configured);
        PropertiesEntry method = Assert.Single(platform.LastParsed!.Entries);
        Assert.Equal(2, method.Index);
        Assert.Equal("bogus", method.Value);
        Assert.Equal(FillableProperties.ObjectMethod.Single, platform.LastBound!.Value!.Method);
        PropertiesDiagnostic bindError = Assert.Single(platform.LastBound.Diagnostics);
        Assert.Equal(PropertiesDiagnosticKind.FieldBindFailed, bindError.Kind);
        Assert.Equal(2, bindError.Index);
        Assert.Equal("OBJECT_METHOD", bindError.Name, ignoreCase: true);
        Assert.Equal(1, installer.Calls);
        LedgeGrabSidePlan side = Assert.Single(installer.Plan!.Sides);
        Assert.Equal(LedgeGrabSide.Right, side.Side);
        Assert.Empty(reported);
        Assert.Empty(reportedIds);
        (string duplicateId, PropertiesDiagnosticSeverity duplicateSeverity, string duplicateMessage) =
            Assert.Single(sharedLogs);
        Assert.Equal("platform-solid-santos", duplicateId);
        Assert.Equal(PropertiesDiagnosticSeverity.Error, duplicateSeverity);
        Assert.Contains("properties[2]", duplicateMessage, StringComparison.Ordinal);
        Assert.Contains("object_method", duplicateMessage, StringComparison.OrdinalIgnoreCase);
        (string bindId, PropertiesDiagnosticSeverity bindSeverity, string bindMessage) =
            Assert.Single(platformLogs);
        Assert.Equal("platform-solid-santos", bindId);
        Assert.Equal(PropertiesDiagnosticSeverity.Error, bindSeverity);
        Assert.Contains("object_method", bindMessage, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void FillRejectionPreservesUnrelatedStageOneDiagnosticsWithOriginalSeverityAndOrder()
    {
        List<string> events = [];
        List<(string Id, PropertiesDiagnosticSeverity Severity, string Message)> sharedLogs = [];
        List<(string Id, PropertiesDiagnosticSeverity Severity, string Message)> platformLogs = [];
        (LedgeGrabPlatformModifier composition, RecordingPlatform platform, RecordingInstaller installer,
            List<LedgeGrabDiagnostic> reported, List<string> reportedIds, _) =
            Create(null, events, CaptureSharedLogs(platformLogs));
        IModifier decorated = new PropertiesContractDecorator(composition, CaptureSharedLogs(sharedLogs));
        ObjectData data = CreateData(
            "platform-solid-santos-fill-shared",
            "object_method = fill",
            "ledge_grab = both",
            "ordinary_empty =",
            "unrelated_gap",
            "x_boundary = outer",
            "X_BOUNDARY = outer",
            null!);

        decorated.Apply(null!, data);

        Assert.Equal(new[] { "platform" }, events);
        Assert.Equal(1, platform.Calls);
        Assert.True(platform.Configured);
        Assert.Equal(
            new[] { "object_method", "X_BOUNDARY" },
            platform.LastParsed!.Entries.Select(e => e.Name));
        Assert.Equal(new[] { "fill", "outer" }, platform.LastParsed.Entries.Select(e => e.Value));
        Assert.Equal(new[] { 0, 5 }, platform.LastParsed.Entries.Select(e => e.Index));
        Assert.Equal(FillableProperties.ObjectMethod.Fill, platform.LastBound!.Value!.Method);
        Assert.Equal(0, installer.Calls);
        Assert.Empty(installer.Installations);
        Assert.Empty(platformLogs);
        LedgeGrabDiagnostic diagnostic = Assert.Single(reported);
        Assert.Equal("platform-solid-santos-fill-shared", Assert.Single(reportedIds));
        AssertFillCombinationDiagnostic(diagnostic, 0, "object_method", "object_method = fill", "fill");
        Assert.Equal(4, sharedLogs.Count);
        Assert.All(sharedLogs, log => Assert.Equal("platform-solid-santos-fill-shared", log.Id));
        Assert.Equal(
            new[]
            {
                PropertiesDiagnosticSeverity.Warning,
                PropertiesDiagnosticSeverity.Error,
                PropertiesDiagnosticSeverity.Error,
                PropertiesDiagnosticSeverity.Error,
            },
            sharedLogs.Select(log => log.Severity));
        Assert.Contains("properties[2]", sharedLogs[0].Message, StringComparison.Ordinal);
        Assert.Contains("ordinary_empty", sharedLogs[0].Message, StringComparison.Ordinal);
        Assert.Contains("properties[3]", sharedLogs[1].Message, StringComparison.Ordinal);
        Assert.Contains("properties[5]", sharedLogs[2].Message, StringComparison.Ordinal);
        Assert.Contains("properties[6]", sharedLogs[3].Message, StringComparison.Ordinal);
    }

    [Fact]
    public void FillRejectionWithInvalidSiblingStillLeavesPlatformStageTwoDiagnosticOnce()
    {
        List<string> events = [];
        List<(string Id, PropertiesDiagnosticSeverity Severity, string Message)> sharedLogs = [];
        List<(string Id, PropertiesDiagnosticSeverity Severity, string Message)> platformLogs = [];
        (LedgeGrabPlatformModifier composition, RecordingPlatform platform, RecordingInstaller installer,
            List<LedgeGrabDiagnostic> reported, List<string> reportedIds, _) =
            Create(null, events, CaptureSharedLogs(platformLogs));
        IModifier decorated = new PropertiesContractDecorator(composition, CaptureSharedLogs(sharedLogs));
        ObjectData data = CreateData(
            "platform-solid-santos-fill-invalid-sibling",
            "object_method = fill",
            "ledge_grab = right",
            "top = abc");

        decorated.Apply(null!, data);

        Assert.Equal(new[] { "platform" }, events);
        Assert.Equal(1, platform.Calls);
        Assert.True(platform.Configured);
        Assert.Equal(FillableProperties.ObjectMethod.Fill, platform.LastBound!.Value!.Method);
        PropertiesDiagnostic bindError = Assert.Single(platform.LastBound.Diagnostics);
        Assert.Equal(PropertiesDiagnosticKind.FieldBindFailed, bindError.Kind);
        Assert.Equal(2, bindError.Index);
        Assert.Equal("top", bindError.Name);
        Assert.Equal(0, installer.Calls);
        Assert.Empty(sharedLogs);
        LedgeGrabDiagnostic diagnostic = Assert.Single(reported);
        Assert.Equal("platform-solid-santos-fill-invalid-sibling", Assert.Single(reportedIds));
        AssertFillCombinationDiagnostic(diagnostic, 0, "object_method", "object_method = fill", "fill");
        (string id, PropertiesDiagnosticSeverity severity, string message) = Assert.Single(platformLogs);
        Assert.Equal("platform-solid-santos-fill-invalid-sibling", id);
        Assert.Equal(PropertiesDiagnosticSeverity.Error, severity);
        Assert.Contains("top", message, StringComparison.Ordinal);
    }

    [Fact]
    public void ValidCustomGeometryReachesOriginalPlatformAndTheInstalledSidesWithDerivedAnchors()
    {
        List<string> events = [];
        (LedgeGrabPlatformModifier composition, RecordingPlatform platform, RecordingInstaller installer,
            List<LedgeGrabDiagnostic> reported, _, _) = Create(null, events);
        List<(string Id, PropertiesDiagnosticSeverity Severity, string Message)> sharedLogs = [];
        IModifier decorated = new PropertiesContractDecorator(composition, CaptureSharedLogs(sharedLogs));
        ObjectData data = CreateData(
            "platform-solid-santos",
            "object_method = single",
            "ledge_grab = both",
            "ledge_grab_left_size_x = 2",
            "ledge_grab_left_size_y = 4",
            "ledge_grab_left_offset_x = 1",
            "ledge_grab_left_offset_y = -2",
            "ledge_grab_right_size_x = 4",
            "ledge_grab_right_size_y = 2",
            "ledge_grab_right_offset_x = -3",
            "ledge_grab_right_offset_y = 1.5",
            "x_boundary = outer");

        decorated.Apply(null!, data);

        Assert.Empty(reported);
        Assert.Empty(sharedLogs);
        Assert.Equal(new[] { "platform", "install", "create", "bind", "create", "bind", "commit" }, events);
        Assert.Equal(1, platform.Calls);
        Assert.True(platform.Configured);
        Assert.Equal(new[] { "object_method", "x_boundary" }, platform.LastParsed!.Entries.Select(e => e.Name));
        Assert.Equal(new[] { "single", "outer" }, platform.LastParsed.Entries.Select(e => e.Value));
        Assert.Equal(new[] { 0, 10 }, platform.LastParsed.Entries.Select(e => e.Index));
        Assert.Equal(1, installer.Calls);
        Assert.Equal("platform-solid-santos", installer.ObjectId);
        LedgeGrabPlan plan = Assert.IsType<LedgeGrabPlan>(installer.Plan);
        Assert.Equal(2, plan.Sides.Count);
        LedgeGrabSidePlan left = plan.Sides[0];
        LedgeGrabSidePlan right = plan.Sides[1];
        Assert.NotSame(left, right);
        AssertGeometrySide(left, LedgeGrabSide.Left, 2f, 4f, 1f, -2f, 1.3125f, -8.375f);
        AssertGeometrySide(right, LedgeGrabSide.Right, 4f, 2f, -3f, 1.5f, -3.625f, -1.6875f);
        SuccessfulResources attempt = Assert.Single(installer.AttemptResources);
        Assert.Equal(2, attempt.CreatedSides.Count);
        Assert.NotSame(attempt.CreatedSides[0], attempt.CreatedSides[1]);
        Assert.Same(left, attempt.BoundSides[0]);
        Assert.Same(right, attempt.BoundSides[1]);
        Assert.NotNull(attempt.CommittedSides);
        Assert.Same(attempt.CreatedSides[0], attempt.CommittedSides![0]);
        Assert.Same(attempt.CreatedSides[1], attempt.CommittedSides[1]);
        Assert.All(attempt.CreatedSides, resource =>
        {
            Assert.True(resource.PartialChange);
            Assert.False(resource.CleanupAttempted);
        });
        Assert.True(attempt.Committed);
        Assert.False(attempt.RolledBack);
        Assert.Empty(attempt.RolledBackSides);
    }

    [Fact]
    public void ValidRightOnlyCustomGeometryInstallsOnlyTheRightSideWithTheRightSign()
    {
        List<string> events = [];
        (LedgeGrabPlatformModifier composition, RecordingPlatform platform, RecordingInstaller installer,
            List<LedgeGrabDiagnostic> reported, _, _) = Create(null, events);
        List<(string Id, PropertiesDiagnosticSeverity Severity, string Message)> sharedLogs = [];
        IModifier decorated = new PropertiesContractDecorator(composition, CaptureSharedLogs(sharedLogs));
        ObjectData data = CreateData(
            "platform-solid-santos",
            "object_method = single",
            "ledge_grab = right",
            "ledge_grab_right_size_x = 2",
            "ledge_grab_right_size_y = 3",
            "ledge_grab_right_offset_x = -1",
            "ledge_grab_right_offset_y = 0.5",
            "x_boundary = outer");

        decorated.Apply(null!, data);

        Assert.Empty(reported);
        Assert.Empty(sharedLogs);
        Assert.Equal(new[] { "platform", "install", "create", "bind", "commit" }, events);
        Assert.Equal(1, platform.Calls);
        Assert.True(platform.Configured);
        Assert.Equal(new[] { "object_method", "x_boundary" }, platform.LastParsed!.Entries.Select(e => e.Name));
        Assert.Equal(new[] { "single", "outer" }, platform.LastParsed.Entries.Select(e => e.Value));
        Assert.Equal(new[] { 0, 6 }, platform.LastParsed.Entries.Select(e => e.Index));
        Assert.Equal(1, installer.Calls);
        LedgeGrabPlan plan = Assert.IsType<LedgeGrabPlan>(installer.Plan);
        LedgeGrabSidePlan right = Assert.Single(plan.Sides);
        AssertGeometrySide(right, LedgeGrabSide.Right, 2f, 3f, -1f, 0.5f, -1.3125f, -4.28125f);
        SuccessfulResources attempt = Assert.Single(installer.AttemptResources);
        FakeSide resource = Assert.Single(attempt.CreatedSides);
        Assert.Same(right, Assert.Single(attempt.BoundSides));
        Assert.Same(resource, Assert.Single(attempt.CommittedSides!));
        Assert.True(resource.PartialChange);
        Assert.True(attempt.Committed);
        Assert.False(attempt.RolledBack);
        Assert.Empty(attempt.RolledBackSides);
    }

    [Fact]
    public void DecoratorReportsInvalidGeometryOnceWithoutUnknownWarningsOrInstallingAnySide()
    {
        List<string> events = [];
        (LedgeGrabPlatformModifier composition, RecordingPlatform platform, RecordingInstaller installer,
            List<LedgeGrabDiagnostic> reported, List<string> reportedIds, _) = Create(null, events);
        List<(string Id, PropertiesDiagnosticSeverity Severity, string Message)> sharedLogs = [];
        IModifier decorated = new PropertiesContractDecorator(composition, CaptureSharedLogs(sharedLogs));
        ObjectData data = CreateData(
            "platform-solid-santos",
            "object_method = single",
            "ledge_grab = both",
            "ledge_grab_left_size_x = 2.5",
            "ledge_grab_left_size_y = 0",
            "ledge_grab_right_offset_x = 0.25",
            "unrelated_gap");

        decorated.Apply(null!, data);

        LedgeGrabDiagnostic issue = Assert.Single(reported);
        Assert.Equal("platform-solid-santos", Assert.Single(reportedIds));
        Assert.Equal(LedgeGrabDiagnosticKind.InvalidGeometryValue, issue.Kind);
        Assert.Equal(3, issue.PropertyIndex);
        Assert.Equal("ledge_grab_left_size_y", issue.Key);
        Assert.Equal("ledge_grab_left_size_y = 0", issue.RawRow);
        Assert.Equal(PropertiesDiagnosticSeverity.Error, issue.Severity);
        Assert.Null(issue.Stage);
        Assert.Contains("greater than zero", issue.Message, StringComparison.Ordinal);
        Assert.Contains("no ledge grab was installed", issue.Message, StringComparison.Ordinal);
        (string id, PropertiesDiagnosticSeverity severity, string message) = Assert.Single(sharedLogs);
        Assert.Equal("platform-solid-santos", id);
        Assert.Equal(PropertiesDiagnosticSeverity.Error, severity);
        Assert.Contains("properties[5]", message, StringComparison.Ordinal);
        Assert.DoesNotContain("ledge_grab", message, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(new[] { "platform" }, events);
        Assert.Equal(1, platform.Calls);
        Assert.True(platform.Configured);
        Assert.Equal(new[] { "object_method" }, platform.LastParsed!.Entries.Select(e => e.Name));
        Assert.Equal(new[] { "single" }, platform.LastParsed.Entries.Select(e => e.Value));
        Assert.Equal(new[] { 0 }, platform.LastParsed.Entries.Select(e => e.Index));
        Assert.Equal(0, installer.Calls);
    }

    [Fact]
    public void DecoratorReportsWrongSideGeometryOnceWithoutUnknownWarningsOrInstallingAnySide()
    {
        List<string> events = [];
        (LedgeGrabPlatformModifier composition, RecordingPlatform platform, RecordingInstaller installer,
            List<LedgeGrabDiagnostic> reported, List<string> reportedIds, _) = Create(null, events);
        List<(string Id, PropertiesDiagnosticSeverity Severity, string Message)> sharedLogs = [];
        IModifier decorated = new PropertiesContractDecorator(composition, CaptureSharedLogs(sharedLogs));
        ObjectData data = CreateData(
            "platform-solid-santos",
            "object_method = single",
            "ledge_grab = left",
            "ledge_grab_left_size_x = 2",
            "ledge_grab_right_size_x = 4",
            "x_boundary = outer");

        decorated.Apply(null!, data);

        LedgeGrabDiagnostic issue = Assert.Single(reported);
        Assert.Equal("platform-solid-santos", Assert.Single(reportedIds));
        Assert.Equal(LedgeGrabDiagnosticKind.GeometryForUnselectedSide, issue.Kind);
        Assert.Equal(3, issue.PropertyIndex);
        Assert.Equal("ledge_grab_right_size_x", issue.Key);
        Assert.Equal("ledge_grab_right_size_x = 4", issue.RawRow);
        Assert.Equal(PropertiesDiagnosticSeverity.Error, issue.Severity);
        Assert.Null(issue.Stage);
        Assert.Contains("does not enable", issue.Message, StringComparison.Ordinal);
        Assert.Contains("no ledge grab was installed", issue.Message, StringComparison.Ordinal);
        Assert.Empty(sharedLogs);
        Assert.Equal(new[] { "platform" }, events);
        Assert.Equal(1, platform.Calls);
        Assert.True(platform.Configured);
        Assert.Equal(new[] { "object_method", "x_boundary" }, platform.LastParsed!.Entries.Select(e => e.Name));
        Assert.Equal(new[] { "single", "outer" }, platform.LastParsed.Entries.Select(e => e.Value));
        Assert.Equal(new[] { 0, 4 }, platform.LastParsed.Entries.Select(e => e.Index));
        Assert.Equal(0, installer.Calls);
    }

    [Fact]
    public void DecoratorReportsGeometryWithoutSelectorOncePerRowWithoutUnknownWarnings()
    {
        List<string> events = [];
        (LedgeGrabPlatformModifier composition, RecordingPlatform platform, RecordingInstaller installer,
            List<LedgeGrabDiagnostic> reported, List<string> reportedIds, _) = Create(null, events);
        List<(string Id, PropertiesDiagnosticSeverity Severity, string Message)> sharedLogs = [];
        IModifier decorated = new PropertiesContractDecorator(composition, CaptureSharedLogs(sharedLogs));
        ObjectData data = CreateData(
            "platform-solid-santos",
            "object_method = single",
            "ledge_grab_left_size_x = 2",
            "LEDGE_GRAB_RIGHT_OFFSET_Y = -1",
            "x_boundary = outer");

        decorated.Apply(null!, data);

        Assert.Equal(2, reported.Count);
        Assert.All(reportedIds, id => Assert.Equal("platform-solid-santos", id));
        Assert.All(reported, issue =>
        {
            Assert.Equal(LedgeGrabDiagnosticKind.GeometryWithoutSelector, issue.Kind);
            Assert.Equal(PropertiesDiagnosticSeverity.Error, issue.Severity);
            Assert.Null(issue.Stage);
            Assert.Contains("without a 'ledge_grab' selector", issue.Message, StringComparison.Ordinal);
            Assert.Contains("no ledge grab was installed", issue.Message, StringComparison.Ordinal);
        });
        Assert.Equal(1, reported[0].PropertyIndex);
        Assert.Equal("ledge_grab_left_size_x", reported[0].Key);
        Assert.Equal("ledge_grab_left_size_x = 2", reported[0].RawRow);
        Assert.Equal(2, reported[1].PropertyIndex);
        Assert.Equal("LEDGE_GRAB_RIGHT_OFFSET_Y", reported[1].Key);
        Assert.Equal("LEDGE_GRAB_RIGHT_OFFSET_Y = -1", reported[1].RawRow);
        Assert.Empty(sharedLogs);
        Assert.Equal(new[] { "platform" }, events);
        Assert.Equal(1, platform.Calls);
        Assert.True(platform.Configured);
        Assert.Equal(new[] { "object_method", "x_boundary" }, platform.LastParsed!.Entries.Select(e => e.Name));
        Assert.Equal(new[] { "single", "outer" }, platform.LastParsed.Entries.Select(e => e.Value));
        Assert.Equal(new[] { 0, 3 }, platform.LastParsed.Entries.Select(e => e.Index));
        Assert.Equal(0, installer.Calls);
    }

    [Fact]
    public void DecoratorReportsEmptyGeometryOnceAsTheGrabConsumersErrorNotASharedDiagnostic()
    {
        List<string> events = [];
        (LedgeGrabPlatformModifier composition, RecordingPlatform platform, RecordingInstaller installer,
            List<LedgeGrabDiagnostic> reported, List<string> reportedIds, _) = Create(null, events);
        List<(string Id, PropertiesDiagnosticSeverity Severity, string Message)> sharedLogs = [];
        IModifier decorated = new PropertiesContractDecorator(composition, CaptureSharedLogs(sharedLogs));
        ObjectData data = CreateData(
            "platform-solid-santos",
            "object_method = single",
            "ledge_grab = left",
            "LEDGE_GRAB_LEFT_SIZE_X =   ");

        decorated.Apply(null!, data);

        LedgeGrabDiagnostic issue = Assert.Single(reported);
        Assert.Equal("platform-solid-santos", Assert.Single(reportedIds));
        Assert.Equal(LedgeGrabDiagnosticKind.EmptyGeometryValue, issue.Kind);
        Assert.Equal(2, issue.PropertyIndex);
        Assert.Equal("LEDGE_GRAB_LEFT_SIZE_X", issue.Key);
        Assert.Equal("LEDGE_GRAB_LEFT_SIZE_X =   ", issue.RawRow);
        Assert.Equal(PropertiesDiagnosticSeverity.Error, issue.Severity);
        Assert.Null(issue.Stage);
        Assert.Contains("empty", issue.Message, StringComparison.Ordinal);
        Assert.Contains("no ledge grab was installed", issue.Message, StringComparison.Ordinal);
        Assert.Empty(sharedLogs);
        Assert.Equal(new[] { "platform" }, events);
        Assert.Equal(1, platform.Calls);
        Assert.True(platform.Configured);
        Assert.Equal(new[] { "object_method" }, platform.LastParsed!.Entries.Select(e => e.Name));
        Assert.Equal(new[] { "single" }, platform.LastParsed.Entries.Select(e => e.Value));
        Assert.Equal(new[] { 0 }, platform.LastParsed.Entries.Select(e => e.Index));
        Assert.Equal(0, installer.Calls);
    }

    [Fact]
    public void DecoratorReportsDuplicateGeometryOnceAsTheGrabConsumersErrorNotASharedDiagnostic()
    {
        List<string> events = [];
        (LedgeGrabPlatformModifier composition, RecordingPlatform platform, RecordingInstaller installer,
            List<LedgeGrabDiagnostic> reported, List<string> reportedIds, _) = Create(null, events);
        List<(string Id, PropertiesDiagnosticSeverity Severity, string Message)> sharedLogs = [];
        IModifier decorated = new PropertiesContractDecorator(composition, CaptureSharedLogs(sharedLogs));
        ObjectData data = CreateData(
            "platform-solid-santos",
            "object_method = single",
            "ledge_grab = left",
            "ledge_grab_left_size_x = 2",
            "LEDGE_GRAB_LEFT_SIZE_X = 3",
            "x_boundary = outer");

        decorated.Apply(null!, data);

        LedgeGrabDiagnostic issue = Assert.Single(reported);
        Assert.Equal("platform-solid-santos", Assert.Single(reportedIds));
        Assert.Equal(LedgeGrabDiagnosticKind.DuplicateGeometryKey, issue.Kind);
        Assert.Equal(3, issue.PropertyIndex);
        Assert.Equal("LEDGE_GRAB_LEFT_SIZE_X", issue.Key);
        Assert.Equal("LEDGE_GRAB_LEFT_SIZE_X = 3", issue.RawRow);
        Assert.Equal(PropertiesDiagnosticSeverity.Error, issue.Severity);
        Assert.Null(issue.Stage);
        Assert.Contains("declared more than once", issue.Message, StringComparison.Ordinal);
        Assert.Contains("no ledge grab was installed", issue.Message, StringComparison.Ordinal);
        Assert.Empty(sharedLogs);
        Assert.Equal(new[] { "platform" }, events);
        Assert.Equal(1, platform.Calls);
        Assert.True(platform.Configured);
        Assert.Equal(new[] { "object_method", "x_boundary" }, platform.LastParsed!.Entries.Select(e => e.Name));
        Assert.Equal(new[] { "single", "outer" }, platform.LastParsed.Entries.Select(e => e.Value));
        Assert.Equal(new[] { 0, 4 }, platform.LastParsed.Entries.Select(e => e.Index));
        Assert.Equal(0, installer.Calls);
    }

    [Fact]
    public void SecondSideBindFailureRollsBackBothCustomGeometrySidesAndPreservesTheOriginalPlatform()
    {
        List<string> events = [];
        SecondSideBindFailResources resources = new(events);
        (LedgeGrabPlatformModifier composition, RecordingPlatform platform, RecordingInstaller installer,
            List<LedgeGrabDiagnostic> reported, List<string> reportedIds, _) = Create(resources, events);
        ObjectData data = CreateData(
            "platform-solid-santos",
            "object_method = single",
            "ledge_grab = both",
            "ledge_grab_left_size_x = 2",
            "ledge_grab_left_offset_y = 1.25",
            "ledge_grab_right_size_y = 4",
            "ledge_grab_right_offset_x = -0.5",
            "x_boundary = outer");
        PropertiesParseResult parsed = PropertiesParser.Parse(data.properties);

        composition.Apply(null!, data, parsed);

        Assert.Equal(
            new[] { "platform", "install", "create", "bind", "create", "bind", "rollback", "rollback" },
            events);
        Assert.Equal(1, platform.Calls);
        Assert.True(platform.Configured);
        Assert.Equal(new[] { "object_method", "x_boundary" }, platform.LastParsed!.Entries.Select(e => e.Name));
        Assert.Equal(new[] { "single", "outer" }, platform.LastParsed.Entries.Select(e => e.Value));
        Assert.Equal(new[] { 0, 6 }, platform.LastParsed.Entries.Select(e => e.Index));
        Assert.Equal(1, installer.Calls);
        LedgeGrabPlan plan = Assert.IsType<LedgeGrabPlan>(installer.Plan);
        Assert.Equal(2, plan.Sides.Count);
        LedgeGrabSidePlan left = plan.Sides[0];
        LedgeGrabSidePlan right = plan.Sides[1];
        AssertGeometrySide(left, LedgeGrabSide.Left, 2f, 1f, 0f, 1.25f, 0.3125f, -0.34375f);
        AssertGeometrySide(right, LedgeGrabSide.Right, 1f, 4f, -0.5f, -0.5f, -0.65625f, -6.875f);
        Assert.Equal(2, resources.BoundSides.Count);
        Assert.Same(left, resources.BoundSides[0]);
        Assert.Same(right, resources.BoundSides[1]);
        Assert.Equal(2, resources.RolledBackSides.Count);
        Assert.Same(right, resources.RolledBackSides[0]);
        Assert.Same(left, resources.RolledBackSides[1]);
        AssertGeometrySide(resources.RolledBackSides[0], LedgeGrabSide.Right, 1f, 4f, -0.5f, -0.5f, -0.65625f, -6.875f);
        AssertGeometrySide(resources.RolledBackSides[1], LedgeGrabSide.Left, 2f, 1f, 0f, 1.25f, 0.3125f, -0.34375f);
        Assert.Equal(2, resources.CreatedSides.Count);
        Assert.NotSame(resources.CreatedSides[0], resources.CreatedSides[1]);
        Assert.All(resources.CreatedSides, resource =>
        {
            Assert.True(resource.CleanupAttempted);
            Assert.False(resource.PartialChange);
        });
        Assert.True(resources.RolledBack);
        Assert.False(resources.CleanupFailed);
        Assert.False(resources.Committed);
        Assert.Null(resources.CommittedSides);
        LedgeGrabDiagnostic failure = Assert.Single(reported);
        Assert.Equal("platform-solid-santos", Assert.Single(reportedIds));
        Assert.Equal(LedgeGrabDiagnosticKind.InstallFailed, failure.Kind);
        Assert.Equal(LedgeGrabInstallStage.BindSide, failure.Stage);
        Assert.Equal(LedgeGrabSide.Right, failure.Side);
        Assert.Equal("right bind failed in fake", failure.Exception!.Message);
    }

    [Fact]
    public void SameTypeInstancesWithDifferentCustomGeometryKeepIndependentSidesAndResources()
    {
        List<string> events = [];
        (LedgeGrabPlatformModifier composition, RecordingPlatform platform, RecordingInstaller installer,
            List<LedgeGrabDiagnostic> reported, _, _) = Create(null, events);
        ObjectData first = CreateData(
            "platform-solid-santos-custom-a",
            "object_method = single",
            "ledge_grab = both",
            "ledge_grab_left_size_x = 2",
            "ledge_grab_left_size_y = 1.5",
            "ledge_grab_left_offset_x = 0.25",
            "ledge_grab_left_offset_y = -0.75",
            "ledge_grab_right_size_x = 0.5",
            "ledge_grab_right_size_y = 4",
            "ledge_grab_right_offset_x = -1",
            "ledge_grab_right_offset_y = 2",
            "x_boundary = outer");
        ObjectData second = CreateData(
            "platform-solid-santos-custom-b",
            "object_method = single",
            "ledge_grab = both",
            "ledge_grab_left_size_x = 4",
            "ledge_grab_left_size_y = 2",
            "ledge_grab_left_offset_x = -0.5",
            "ledge_grab_left_offset_y = 0.5",
            "ledge_grab_right_size_x = 2",
            "ledge_grab_right_size_y = 1",
            "ledge_grab_right_offset_x = 1.5",
            "ledge_grab_right_offset_y = 0.25",
            "x_boundary = outer");

        composition.Apply(null!, first, PropertiesParser.Parse(first.properties));
        composition.Apply(null!, second, PropertiesParser.Parse(second.properties));

        Assert.Empty(reported);
        Assert.Equal(2, platform.Calls);
        Assert.True(platform.Configured);
        Assert.Equal(2, installer.Calls);
        Assert.Equal(
            new[]
            {
                "platform", "install", "create", "bind", "create", "bind", "commit",
                "platform", "install", "create", "bind", "create", "bind", "commit",
            },
            events);
        Assert.Equal(
            new[] { "platform-solid-santos-custom-a", "platform-solid-santos-custom-b" },
            installer.Installations.Select(call => call.ObjectId));
        LedgeGrabPlan firstPlan = installer.Installations[0].Plan;
        LedgeGrabPlan secondPlan = installer.Installations[1].Plan;
        Assert.NotSame(firstPlan, secondPlan);
        Assert.Equal(2, firstPlan.Sides.Count);
        Assert.Equal(2, secondPlan.Sides.Count);
        LedgeGrabSidePlan firstLeft = firstPlan.Sides[0];
        LedgeGrabSidePlan firstRight = firstPlan.Sides[1];
        LedgeGrabSidePlan secondLeft = secondPlan.Sides[0];
        LedgeGrabSidePlan secondRight = secondPlan.Sides[1];
        AssertGeometrySide(firstLeft, LedgeGrabSide.Left, 2f, 1.5f, 0.25f, -0.75f, 0.5625f, -3.140625f);
        AssertGeometrySide(firstRight, LedgeGrabSide.Right, 0.5f, 4f, -1f, 2f, -1.078125f, -4.375f);
        AssertGeometrySide(secondLeft, LedgeGrabSide.Left, 4f, 2f, -0.5f, 0.5f, 0.125f, -2.6875f);
        AssertGeometrySide(secondRight, LedgeGrabSide.Right, 2f, 1f, 1.5f, 0.25f, 1.1875f, -1.34375f);
        LedgeGrabSidePlan[] allSides = [firstLeft, firstRight, secondLeft, secondRight];
        Assert.Equal(allSides.Length, allSides.Distinct().Count());
        Assert.Equal(2, installer.AttemptResources.Count);
        SuccessfulResources firstAttempt = installer.AttemptResources[0];
        SuccessfulResources secondAttempt = installer.AttemptResources[1];
        Assert.Same(firstLeft, firstAttempt.BoundSides[0]);
        Assert.Same(firstRight, firstAttempt.BoundSides[1]);
        Assert.Same(secondLeft, secondAttempt.BoundSides[0]);
        Assert.Same(secondRight, secondAttempt.BoundSides[1]);
        Assert.Equal(2, firstAttempt.CreatedSides.Count);
        Assert.Equal(2, secondAttempt.CreatedSides.Count);
        FakeSide[] allResources = firstAttempt.CreatedSides.Concat(secondAttempt.CreatedSides).ToArray();
        Assert.Equal(allResources.Length, allResources.Distinct().Count());
        Assert.All(allResources, resource =>
        {
            Assert.True(resource.PartialChange);
            Assert.False(resource.CleanupAttempted);
        });
        Assert.Same(firstAttempt.CreatedSides[0], firstAttempt.CommittedSides![0]);
        Assert.Same(firstAttempt.CreatedSides[1], firstAttempt.CommittedSides[1]);
        Assert.Same(secondAttempt.CreatedSides[0], secondAttempt.CommittedSides![0]);
        Assert.Same(secondAttempt.CreatedSides[1], secondAttempt.CommittedSides[1]);
        Assert.All(installer.AttemptResources, attempt =>
        {
            Assert.True(attempt.Committed);
            Assert.False(attempt.RolledBack);
            Assert.Empty(attempt.RolledBackSides);
        });

        // The later same-type instance never recalculates or overwrites the earlier instance's sides.
        Assert.Same(firstPlan, installer.Installations[0].Plan);
        AssertGeometrySide(firstPlan.Sides[0], LedgeGrabSide.Left, 2f, 1.5f, 0.25f, -0.75f, 0.5625f, -3.140625f);
        AssertGeometrySide(firstPlan.Sides[1], LedgeGrabSide.Right, 0.5f, 4f, -1f, 2f, -1.078125f, -4.375f);
    }

    [Theory]
    [InlineData(
        "ledge_grab_left_offset_x = 3.4e38|ledge_grab_left_size_x = 3e38|ledge_grab_right_size_x = 2|ledge_grab_right_size_y = 2",
        "ledge_grab_left_size_x",
        "x",
        "left")]
    [InlineData(
        "ledge_grab_left_size_x = 2|ledge_grab_left_size_y = 4|ledge_grab_right_size_x = 1.5|ledge_grab_right_size_y = 3e38",
        "ledge_grab_right_size_y",
        "y",
        "right")]
    public void NonRepresentableDerivedAnchorRejectsTheWholeBothPlanBeforeCreatingAnyResource(
        string encodedGeometryRows,
        string expectedKey,
        string expectedAxis,
        string expectedSide)
    {
        List<string> events = [];
        (LedgeGrabPlatformModifier composition, RecordingPlatform platform, RecordingInstaller installer,
            List<LedgeGrabDiagnostic> reported, List<string> reportedIds, _) = Create(null, events);
        List<(string Id, PropertiesDiagnosticSeverity Severity, string Message)> sharedLogs = [];
        IModifier decorated = new PropertiesContractDecorator(composition, CaptureSharedLogs(sharedLogs));
        string[] geometryRows = encodedGeometryRows.Split('|');
        int expectedIndex = 2 + Array.FindIndex(
            geometryRows,
            row => row.StartsWith(expectedKey + " =", StringComparison.Ordinal));
        string?[] raw = ["object_method = single", "ledge_grab = both", .. geometryRows, "x_boundary = outer"];
        ObjectData data = CreateData("platform-solid-santos", raw);

        decorated.Apply(null!, data);

        LedgeGrabDiagnostic issue = Assert.Single(reported);
        Assert.Equal("platform-solid-santos", Assert.Single(reportedIds));
        Assert.Equal(LedgeGrabDiagnosticKind.DerivedAnchorOutOfRange, issue.Kind);
        Assert.Equal(expectedIndex, issue.PropertyIndex);
        Assert.Equal(expectedKey, issue.Key);
        Assert.Equal(geometryRows[expectedIndex - 2], issue.RawRow);
        Assert.Equal(PropertiesDiagnosticSeverity.Error, issue.Severity);
        Assert.Null(issue.Stage);
        Assert.Null(issue.Side);
        Assert.Contains($"on the {expectedSide} side", issue.Message, StringComparison.Ordinal);
        Assert.Contains($"produces an automatic anchor_{expectedAxis}", issue.Message, StringComparison.Ordinal);
        Assert.Contains("outside the finite float range", issue.Message, StringComparison.Ordinal);
        Assert.Contains("no ledge grab was installed", issue.Message, StringComparison.Ordinal);
        Assert.Empty(sharedLogs);
        Assert.Equal(new[] { "platform" }, events);
        Assert.Equal(1, platform.Calls);
        Assert.True(platform.Configured);
        Assert.Equal(new[] { "object_method", "x_boundary" }, platform.LastParsed!.Entries.Select(e => e.Name));
        Assert.Equal(new[] { "single", "outer" }, platform.LastParsed.Entries.Select(e => e.Value));
        Assert.Equal(new[] { 0, raw.Length - 1 }, platform.LastParsed.Entries.Select(e => e.Index));
        Assert.Equal(0, installer.Calls);
        Assert.Null(installer.Plan);
        Assert.Empty(installer.Installations);
        Assert.Empty(installer.AttemptResources);
    }

    [Fact]
    public void ExplicitFinalAnchorsReachOriginalPlatformAndInstalledSidesWithoutChangingGeometry()
    {
        List<string> events = [];
        (LedgeGrabPlatformModifier composition, RecordingPlatform platform, RecordingInstaller installer,
            List<LedgeGrabDiagnostic> reported, _, _) = Create(null, events);
        List<(string Id, PropertiesDiagnosticSeverity Severity, string Message)> sharedLogs = [];
        IModifier decorated = new PropertiesContractDecorator(composition, CaptureSharedLogs(sharedLogs));
        ObjectData data = CreateData(
            "platform-solid-santos",
            "object_method = single",
            "ledge_grab = both",
            "ledge_grab_left_size_x = 2",
            "ledge_grab_left_size_y = 4",
            "ledge_grab_left_offset_x = 1",
            "ledge_grab_left_offset_y = -2",
            "ledge_grab_left_anchor_x = -7.5",
            "ledge_grab_left_anchor_y = 0",
            "ledge_grab_right_size_x = 3",
            "ledge_grab_right_size_y = 2",
            "ledge_grab_right_offset_x = -1",
            "ledge_grab_right_offset_y = 1.5",
            "ledge_grab_right_anchor_x = 12.25",
            "ledge_grab_right_anchor_y = -0.125",
            "x_boundary = outer");

        decorated.Apply(null!, data);

        Assert.Empty(reported);
        Assert.Empty(sharedLogs);
        Assert.Equal(new[] { "platform", "install", "create", "bind", "create", "bind", "commit" }, events);
        Assert.Equal(1, platform.Calls);
        Assert.True(platform.Configured);
        Assert.Equal(FillableProperties.ObjectMethod.Single, platform.LastBound!.Value!.Method);
        Assert.Equal(new[] { "object_method", "x_boundary" }, platform.LastParsed!.Entries.Select(entry => entry.Name));
        Assert.Equal(new[] { "single", "outer" }, platform.LastParsed.Entries.Select(entry => entry.Value));
        Assert.Equal(new[] { 0, 14 }, platform.LastParsed.Entries.Select(entry => entry.Index));
        Assert.Equal(1, installer.Calls);
        Assert.Equal("platform-solid-santos", installer.ObjectId);
        LedgeGrabPlan plan = Assert.IsType<LedgeGrabPlan>(installer.Plan);
        Assert.Equal(2, plan.Sides.Count);
        LedgeGrabSidePlan left = plan.Sides[0];
        LedgeGrabSidePlan right = plan.Sides[1];
        Assert.NotSame(left, right);
        AssertGeometrySide(left, LedgeGrabSide.Left, 2f, 4f, 1f, -2f, -7.5f, 0f);
        AssertGeometrySide(right, LedgeGrabSide.Right, 3f, 2f, -1f, 1.5f, 12.25f, -0.125f);
        SuccessfulResources attempt = Assert.Single(installer.AttemptResources);
        Assert.Equal(2, attempt.CreatedSides.Count);
        Assert.NotSame(attempt.CreatedSides[0], attempt.CreatedSides[1]);
        Assert.Same(left, attempt.BoundSides[0]);
        Assert.Same(right, attempt.BoundSides[1]);
        Assert.Same(attempt.CreatedSides[0], attempt.CommittedSides![0]);
        Assert.Same(attempt.CreatedSides[1], attempt.CommittedSides[1]);
        Assert.All(attempt.CreatedSides, resource =>
        {
            Assert.True(resource.PartialChange);
            Assert.False(resource.CleanupAttempted);
        });
        Assert.True(attempt.Committed);
        Assert.False(attempt.RolledBack);
        Assert.Empty(attempt.RolledBackSides);
    }

    [Fact]
    public void SameTypeInstancesWithExplicitAnchorsKeepIndependentCoordinatesAndResources()
    {
        List<string> events = [];
        (LedgeGrabPlatformModifier composition, RecordingPlatform platform, RecordingInstaller installer,
            List<LedgeGrabDiagnostic> reported, _, _) = Create(null, events);
        ObjectData first = CreateData(
            "platform-solid-santos-explicit-a",
            "object_method = single",
            "ledge_grab = both",
            "ledge_grab_left_anchor_x = -11.5",
            "ledge_grab_left_anchor_y = 3.75",
            "ledge_grab_right_anchor_y = 0.25",
            "x_boundary = outer");
        ObjectData second = CreateData(
            "platform-solid-santos-explicit-b",
            "object_method = single",
            "ledge_grab = both",
            "ledge_grab_left_size_x = 2",
            "ledge_grab_left_anchor_y = -8.5",
            "ledge_grab_right_size_y = 3",
            "ledge_grab_right_anchor_x = 6.5",
            "x_boundary = outer");

        composition.Apply(null!, first, PropertiesParser.Parse(first.properties));
        composition.Apply(null!, second, PropertiesParser.Parse(second.properties));

        Assert.Empty(reported);
        Assert.Equal(2, platform.Calls);
        Assert.True(platform.Configured);
        Assert.Equal(2, installer.Calls);
        Assert.Equal(
            new[]
            {
                "platform", "install", "create", "bind", "create", "bind", "commit",
                "platform", "install", "create", "bind", "create", "bind", "commit",
            },
            events);
        Assert.Equal(
            new[] { "platform-solid-santos-explicit-a", "platform-solid-santos-explicit-b" },
            installer.Installations.Select(call => call.ObjectId));
        LedgeGrabPlan firstPlan = installer.Installations[0].Plan;
        LedgeGrabPlan secondPlan = installer.Installations[1].Plan;
        Assert.NotSame(firstPlan, secondPlan);
        Assert.Equal(2, firstPlan.Sides.Count);
        Assert.Equal(2, secondPlan.Sides.Count);
        LedgeGrabSidePlan firstLeft = firstPlan.Sides[0];
        LedgeGrabSidePlan firstRight = firstPlan.Sides[1];
        LedgeGrabSidePlan secondLeft = secondPlan.Sides[0];
        LedgeGrabSidePlan secondRight = secondPlan.Sides[1];
        AssertGeometrySide(firstLeft, LedgeGrabSide.Left, 1f, 1f, 0f, -0.5f, -11.5f, 3.75f);
        AssertGeometrySide(firstRight, LedgeGrabSide.Right, 1f, 1f, 0f, -0.5f, -0.15625f, 0.25f);
        AssertGeometrySide(secondLeft, LedgeGrabSide.Left, 2f, 1f, 0f, -0.5f, 0.3125f, -8.5f);
        AssertGeometrySide(secondRight, LedgeGrabSide.Right, 1f, 3f, 0f, -0.5f, 6.5f, -5.28125f);
        LedgeGrabSidePlan[] allSides = [firstLeft, firstRight, secondLeft, secondRight];
        Assert.Equal(allSides.Length, allSides.Distinct().Count());
        Assert.Equal(2, installer.AttemptResources.Count);
        SuccessfulResources firstAttempt = installer.AttemptResources[0];
        SuccessfulResources secondAttempt = installer.AttemptResources[1];
        Assert.Same(firstLeft, firstAttempt.BoundSides[0]);
        Assert.Same(firstRight, firstAttempt.BoundSides[1]);
        Assert.Same(secondLeft, secondAttempt.BoundSides[0]);
        Assert.Same(secondRight, secondAttempt.BoundSides[1]);
        FakeSide[] allResources = firstAttempt.CreatedSides.Concat(secondAttempt.CreatedSides).ToArray();
        Assert.Equal(4, allResources.Length);
        Assert.Equal(allResources.Length, allResources.Distinct().Count());
        Assert.All(allResources, resource =>
        {
            Assert.True(resource.PartialChange);
            Assert.False(resource.CleanupAttempted);
        });
        Assert.All(installer.AttemptResources, attempt =>
        {
            Assert.True(attempt.Committed);
            Assert.False(attempt.RolledBack);
            Assert.Empty(attempt.RolledBackSides);
            Assert.Equal(2, attempt.CommittedSides!.Count);
        });

        // The later same-type instance neither recomputes nor replaces the earlier instance's final anchors.
        Assert.Same(firstPlan, installer.Installations[0].Plan);
        AssertGeometrySide(firstPlan.Sides[0], LedgeGrabSide.Left, 1f, 1f, 0f, -0.5f, -11.5f, 3.75f);
        AssertGeometrySide(firstPlan.Sides[1], LedgeGrabSide.Right, 1f, 1f, 0f, -0.5f, -0.15625f, 0.25f);
    }

    [Fact]
    public void DecoratorReportsInvalidExplicitAnchorWithoutInstallingAnySideAndKeepsOriginalPlatform()
    {
        List<string> events = [];
        (LedgeGrabPlatformModifier composition, RecordingPlatform platform, RecordingInstaller installer,
            List<LedgeGrabDiagnostic> reported, List<string> reportedIds, _) = Create(null, events);
        List<(string Id, PropertiesDiagnosticSeverity Severity, string Message)> sharedLogs = [];
        IModifier decorated = new PropertiesContractDecorator(composition, CaptureSharedLogs(sharedLogs));
        ObjectData data = CreateData(
            "platform-solid-santos",
            "object_method = single",
            "ledge_grab = both",
            "ledge_grab_left_anchor_x = 4.5",
            "ledge_grab_left_anchor_y = -2",
            "LEDGE_GRAB_RIGHT_ANCHOR_X = Infinity",
            "ledge_grab_right_anchor_y = 1",
            "x_boundary = outer");

        decorated.Apply(null!, data);

        LedgeGrabDiagnostic issue = Assert.Single(reported);
        Assert.Equal("platform-solid-santos", Assert.Single(reportedIds));
        Assert.Equal(LedgeGrabDiagnosticKind.InvalidAnchorValue, issue.Kind);
        Assert.Equal(4, issue.PropertyIndex);
        Assert.Equal("LEDGE_GRAB_RIGHT_ANCHOR_X", issue.Key);
        Assert.Equal("LEDGE_GRAB_RIGHT_ANCHOR_X = Infinity", issue.RawRow);
        Assert.Equal(PropertiesDiagnosticSeverity.Error, issue.Severity);
        Assert.Null(issue.Stage);
        Assert.Null(issue.Side);
        Assert.Null(issue.Exception);
        Assert.Contains("LEDGE_GRAB_RIGHT_ANCHOR_X", issue.Message, StringComparison.Ordinal);
        Assert.Contains("Infinity", issue.Message, StringComparison.Ordinal);
        Assert.Contains("finite number", issue.Message, StringComparison.Ordinal);
        Assert.Contains("no ledge grab was installed", issue.Message, StringComparison.Ordinal);
        Assert.DoesNotContain("greater than zero", issue.Message, StringComparison.Ordinal);
        Assert.Empty(sharedLogs);
        Assert.Equal(new[] { "platform" }, events);
        Assert.Equal(1, platform.Calls);
        Assert.True(platform.Configured);
        Assert.Equal(new[] { "object_method", "x_boundary" }, platform.LastParsed!.Entries.Select(entry => entry.Name));
        Assert.Equal(new[] { "single", "outer" }, platform.LastParsed.Entries.Select(entry => entry.Value));
        Assert.Equal(new[] { 0, 6 }, platform.LastParsed.Entries.Select(entry => entry.Index));
        Assert.Equal(0, installer.Calls);
        Assert.Null(installer.Plan);
        Assert.Empty(installer.Installations);
        Assert.Empty(installer.AttemptResources);
    }

    [Fact]
    public void SecondSideBindFailureRollsBackBothExplicitAnchorSidesAndReportsStructuredFailure()
    {
        List<string> events = [];
        SecondSideBindFailResources resources = new(events);
        (LedgeGrabPlatformModifier composition, RecordingPlatform platform, RecordingInstaller installer,
            List<LedgeGrabDiagnostic> reported, List<string> reportedIds, _) = Create(resources, events);
        List<(string Id, PropertiesDiagnosticSeverity Severity, string Message)> sharedLogs = [];
        IModifier decorated = new PropertiesContractDecorator(composition, CaptureSharedLogs(sharedLogs));
        ObjectData data = CreateData(
            "platform-solid-santos",
            "object_method = single",
            "ledge_grab = both",
            "ledge_grab_left_size_x = 2",
            "ledge_grab_left_anchor_x = -9.5",
            "ledge_grab_left_anchor_y = 4.25",
            "ledge_grab_right_size_y = 3",
            "ledge_grab_right_anchor_x = 6.75",
            "ledge_grab_right_anchor_y = 0",
            "x_boundary = outer");

        decorated.Apply(null!, data);

        Assert.Empty(sharedLogs);
        Assert.Equal(
            new[] { "platform", "install", "create", "bind", "create", "bind", "rollback", "rollback" },
            events);
        Assert.Equal(1, platform.Calls);
        Assert.True(platform.Configured);
        Assert.Equal(FillableProperties.ObjectMethod.Single, platform.LastBound!.Value!.Method);
        Assert.Equal(new[] { "object_method", "x_boundary" }, platform.LastParsed!.Entries.Select(entry => entry.Name));
        Assert.Equal(new[] { "single", "outer" }, platform.LastParsed.Entries.Select(entry => entry.Value));
        Assert.Equal(new[] { 0, 8 }, platform.LastParsed.Entries.Select(entry => entry.Index));
        Assert.Equal(1, installer.Calls);
        LedgeGrabPlan plan = Assert.IsType<LedgeGrabPlan>(installer.Plan);
        Assert.Equal(2, plan.Sides.Count);
        LedgeGrabSidePlan left = plan.Sides[0];
        LedgeGrabSidePlan right = plan.Sides[1];
        AssertGeometrySide(left, LedgeGrabSide.Left, 2f, 1f, 0f, -0.5f, -9.5f, 4.25f);
        AssertGeometrySide(right, LedgeGrabSide.Right, 1f, 3f, 0f, -0.5f, 6.75f, 0f);
        Assert.Equal(2, resources.BoundSides.Count);
        Assert.Same(left, resources.BoundSides[0]);
        Assert.Same(right, resources.BoundSides[1]);
        Assert.Equal(2, resources.RolledBackSides.Count);
        Assert.Same(right, resources.RolledBackSides[0]);
        Assert.Same(left, resources.RolledBackSides[1]);
        AssertGeometrySide(resources.RolledBackSides[0], LedgeGrabSide.Right, 1f, 3f, 0f, -0.5f, 6.75f, 0f);
        AssertGeometrySide(resources.RolledBackSides[1], LedgeGrabSide.Left, 2f, 1f, 0f, -0.5f, -9.5f, 4.25f);
        Assert.Equal(2, resources.CreatedSides.Count);
        Assert.NotSame(resources.CreatedSides[0], resources.CreatedSides[1]);
        Assert.All(resources.CreatedSides, resource =>
        {
            Assert.True(resource.CleanupAttempted);
            Assert.False(resource.PartialChange);
        });
        Assert.True(resources.RolledBack);
        Assert.False(resources.CleanupFailed);
        Assert.False(resources.Committed);
        Assert.Null(resources.CommittedSides);
        LedgeGrabDiagnostic failure = Assert.Single(reported);
        Assert.Equal("platform-solid-santos", Assert.Single(reportedIds));
        Assert.Equal(LedgeGrabDiagnosticKind.InstallFailed, failure.Kind);
        Assert.Equal(LedgeGrabInstallStage.BindSide, failure.Stage);
        Assert.Equal(LedgeGrabSide.Right, failure.Side);
        Assert.Equal(PropertiesDiagnosticSeverity.Error, failure.Severity);
        Assert.Equal(-1, failure.PropertyIndex);
        Assert.Null(failure.Key);
        Assert.Null(failure.RawRow);
        InvalidOperationException exception = Assert.IsType<InvalidOperationException>(failure.Exception);
        Assert.Equal("right bind failed in fake", exception.Message);
        Assert.Contains("BindSide", failure.Message, StringComparison.Ordinal);
        Assert.Contains("Right side", failure.Message, StringComparison.Ordinal);
        Assert.Contains("right bind failed in fake", failure.Message, StringComparison.Ordinal);
        Assert.Contains("rolling back", failure.Message, StringComparison.Ordinal);
    }

    private sealed class DecoratedRunOutcome
    {
        public DecoratedRunOutcome(string id, string?[] properties)
        {
            Id = id;
            Data = CreateData(id, properties);
        }

        public string Id { get; }
        public ObjectData Data { get; }
        public PropertiesParseResult Parsed { get; set; } = null!;
        public RecordingPlatform Platform { get; set; } = null!;
        public RecordingInstaller Installer { get; set; } = null!;
        public List<(string Id, PropertiesDiagnosticSeverity Severity, string Message)> SharedLogs { get; } = [];
        public List<(string Id, LedgeGrabDiagnostic Diagnostic)> Reported { get; } = [];
        public List<string> Events { get; } = [];
    }

    private static DecoratedRunOutcome RunGrab(
        string id,
        string?[] properties,
        ILedgeGrabResourceOperations<FakeSide>? resources = null,
        bool reportPlatformDiagnostics = false,
        bool useFallback = false)
    {
        DecoratedRunOutcome outcome = new(id, properties);
        Action<string, List<PropertiesDiagnostic>>? platformReport = reportPlatformDiagnostics
            ? CaptureSharedLogs(outcome.SharedLogs)
            : null;
        RecordingPlatform platform = new(outcome.Events, platformReport);
        RecordingInstaller installer = new(outcome.Events, resources);
        LedgeGrabPlatformModifier composition = new(
            platform,
            installer,
            (reportedId, diagnostic) => outcome.Reported.Add((reportedId, diagnostic)));
        outcome.Platform = platform;
        outcome.Installer = installer;
        outcome.Parsed = PropertiesParser.Parse(outcome.Data.properties);
        if (useFallback)
        {
            composition.Apply(null!, outcome.Data);
        }
        else
        {
            IModifier decorated = new PropertiesContractDecorator(
                composition,
                CaptureSharedLogs(outcome.SharedLogs));
            decorated.Apply(null!, outcome.Data);
        }

        return outcome;
    }

    private static LedgeGrabDiagnostic AssertSingleFatal(
        DecoratedRunOutcome outcome,
        GrabDiagnosticExpectation expected,
        FillableProperties.ObjectMethod expectedMethod = FillableProperties.ObjectMethod.Single)
    {
        Assert.Empty(outcome.SharedLogs);
        (string id, LedgeGrabDiagnostic diagnostic) = Assert.Single(outcome.Reported);
        Assert.Equal(outcome.Id, id);
        AssertDiagnostic(diagnostic, expected);
        AssertPlatformRunWithoutGrab(outcome, expectedMethod);
        return diagnostic;
    }

    private static void AssertFatalReports(
        DecoratedRunOutcome outcome,
        params GrabDiagnosticExpectation[] expected)
    {
        AssertFatalReports(outcome, FillableProperties.ObjectMethod.Single, expected);
    }

    private static void AssertFatalReports(
        DecoratedRunOutcome outcome,
        FillableProperties.ObjectMethod expectedMethod,
        params GrabDiagnosticExpectation[] expected)
    {
        Assert.Empty(outcome.SharedLogs);
        Assert.Equal(expected.Length, outcome.Reported.Count);
        for (int i = 0; i < expected.Length; i++)
        {
            (string id, LedgeGrabDiagnostic diagnostic) = outcome.Reported[i];
            Assert.Equal(outcome.Id, id);
            AssertDiagnostic(diagnostic, expected[i]);
        }
        AssertPlatformRunWithoutGrab(outcome, expectedMethod);
    }

    private static void AssertPlatformRunWithoutGrab(
        DecoratedRunOutcome outcome,
        FillableProperties.ObjectMethod expectedMethod = FillableProperties.ObjectMethod.Single)
    {
        Assert.Equal(new[] { "platform" }, outcome.Events);
        Assert.Equal(1, outcome.Platform.Calls);
        Assert.True(outcome.Platform.Configured);
        Assert.Equal(
            new[] { "object_method" },
            outcome.Platform.LastParsed!.Entries.Select(entry => entry.Name));
        Assert.NotNull(outcome.Platform.LastBound);
        Assert.NotNull(outcome.Platform.LastBound!.Value);
        Assert.Equal(expectedMethod, outcome.Platform.LastBound.Value!.Method);
        Assert.Equal(0, outcome.Installer.Calls);
        Assert.Null(outcome.Installer.Plan);
        Assert.Empty(outcome.Installer.Installations);
        Assert.Empty(outcome.Installer.AttemptResources);
    }

    private static LedgeGrabPlan AssertInstalledDefaultSides(DecoratedRunOutcome outcome, string selector)
    {
        LedgeGrabSide[] expectedSides = selector == "both"
            ? [LedgeGrabSide.Left, LedgeGrabSide.Right]
            : [selector == "left" ? LedgeGrabSide.Left : LedgeGrabSide.Right];
        string[] expectedEvents = new[] { "platform", "install" }
            .Concat(expectedSides.Length == 1
                ? new[] { "create", "bind", "commit" }
                : new[] { "create", "bind", "create", "bind", "commit" })
            .ToArray();
        Assert.Equal(expectedEvents, outcome.Events);
        Assert.Equal(1, outcome.Installer.Calls);
        LedgeGrabPlan plan = Assert.IsType<LedgeGrabPlan>(outcome.Installer.Plan);
        Assert.Equal(expectedSides, plan.Sides.Select(side => side.Side));
        foreach (LedgeGrabSidePlan side in plan.Sides)
        {
            AssertDefaultSide(
                side,
                side.Side,
                side.Side == LedgeGrabSide.Left ? 0.15625f : -0.15625f);
        }
        Assert.True(outcome.Platform.Configured);
        return plan;
    }

    [Theory]
    [MemberData(nameof(GrabRejectionMatrix.EmptyTuningKeyCases), MemberType = typeof(GrabRejectionMatrix))]
    public void DecoratorRejectsEmptyTuningValueForEveryKeyAndSelectorOnceWithoutInstalling(
        string key,
        string selector)
    {
        string tuningRow = $"  {key} =   ";
        DecoratedRunOutcome outcome = RunGrab(
            $"instance-empty-{key}-{selector}",
            ["object_method = single", $"ledge_grab = {selector}", tuningRow]);

        AssertSingleFatal(outcome, Expect(EmptyKindOfKey(key), 2, key, tuningRow));
        Assert.Contains(
            outcome.Platform.LastParsed!.Diagnostics,
            diagnostic => diagnostic.Kind == PropertiesDiagnosticKind.EmptyValue
                && diagnostic.Severity == PropertiesDiagnosticSeverity.Warning
                && diagnostic.Index == 2
                && diagnostic.Name == key);
    }

    [Theory]
    [MemberData(nameof(GrabRejectionMatrix.RepresentativeInvalidNumberCases), MemberType = typeof(GrabRejectionMatrix))]
    public void DecoratorRejectsInvalidNumberForEveryTuningKeyAndEnablingSelectorOnceWithoutSharedLogsOrInstall(
        string key,
        string selector)
    {
        string badValue = InvalidValueText(key);
        string tuningRow = TuningRow(key, badValue);
        DecoratedRunOutcome outcome = RunGrab(
            $"instance-invalid-number-{key}-{selector}",
            ["object_method = single", $"ledge_grab = {selector}", tuningRow]);

        LedgeGrabDiagnostic diagnostic = AssertSingleFatal(
            outcome,
            Expect(InvalidKindOfKey(key), 2, key, tuningRow));
        AssertMentionsValue(diagnostic, badValue);
    }

    [Theory]
    [MemberData(nameof(GrabRejectionMatrix.AllTuningKeyCases), MemberType = typeof(GrabRejectionMatrix))]
    public void DecoratorRejectsDuplicateTuningKeyForEveryKeyOnceAtTheLaterRowWithoutInstalling(string key)
    {
        string firstRow = TuningRow(key, "2");
        string secondSpelling = key.ToUpperInvariant();
        string secondRow = TuningRow(secondSpelling, "3");
        DecoratedRunOutcome outcome = RunGrab(
            $"instance-duplicate-{key}",
            ["object_method = single", "ledge_grab = both", firstRow, secondRow]);

        AssertSingleFatal(outcome, Expect(DuplicateKindOfKey(key), 3, secondSpelling, secondRow));
    }

    [Theory]
    [MemberData(nameof(GrabRejectionMatrix.AllTuningKeyCases), MemberType = typeof(GrabRejectionMatrix))]
    public void DecoratorRejectsEveryTuningKeyOnAnUnselectedSideWithoutInstalling(string key)
    {
        string unselectedSide = OppositeSideNameOfKey(key);
        string tuningRow = TuningRow(key, "2");
        DecoratedRunOutcome outcome = RunGrab(
            $"instance-wrong-side-{key}",
            ["object_method = single", $"ledge_grab = {unselectedSide}", tuningRow]);

        LedgeGrabDiagnostic diagnostic = AssertSingleFatal(
            outcome,
            Expect(UnselectedKindOfKey(key), 2, key, tuningRow));
        AssertMentionsUnselectedSide(diagnostic);
    }

    [Theory]
    [MemberData(nameof(GrabRejectionMatrix.AllTuningKeyCases), MemberType = typeof(GrabRejectionMatrix))]
    public void DecoratorRejectsEveryTuningKeyWithoutSelectorWithoutInstalling(string key)
    {
        string tuningRow = TuningRow(key, "2");
        DecoratedRunOutcome outcome = RunGrab(
            $"instance-without-selector-{key}",
            ["object_method = single", tuningRow]);

        LedgeGrabDiagnostic diagnostic = AssertSingleFatal(
            outcome,
            Expect(WithoutSelectorKindOfKey(key), 1, key, tuningRow));
        AssertMentionsMissingSelector(diagnostic);
    }

    [Theory]
    [MemberData(nameof(GrabRejectionMatrix.AllTuningKeyCases), MemberType = typeof(GrabRejectionMatrix))]
    public void DecoratorReportsUnsupportedOrEmptySelectorBesideEveryTuningKeyOnceWithoutInstalling(string key)
    {
        string tuningRow = TuningRow(key, "2");
        string unsupportedSelectorRow = "ledge_grab = off";
        DecoratedRunOutcome unsupported = RunGrab(
            $"instance-invalid-selector-{key}",
            ["object_method = single", unsupportedSelectorRow, tuningRow]);
        AssertFatalReports(
            unsupported,
            Expect(LedgeGrabDiagnosticKind.UnsupportedSelector, 1, "ledge_grab", unsupportedSelectorRow),
            Expect(UnselectedKindOfKey(key), 2, key, tuningRow));

        const string emptySelectorRow = "ledge_grab =   ";
        DecoratedRunOutcome empty = RunGrab(
            $"instance-empty-selector-{key}",
            ["object_method = single", emptySelectorRow, tuningRow]);
        AssertFatalReports(
            empty,
            Expect(LedgeGrabDiagnosticKind.EmptySelector, 1, "ledge_grab", emptySelectorRow),
            Expect(WithoutSelectorKindOfKey(key), 2, key, tuningRow));
    }

    [Theory]
    [MemberData(nameof(GrabRejectionMatrix.ReservedMalformedRowCases), MemberType = typeof(GrabRejectionMatrix))]
    public void DecoratorClaimsAttributedReservedMalformedRowForEverySelectorAndNeverInstallsGrab(
        string selector,
        string malformedRow,
        string expectedToken)
    {
        DecoratedRunOutcome outcome = RunGrab(
            $"instance-malformed-{selector}-{expectedToken}",
            ["object_method = single", $"ledge_grab = {selector}", malformedRow]);

        AssertSingleFatal(
            outcome,
            Expect(LedgeGrabDiagnosticKind.MalformedGrabRow, 2, expectedToken, malformedRow));
    }

    [Theory]
    [InlineData("left")]
    [InlineData("right")]
    [InlineData("both")]
    public void DecoratorKeepsUnrelatedMalformedEmptyOrNullRowsAtOriginalSeverityAndStillInstalls(
        string selector)
    {
        string?[] raw =
        [
            "object_method = single",
            "not a property",
            " = orphan value",
            "empty_name =",
            "ledge_grabfoo 2",
            "ledge_grab-extra 2",
            "ledge_grab.extra 2",
            "ledge_gr\u0430b_extra 2",
            null,
            $"ledge_grab = {selector}",
        ];
        DecoratedRunOutcome outcome = RunGrab($"instance-unrelated-{selector}", raw);

        Assert.Empty(outcome.Reported);
        Assert.Equal(8, outcome.SharedLogs.Count);
        Assert.All(outcome.SharedLogs, log => Assert.Equal(outcome.Id, log.Id));
        Assert.Equal(
            new[]
            {
                PropertiesDiagnosticSeverity.Error,
                PropertiesDiagnosticSeverity.Error,
                PropertiesDiagnosticSeverity.Warning,
                PropertiesDiagnosticSeverity.Error,
                PropertiesDiagnosticSeverity.Error,
                PropertiesDiagnosticSeverity.Error,
                PropertiesDiagnosticSeverity.Error,
                PropertiesDiagnosticSeverity.Error,
            },
            outcome.SharedLogs.Select(log => log.Severity));
        for (int i = 0; i < outcome.SharedLogs.Count; i++)
        {
            Assert.Contains($"properties[{i + 1}]", outcome.SharedLogs[i].Message, StringComparison.Ordinal);
        }
        AssertInstalledDefaultSides(outcome, selector);
        Assert.Equal(
            new[] { "object_method" },
            outcome.Platform.LastParsed!.Entries.Select(entry => entry.Name));
    }

    [Fact]
    public void DecoratorReportsOnlyAttributedReservedMalformedRowAndKeepsUnrelatedDiagnosticsSharedOnce()
    {
        string?[] raw =
        [
            "object_method = single",
            "ledge_grab = left",
            "ordinary_empty =",
            "ledge_grab_extra 3",
            "not a property",
            null,
        ];
        DecoratedRunOutcome outcome = RunGrab("instance-mixed-reserved", raw);

        Assert.Equal(3, outcome.SharedLogs.Count);
        Assert.All(outcome.SharedLogs, log => Assert.Equal(outcome.Id, log.Id));
        Assert.Equal(
            new[]
            {
                PropertiesDiagnosticSeverity.Warning,
                PropertiesDiagnosticSeverity.Error,
                PropertiesDiagnosticSeverity.Error,
            },
            outcome.SharedLogs.Select(log => log.Severity));
        Assert.Contains("properties[2]", outcome.SharedLogs[0].Message, StringComparison.Ordinal);
        Assert.Contains("properties[4]", outcome.SharedLogs[1].Message, StringComparison.Ordinal);
        Assert.Contains("properties[5]", outcome.SharedLogs[2].Message, StringComparison.Ordinal);
        Assert.DoesNotContain(outcome.SharedLogs, log =>
            log.Message.Contains("properties[3]", StringComparison.Ordinal)
            || log.Message.Contains("ledge_grab_extra", StringComparison.Ordinal));
        (string id, LedgeGrabDiagnostic report) = Assert.Single(outcome.Reported);
        Assert.Equal(outcome.Id, id);
        AssertDiagnostic(
            report,
            Expect(LedgeGrabDiagnosticKind.MalformedGrabRow, 3, "ledge_grab_extra", raw[3]!));
        AssertPlatformRunWithoutGrab(outcome);
    }

    [Theory]
    [InlineData("ledge_grab = off", (int)LedgeGrabDiagnosticKind.UnsupportedSelector)]
    [InlineData("ledge_grab =   ", (int)LedgeGrabDiagnosticKind.EmptySelector)]
    public void DecoratorLeavesReservedMalformedRowSharedWhenNoValidSelectorEnablesGrab(
        string selectorRow,
        int expectedSelectorIssue)
    {
        string?[] raw = ["object_method = single", selectorRow, "ledge_grab_extra 3"];
        DecoratedRunOutcome outcome = RunGrab("instance-malformed-without-valid-selector", raw);

        (string id, PropertiesDiagnosticSeverity severity, string message) = Assert.Single(outcome.SharedLogs);
        Assert.Equal(outcome.Id, id);
        Assert.Equal(PropertiesDiagnosticSeverity.Error, severity);
        Assert.Contains("properties[2]", message, StringComparison.Ordinal);
        (string reportId, LedgeGrabDiagnostic report) = Assert.Single(outcome.Reported);
        Assert.Equal(outcome.Id, reportId);
        AssertDiagnostic(
            report,
            Expect((LedgeGrabDiagnosticKind)expectedSelectorIssue, 1, "ledge_grab", selectorRow));
        Assert.NotEqual(LedgeGrabDiagnosticKind.MalformedGrabRow, report.Kind);
        AssertPlatformRunWithoutGrab(outcome);
    }

    [Fact]
    public void DecoratorBlocksBothSelectedSidesWhenAReservedMalformedRowSitsBesideAllTwelveValidTuningKeys()
    {
        string?[] raw =
        [
            "object_method = single",
            "ledge_grab = both",
            .. AllTuningKeys.Select(key => TuningRow(key, ValidValueText(key))),
            "ledge_grab_extra 3",
        ];
        const int malformedIndex = 14;

        DecoratedRunOutcome outcome = RunGrab("instance-all-valid-keys-plus-malformed", raw);

        AssertSingleFatal(
            outcome,
            Expect(LedgeGrabDiagnosticKind.MalformedGrabRow, malformedIndex, "ledge_grab_extra", raw[malformedIndex]!));
    }

    [Theory]
    [MemberData(nameof(GrabRejectionMatrix.UnknownGrabLookingRowCases), MemberType = typeof(GrabRejectionMatrix))]
    public void DecoratorLeavesWellFormedUnknownGrabLookingKeyToPlatformWarningAndInstallsForEverySelector(
        string selector,
        string unknownRow,
        string unknownName,
        string unknownValue)
    {
        DecoratedRunOutcome outcome = RunGrab(
            $"instance-unknown-{unknownName}-{selector}",
            ["object_method = single", unknownRow, $"ledge_grab = {selector}"],
            reportPlatformDiagnostics: true);

        Assert.Empty(outcome.Reported);
        (string id, PropertiesDiagnosticSeverity severity, string message) = Assert.Single(outcome.SharedLogs);
        Assert.Equal(outcome.Id, id);
        Assert.Equal(PropertiesDiagnosticSeverity.Warning, severity);
        Assert.Contains(unknownName, message, StringComparison.Ordinal);
        AssertInstalledDefaultSides(outcome, selector);
        Assert.Equal(
            new[] { "object_method", unknownName },
            outcome.Platform.LastParsed!.Entries.Select(entry => entry.Name));
        Assert.Equal(
            new[] { "single", unknownValue },
            outcome.Platform.LastParsed.Entries.Select(entry => entry.Value));
        Assert.Equal(new[] { 0, 1 }, outcome.Platform.LastParsed.Entries.Select(entry => entry.Index));
        PropertiesDiagnostic bindingWarning = Assert.Single(outcome.Platform.LastBound!.Diagnostics);
        Assert.Equal(PropertiesDiagnosticKind.UnknownKey, bindingWarning.Kind);
        Assert.Equal(PropertiesDiagnosticSeverity.Warning, bindingWarning.Severity);
        Assert.Equal(unknownName, bindingWarning.Name);
        Assert.Equal(1, bindingWarning.Index);
    }

    [Theory]
    [MemberData(nameof(GrabRejectionMatrix.UnknownEmptyGrabLookingRowCases), MemberType = typeof(GrabRejectionMatrix))]
    public void DecoratorKeepsEmptyUnknownGrabLookingKeyAsOneSharedWarningAndInstalls(
        string selector,
        string unknownRow,
        string unknownName)
    {
        DecoratedRunOutcome outcome = RunGrab(
            $"instance-unknown-empty-{selector}-{unknownName}",
            ["object_method = single", unknownRow, $"ledge_grab = {selector}"]);

        Assert.Empty(outcome.Reported);
        (string id, PropertiesDiagnosticSeverity severity, string message) = Assert.Single(outcome.SharedLogs);
        Assert.Equal(outcome.Id, id);
        Assert.Equal(PropertiesDiagnosticSeverity.Warning, severity);
        Assert.Contains(unknownName, message, StringComparison.Ordinal);
        AssertInstalledDefaultSides(outcome, selector);
        Assert.Equal(
            new[] { "object_method" },
            outcome.Platform.LastParsed!.Entries.Select(entry => entry.Name));
        Assert.Empty(outcome.Platform.LastBound!.Diagnostics);
    }

    [Theory]
    [InlineData("left")]
    [InlineData("right")]
    [InlineData("both")]
    public void DecoratorKeepsDuplicateUnknownGrabLookingKeyWithSharedStageDiagnosticsAndInstalls(
        string selector)
    {
        DecoratedRunOutcome outcome = RunGrab(
            $"instance-unknown-duplicate-{selector}",
            [
                "object_method = single",
                "ledge_grab_typo = 2",
                "LEDGE_GRAB_TYPO = 3",
                $"ledge_grab = {selector}",
            ],
            reportPlatformDiagnostics: true);

        Assert.Empty(outcome.Reported);
        Assert.Equal(2, outcome.SharedLogs.Count);
        Assert.All(outcome.SharedLogs, log => Assert.Equal(outcome.Id, log.Id));
        Assert.Equal(PropertiesDiagnosticSeverity.Error, outcome.SharedLogs[0].Severity);
        Assert.Contains("properties[2]", outcome.SharedLogs[0].Message, StringComparison.Ordinal);
        Assert.Equal(PropertiesDiagnosticSeverity.Warning, outcome.SharedLogs[1].Severity);
        Assert.Contains("LEDGE_GRAB_TYPO", outcome.SharedLogs[1].Message, StringComparison.Ordinal);
        AssertInstalledDefaultSides(outcome, selector);
        Assert.Equal(
            new[] { "object_method", "LEDGE_GRAB_TYPO" },
            outcome.Platform.LastParsed!.Entries.Select(entry => entry.Name));
        Assert.Equal(
            new[] { "single", "3" },
            outcome.Platform.LastParsed.Entries.Select(entry => entry.Value));
        Assert.Equal(new[] { 0, 2 }, outcome.Platform.LastParsed.Entries.Select(entry => entry.Index));
        PropertiesDiagnostic bindingWarning = Assert.Single(outcome.Platform.LastBound!.Diagnostics);
        Assert.Equal(PropertiesDiagnosticKind.UnknownKey, bindingWarning.Kind);
        Assert.Equal(PropertiesDiagnosticSeverity.Warning, bindingWarning.Severity);
        Assert.Equal("LEDGE_GRAB_TYPO", bindingWarning.Name);
        Assert.Equal(2, bindingWarning.Index);
    }

    [Fact]
    public void DecoratorReportsEveryFatalKeyIssueWithLocatorsAndKeepsOnlyUnclaimedDiagnosticsShared()
    {
        string?[] raw =
        [
            "object_method = single",
            "ordinary_empty =",
            "ledge_grab =",
            "ledge_grab_left_size_x = abc",
            "ledge_grab_right_anchor_y =",
            "ledge_grab_extra 3",
            null,
        ];
        DecoratedRunOutcome outcome = RunGrab("instance-multiple-key-errors", raw);

        Assert.Equal(3, outcome.SharedLogs.Count);
        Assert.All(outcome.SharedLogs, log => Assert.Equal(outcome.Id, log.Id));
        Assert.Equal(
            new[]
            {
                PropertiesDiagnosticSeverity.Warning,
                PropertiesDiagnosticSeverity.Error,
                PropertiesDiagnosticSeverity.Error,
            },
            outcome.SharedLogs.Select(log => log.Severity));
        Assert.Contains("properties[1]", outcome.SharedLogs[0].Message, StringComparison.Ordinal);
        Assert.Contains("properties[5]", outcome.SharedLogs[1].Message, StringComparison.Ordinal);
        Assert.Contains("properties[6]", outcome.SharedLogs[2].Message, StringComparison.Ordinal);
        Assert.Equal(3, outcome.Reported.Count);
        Assert.All(outcome.Reported, item => Assert.Equal(outcome.Id, item.Id));
        AssertDiagnostic(
            outcome.Reported[0].Diagnostic,
            Expect(LedgeGrabDiagnosticKind.EmptySelector, 2, "ledge_grab", raw[2]!));
        AssertDiagnostic(
            outcome.Reported[1].Diagnostic,
            Expect(LedgeGrabDiagnosticKind.EmptyAnchorValue, 4, "ledge_grab_right_anchor_y", raw[4]!));
        AssertDiagnostic(
            outcome.Reported[2].Diagnostic,
            Expect(LedgeGrabDiagnosticKind.GeometryWithoutSelector, 3, "ledge_grab_left_size_x", raw[3]!));
        AssertPlatformRunWithoutGrab(outcome);
    }

    [Fact]
    public void FatalSideKeyBesideInvalidSelectorPreservesFillConfigurationAndNeverInstallsGrab()
    {
        string?[] raw =
        [
            "object_method = fill",
            "ledge_grab = off",
            "ledge_grab_left_size_x = 2",
        ];
        DecoratedRunOutcome outcome = RunGrab("instance-fill-invalid-selector-side-key", raw);

        AssertFatalReports(
            outcome,
            FillableProperties.ObjectMethod.Fill,
            Expect(LedgeGrabDiagnosticKind.UnsupportedSelector, 1, "ledge_grab", raw[1]!),
            Expect(LedgeGrabDiagnosticKind.GeometryForUnselectedSide, 2, "ledge_grab_left_size_x", raw[2]!));
    }

    [Fact]
    public void FatalGrabConfigurationOnOneInstanceDoesNotBlockAValidSiblingInstance()
    {
        List<string> events = [];
        (LedgeGrabPlatformModifier composition, RecordingPlatform platform, RecordingInstaller installer,
            List<LedgeGrabDiagnostic> reported, List<string> reportedIds, _) = Create(null, events);
        List<(string Id, PropertiesDiagnosticSeverity Severity, string Message)> sharedLogs = [];
        IModifier decorated = new PropertiesContractDecorator(composition, CaptureSharedLogs(sharedLogs));
        ObjectData fatal = CreateData(
            "instance-grab-fatal",
            "object_method = single",
            "ledge_grab = left",
            "ledge_grab_left_anchor_x = NaN");
        ObjectData valid = CreateData(
            "instance-grab-valid",
            "object_method = single",
            "ledge_grab = both",
            "ledge_grab_left_size_x = 2.5",
            "ledge_grab_right_anchor_y = -3.5");

        decorated.Apply(null!, fatal);

        Assert.Empty(sharedLogs);
        Assert.Equal(new[] { "platform" }, events);
        Assert.Equal(0, installer.Calls);
        Assert.True(platform.Configured);
        LedgeGrabDiagnostic issue = Assert.Single(reported);
        Assert.Equal("instance-grab-fatal", Assert.Single(reportedIds));
        AssertDiagnostic(
            issue,
            Expect(
                LedgeGrabDiagnosticKind.InvalidAnchorValue,
                2,
                "ledge_grab_left_anchor_x",
                "ledge_grab_left_anchor_x = NaN"));

        decorated.Apply(null!, valid);

        Assert.Empty(sharedLogs);
        Assert.Single(reported);
        Assert.Equal("instance-grab-fatal", Assert.Single(reportedIds));
        Assert.Equal(
            new[] { "platform", "platform", "install", "create", "bind", "create", "bind", "commit" },
            events);
        Assert.Equal(2, platform.Calls);
        Assert.Equal(1, installer.Calls);
        Assert.Equal("instance-grab-valid", installer.ObjectId);
        LedgeGrabPlan plan = Assert.IsType<LedgeGrabPlan>(installer.Plan);
        Assert.Equal(2, plan.Sides.Count);
        Assert.Equal(2.5f, plan.Sides[0].SizeX);
        Assert.Equal(-3.5f, plan.Sides[1].AnchorY);
    }

    [Fact]
    public void TwoArgumentFallbackReportsClaimedSelectorAndTuningDiagnosticsOnceWithoutInstalling()
    {
        string?[] invalidSelectorRaw =
        [
            "object_method = single",
            "ledge_grab = off",
            "  ledge_grab_left_anchor_x = -1.5  ",
        ];
        DecoratedRunOutcome invalidSelector = RunGrab(
            "instance-fallback-invalid-selector",
            invalidSelectorRaw,
            useFallback: true);

        AssertFatalReports(
            invalidSelector,
            Expect(LedgeGrabDiagnosticKind.UnsupportedSelector, 1, "ledge_grab", invalidSelectorRaw[1]!),
            Expect(
                LedgeGrabDiagnosticKind.AnchorForUnselectedSide,
                2,
                "ledge_grab_left_anchor_x",
                invalidSelectorRaw[2]!));

        string?[] emptyTuningRaw =
        [
            "object_method = single",
            "ledge_grab = both",
            "  ledge_grab_left_size_y =   ",
        ];
        DecoratedRunOutcome emptyTuning = RunGrab(
            "instance-fallback-empty-tuning",
            emptyTuningRaw,
            useFallback: true);

        AssertSingleFatal(
            emptyTuning,
            Expect(LedgeGrabDiagnosticKind.EmptyGeometryValue, 2, "ledge_grab_left_size_y", emptyTuningRaw[2]!));
    }

    [Fact]
    public void AllTwelveSelectedTuningKeysReachBothSidesAndRollBackAtomicallyOnSecondSideBindFailure()
    {
        List<string> events = [];
        SecondSideBindFailResources resources = new(events);
        (LedgeGrabPlatformModifier composition, RecordingPlatform platform, RecordingInstaller installer,
            List<LedgeGrabDiagnostic> reported, List<string> reportedIds, _) = Create(resources, events);
        List<(string Id, PropertiesDiagnosticSeverity Severity, string Message)> sharedLogs = [];
        IModifier decorated = new PropertiesContractDecorator(composition, CaptureSharedLogs(sharedLogs));
        ObjectData data = CreateData(
            "instance-all-keys-rollback",
            "object_method = single",
            "ledge_grab = both",
            "ledge_grab_left_size_x = 2",
            "ledge_grab_left_size_y = 3",
            "ledge_grab_left_offset_x = 0.5",
            "ledge_grab_left_offset_y = -0.25",
            "ledge_grab_left_anchor_x = -4",
            "ledge_grab_left_anchor_y = 5",
            "ledge_grab_right_size_x = 2.5",
            "ledge_grab_right_size_y = 3.5",
            "ledge_grab_right_offset_x = 0.75",
            "ledge_grab_right_offset_y = -0.125",
            "ledge_grab_right_anchor_x = 6",
            "ledge_grab_right_anchor_y = -7");

        decorated.Apply(null!, data);

        Assert.Empty(sharedLogs);
        Assert.Equal(
            new[] { "platform", "install", "create", "bind", "create", "bind", "rollback", "rollback" },
            events);
        Assert.True(platform.Configured);
        Assert.Equal(
            new[] { "object_method" },
            platform.LastParsed!.Entries.Select(entry => entry.Name));
        Assert.Equal(1, installer.Calls);
        LedgeGrabPlan plan = Assert.IsType<LedgeGrabPlan>(installer.Plan);
        AssertGeometrySide(plan.Sides[0], LedgeGrabSide.Left, 2f, 3f, 0.5f, -0.25f, -4f, 5f);
        AssertGeometrySide(plan.Sides[1], LedgeGrabSide.Right, 2.5f, 3.5f, 0.75f, -0.125f, 6f, -7f);
        Assert.True(resources.RolledBack);
        Assert.False(resources.CleanupFailed);
        Assert.False(resources.Committed);
        Assert.Null(resources.CommittedSides);
        Assert.Equal(2, resources.CreatedSides.Count);
        Assert.Equal(2, resources.RolledBackSides.Count);
        Assert.Same(plan.Sides[1], resources.RolledBackSides[0]);
        Assert.Same(plan.Sides[0], resources.RolledBackSides[1]);
        Assert.All(resources.CreatedSides, resource =>
        {
            Assert.True(resource.CleanupAttempted);
            Assert.False(resource.PartialChange);
        });
        LedgeGrabDiagnostic failure = Assert.Single(reported);
        Assert.Equal("instance-all-keys-rollback", Assert.Single(reportedIds));
        Assert.Equal(LedgeGrabDiagnosticKind.InstallFailed, failure.Kind);
        Assert.Equal(LedgeGrabInstallStage.BindSide, failure.Stage);
        Assert.Equal(LedgeGrabSide.Right, failure.Side);
        Assert.Equal(PropertiesDiagnosticSeverity.Error, failure.Severity);
        Assert.Equal(-1, failure.PropertyIndex);
        Assert.Null(failure.Key);
        Assert.Null(failure.RawRow);
        Assert.Contains("right bind failed in fake", failure.Message, StringComparison.Ordinal);
        Assert.Contains("rolling back", failure.Message, StringComparison.Ordinal);
    }
}
