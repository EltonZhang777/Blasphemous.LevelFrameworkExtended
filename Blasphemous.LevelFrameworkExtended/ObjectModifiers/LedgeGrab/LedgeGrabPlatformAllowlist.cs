#nullable enable
using System;
using System.Collections.Generic;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers.LedgeGrab;

/// <summary>
/// The frozen, explicit set of platform registrations whose creator composes the optional ledge
/// grab with an existing property-bound modifier.
/// </summary>
/// <remarks>
/// <para>
/// Every entry was checked against <see cref="LevelFrameworkExtended"/>'s creator table on
/// 2026-12-26. The 128 ids below are the property-bound <c>platform-*</c> entries that use
/// <see cref="ColliderModifer"/>. Their properties already pass through
/// <see cref="Properties.PropertiesContractDecorator"/>. This is an opt-in list, not a prefix
/// test or a runtime capability probe; an id absent here keeps its original creator and modifier.
/// </para>
/// <para>
/// Six other <c>platform-*</c> entries were excluded because they do not use the properties
/// contract: <c>platform-droppable-peaks</c>, <c>platform-droppable-duskMountains</c>,
/// <c>platform-droppable-patio</c> and <c>platform-droppable-patio-1</c> use <c>NoModifier</c>;
/// <c>platform-droppable-duskMountains-2</c> uses <c>MovingPlatformModifier</c>; and
/// <c>platform-blood-groupRegister</c> uses <c>BloodPlatformGraphModifier</c>. Climbable walls,
/// ladders and every other family are outside the platform registration scope, as are native
/// legacy platforms that are not registered by this mod. Entries with non-zero collider angles
/// and the two invisible platforms with their own loader remain included: the original modifier
/// still owns their collision setup and the grab side is a separate root child, so no API-level
/// incompatibility excludes them. Rotation and moving-platform playability are not claimed by the
/// offline tests.
/// </para>
/// </remarks>
internal static class LedgeGrabPlatformAllowlist
{
    private static readonly string[] AllowedIds =
    [
        "platform-amanecidas-1",
        "platform-amanecidas-2",
        "platform-amanecidas-3",
        "platform-amanecidas-4",
        "platform-arena",
        "platform-arena-1",
        "platform-boss-ending-2",
        "platform-boss-sisterBridge",
        "platform-canvases",
        "platform-canvases-2",
        "platform-cathedral",
        "platform-cathedral-knotOfThreeWords",
        "platform-cathedral-melquiades",
        "platform-cathedral-miscFloor",
        "platform-convent",
        "platform-convent-wooden-1",
        "platform-convent-wooden-2",
        "platform-dawning",
        "platform-dawning-1",
        "platform-dreamsea",
        "platform-droppable-albero-woodenFloor",
        "platform-droppable-brotherhood",
        "platform-droppable-brotherhood-2",
        "platform-droppable-cistern-1",
        "platform-droppable-cistern-2",
        "platform-droppable-holyLine-4",
        "platform-droppable-invisible",
        "platform-droppable-library",
        "platform-droppable-mercyDreams-boss",
        "platform-droppable-mercyDreams-stairs-2",
        "platform-droppable-oliveWither-wooden-1",
        "platform-droppable-oliveWither-wooden-2",
        "platform-droppable-patio-2",
        "platform-droppable-wasteland-floor-4",
        "platform-droppable-wasteland-floor-inside-house",
        "platform-droppable-wasteland-floor-inside-house-1",
        "platform-duskMountains",
        "platform-duskMountains-1",
        "platform-duskMountains-2",
        "platform-duskMountains-3",
        "platform-ending-boss",
        "platform-ferrousTree-1",
        "platform-ferrousTree-2",
        "platform-ferrousTree-3",
        "platform-gnarledTongue-horizontal",
        "platform-gnarledTongue-vertical",
        "platform-grievanceAscends",
        "platform-grievanceAscends-1",
        "platform-library-stone",
        "platform-library-wooden-1",
        "platform-library-wooden-2",
        "platform-miriam",
        "platform-miriam-1",
        "platform-mourningHavoc-1",
        "platform-mourningHavoc-2",
        "platform-mourningHavoc-3",
        "platform-mourningHavoc-4",
        "platform-mourningHavoc-5",
        "platform-mourningHavoc-ship-2",
        "platform-mourningHavoc-wooden",
        "platform-mourningHavoc-wooden-1",
        "platform-mourningHavoc-wooden-2",
        "platform-moveable-duskMountains",
        "platform-oliveWither-ashMount",
        "platform-oliveWither-iceCave",
        "platform-oliveWither-underground",
        "platform-oliveWither-underground-2",
        "platform-patio",
        "platform-patio-1",
        "platform-patio-2",
        "platform-peaks",
        "platform-peaks-2",
        "platform-peaks-3",
        "platform-peaks-elevator",
        "platform-peaks-elevator-1",
        "platform-peaks-elevator-2",
        "platform-peaks-wooden",
        "platform-prison-1",
        "platform-prison-2",
        "platform-prison-3",
        "platform-prison-4",
        "platform-prison-5",
        "platform-prison-5-1",
        "platform-prison-5-2",
        "platform-prison-boss",
        "platform-rooftops-1",
        "platform-rooftops-2",
        "platform-rooftops-3",
        "platform-rooftops-4",
        "platform-rooftops-4-up",
        "platform-rooftops-elevator",
        "platform-saltEchoes-1",
        "platform-saltEchoes-2",
        "platform-saltEchoes-3",
        "platform-solid-albero",
        "platform-solid-albero-1",
        "platform-solid-albero-caveStone",
        "platform-solid-albero-withCarpet-3",
        "platform-solid-boss-ossuary",
        "platform-solid-brotherhood-1",
        "platform-solid-brotherhood-3",
        "platform-solid-brotherhood-4",
        "platform-solid-brotherhood-5",
        "platform-solid-brotherhood-6",
        "platform-solid-brotherhood-slope",
        "platform-solid-cistern-2",
        "platform-solid-cistern-elevatorShaft",
        "platform-solid-cistern-nacimiento",
        "platform-solid-floor-in-teleport",
        "platform-solid-holyLine",
        "platform-solid-holyLine-2",
        "platform-solid-holyLine-3",
        "platform-solid-holyLine-jibraelsCave",
        "platform-solid-invisible",
        "platform-solid-mercyDreams-stairs",
        "platform-solid-mercyDreams-stairs-1",
        "platform-solid-oliveWither-1",
        "platform-solid-ossuary",
        "platform-solid-santos",
        "platform-solid-santos-1",
        "platform-solid-sewerPuzzleReward",
        "platform-solid-sheng-rong",
        "platform-solid-wasteland-floor",
        "platform-solid-wasteland-floor-1",
        "platform-solid-wasteland-floor-2",
        "platform-solid-wasteland-floor-3",
        "platform-solid-wasteland-trunkFloor",
        "platform-solid-wasteland-wall",
    ];

    private static readonly HashSet<string> AllowedSet = new(AllowedIds, StringComparer.Ordinal);

    /// <summary>Gets a copy of the frozen ids, in ordinal order.</summary>
    internal static string[] Ids => (string[])AllowedIds.Clone();

    /// <summary>Checks an id with an ordinal, case-sensitive comparison.</summary>
    /// <param name="id">The registered type id to check.</param>
    /// <returns><see langword="true"/> only for an id in the frozen list.</returns>
    internal static bool IsAllowed(string? id) => id != null && AllowedSet.Contains(id);
}
