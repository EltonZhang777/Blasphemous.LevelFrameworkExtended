using Blasphemous.LevelFrameworkExtended.ObjectLoaders;
using Xunit;

namespace Blasphemous.LevelFrameworkExtended.DonorPathTests;

/// <summary>
/// Covers the literal-name path grammar a donor loader walks: one segment per object name, in
/// hierarchy order, with no index syntax.
/// </summary>
public class DonorPathTests
{
    [Fact]
    public void SplitsAPathIntoItsObjectNames()
    {
        bool parsed = DonorPath.TryParse(
            "CHARACTERS/NPCs/DaggerLady",
            out string[] segments,
            out string? error);

        Assert.True(parsed);
        Assert.Null(error);
        Assert.Equal(new[] { "CHARACTERS", "NPCs", "DaggerLady" }, segments);
    }

    [Fact]
    public void KeepsCaseAndSpacesInNames()
    {
        bool parsed = DonorPath.TryParse(
            "LOGIC/INTERACTABLES/ACT_Iron Chest",
            out string[] segments,
            out _);

        Assert.True(parsed);
        Assert.Equal("ACT_Iron Chest", segments[2]);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("/")]
    [InlineData("A//B")]
    [InlineData("A/")]
    [InlineData("/A")]
    public void RejectsAPathWithAnEmptySegment(string? path)
    {
        bool parsed = DonorPath.TryParse(path, out string[] segments, out string? error);

        Assert.False(parsed);
        Assert.Empty(segments);
        Assert.False(string.IsNullOrEmpty(error));
    }

    [Theory]
    [InlineData("LOGIC/{0}")]
    [InlineData("{0}")]
    [InlineData("LOGIC/{1}/ACT_PrieDieu")]
    public void RejectsIndexSyntax(string path)
    {
        bool parsed = DonorPath.TryParse(path, out string[] segments, out string? error);

        Assert.False(parsed);
        Assert.Empty(segments);
        Assert.Contains("literal", error);
    }
}
