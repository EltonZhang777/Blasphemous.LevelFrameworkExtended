using Blasphemous.Framework.Levels;
using Blasphemous.LevelFrameworkExtended.ObjectModifiers;
using Blasphemous.LevelFrameworkExtended.Patches;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Xunit;

namespace Blasphemous.LevelFrameworkExtended.Tests;

/// <summary>
/// Covers the harvest of anchor placements from the framework's level edit documents into the
/// catalog the use-time destination check reads.
/// </summary>
/// <remarks>
/// The framework's LevelEdit type is internal, so the test builds the real object through
/// reflection, the way the framework's deserializer fills the readonly additions array, and then
/// lets <see cref="DoorAnchorCatalog.AddEdits"/> read it back.
/// </remarks>
public class DoorAnchorCatalogTests
{
    private const string Scene = "DOORCATALOGTEST";

    [Fact]
    public void RecordsOnlyAnchorPlacementsOfEachScene()
    {
        IDictionary edits = new Dictionary<string, object>();
        edits.Add(Scene, CreateEdit(
            CreateAddition("interactable-doorTeleportAnchor", "anchor-one"),
            CreateAddition("interactable-doorTeleportAnchor", "anchor-two"),
            CreateAddition("sprite-patio-column", "not-an-anchor"),
            CreateAddition("interactable-doorTeleportAnchor", "")));
        edits.Add(Scene + "OTHER", CreateEdit(
            CreateAddition("interactable-doorTeleportAnchor", "anchor-other-scene")));

        DoorAnchorCatalog.AddEdits(edits);

        List<string> placements = new List<string>(DoorAnchorCatalog.PlacementsIn(Scene));
        Assert.Equal(2, placements.Count);
        Assert.Contains("anchor-one", placements);
        Assert.Contains("anchor-two", placements);
        Assert.DoesNotContain("not-an-anchor", placements);
        Assert.DoesNotContain("", placements);
        Assert.Equal(
            ["anchor-other-scene"],
            DoorAnchorCatalog.PlacementsIn(Scene + "OTHER"));
        Assert.Empty(DoorAnchorCatalog.PlacementsIn("DOORCATALOGTEST-UNKNOWN"));
    }

    [Fact]
    public void IgnoresNullEditsAndUnknownScenes()
    {
        DoorAnchorCatalog.AddEdits(null);
        Assert.Empty(DoorAnchorCatalog.PlacementsIn(Scene + "-UNKNOWN-2"));
        Assert.Empty(DoorAnchorCatalog.PlacementsIn(null));
    }

    [Fact]
    public void KeepsAPlacementRecordedByAnEarlierCall()
    {
        IDictionary first = new Dictionary<string, object>();
        first.Add(Scene + "MERGE", CreateEdit(
            CreateAddition("interactable-doorTeleportAnchor", "anchor-first")));
        DoorAnchorCatalog.AddEdits(first);

        IDictionary second = new Dictionary<string, object>();
        second.Add(Scene + "MERGE", CreateEdit(
            CreateAddition("interactable-doorTeleportAnchor", "anchor-first"),
            CreateAddition("interactable-doorTeleportAnchor", "anchor-second")));
        DoorAnchorCatalog.AddEdits(second);

        List<string> placements = new List<string>(DoorAnchorCatalog.PlacementsIn(Scene + "MERGE"));
        Assert.Equal(2, placements.Count);
        Assert.Contains("anchor-first", placements);
        Assert.Contains("anchor-second", placements);
    }

    private static object CreateEdit(params ObjectData[] additions)
    {
        Type levelEditType = typeof(LevelFramework).Assembly
            .GetType(LevelEditLoader.LevelEditTypeName, throwOnError: true)!;
        object edit = Activator.CreateInstance(levelEditType)!;
        FieldInfo additionsField = levelEditType.GetField(
            "additions",
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)!;
        additionsField.SetValue(edit, additions);
        return edit;
    }

    private static ObjectData CreateAddition(string type, string id)
    {
        ObjectData data = new ObjectData();
        SetField(data, "type", type);
        SetField(data, "id", id);
        return data;
    }

    private static void SetField(ObjectData data, string name, string value)
    {
        typeof(ObjectData)
            .GetField(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)!
            .SetValue(data, value);
    }
}
