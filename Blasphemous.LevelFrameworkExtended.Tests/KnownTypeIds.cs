using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Blasphemous.LevelFrameworkExtended.Tests;

/// <summary>
/// Type-id rules shared by the registry test and the advisory source audit.
/// </summary>
internal static class KnownTypeIds
{
    /// <summary>The documented type-id pattern, from ADR 0006 and ADR 0007.</summary>
    internal const string Pattern = "^[a-z][a-zA-Z]*(-([a-z][a-zA-Z]*|[0-9]+))*$";

    /// <summary>Compiled matcher for <see cref="Pattern"/>.</summary>
    internal static readonly Regex IdRegex = new(Pattern, RegexOptions.CultureInvariant);

    /// <summary>The family tokens currently in use. The list is open: an unknown family is information, not a violation.</summary>
    internal static readonly HashSet<string> KnownFamilies = new(StringComparer.Ordinal)
    {
        "platform",
        "enemy",
        "trap",
        "ladder",
        "spikes",
        "interactable",
        "sprite",
        "climbableWall",
        "door",
        "npc",
        "empty",
        "collectible",
        "boss"
    };

    // Copied from `.references/Blasphemous.Framework.Levels/LevelFramework.cs`, the
    // RegisterObjectCreator calls around lines 279-314. This list is a copy: it must be kept in
    // step with the framework. A stale copy can miss a newly added framework id or flag an id the
    // framework has since removed; it cannot distinguish the two.
    /// <summary>The type ids Level Framework registers itself.</summary>
    internal static readonly HashSet<string> FrameworkTypeIds = new(StringComparer.Ordinal)
    {
        "item-ground",
        "item-shrine",
        "chest-iron",
        "chest-gold",
        "chest-relic",
        "platform-wood",
        "platform-blood",
        "spikes-wasteland",
        "lantern",
        "bell-iron"
    };
}
