using Blasphemous.LevelFrameworkExtended.ObjectLoaders;
using Xunit;

namespace Blasphemous.LevelFrameworkExtended.DonorSceneSelectionPolicyTests;

/// <summary>
/// Covers handle-difference selection for donor loads, including an older loaded scene with the
/// same name that must never become the donor scene.
/// </summary>
public class DonorSceneSelectionPolicyTests
{
    [Fact]
    public void OlderSameNameSceneIsExcludedWhenOneNewHandleAppears()
    {
        DonorSceneSelection selection = DonorSceneSelectionPolicy.Select(
            new[] { 11, 17 },
            new[] { 11, 17, 42 });

        Assert.True(selection.IsSelected);
        Assert.Equal(42, selection.Handle);
        Assert.Empty(selection.Diagnostic);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(-17018)]
    [InlineData(int.MinValue)]
    public void NonZeroSignedHandlesAreAcceptedAsSceneIdentity(int handle)
    {
        DonorSceneSelection selection = DonorSceneSelectionPolicy.Select(
            new[] { 11, 17 },
            new[] { 11, 17, handle });

        Assert.True(selection.IsSelected);
        Assert.Equal(handle, selection.Handle);
        Assert.Empty(selection.Diagnostic);
    }

    [Fact]
    public void NegativeHandleOfNewlyLoadedRuntimeSceneIsAccepted()
    {
        // Real-profile evidence (session b38ad4aa68714482b0fb4d8c377eda4c): Unity's additive
        // donor scenes have signed negative handles. Zero is the invalid/default identity.
        DonorSceneSelection selection = DonorSceneSelectionPolicy.Select(
            new[] { 11, 17 },
            new[] { 11, 17, -16992 });

        Assert.True(selection.IsSelected);
        Assert.Equal(-16992, selection.Handle);
        Assert.Empty(selection.Diagnostic);
    }

    [Fact]
    public void LoadThatAddsNoSceneIsRejected()
    {
        DonorSceneSelection selection = DonorSceneSelectionPolicy.Select(
            new[] { 11, 17 },
            new[] { 11, 17 });

        Assert.False(selection.IsSelected);
        Assert.Equal(0, selection.Handle);
        Assert.Contains("did not add a new scene", selection.Diagnostic);
    }

    [Fact]
    public void ZeroNewHandleIsRejected()
    {
        DonorSceneSelection selection = DonorSceneSelectionPolicy.Select(
            new[] { 11 },
            new[] { 11, 0 });

        Assert.False(selection.IsSelected);
        Assert.Equal(0, selection.Handle);
        Assert.Contains("invalid handle 0", selection.Diagnostic);
    }

    [Fact]
    public void MoreThanOneNewHandleIsRejected()
    {
        DonorSceneSelection selection = DonorSceneSelectionPolicy.Select(
            new[] { 11 },
            new[] { 11, 42, 43 });

        Assert.False(selection.IsSelected);
        Assert.Equal(0, selection.Handle);
        Assert.Contains("more than one new scene", selection.Diagnostic);
        Assert.Contains("42", selection.Diagnostic);
        Assert.Contains("43", selection.Diagnostic);
    }
}
