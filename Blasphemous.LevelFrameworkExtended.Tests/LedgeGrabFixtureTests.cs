#nullable enable
using Blasphemous.Framework.Levels;
using Blasphemous.Framework.Levels.Modifiers;
using Blasphemous.LevelFrameworkExtended.Components;
using Blasphemous.LevelFrameworkExtended.LedgeGrabFixtureTests;
using Blasphemous.LevelFrameworkExtended.ObjectModifiers;
using Blasphemous.LevelFrameworkExtended.ObjectModifiers.LedgeGrab;
using Blasphemous.LevelFrameworkExtended.ObjectModifiers.Properties;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;
using UnityEngine;
using Xunit;
using FixturePackagingTests = Blasphemous.LevelFrameworkExtended.LedgeGrabFixturePackagingTests.LedgeGrabFixturePackagingTests;

namespace Blasphemous.LevelFrameworkExtended.LedgeGrabFixtureTests;

/// <summary>
/// Reads the checked-in LevelEdit fixtures, feeds their real rows to the production parser, binder
/// and composition seam with in-memory doubles, and checks the test-only packaging boundary.
/// These are offline configuration checks only; they are not Unity or gameplay proof.
/// </summary>
public class LedgeGrabFixtureTests
{
    private const string FixtureFileName = "D08Z01S01.json";
    public static IEnumerable<object[]> FixtureNames =>
        LedgeGrabFixtureMatrix.Fixtures.Keys.OrderBy(name => name, StringComparer.Ordinal)
            .Select(name => new object[] { name });

    [Fact]
    public void MatrixCoversEveryFixtureCopiedForTheTests()
    {
        string root = Path.Combine(AppContext.BaseDirectory, "fixtures", "ledge-grab");
        string[] directories = Directory.GetDirectories(root)
            .Select(path => Path.GetFileName(path) ?? string.Empty)
            .OrderBy(name => name, StringComparer.Ordinal)
            .ToArray();
        Assert.Equal(
            LedgeGrabFixtureMatrix.Fixtures.Keys.OrderBy(name => name, StringComparer.Ordinal),
            directories);
        foreach (string directory in directories)
        {
            string[] files = Directory.GetFiles(Path.Combine(root, directory))
                .Select(path => Path.GetFileName(path) ?? string.Empty)
                .ToArray();
            Assert.Equal(new[] { FixtureFileName }, files);
        }
    }

    [Fact]
    public void CopiedFixturesAreByteIdenticalToCheckedInSources()
    {
        string repositoryRoot = FixturePackagingTests.FindRepositoryRoot();
        foreach (string fixtureName in LedgeGrabFixtureMatrix.Fixtures.Keys.OrderBy(name => name, StringComparer.Ordinal))
        {
            string sourcePath = Path.Combine(
                repositoryRoot,
                "test",
                "ledge-grab-fixtures",
                fixtureName,
                FixtureFileName);
            string copiedPath = FixturePath(fixtureName);
            Assert.True(File.Exists(sourcePath), $"Checked-in fixture is missing: '{sourcePath}'.");
            Assert.True(File.Exists(copiedPath), $"Copied fixture is missing: '{copiedPath}'.");
            byte[] sourceBytes = File.ReadAllBytes(sourcePath);
            byte[] copiedBytes = File.ReadAllBytes(copiedPath);
            Assert.Equal(sourceBytes.Length, copiedBytes.Length);
            Assert.True(
                sourceBytes.SequenceEqual(copiedBytes),
                $"Copied fixture differs from its checked-in source: '{fixtureName}'.");
        }
    }

    [Fact]
    public void MatrixKeepsScenarioCategoriesAndObjectCountsVisible()
    {
        IReadOnlyDictionary<string, FixtureExpectation> matrix = LedgeGrabFixtureMatrix.Fixtures;
        Assert.Equal(22, matrix.Count);
        Assert.Equal(13, matrix.Values.Count(fixture => fixture.Category == FixtureCategory.Positive));
        Assert.Equal(8, matrix.Values.Count(fixture => fixture.Category == FixtureCategory.Rejected));
        Assert.Equal(1, matrix.Values.Count(fixture => fixture.Category == FixtureCategory.ExploratoryOnly));
        Assert.Equal(38, matrix.Values.Sum(fixture => fixture.Objects.Length));
        Assert.Single(matrix.Values.SelectMany(fixture => fixture.Objects),
            item => item.Disposition == ExpectedDisposition.OutOfSupport);
    }

    [Theory]
    [MemberData(nameof(FixtureNames))]
    public void CheckedInJsonHasLevelEditShapeAndTheMatrixInputs(string fixtureName)
    {
        FixtureExpectation expectation = LedgeGrabFixtureMatrix.Fixtures[fixtureName];
        DiskFixture fixture = ReadFixture(fixtureName);
        Assert.Equal(expectation.Objects.Length, fixture.Additions.Count);
        for (int index = 0; index < expectation.Objects.Length; index++)
        {
            AssertInputMatches(expectation.Objects[index], fixture.Additions[index]);
        }
    }

    [Fact]
    public void CheckedInTypesUseTheActualAllowlistAndRegistrationBoundary()
    {
        foreach (ExpectedObject expected in LedgeGrabFixtureMatrix.Fixtures.Values.SelectMany(fixture => fixture.Objects))
        {
            LevelObject creator = Assert.Single(
                LevelFrameworkExtended.Creators,
                item => string.Equals(item.id, expected.TypeId, StringComparison.Ordinal));
            if (expected.Disposition == ExpectedDisposition.OutOfSupport)
            {
                Assert.False(LedgeGrabPlatformAllowlist.IsAllowed(expected.TypeId));
                Assert.Equal("NoModifier", creator.modifier.GetType().Name);
                continue;
            }

            Assert.True(LedgeGrabPlatformAllowlist.IsAllowed(expected.TypeId));
            LedgeGrabPlatformModifier composition = Assert.IsType<LedgeGrabPlatformModifier>(creator.modifier);
            Assert.IsType<ColliderModifer>(composition.Platform);
            Assert.IsType<UnityLedgeGrabPlanInstaller>(composition.Installer);
        }
    }

    [Theory]
    [MemberData(nameof(FixtureNames))]
    public void CheckedInObjectsReachTheExpectedDecisionConfigurationAndDiagnostics(string fixtureName)
    {
        FixtureExpectation expectation = LedgeGrabFixtureMatrix.Fixtures[fixtureName];
        DiskFixture fixture = ReadFixture(fixtureName);
        Assert.Equal(expectation.Objects.Length, fixture.Additions.Count);
        for (int index = 0; index < expectation.Objects.Length; index++)
        {
            ExpectedObject expected = expectation.Objects[index];
            DiskAddition actual = fixture.Additions[index];
            AssertInputMatches(expected, actual);
            if (expected.Disposition == ExpectedDisposition.OutOfSupport)
            {
                Assert.Null(actual.Properties);
                Assert.Null(expected.Binding);
                continue;
            }
            Assert.NotNull(actual.Properties);
            Assert.NotNull(expected.Binding);
            AssertExpectedOfflineOutcome(expected, actual);
        }
    }

    private static void AssertExpectedOfflineOutcome(ExpectedObject expected, DiskAddition actual)
    {
        string[] rows = actual.Properties!;
        PropertiesParseResult parsedForDecision = PropertiesParser.Parse(rows);
        LedgeGrabDecision decision = LedgeGrabConfiguration.Decide(rows, parsedForDecision);
        AssertDecisionStatus(expected.Disposition, decision.Status);
        AssertGrabDiagnostics(expected.Diagnostics, decision.Diagnostics);
        if (expected.Disposition == ExpectedDisposition.Planned)
        {
            LedgeGrabPlan? planned = decision.Plan;
            Assert.NotNull(planned);
            AssertSides(expected.Sides, planned!.Sides);
        }
        else
        {
            Assert.Null(decision.Plan);
            if (expected.Disposition == ExpectedDisposition.Disabled)
            {
                Assert.Empty(decision.Diagnostics);
            }
            else
            {
                Assert.NotEmpty(decision.Diagnostics);
            }
        }

        List<string> events = [];
        DiagnosticSink sink = new();
        RecordingPlatform platform = new(events, sink);
        RecordingInstaller installer = new(events);
        List<ReportedGrabDiagnostic> reported = [];
        LedgeGrabPlatformModifier composition = new(
            platform,
            installer,
            (objectId, diagnostic) => reported.Add(new ReportedGrabDiagnostic(objectId, diagnostic)));
        PropertiesContractDecorator decorated = new(composition, sink.AcceptUnclaimed);
        ObjectData data = CreateData(actual.TypeId, actual.Id, rows);

        decorated.Apply(null!, data);

        Assert.Equal(1, platform.Calls);
        Assert.Equal(new[] { actual.Id }, platform.AppliedIds);
        Assert.Equal(expected.Diagnostics.Length, reported.Count);
        Assert.Equal(expected.Diagnostics.Length, decision.Diagnostics.Count);
        for (int index = 0; index < expected.Diagnostics.Length; index++)
        {
            ReportedGrabDiagnostic report = reported[index];
            Assert.Equal(actual.Id, report.ObjectId);
            AssertGrabDiagnostic(expected.Diagnostics[index], report.Diagnostic);
            AssertGrabDiagnostic(expected.Diagnostics[index], decision.Diagnostics[index]);
        }
        if (expected.Disposition == ExpectedDisposition.Planned)
        {
            Assert.Equal(new[] { "platform", "install" }, events);
            Assert.Equal(1, installer.Calls);
            Assert.Equal(new[] { actual.Id }, installer.ObjectIds);
            LedgeGrabPlan? installed = installer.LastPlan;
            Assert.NotNull(installed);
            AssertSides(expected.Sides, installed!.Sides);
        }
        else
        {
            Assert.Equal(new[] { "platform" }, events);
            Assert.Equal(0, installer.Calls);
            Assert.Empty(installer.ObjectIds);
            Assert.Null(installer.LastPlan);
        }

        AssertUnclaimedAndBinderDiagnostics(expected, actual, sink);
        AssertPlatformReceivedItsOriginalRowsAndBinding(expected, actual, platform);
    }

    private static void AssertUnclaimedAndBinderDiagnostics(
        ExpectedObject expected,
        DiskAddition actual,
        DiagnosticSink sink)
    {
        Assert.Equal(expected.SharedDiagnostics.Length, sink.Shared.Count);
        Assert.Equal(expected.SharedDiagnostics.Length, sink.LogLines.Count);
        for (int index = 0; index < expected.SharedDiagnostics.Length; index++)
        {
            ExpectedSharedDiagnostic wanted = expected.SharedDiagnostics[index];
            CapturedSharedDiagnostic shared = sink.Shared[index];
            Assert.Equal(wanted.Origin, shared.Origin);
            Assert.Equal(actual.Id, shared.ObjectId);
            Assert.Equal(wanted.Kind, shared.Diagnostic.Kind);
            Assert.Equal(wanted.Index, shared.Diagnostic.Index);
            Assert.Equal(wanted.Severity, shared.Diagnostic.Severity);
            Assert.Equal(wanted.Name, shared.Diagnostic.Name);
            Assert.Equal(wanted.Message, shared.Diagnostic.Message);

            ReportedLogLine line = sink.LogLines[index];
            Assert.Equal(actual.Id, line.ObjectId);
            Assert.Equal(wanted.Severity, line.Severity);
            Assert.Equal(wanted.Message, line.Message);
        }
    }

    private static void AssertPlatformReceivedItsOriginalRowsAndBinding(
        ExpectedObject expected,
        DiskAddition actual,
        RecordingPlatform platform)
    {
        PropertiesParseResult wanted = PropertiesParser.Parse(expected.PlatformProperties);
        PropertiesParseResult? received = platform.LastParsed;
        Assert.NotNull(received);
        Assert.Equal(wanted.Entries.Count, received!.Entries.Count);
        for (int index = 0; index < wanted.Entries.Count; index++)
        {
            PropertiesEntry expectedEntry = wanted.Entries[index];
            PropertiesEntry receivedEntry = received.Entries[index];
            Assert.Equal(expectedEntry.Name, receivedEntry.Name);
            Assert.Equal(expectedEntry.Value, receivedEntry.Value);
            int rawIndex = Array.IndexOf(actual.Properties!, expected.PlatformProperties[index]);
            Assert.True(rawIndex >= 0);
            Assert.Equal(rawIndex, receivedEntry.Index);
        }

        PropertiesBindResult<FillableProperties>? bound = platform.LastBound;
        Assert.NotNull(bound);
        FillableProperties? value = bound!.Value;
        Assert.NotNull(value);
        ExpectedBinding binding = expected.Binding
            ?? throw new InvalidOperationException($"No binding was declared for '{actual.Id}'.");
        FillableProperties fill = value!;
        Assert.Equal(binding.Method, fill.Method);
        Assert.Equal(binding.XBoundary, fill.XBoundary);
        Assert.Equal(binding.YBoundary, fill.YBoundary);
        Assert.Equal(binding.XAdjust, fill.XAdjust);
        Assert.Equal(binding.YAdjust, fill.YAdjust);
        Assert.Equal(binding.Top, fill.Top);
        Assert.Equal(binding.Bottom, fill.Bottom);
        Assert.Equal(binding.Left, fill.Left);
        Assert.Equal(binding.Right, fill.Right);
    }

    private static void AssertDecisionStatus(
        ExpectedDisposition expected,
        LedgeGrabDecisionStatus actual)
    {
        LedgeGrabDecisionStatus wanted = expected switch
        {
            ExpectedDisposition.Disabled => LedgeGrabDecisionStatus.Disabled,
            ExpectedDisposition.Planned => LedgeGrabDecisionStatus.Planned,
            ExpectedDisposition.Rejected => LedgeGrabDecisionStatus.Rejected,
            _ => throw new InvalidOperationException($"Unexpected allowlisted disposition {expected}."),
        };
        Assert.Equal(wanted, actual);
    }

    private static void AssertSides(ExpectedSide[] expected, IList<LedgeGrabSidePlan> actual)
    {
        Assert.Equal(expected.Length, actual.Count);
        for (int index = 0; index < expected.Length; index++)
        {
            ExpectedSide wanted = expected[index];
            LedgeGrabSidePlan plan = actual[index];
            Assert.Equal(wanted.Side, plan.Side);
            Assert.Equal(wanted.SizeX, plan.SizeX);
            Assert.Equal(wanted.SizeY, plan.SizeY);
            Assert.Equal(wanted.OffsetX, plan.OffsetX);
            Assert.Equal(wanted.OffsetY, plan.OffsetY);
            Assert.Equal(wanted.AnchorX, plan.AnchorX);
            Assert.Equal(wanted.AnchorY, plan.AnchorY);
        }
    }

    private static void AssertGrabDiagnostics(
        ExpectedGrabDiagnostic[] expected,
        IList<LedgeGrabDiagnostic> actual)
    {
        Assert.Equal(expected.Length, actual.Count);
        for (int index = 0; index < expected.Length; index++)
        {
            AssertGrabDiagnostic(expected[index], actual[index]);
        }
    }

    private static void AssertGrabDiagnostic(
        ExpectedGrabDiagnostic expected,
        LedgeGrabDiagnostic actual)
    {
        Assert.Equal(expected.Kind, actual.Kind);
        Assert.Equal(expected.PropertyIndex, actual.PropertyIndex);
        Assert.Equal(expected.Key, actual.Key);
        Assert.Equal(expected.RawRow, actual.RawRow);
        Assert.Equal(PropertiesDiagnosticSeverity.Error, actual.Severity);
        Assert.Null(actual.Stage);
        Assert.Null(actual.Side);
        Assert.Null(actual.Exception);
        Assert.StartsWith($"properties[{expected.PropertyIndex}]:", actual.Message);
        Assert.Contains(expected.MessageFragment, actual.Message, StringComparison.Ordinal);
    }

    private static void AssertInputMatches(ExpectedObject expected, DiskAddition actual)
    {
        Assert.Equal(expected.TypeId, actual.TypeId);
        Assert.Equal(expected.Id, actual.Id);
        if (expected.Properties == null)
        {
            Assert.Null(actual.Properties);
        }
        else
        {
            Assert.NotNull(actual.Properties);
            Assert.Equal(expected.Properties, actual.Properties);
        }

        if (expected.Rotation == null)
        {
            Assert.Null(actual.Rotation);
        }
        else
        {
            AssertVector(expected.Rotation, actual.Rotation);
        }

        if (expected.Scale == null)
        {
            Assert.Null(actual.Scale);
        }
        else
        {
            AssertVector(expected.Scale, actual.Scale);
        }
    }

    private static void AssertVector(ExpectedVector expected, DiskVector? actual)
    {
        Assert.NotNull(actual);
        Assert.Equal((double)expected.X, actual!.X);
        Assert.Equal((double)expected.Y, actual.Y);
        Assert.Equal((double)expected.Z, actual.Z);
    }

    private static ObjectData CreateData(string typeId, string id, string[] properties)
    {
        ObjectData data = new();
        SetField(data, "type", typeId);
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

    private static string FixturePath(string fixtureName) =>
        Path.Combine(AppContext.BaseDirectory, "fixtures", "ledge-grab", fixtureName, FixtureFileName);

    private static DiskFixture ReadFixture(string fixtureName)
    {
        using JsonDocument document = JsonDocument.Parse(
            File.ReadAllText(FixturePath(fixtureName)),
            new JsonDocumentOptions
            {
                AllowTrailingCommas = false,
                CommentHandling = JsonCommentHandling.Disallow,
            });
        JsonElement root = document.RootElement;
        Assert.Equal(JsonValueKind.Object, root.ValueKind);
        Assert.Equal(
            new[] { "additions", "modifications", "deletions" },
            root.EnumerateObject().Select(property => property.Name).ToArray());
        AssertEmptyArray(root.GetProperty("modifications"));
        AssertEmptyArray(root.GetProperty("deletions"));
        JsonElement additions = root.GetProperty("additions");
        Assert.Equal(JsonValueKind.Array, additions.ValueKind);
        List<DiskAddition> parsedAdditions = [];
        foreach (JsonElement addition in additions.EnumerateArray())
        {
            parsedAdditions.Add(ReadAddition(addition));
        }
        return new DiskFixture(parsedAdditions);
    }

    private static DiskAddition ReadAddition(JsonElement addition)
    {
        Assert.Equal(JsonValueKind.Object, addition.ValueKind);
        string typeId = ReadString(addition.GetProperty("type"));
        string id = ReadString(addition.GetProperty("id"));
        _ = ReadVector(addition.GetProperty("position"));
        DiskVector? rotation = addition.TryGetProperty("rotation", out JsonElement rotationElement)
            ? ReadVector(rotationElement)
            : null;
        DiskVector? scale = addition.TryGetProperty("scale", out JsonElement scaleElement)
            ? ReadVector(scaleElement)
            : null;
        string[]? properties = null;
        string[] expectedFields = rotation == null
            ? (scale == null
                ? new[] { "type", "id", "position" }
                : new[] { "type", "id", "position", "scale" })
            : (scale == null
                ? new[] { "type", "id", "position", "rotation" }
                : new[] { "type", "id", "position", "rotation", "scale" });
        List<string> fields = expectedFields.ToList();
        if (addition.TryGetProperty("properties", out JsonElement propertiesElement))
        {
            Assert.Equal(JsonValueKind.Array, propertiesElement.ValueKind);
            properties = propertiesElement.EnumerateArray()
                .Select(element => ReadString(element))
                .ToArray();
            fields.Add("properties");
        }
        Assert.Equal(fields, addition.EnumerateObject().Select(property => property.Name).ToArray());
        return new DiskAddition(typeId, id, properties, rotation, scale);
    }

    private static DiskVector ReadVector(JsonElement vector)
    {
        Assert.Equal(JsonValueKind.Object, vector.ValueKind);
        Assert.Equal(
            new[] { "x", "y", "z" },
            vector.EnumerateObject().Select(property => property.Name).ToArray());
        return new DiskVector(
            ReadFiniteNumber(vector.GetProperty("x")),
            ReadFiniteNumber(vector.GetProperty("y")),
            ReadFiniteNumber(vector.GetProperty("z")));
    }

    private static double ReadFiniteNumber(JsonElement element)
    {
        Assert.Equal(JsonValueKind.Number, element.ValueKind);
        Assert.True(element.TryGetDouble(out double value));
        Assert.False(double.IsNaN(value) || double.IsInfinity(value));
        return value;
    }

    private static string ReadString(JsonElement element)
    {
        Assert.Equal(JsonValueKind.String, element.ValueKind);
        string? value = element.GetString();
        Assert.NotNull(value);
        return value!;
    }

    private static void AssertEmptyArray(JsonElement element)
    {
        Assert.Equal(JsonValueKind.Array, element.ValueKind);
        Assert.Equal(0, element.GetArrayLength());
    }

    private sealed class DiskFixture
    {
        public DiskFixture(List<DiskAddition> additions)
        {
            Additions = additions;
        }

        public List<DiskAddition> Additions { get; }
    }

    private sealed class DiskAddition
    {
        public DiskAddition(
            string typeId,
            string id,
            string[]? properties,
            DiskVector? rotation,
            DiskVector? scale)
        {
            TypeId = typeId;
            Id = id;
            Properties = properties;
            Rotation = rotation;
            Scale = scale;
        }

        public string TypeId { get; }
        public string Id { get; }
        public string[]? Properties { get; }
        public DiskVector? Rotation { get; }
        public DiskVector? Scale { get; }
    }

    private sealed class DiskVector
    {
        public DiskVector(double x, double y, double z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        public double X { get; }
        public double Y { get; }
        public double Z { get; }
    }

    private sealed class ReportedGrabDiagnostic
    {
        public ReportedGrabDiagnostic(string objectId, LedgeGrabDiagnostic diagnostic)
        {
            ObjectId = objectId;
            Diagnostic = diagnostic;
        }

        public string ObjectId { get; }
        public LedgeGrabDiagnostic Diagnostic { get; }
    }

    private sealed class CapturedSharedDiagnostic
    {
        public CapturedSharedDiagnostic(
            SharedOrigin origin,
            string objectId,
            PropertiesDiagnostic diagnostic)
        {
            Origin = origin;
            ObjectId = objectId;
            Diagnostic = diagnostic;
        }

        public SharedOrigin Origin { get; }
        public string ObjectId { get; }
        public PropertiesDiagnostic Diagnostic { get; }
    }

    private sealed class ReportedLogLine
    {
        public ReportedLogLine(string objectId, PropertiesDiagnosticSeverity severity, string message)
        {
            ObjectId = objectId;
            Severity = severity;
            Message = message;
        }

        public string ObjectId { get; }
        public PropertiesDiagnosticSeverity Severity { get; }
        public string Message { get; }
    }

    private sealed class DiagnosticSink
    {
        private readonly List<CapturedSharedDiagnostic> _shared = [];
        private readonly List<ReportedLogLine> _logLines = [];

        public IReadOnlyList<CapturedSharedDiagnostic> Shared => _shared;
        public IReadOnlyList<ReportedLogLine> LogLines => _logLines;

        public void AcceptUnclaimed(string objectId, List<PropertiesDiagnostic> diagnostics)
        {
            Accept(SharedOrigin.DecoratorUnclaimed, objectId, diagnostics);
        }

        public void AcceptPlatform(string objectId, List<PropertiesDiagnostic> diagnostics)
        {
            Accept(SharedOrigin.PlatformBinder, objectId, diagnostics);
        }

        private void Accept(
            SharedOrigin origin,
            string objectId,
            List<PropertiesDiagnostic> diagnostics)
        {
            foreach (PropertiesDiagnostic diagnostic in diagnostics)
            {
                _shared.Add(new CapturedSharedDiagnostic(origin, objectId, diagnostic));
            }
            PropertiesDiagnosticLog.Report(
                objectId,
                diagnostics,
                (reportedId, severity, message) =>
                    _logLines.Add(new ReportedLogLine(reportedId, severity, message)));
        }
    }

    private sealed class RecordingPlatform : IPropertiesContract
    {
        private readonly List<string> _events;
        private readonly DiagnosticSink _sink;

        public RecordingPlatform(List<string> events, DiagnosticSink sink)
        {
            _events = events;
            _sink = sink;
        }

        public int Calls { get; private set; }
        public List<string> AppliedIds { get; } = [];
        public PropertiesParseResult? LastParsed { get; private set; }
        public PropertiesBindResult<FillableProperties>? LastBound { get; private set; }

        public void Apply(GameObject obj, ObjectData data, PropertiesParseResult parsed)
        {
            _events.Add("platform");
            Calls++;
            AppliedIds.Add(data.id);
            LastParsed = parsed;
            PropertiesBindResult<FillableProperties> bound =
                PropertiesBinder.Bind<FillableProperties>(parsed);
            LastBound = bound;
            _sink.AcceptPlatform(data.id, bound.Diagnostics);
        }
    }

    private sealed class RecordingInstaller : ILedgeGrabPlanInstaller
    {
        private readonly List<string> _events;

        public RecordingInstaller(List<string> events)
        {
            _events = events;
        }

        public int Calls { get; private set; }
        public List<string> ObjectIds { get; } = [];
        public LedgeGrabPlan? LastPlan { get; private set; }

        public LedgeGrabInstallResult Install(GameObject platformObject, string objectId, LedgeGrabPlan plan)
        {
            _events.Add("install");
            Calls++;
            ObjectIds.Add(objectId);
            LastPlan = plan;
            return LedgeGrabInstallResult.Succeeded();
        }
    }
}
