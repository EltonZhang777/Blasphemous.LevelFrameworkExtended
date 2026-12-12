using Blasphemous.LevelFrameworkExtended.ObjectModifiers;
using Xunit;

namespace Blasphemous.LevelFrameworkExtended.DonorIdentityTests;

/// <summary>
/// Covers the derived save identity a placed donor receives: it must come from the edit id and it
/// must differ between two placements, so a clone never shares the donor's own save record.
/// </summary>
public class DonorIdentityTests
{
    [Fact]
    public void UsesTheEditIdWhenPresent()
    {
        Assert.Equal("shrine-a", DonorIdentity.BaseId("shrine-a", "interactable-prieDieu"));
    }

    [Fact]
    public void FallsBackToTheTypeWhenTheEditIdIsMissing()
    {
        Assert.Equal("interactable-prieDieu", DonorIdentity.BaseId(null, "interactable-prieDieu"));
        Assert.Equal("interactable-prieDieu", DonorIdentity.BaseId(string.Empty, "interactable-prieDieu"));
    }

    [Fact]
    public void TwoPlacementsOfOneEditIdDoNotShareAnIdentity()
    {
        string first = DonorIdentity.ForPlacement("shrine-a", 0);
        string second = DonorIdentity.ForPlacement("shrine-a", 1);

        Assert.NotEqual(first, second);
    }

    [Fact]
    public void TwoEditIdsProduceTwoIdentities()
    {
        string first = DonorIdentity.ForPlacement(DonorIdentity.BaseId("shrine-a", "interactable-prieDieu"), 0);
        string second = DonorIdentity.ForPlacement(DonorIdentity.BaseId("shrine-b", "interactable-prieDieu"), 0);

        Assert.NotEqual(first, second);
        Assert.Contains("shrine-a", first);
        Assert.Contains("shrine-b", second);
    }
}
