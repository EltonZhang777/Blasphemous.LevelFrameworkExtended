using Blasphemous.LevelFrameworkExtended.Components;
using System.Collections.Generic;
using System.Linq;
using Xunit;
using Xunit.Abstractions;

namespace Blasphemous.LevelFrameworkExtended.Tests;

/// <summary>
/// Asserts the patio decoration props are registered from the live creator list.
/// </summary>
/// <remarks>
/// This reads the same list the game registers from, so it checks the actual registration rather
/// than the source text. The <c>GameObject</c> types are throwing reference stubs in the test
/// host, so the test never constructs them.
/// </remarks>
public class PatioPropRegistrationTests
{
    private readonly ITestOutputHelper _output;

    public PatioPropRegistrationTests(ITestOutputHelper output)
    {
        _output = output;
    }

    /// <summary>
    /// Both patio prop ids are registered under creators the framework can instantiate.
    /// </summary>
    [Theory]
    [InlineData("sprite-patio-column")]
    [InlineData("sprite-patio-bricks")]
    public void PatioPropIdIsRegistered(string id)
    {
        IList<LevelObject> creators = LevelFrameworkExtended.Creators;
        string[] ids = creators.Select(creator => creator.id).ToArray();
        _output.WriteLine($"patio-prop-test: {ids.Length} registered creators.");

        Assert.Contains(id, ids);
    }
}
