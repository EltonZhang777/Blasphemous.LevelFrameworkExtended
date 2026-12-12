using Blasphemous.LevelFrameworkExtended.ObjectModifiers.Flags;
using Xunit;

namespace Blasphemous.LevelFrameworkExtended.SwitchPlacementIdentityTests;

/// <summary>
/// Covers the Unity-free half of ticket #150's per-placement persistence: the identity a placed
/// switch writes into its clone's <c>UniqueId</c>.
/// </summary>
public class SwitchPlacementIdentityTests
{
    [Fact]
    public void DeriveUsesThePlacementIdWithTheFixedPrefix()
    {
        Assert.Equal("LFE_SWITCH_test_levelobject_25", SwitchPlacementIdentity.Derive("test_levelobject_25"));
    }

    [Fact]
    public void DeriveIsStableAcrossCalls()
    {
        string? first = SwitchPlacementIdentity.Derive("glass-switch-mercy-dreams");
        string? second = SwitchPlacementIdentity.Derive("glass-switch-mercy-dreams");

        Assert.Equal(first, second);
        Assert.Equal(SwitchPlacementIdentity.Prefix + "glass-switch-mercy-dreams", first);
    }

    [Fact]
    public void DistinctPlacementIdsProduceDistinctIdentities()
    {
        string? first = SwitchPlacementIdentity.Derive("test_levelobject_24");
        string? second = SwitchPlacementIdentity.Derive("test_levelobject_25");

        Assert.NotNull(first);
        Assert.NotNull(second);
        Assert.NotEqual(first, second);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void MissingOrBlankPlacementIdHasNoIdentity(string? placementId)
    {
        Assert.Null(SwitchPlacementIdentity.Derive(placementId));
    }
}
