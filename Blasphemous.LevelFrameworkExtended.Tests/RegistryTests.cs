using Blasphemous.LevelFrameworkExtended.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;
using Xunit.Abstractions;

namespace Blasphemous.LevelFrameworkExtended.Tests;

/// <summary>
/// Asserts the type ids of the creators the mod actually registers.
/// </summary>
/// <remarks>
/// This test reads the live creator list through the mod's internals access, so it checks the
/// registration the game would perform instead of the source text. The list is built by the
/// mod's type initializer; the stub-safe factory in <c>UnityStructs</c> keeps that construction
/// free of Unity reference-assembly calls.
/// </remarks>
public class RegistryTests
{
    private readonly ITestOutputHelper _output;

    public RegistryTests(ITestOutputHelper output)
    {
        _output = output;
    }

    /// <summary>
    /// Every registered id is unique, matches the documented pattern, and is not an id Level
    /// Framework registers itself.
    /// </summary>
    [Fact]
    public void RegisteredIdsAreUniquePatternConformingAndNotFrameworkIds()
    {
        IList<LevelObject> creators = LevelFrameworkExtended.Creators;
        Assert.True(creators.Count > 0, "The mod must register at least one object creator.");

        string[] ids = creators.Select(creator => creator.id).ToArray();
        _output.WriteLine($"registry-test: {creators.Count} registered creators.");

        string[] duplicates = ids
            .GroupBy(id => id, StringComparer.Ordinal)
            .Where(group => group.Count() > 1)
            .Select(group => group.Key)
            .ToArray();
        Assert.True(
            duplicates.Length == 0,
            "Registered type ids must be unique (ordinal). " +
            $"Duplicates: {string.Join(", ", duplicates)}");

        string[] invalid = ids
            .Where(id => !KnownTypeIds.IdRegex.IsMatch(id))
            .ToArray();
        Assert.True(
            invalid.Length == 0,
            $"Registered type ids must match {KnownTypeIds.Pattern}. " +
            $"Offending ids: {string.Join(", ", invalid)}");

        string[] collisions = ids
            .Where(KnownTypeIds.FrameworkTypeIds.Contains)
            .ToArray();
        Assert.True(
            collisions.Length == 0,
            "Registered type ids must not collide with the ids Level Framework registers itself. " +
            $"Colliding ids: {string.Join(", ", collisions)}");
    }

    /// <summary>
    /// The two ringer-named enemies are published under the ids that describe the prefabs their
    /// donors serialize. The misleading intermediate id is retired and must stay unregistered.
    /// </summary>
    [Fact]
    public void Ev13AndEv14EnemyRegistrationsUseTheirTruthfulTypeIds()
    {
        IList<LevelObject> creators = LevelFrameworkExtended.Creators;
        HashSet<string> ids = new(creators.Select(creator => creator.id), StringComparer.Ordinal);
        _output.WriteLine($"registry-test: {creators.Count} registered creators.");

        Assert.True(
            ids.Contains("enemy-brassRinger"),
            "The authentic EV13 ChimeRinger prefab must stay registered as enemy-brassRinger.");
        Assert.True(
            ids.Contains("enemy-cauldronNun"),
            "The EV14 CauldronNun prefab must be registered as enemy-cauldronNun.");
        Assert.False(
            ids.Contains("enemy-chimeRinger"),
            "enemy-chimeRinger is retired and must not be registered, aliased, or kept as a duplicate.");
    }
}
