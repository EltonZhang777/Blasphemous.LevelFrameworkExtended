using Blasphemous.LevelFrameworkExtended.Components;
using System.Collections.Generic;
using System.Linq;
using Xunit;
using Xunit.Abstractions;

namespace Blasphemous.LevelFrameworkExtended.Tests;

/// <summary>
/// Asserts the invisible collider creators are registered from the live creator list.
/// </summary>
/// <remarks>
/// This reads the same list the game registers from, so it checks the actual registration rather
/// than the source text. The <c>GameObject</c> and collider types are throwing reference stubs in
/// the test host, so the test never constructs them.
/// </remarks>
public class InvisibleColliderRegistrationTests
{
    private readonly ITestOutputHelper _output;

    public InvisibleColliderRegistrationTests(ITestOutputHelper output)
    {
        _output = output;
    }

    /// <summary>
    /// Both invisible collider ids are registered under creators the framework can instantiate.
    /// </summary>
    [Fact]
    public void InvisibleColliderIdsAreRegistered()
    {
        IList<LevelObject> creators = LevelFrameworkExtended.Creators;
        string[] ids = creators.Select(creator => creator.id).ToArray();
        _output.WriteLine($"invisible-collider-test: {ids.Length} registered creators.");

        Assert.Contains("platform-solid-invisible", ids);
        Assert.Contains("platform-droppable-invisible", ids);
    }

    /// <summary>
    /// The modification-only <c>empty</c> creator is not registered under a second, additive id.
    /// </summary>
    [Fact]
    public void EmptyCreatorHasNoAdditiveId()
    {
        IList<LevelObject> creators = LevelFrameworkExtended.Creators;
        string[] ids = creators.Select(creator => creator.id).ToArray();

        Assert.DoesNotContain("empty-creator", ids);
    }
}
