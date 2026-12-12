using Blasphemous.LevelFrameworkExtended.Components;
using Blasphemous.LevelFrameworkExtended.ObjectModifiers.Properties;
using Xunit;

namespace Blasphemous.LevelFrameworkExtended.FoldedLadderTests;

/// <summary>
/// Pins the parts of issue #167 that need no Unity runtime: the folded ladder's property contract,
/// the warning an absent <c>open_flag</c> produces, the one-way latch and the derived persistent id.
/// </summary>
/// <remarks>
/// The modifier itself touches <c>GameObject</c>, <c>ActionableLadder</c> and the flag manager, and
/// the Level Framework reference assemblies throw outside the game (ADR 0003), so it cannot be
/// linked here. What is proven here is every decision it delegates to a pure type.
/// </remarks>
public class FoldedLadderTests
{
    [Fact]
    public void OpenFlagAndMaxRangeBindToTheConfiguredValues()
    {
        PropertiesBindResult<FoldedLadderProperties> bound = Bind("open_flag = ladder_open", "max_range = 12.5");

        Assert.Empty(bound.Diagnostics);
        FoldedLadderProperties props = Assert.IsType<FoldedLadderProperties>(bound.Value);
        Assert.Equal("ladder_open", props.OpenFlag);
        Assert.Equal(12.5f, props.MaxRange);
    }

    [Fact]
    public void MaxRangeDefaultsToTheDonorsEight()
    {
        PropertiesBindResult<FoldedLadderProperties> bound = Bind("open_flag = ladder_open");

        Assert.Empty(bound.Diagnostics);
        FoldedLadderProperties props = Assert.IsType<FoldedLadderProperties>(bound.Value);
        Assert.Equal(8f, props.MaxRange);
        Assert.Equal(FoldedLadderProperties.DefaultMaxRange, props.MaxRange);
    }

    [Fact]
    public void UnknownKeyIsAWarningAndStillBinds()
    {
        PropertiesBindResult<FoldedLadderProperties> bound = Bind("open_flag = ladder_open", "ladder_speed = 3");

        PropertiesDiagnostic diagnostic = Assert.Single(bound.Diagnostics);
        Assert.Equal(PropertiesDiagnosticKind.UnknownKey, diagnostic.Kind);
        Assert.Equal(PropertiesDiagnosticSeverity.Warning, diagnostic.Severity);
        Assert.Equal("ladder_speed", diagnostic.Name);

        FoldedLadderProperties props = Assert.IsType<FoldedLadderProperties>(bound.Value);
        Assert.Equal("ladder_open", props.OpenFlag);
    }

    [Fact]
    public void AbsentOpenFlagIsReportedExactlyOnceAsAWarning()
    {
        PropertiesBindResult<FoldedLadderProperties> bound = Bind("max_range = 12");

        PropertiesDiagnostic diagnostic = Assert.Single(bound.Diagnostics);
        Assert.Equal(PropertiesDiagnosticKind.MissingRequired, diagnostic.Kind);
        Assert.Equal(PropertiesDiagnosticSeverity.Warning, diagnostic.Severity);
        Assert.Equal("open_flag", diagnostic.Name);

        // The placement still binds, so the ladder is placed folded with the configured length.
        FoldedLadderProperties props = Assert.IsType<FoldedLadderProperties>(bound.Value);
        Assert.Null(props.OpenFlag);
        Assert.Equal(12f, props.MaxRange);
    }

    [Fact]
    public void EmptyPropertiesReportTheOpenFlagWarningOnce()
    {
        PropertiesBindResult<FoldedLadderProperties> bound = Bind();

        PropertiesDiagnostic diagnostic = Assert.Single(bound.Diagnostics);
        Assert.Equal(PropertiesDiagnosticKind.MissingRequired, diagnostic.Kind);
        Assert.Equal(PropertiesDiagnosticSeverity.Warning, diagnostic.Severity);
    }

    [Fact]
    public void LatchUnfoldsTheLadderOnlyOnce()
    {
        FoldedLadderState state = new();

        Assert.False(state.TryOpen(flagValue: false, ladderIsOpen: false));
        Assert.False(state.HasOpened);

        Assert.True(state.TryOpen(flagValue: true, ladderIsOpen: false));
        Assert.True(state.HasOpened);

        // A second true flag must not call Use() again.
        Assert.False(state.TryOpen(flagValue: true, ladderIsOpen: false));
    }

    [Fact]
    public void LatchNeverTogglesAnOpenLadderClosed()
    {
        FoldedLadderState state = new();

        Assert.True(state.TryOpen(flagValue: true, ladderIsOpen: false));

        // The flag changing back must not close an unfolded ladder.
        Assert.False(state.TryOpen(flagValue: false, ladderIsOpen: true));

        // Use() toggles, so an already-open ladder is adopted instead of being used again.
        Assert.False(state.TryOpen(flagValue: true, ladderIsOpen: true));
        Assert.True(state.HasOpened);
    }

    [Fact]
    public void LadderAlreadyOpenBeforeTheLatchIsAdoptedNotToggled()
    {
        FoldedLadderState state = new();

        Assert.False(state.TryOpen(flagValue: false, ladderIsOpen: true));
        Assert.True(state.HasOpened);
        Assert.False(state.TryOpen(flagValue: true, ladderIsOpen: true));
    }

    [Fact]
    public void PersistentIdDerivesFromTheEditId()
    {
        Assert.Equal("LADDER-ladder-one", FoldedLadderState.PersistentId("ladder-one"));
        Assert.NotEqual(
            FoldedLadderState.PersistentId("ladder-one"),
            FoldedLadderState.PersistentId("ladder-two"));
    }

    private static PropertiesBindResult<FoldedLadderProperties> Bind(params string[] properties)
    {
        return FoldedLadderProperties.Bind(PropertiesParser.Parse(properties));
    }
}
