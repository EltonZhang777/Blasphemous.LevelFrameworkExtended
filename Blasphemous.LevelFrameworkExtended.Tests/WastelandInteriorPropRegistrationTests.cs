using Blasphemous.LevelFrameworkExtended.Components;
using System.Collections.Generic;
using System.Linq;
using Xunit;
using Xunit.Abstractions;

namespace Blasphemous.LevelFrameworkExtended.Tests;

/// <summary>
/// Asserts the wasteland interior props are registered from the live creator list.
/// </summary>
/// <remarks>
/// This reads the same list the game registers from, so it checks the actual registration rather
/// than the source text. The <c>GameObject</c> types are throwing reference stubs in the test
/// host, so the test never constructs them.
/// </remarks>
public class WastelandInteriorPropRegistrationTests
{
    private readonly ITestOutputHelper _output;

    public WastelandInteriorPropRegistrationTests(ITestOutputHelper output)
    {
        _output = output;
    }

    /// <summary>
    /// All four wasteland interior prop ids are registered under creators the framework can
    /// instantiate.
    /// </summary>
    [Theory]
    [InlineData("sprite-wasteland-shadowWall")]
    [InlineData("sprite-wasteland-interiorDoor-1")]
    [InlineData("sprite-wasteland-interiorDoor-2")]
    [InlineData("sprite-wasteland-doorLighting")]
    public void WastelandInteriorPropIdIsRegistered(string id)
    {
        IList<LevelObject> creators = LevelFrameworkExtended.Creators;
        string[] ids = creators.Select(creator => creator.id).ToArray();
        _output.WriteLine($"wasteland-interior-prop-test: {ids.Length} registered creators.");

        Assert.Contains(id, ids);
    }
}
