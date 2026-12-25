using Blasphemous.LevelFrameworkExtended.ObjectModifiers.Flags;
using System;
using Xunit;

namespace Blasphemous.LevelFrameworkExtended.SwitchFlagPolicyTests;

/// <summary>
/// Covers the Unity-free decision seam of ticket #147: which flag value a state transition writes
/// for each switch family, and the load-time repair that may only raise a flag.
/// </summary>
public class SwitchFlagPolicyTests
{
    [Theory]
    [InlineData(SwitchFlagKind.OneShotLever, false, true, SwitchFlagWrite.True)]
    [InlineData(SwitchFlagKind.OneShotLever, true, false, SwitchFlagWrite.None)]
    [InlineData(SwitchFlagKind.OneShotLever, true, true, SwitchFlagWrite.None)]
    [InlineData(SwitchFlagKind.OneShotLever, false, false, SwitchFlagWrite.None)]
    [InlineData(SwitchFlagKind.ElevatorLever, false, true, SwitchFlagWrite.True)]
    [InlineData(SwitchFlagKind.ElevatorLever, true, false, SwitchFlagWrite.None)]
    [InlineData(SwitchFlagKind.ElevatorLever, true, true, SwitchFlagWrite.None)]
    [InlineData(SwitchFlagKind.ElevatorLever, false, false, SwitchFlagWrite.None)]
    [InlineData(SwitchFlagKind.OneShotGlassCover, false, true, SwitchFlagWrite.True)]
    [InlineData(SwitchFlagKind.OneShotGlassCover, true, false, SwitchFlagWrite.None)]
    [InlineData(SwitchFlagKind.OneShotGlassCover, true, true, SwitchFlagWrite.None)]
    [InlineData(SwitchFlagKind.OneShotGlassCover, false, false, SwitchFlagWrite.None)]
    public void FamiliesThatNeverLowerWriteTrueOnlyOnConsumption(
        SwitchFlagKind kind,
        bool wasConsumed,
        bool isConsumed,
        SwitchFlagWrite expected)
    {
        SwitchFlagPolicy policy = new("MY_FLAG");

        SwitchFlagDecision decision = policy.Decide(
            kind,
            new SwitchFlagTransition(wasConsumed, isConsumed));

        Assert.Equal(expected, decision.Write);
        Assert.Equal(expected == SwitchFlagWrite.True, decision.ShouldWrite);
        Assert.Equal(expected == SwitchFlagWrite.True, decision.Value);
    }

    [Theory]
    [InlineData(false, true, SwitchFlagWrite.True)]
    [InlineData(true, false, SwitchFlagWrite.False)]
    [InlineData(true, true, SwitchFlagWrite.None)]
    [InlineData(false, false, SwitchFlagWrite.None)]
    public void MultipleActivationLeverWritesBothValues(
        bool wasConsumed,
        bool isConsumed,
        SwitchFlagWrite expected)
    {
        SwitchFlagPolicy policy = new("MY_FLAG");

        SwitchFlagDecision decision = policy.Decide(
            SwitchFlagKind.MultipleActivationLever,
            new SwitchFlagTransition(wasConsumed, isConsumed));

        Assert.Equal(expected, decision.Write);
        Assert.Equal(expected != SwitchFlagWrite.None, decision.ShouldWrite);
        Assert.Equal(expected == SwitchFlagWrite.True, decision.Value);
    }

    [Fact]
    public void NoDeclaredFlagWritesNothingForEveryFamilyAndTransition()
    {
        SwitchFlagPolicy policy = new((string?)null);
        SwitchFlagTransition[] transitions =
        {
            new(false, true),
            new(true, false),
            new(true, true),
            new(false, false)
        };

        foreach (SwitchFlagKind kind in Enum.GetValues(typeof(SwitchFlagKind)))
        {
            foreach (SwitchFlagTransition transition in transitions)
            {
                Assert.Equal(SwitchFlagWrite.None, policy.Decide(kind, transition).Write);
            }
        }
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void EmptyOrWhitespaceFlagIdCannotWrite(string flagId)
    {
        SwitchFlagPolicy policy = new(flagId);

        Assert.Null(policy.FlagId);
        Assert.False(policy.CanWrite);
        Assert.Equal(
            SwitchFlagWrite.None,
            policy.Decide(SwitchFlagKind.OneShotLever, new SwitchFlagTransition(false, true)).Write);
        Assert.Equal(SwitchFlagWrite.None, policy.DecideLoadRepair(true, false).Write);
    }

    [Fact]
    public void PolicyUsesTheNormalisedSpellingFromTheBinding()
    {
        SwitchFlagBindResult binding = SwitchFlagBinding.Bind(new[] { "flag_changed_on_trigger = my flag" });
        SwitchFlagPolicy policy = new(binding);

        Assert.Equal("MY_FLAG", policy.FlagId);
        Assert.Single(binding.Diagnostics);
    }

    [Theory]
    [InlineData(true, false, SwitchFlagWrite.True)]
    [InlineData(true, true, SwitchFlagWrite.None)]
    [InlineData(false, false, SwitchFlagWrite.None)]
    [InlineData(false, true, SwitchFlagWrite.None)]
    public void LoadRepairOnlyRaisesTheFlagOfAnAlreadyUsedReceiver(
        bool receiverAlreadyUsed,
        bool flagCurrentlyTrue,
        SwitchFlagWrite expected)
    {
        SwitchFlagPolicy policy = new("MY_FLAG");

        SwitchFlagDecision decision = policy.DecideLoadRepair(receiverAlreadyUsed, flagCurrentlyTrue);

        Assert.Equal(expected, decision.Write);
        Assert.Equal(expected == SwitchFlagWrite.True, decision.ShouldWrite);
        Assert.Equal(expected == SwitchFlagWrite.True, decision.Value);
    }

    [Fact]
    public void LoadRepairWithoutADeclaredFlagWritesNothing()
    {
        SwitchFlagPolicy policy = new((string?)null);

        SwitchFlagDecision decision = policy.DecideLoadRepair(true, false);

        Assert.Equal(SwitchFlagWrite.None, decision.Write);
    }
}
