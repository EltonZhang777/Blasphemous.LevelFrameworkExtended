using Blasphemous.LevelFrameworkExtended.Components;
using Blasphemous.LevelFrameworkExtended.ObjectModifiers.Properties;
using System;
using System.Linq;
using Xunit;

namespace Blasphemous.LevelFrameworkExtended.Tests;

/// <summary>
/// Covers the Unity-free half of the door teleport anchor: binding and validating the five
/// properties through the real parser and binder, plus the registry entry that exposes the type.
/// </summary>
/// <remarks>
/// The modifier itself runs against Unity objects, which cannot exist in this process, so its
/// component writes and inert fallback remain in-game checks. Everything asserted here is reachable
/// through <see cref="PropertiesParser"/>, <see cref="PropertiesBinder"/> and
/// <see cref="DoorTeleportAnchorProperties.TryValidate"/> only.
/// </remarks>
public class DoorTeleportAnchorTests
{
    /// <summary>A complete, valid row used by most cases below.</summary>
    private static readonly string[] CompleteRow =
    [
        "target_scene = D01Z02S01",
        "target_door = door-target",
        "exit_orientation = left",
        "spawn_offset_x = 12.5",
        "spawn_offset_y = -3.25"
    ];

    /// <summary>Runs stage one and stage two exactly as the registration path does.</summary>
    private static PropertiesBindResult<DoorTeleportAnchorProperties> Bind(params string[] rows)
    {
        PropertiesParseResult parsed = PropertiesParser.Parse(rows);
        return PropertiesBinder.Bind<DoorTeleportAnchorProperties>(parsed);
    }

    /// <summary>Removes one key from the complete row.</summary>
    private static string[] RowWithout(string key)
    {
        return CompleteRow
            .Where(row => !row.StartsWith(key + " =", StringComparison.Ordinal))
            .ToArray();
    }

    [Fact]
    public void CompleteRowBindsAndValidates()
    {
        PropertiesBindResult<DoorTeleportAnchorProperties> bound = Bind(CompleteRow);

        Assert.Empty(bound.Diagnostics);
        DoorTeleportAnchorProperties props =
            Assert.IsType<DoorTeleportAnchorProperties>(bound.Value);
        Assert.Equal("D01Z02S01", props.TargetScene);
        Assert.Equal("door-target", props.TargetDoor);
        Assert.Equal("left", props.ExitOrientation);
        Assert.Equal(12.5f, props.SpawnOffsetX!.Value);
        Assert.Equal(-3.25f, props.SpawnOffsetY!.Value);

        Assert.True(props.TryValidate(out string error));
        Assert.Equal(string.Empty, error);
    }

    [Theory]
    [InlineData("target_scene")]
    [InlineData("target_door")]
    [InlineData("exit_orientation")]
    [InlineData("spawn_offset_x")]
    [InlineData("spawn_offset_y")]
    public void MissingRequiredKeyIsRejected(string key)
    {
        PropertiesBindResult<DoorTeleportAnchorProperties> bound = Bind(RowWithout(key));

        // A missing key is not itself a binding failure: the property keeps its default and the
        // configuration validator is what rejects it.
        Assert.Empty(bound.Diagnostics);
        DoorTeleportAnchorProperties props =
            Assert.IsType<DoorTeleportAnchorProperties>(bound.Value);
        Assert.False(props.TryValidate(out string error));
        Assert.Contains(key, error);
    }

    [Theory]
    [InlineData("left", true)]
    [InlineData("right", true)]
    [InlineData("Left", false)]
    [InlineData("RIGHT", false)]
    [InlineData("top", false)]
    [InlineData("lefty", false)]
    public void OrientationAcceptsOnlyExactLowercaseValues(string value, bool accepted)
    {
        string[] rows = RowWithout("exit_orientation")
            .Append("exit_orientation = " + value)
            .ToArray();
        PropertiesBindResult<DoorTeleportAnchorProperties> bound = Bind(rows);

        Assert.Empty(bound.Diagnostics);
        DoorTeleportAnchorProperties props =
            Assert.IsType<DoorTeleportAnchorProperties>(bound.Value);
        Assert.Equal(accepted, props.TryValidate(out string error));
        if (accepted)
        {
            Assert.Equal(string.Empty, error);
        }
        else
        {
            Assert.Contains("exit_orientation", error);
            Assert.Contains(value, error);
        }
    }

    [Fact]
    public void EmptyOrientationIsRejected()
    {
        string[] rows = RowWithout("exit_orientation")
            .Append("exit_orientation =")
            .ToArray();
        PropertiesParseResult parsed = PropertiesParser.Parse(rows);
        Assert.Contains(
            parsed.Diagnostics,
            diagnostic => diagnostic.Kind == PropertiesDiagnosticKind.EmptyValue);
        PropertiesBindResult<DoorTeleportAnchorProperties> bound =
            PropertiesBinder.Bind<DoorTeleportAnchorProperties>(parsed);

        DoorTeleportAnchorProperties props =
            Assert.IsType<DoorTeleportAnchorProperties>(bound.Value);
        Assert.False(props.TryValidate(out string error));
        Assert.Contains("exit_orientation", error);
    }

    [Fact]
    public void OffsetsAcceptNegativeAndFractionalValues()
    {
        PropertiesBindResult<DoorTeleportAnchorProperties> bound = Bind(
            "target_scene = D01Z02S01",
            "target_door = door-target",
            "exit_orientation = right",
            "spawn_offset_x = -0.5",
            "spawn_offset_y = 12.75");

        Assert.Empty(bound.Diagnostics);
        DoorTeleportAnchorProperties props =
            Assert.IsType<DoorTeleportAnchorProperties>(bound.Value);
        Assert.Equal(-0.5f, props.SpawnOffsetX!.Value);
        Assert.Equal(12.75f, props.SpawnOffsetY!.Value);
        Assert.True(props.TryValidate(out _));
    }

    [Fact]
    public void UnknownKeyIsWarnedWhileKnownKeysStillBind()
    {
        string[] rows = CompleteRow.Append("unexpected_key = 1").ToArray();
        PropertiesBindResult<DoorTeleportAnchorProperties> bound = Bind(rows);

        PropertiesDiagnostic diagnostic = Assert.Single(bound.Diagnostics);
        Assert.Equal(PropertiesDiagnosticKind.UnknownKey, diagnostic.Kind);
        Assert.Equal(PropertiesDiagnosticSeverity.Warning, diagnostic.Severity);
        Assert.Equal("unexpected_key", diagnostic.Name);

        DoorTeleportAnchorProperties props =
            Assert.IsType<DoorTeleportAnchorProperties>(bound.Value);
        Assert.Equal("D01Z02S01", props.TargetScene);
        Assert.True(props.TryValidate(out _));
    }

    [Fact]
    public void KeyNamesAreMatchedIgnoringCase()
    {
        PropertiesBindResult<DoorTeleportAnchorProperties> bound = Bind(
            "TARGET_SCENE = D01Z02S01",
            "Target_Door = door-target",
            "EXIT_ORIENTATION = right",
            "Spawn_Offset_X = 1.5",
            "SPAWN_OFFSET_Y = -2.5");

        Assert.Empty(bound.Diagnostics);
        DoorTeleportAnchorProperties props =
            Assert.IsType<DoorTeleportAnchorProperties>(bound.Value);
        Assert.Equal("D01Z02S01", props.TargetScene);
        Assert.Equal("door-target", props.TargetDoor);
        Assert.Equal("right", props.ExitOrientation);
        Assert.Equal(1.5f, props.SpawnOffsetX!.Value);
        Assert.Equal(-2.5f, props.SpawnOffsetY!.Value);
        Assert.True(props.TryValidate(out _));
    }

    [Fact]
    public void StringValuesArePreservedVerbatim()
    {
        PropertiesBindResult<DoorTeleportAnchorProperties> bound = Bind(
            "target_scene = d01Z02s01",
            "target_door = Door-WithCase",
            "exit_orientation = left",
            "spawn_offset_x = 0",
            "spawn_offset_y = 0");

        Assert.Empty(bound.Diagnostics);
        DoorTeleportAnchorProperties props =
            Assert.IsType<DoorTeleportAnchorProperties>(bound.Value);
        Assert.Equal("d01Z02s01", props.TargetScene);
        Assert.Equal("Door-WithCase", props.TargetDoor);
        Assert.True(props.TryValidate(out _));
    }

    [Fact]
    public void RegistryContainsDoorTeleportAnchor()
    {
        Assert.Contains(
            LevelFrameworkExtended.Creators,
            creator => creator.id == "interactable-doorTeleportAnchor");
    }
}
