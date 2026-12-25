using Blasphemous.LevelFrameworkExtended.ObjectModifiers.Flags;
using Blasphemous.LevelFrameworkExtended.ObjectModifiers.Levers;
using Xunit;

namespace Blasphemous.LevelFrameworkExtended.LeverFlagTests;

/// <summary>
/// Covers the Unity-free half of ticket #151: the mapping from a lever type id to the flag
/// family its transitions are judged by. The Harmony adapter and the in-game transition need a
/// runtime pass and are not exercised here.
/// </summary>
public class LeverFlagKindMapTests
{
    [Theory]
    [InlineData("trap-lever")]
    [InlineData("trap-switch-convent-golden")]
    public void OneShotVariantsNeverLowerTheirFlag(string typeId)
    {
        Assert.True(LeverFlagKindMap.TryFor(typeId, out SwitchFlagKind kind));
        Assert.Equal(SwitchFlagKind.OneShotLever, kind);
    }

    [Theory]
    [InlineData("trap-lever-up")]
    [InlineData("trap-lever-top-elevator")]
    [InlineData("trap-lever-bottom-elevator")]
    public void ElevatorVariantsNeverLowerTheirFlag(string typeId)
    {
        Assert.True(LeverFlagKindMap.TryFor(typeId, out SwitchFlagKind kind));
        Assert.Equal(SwitchFlagKind.ElevatorLever, kind);
    }

    [Theory]
    [InlineData("trap-switch-convent-golden-multiple")]
    [InlineData("trap-lever-multiple")]
    [InlineData("trap-lever-top")]
    [InlineData("trap-lever-top-2")]
    [InlineData("trap-lever-bottom")]
    [InlineData("trap-lever-down")]
    public void MultipleActivationVariantsMayLowerTheirFlagAgain(string typeId)
    {
        Assert.True(LeverFlagKindMap.TryFor(typeId, out SwitchFlagKind kind));
        Assert.Equal(SwitchFlagKind.MultipleActivationLever, kind);
    }

    [Fact]
    public void AnUnknownVariantHasNoFamilyAndThereforeCannotProduceAWriter()
    {
        Assert.False(LeverFlagKindMap.TryFor("trap-lever-undocumented", out SwitchFlagKind kind));
        Assert.Equal(default, kind);

        // A usable flag and a placement identity are not enough: without a family the placement
        // must not receive a writer, so it cannot write either value.
        Assert.False(LeverModifier.ShouldAttachWriter(
            "MY_FLAG",
            null,
            "LFE_SWITCH_trap-lever-undocumented_door_0.000_0.000_0.000",
            hasUniqueId: true));

        // The same inputs with the documented family do attach one, so the check above is not
        // simply always false.
        Assert.True(LeverModifier.ShouldAttachWriter(
            "MY_FLAG",
            SwitchFlagKind.OneShotLever,
            "LFE_SWITCH_trap-lever_door_0.000_0.000_0.000",
            hasUniqueId: true));
    }
}
