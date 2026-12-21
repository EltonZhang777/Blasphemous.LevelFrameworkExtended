using Blasphemous.LevelFrameworkExtended.Components;
using System;
using Xunit;

namespace Blasphemous.LevelFrameworkExtended.FoldedLadderSubscriptionTests;

/// <summary>
/// Covers the Unity-free subscription lifecycle used by the folded-ladder behaviour, including
/// enable-before-initialize, repeated disable/enable transitions, disposal and the one-way latch.
/// </summary>
public class FoldedLadderSubscriptionTests
{
    [Fact]
    public void InitializingWhileActiveSubscribesOnce()
    {
        SubscriptionProbe probe = new();
        FoldedLadderSubscription subscription = Create(probe);

        subscription.Initialize(active: true);
        subscription.Initialize(active: true);

        Assert.True(subscription.IsSubscribed);
        Assert.Equal(1, probe.SubscribeCount);
        Assert.Equal(0, probe.UnsubscribeCount);
        Assert.Equal(1, probe.AttachedCount);
    }

    [Fact]
    public void EnableBeforeInitializeIsRemembered()
    {
        SubscriptionProbe probe = new();
        FoldedLadderSubscription subscription = Create(probe);

        subscription.SetActive(true);
        Assert.False(subscription.IsSubscribed);
        Assert.Equal(0, probe.SubscribeCount);

        subscription.Initialize(active: true);

        Assert.True(subscription.IsSubscribed);
        Assert.Equal(1, probe.SubscribeCount);
        Assert.Equal(0, probe.UnsubscribeCount);
    }

    [Fact]
    public void InitializingWhileInactiveWaitsForEnable()
    {
        SubscriptionProbe probe = new();
        FoldedLadderSubscription subscription = Create(probe);

        subscription.Initialize(active: false);
        Assert.False(subscription.IsSubscribed);
        Assert.Equal(0, probe.SubscribeCount);

        subscription.SetActive(true);
        subscription.SetActive(true);

        Assert.True(subscription.IsSubscribed);
        Assert.Equal(1, probe.SubscribeCount);
        Assert.Equal(0, probe.UnsubscribeCount);
    }

    [Fact]
    public void RepeatedDisableAndEnableTransitionsStayBalanced()
    {
        SubscriptionProbe probe = new();
        FoldedLadderSubscription subscription = Create(probe);
        subscription.Initialize(active: true);

        subscription.SetActive(false);
        subscription.SetActive(false);
        Assert.False(subscription.IsSubscribed);
        Assert.Equal(1, probe.SubscribeCount);
        Assert.Equal(1, probe.UnsubscribeCount);

        subscription.SetActive(true);
        subscription.SetActive(false);
        subscription.SetActive(true);

        Assert.True(subscription.IsSubscribed);
        Assert.Equal(3, probe.SubscribeCount);
        Assert.Equal(2, probe.UnsubscribeCount);
        Assert.Equal(1, probe.AttachedCount);
    }

    [Fact]
    public void DisposeDetachesAndIgnoresAllLaterLifecycleCalls()
    {
        SubscriptionProbe probe = new();
        FoldedLadderSubscription subscription = Create(probe);
        subscription.Initialize(active: true);

        subscription.Dispose();

        Assert.False(subscription.IsSubscribed);
        Assert.Equal(1, probe.UnsubscribeCount);
        Assert.Equal(0, probe.AttachedCount);

        subscription.Dispose();
        subscription.SetActive(true);
        subscription.Initialize(active: true);

        Assert.False(subscription.IsSubscribed);
        Assert.Equal(1, probe.SubscribeCount);
        Assert.Equal(1, probe.UnsubscribeCount);
        Assert.Equal(0, probe.AttachedCount);
    }

    [Fact]
    public void InactiveFlagChangeDoesNotLatchAndReenableOpensExactlyOnce()
    {
        SubscriptionProbe probe = new();
        FoldedLadderSubscription subscription = Create(probe);
        FoldedLadderState state = new();
        int uses = 0;
        Action<bool> raiseFlagChanged = flagValue =>
        {
            if (!subscription.IsSubscribed)
            {
                return;
            }

            if (state.TryOpen(flagValue, ladderIsOpen: false))
            {
                uses++;
            }
        };
        Action enableAndCheck = () =>
        {
            subscription.SetActive(true);
            if (subscription.IsSubscribed && state.TryOpen(flagValue: true, ladderIsOpen: false))
            {
                uses++;
            }
        };

        subscription.Initialize(active: false);
        raiseFlagChanged(true);

        Assert.False(state.HasOpened);
        Assert.Equal(0, uses);
        Assert.Equal(0, probe.SubscribeCount);

        enableAndCheck();
        Assert.True(state.HasOpened);
        Assert.Equal(1, uses);

        raiseFlagChanged(true);
        subscription.SetActive(false);
        raiseFlagChanged(false);
        enableAndCheck();

        Assert.Equal(1, uses);
        Assert.Equal(2, probe.SubscribeCount);
        Assert.Equal(1, probe.UnsubscribeCount);
        Assert.Equal(1, probe.AttachedCount);
    }

    [Fact]
    public void AnAlreadyOpenLadderIsAdoptedOnEnableWithoutUsingIt()
    {
        SubscriptionProbe probe = new();
        FoldedLadderSubscription subscription = Create(probe);
        FoldedLadderState state = new();
        int uses = 0;

        subscription.Initialize(active: false);
        subscription.SetActive(true);

        // Use() toggles, so adopting an open ladder must not count as an opening action.
        bool shouldUse = subscription.IsSubscribed
            && state.TryOpen(flagValue: true, ladderIsOpen: true);
        if (shouldUse)
        {
            uses++;
        }

        subscription.SetActive(false);
        subscription.SetActive(true);
        if (subscription.IsSubscribed && state.TryOpen(flagValue: true, ladderIsOpen: true))
        {
            uses++;
        }

        Assert.False(shouldUse);
        Assert.True(state.HasOpened);
        Assert.Equal(0, uses);
    }

    [Fact]
    public void ReactivationWhileTheFlagIsStillFalseCanOpenOnALaterTrueFlag()
    {
        SubscriptionProbe probe = new();
        FoldedLadderSubscription subscription = Create(probe);
        FoldedLadderState state = new();
        int uses = 0;
        Action<bool> raiseFlagChanged = flagValue =>
        {
            if (subscription.IsSubscribed && state.TryOpen(flagValue, ladderIsOpen: false))
            {
                uses++;
            }
        };

        subscription.Initialize(active: false);
        subscription.SetActive(true);
        raiseFlagChanged(false);

        Assert.False(state.HasOpened);
        Assert.Equal(0, uses);
        Assert.True(subscription.IsSubscribed);

        raiseFlagChanged(true);

        Assert.True(state.HasOpened);
        Assert.Equal(1, uses);
        Assert.Equal(1, probe.SubscribeCount);
        Assert.Equal(0, probe.UnsubscribeCount);
    }

    private static FoldedLadderSubscription Create(SubscriptionProbe probe)
    {
        return new FoldedLadderSubscription(probe.Subscribe, probe.Unsubscribe);
    }

    private sealed class SubscriptionProbe
    {
        internal int SubscribeCount { get; private set; }

        internal int UnsubscribeCount { get; private set; }

        internal int AttachedCount => SubscribeCount - UnsubscribeCount;

        internal void Subscribe()
        {
            SubscribeCount++;
        }

        internal void Unsubscribe()
        {
            UnsubscribeCount++;
        }
    }
}
