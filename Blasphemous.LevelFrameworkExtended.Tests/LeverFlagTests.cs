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
        Assert.Equal(SwitchFlagKind.OneShotLever, LeverFlagKindMap.For(typeId));
    }

    [Theory]
    [InlineData("trap-lever-up")]
    [InlineData("trap-lever-top-elevator")]
    [InlineData("trap-lever-bottom-elevator")]
    public void ElevatorVariantsNeverLowerTheirFlag(string typeId)
    {
        Assert.Equal(SwitchFlagKind.ElevatorLever, LeverFlagKindMap.For(typeId));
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
        Assert.Equal(SwitchFlagKind.MultipleActivationLever, LeverFlagKindMap.For(typeId));
    }
}
