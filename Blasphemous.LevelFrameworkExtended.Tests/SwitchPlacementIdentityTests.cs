using Blasphemous.LevelFrameworkExtended.ObjectModifiers.Flags;
using Xunit;

namespace Blasphemous.LevelFrameworkExtended.SwitchPlacementIdentityTests;

/// <summary>
/// Covers the Unity-free half of tickets #150 and #151: the identity a placed switch or lever
/// writes into its clone's <c>UniqueId</c>.
/// </summary>
public class SwitchPlacementIdentityTests
{
    [Fact]
    public void DeriveIncludesTheTypeIdAndThePosition()
    {
        Assert.Equal(
            "LFE_SWITCH_trap-glassSwitchBulb_test_levelobject_25_-100.000_19.000_0.000",
            SwitchPlacementIdentity.Derive("trap-glassSwitchBulb", "test_levelobject_25", -100f, 19f, 0f));
    }

    [Fact]
    public void DeriveIsStableAcrossCalls()
    {
        string? first = SwitchPlacementIdentity.Derive("trap-lever", "glass-switch-mercy-dreams", 1.5f, 2f, 3f);
        string? second = SwitchPlacementIdentity.Derive("trap-lever", "glass-switch-mercy-dreams", 1.5f, 2f, 3f);

        Assert.Equal(first, second);
    }

    [Fact]
    public void DistinctPlacementIdsAtTheSamePositionProduceDistinctIdentities()
    {
        string? first = SwitchPlacementIdentity.Derive("trap-lever", "test_levelobject_24", 5f, 6f, 0f);
        string? second = SwitchPlacementIdentity.Derive("trap-lever", "test_levelobject_25", 5f, 6f, 0f);

        Assert.NotNull(first);
        Assert.NotNull(second);
        Assert.NotEqual(first, second);
    }

    // This is the case the first review round reported: a level edit may repeat an id, and the
    // repository's own edits do, so the id alone cannot keep two placements apart.
    [Fact]
    public void TheSamePlacementIdAtDifferentPositionsProducesDistinctIdentities()
    {
        string? first = SwitchPlacementIdentity.Derive("trap-lever", "spike_001", 10f, 20f, 0f);
        string? second = SwitchPlacementIdentity.Derive("trap-lever", "spike_001", 10f, 21f, 0f);

        Assert.NotNull(first);
        Assert.NotNull(second);
        Assert.NotEqual(first, second);
    }

    [Fact]
    public void DifferentTypesAtTheSamePositionProduceDistinctIdentities()
    {
        string? first = SwitchPlacementIdentity.Derive("trap-lever", "shared", 0f, 0f, 0f);
        string? second = SwitchPlacementIdentity.Derive("trap-glassSwitchBulb", "shared", 0f, 0f, 0f);

        Assert.NotEqual(first, second);
    }

    [Fact]
    public void FloatNoiseBelowTheDocumentedPrecisionDoesNotSplitAnIdentity()
    {
        string? first = SwitchPlacementIdentity.Derive("trap-lever", "noise", 1.0001f, 2f, 3f);
        string? second = SwitchPlacementIdentity.Derive("trap-lever", "noise", 1.0004f, 2f, 3f);

        Assert.Equal(first, second);
    }

    [Fact]
    public void NegativeZeroFormatsLikeZero()
    {
        string? zero = SwitchPlacementIdentity.Derive("trap-lever", "origin", 0f, 0f, 0f);
        string? negativeZero = SwitchPlacementIdentity.Derive("trap-lever", "origin", -0.0001f, 0f, 0f);

        Assert.Equal(zero, negativeZero);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void MissingOrBlankPlacementIdHasNoIdentity(string? placementId)
    {
        Assert.Null(SwitchPlacementIdentity.Derive("trap-lever", placementId, 1f, 2f, 3f));
    }
}
