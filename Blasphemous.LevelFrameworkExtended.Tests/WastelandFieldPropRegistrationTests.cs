using Blasphemous.LevelFrameworkExtended.Components;
using System.Collections.Generic;
using System.Linq;
using Xunit;
using Xunit.Abstractions;

namespace Blasphemous.LevelFrameworkExtended.Tests;

/// <summary>
/// Asserts the wasteland field prop creators are registered from the live creator list.
/// </summary>
/// <remarks>
/// This reads the same list the game registers from, so it checks the actual registration rather
/// than the source text. The fixtures under <c>test/all-levelobjects-lostdreams-wasteland-field</c>
/// name the same ids for the advisory id audit.
/// </remarks>
public class WastelandFieldPropRegistrationTests
{
    private readonly ITestOutputHelper _output;

    public WastelandFieldPropRegistrationTests(ITestOutputHelper output)
    {
        _output = output;
    }

    /// <summary>
    /// Every wasteland field decoration and platform id is registered.
    /// </summary>
    [Theory]
    [InlineData("sprite-wasteland-stoneDiagonal")]
    [InlineData("sprite-wasteland-stoneVertical")]
    [InlineData("sprite-wasteland-tree")]
    [InlineData("sprite-wasteland-rock-1")]
    [InlineData("sprite-wasteland-rock-2")]
    [InlineData("sprite-wasteland-grass-1")]
    [InlineData("sprite-wasteland-grass-2")]
    [InlineData("sprite-wasteland-grass-3")]
    [InlineData("platform-droppable-wasteland-rock")]
    [InlineData("platform-solid-wasteland-wall")]
    public void WastelandFieldPropIdIsRegistered(string id)
    {
        IList<LevelObject> creators = LevelFrameworkExtended.Creators;
        string[] ids = creators.Select(creator => creator.id).ToArray();
        _output.WriteLine($"wasteland-field-test: {ids.Length} registered creators.");

        Assert.Contains(id, ids);
    }
}
