using Blasphemous.Framework.Levels;
using Blasphemous.Framework.Levels.Modifiers;
using Blasphemous.LevelFrameworkExtended.ObjectModifiers.LedgeGrab;
using Blasphemous.LevelFrameworkExtended.ObjectModifiers.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;
using Xunit;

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

        public RecordingPlatform(List<string> events)
        {
            _events = events;
        }
        public int Calls { get; private set; }
        public PropertiesParseResult? LastParsed { get; private set; }
        public bool Configured { get; private set; }

        public void Apply(GameObject obj, ObjectData data, PropertiesParseResult parsed)
        {
            Calls++;
            LastParsed = parsed;
            _events.Add("platform");
            PropertiesBindResult<FillableProperties> bound =
                PropertiesBinder.Bind<FillableProperties>(parsed);
            Configured = bound.Value != null;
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

        public LedgeGrabInstallResult Install(GameObject platformObject, string objectId, LedgeGrabPlan plan)
        {
            Calls++;
            ObjectId = objectId;
            Plan = plan;
            _events.Add("install");
            return _resources == null
                ? LedgeGrabInstaller.Install(plan, new SuccessfulResources(_events))
                : LedgeGrabInstaller.Install(plan, _resources);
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

        public virtual FakeSide CreateSide(LedgeGrabSidePlan side)
        {
            Events.Add("create");
            return new FakeSide();
        }

        public virtual void BindSide(LedgeGrabSidePlan side, FakeSide resource)
        {
            Events.Add("bind");
            resource.PartialChange = true;
        }

        public virtual void Commit(IList<FakeSide> sideResources)
        {
            Events.Add("commit");
            Committed = true;
        }

        public virtual void RollbackSide(LedgeGrabSidePlan side, FakeSide resource)
        {
            Events.Add("rollback");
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
        Create(ILedgeGrabResourceOperations<FakeSide>? resources = null, List<string>? sharedEvents = null)
    {
        List<string> events = sharedEvents ?? [];
        RecordingPlatform platform = new(events);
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

    [Theory]
    [InlineData("ledge_grab = right", (int)LedgeGrabDiagnosticKind.UnsupportedSelector, 1)]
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
}
