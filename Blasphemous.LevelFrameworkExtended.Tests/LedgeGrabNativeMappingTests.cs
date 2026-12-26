#nullable enable
using Blasphemous.LevelFrameworkExtended.ObjectModifiers.LedgeGrab;
using Gameplay.GameControllers.Environment;
using System;
using Xunit;

namespace Blasphemous.LevelFrameworkExtended.LedgeGrabNativeMappingTests;

/// <summary>
/// Offline checks of the pure native-side mapping and naming rules used by the Unity adapter.
/// They do not create GameObjects or execute Unity lifecycle methods.
/// </summary>
public class LedgeGrabNativeMappingTests
{
    [Fact]
    public void PlannedSidesMapToTheirMatchingNativeCliffLedeSides()
    {
        Assert.Equal(CliffLede.CliffLedeSide.Left, UnityLedgeGrabResources.MapNativeSide(LedgeGrabSide.Left));
        Assert.Equal(CliffLede.CliffLedeSide.Right, UnityLedgeGrabResources.MapNativeSide(LedgeGrabSide.Right));
        Assert.Equal(0, (int)UnityLedgeGrabResources.MapNativeSide(LedgeGrabSide.Left));
        Assert.Equal(1, (int)UnityLedgeGrabResources.MapNativeSide(LedgeGrabSide.Right));
        Assert.NotEqual(
            UnityLedgeGrabResources.MapNativeSide(LedgeGrabSide.Left),
            UnityLedgeGrabResources.MapNativeSide(LedgeGrabSide.Right));
    }

    [Fact]
    public void UndefinedPlannedSideHasNoNativeMapping()
    {
        Assert.Throws<NotSupportedException>(() => UnityLedgeGrabResources.MapNativeSide((LedgeGrabSide)999));
        Assert.Throws<NotSupportedException>(() => UnityLedgeGrabResources.MapNativeSide((LedgeGrabSide)(-1)));
    }

    [Fact]
    public void LeftAndRightSidesGetDistinctRootAndAnchorNames()
    {
        string leftRoot = UnityLedgeGrabResources.SideRootName("platform-solid-santos", LedgeGrabSide.Left);
        string rightRoot = UnityLedgeGrabResources.SideRootName("platform-solid-santos", LedgeGrabSide.Right);

        Assert.Equal("platform-solid-santos_LedgeGrab_Left", leftRoot);
        Assert.Equal("platform-solid-santos_LedgeGrab_Right", rightRoot);
        Assert.NotEqual(leftRoot, rightRoot);
        string leftAnchor = UnityLedgeGrabResources.RootTargetName(leftRoot);
        string rightAnchor = UnityLedgeGrabResources.RootTargetName(rightRoot);
        Assert.Equal("platform-solid-santos_LedgeGrab_Left_RootTarget", leftAnchor);
        Assert.Equal("platform-solid-santos_LedgeGrab_Right_RootTarget", rightAnchor);
        Assert.NotEqual(leftAnchor, rightAnchor);
        Assert.DoesNotContain("/", leftRoot, StringComparison.Ordinal);
        Assert.DoesNotContain("/", rightRoot, StringComparison.Ordinal);
        Assert.DoesNotContain("/", leftAnchor, StringComparison.Ordinal);
        Assert.DoesNotContain("/", rightAnchor, StringComparison.Ordinal);
    }

    [Fact]
    public void UnknownSideHasNoRootNameAndAnchorNameMustBeSupplied()
    {
        Assert.Throws<NotSupportedException>(
            () => UnityLedgeGrabResources.SideRootName("platform-solid-santos", (LedgeGrabSide)999));
        Assert.Throws<ArgumentNullException>(() => UnityLedgeGrabResources.SideRootName(null!, LedgeGrabSide.Left));
        Assert.Throws<ArgumentNullException>(() => UnityLedgeGrabResources.RootTargetName(null!));
    }

    [Fact]
    public void ExplicitAnchorPlanMapsVerbatimToTheNativeRootTargetLocalPosition()
    {
        LedgeGrabSidePlan left = LedgeGrabSidePlan.Create(
            LedgeGrabSide.Left,
            2f,
            4f,
            1f,
            -2f,
            -7.5f,
            12.25f);
        LedgeGrabSidePlan right = LedgeGrabSidePlan.Create(
            LedgeGrabSide.Right,
            3f,
            2f,
            -1f,
            1.5f,
            0f,
            -4.75f);

        var leftPosition = UnityLedgeGrabResources.RootTargetLocalPosition(left);
        var rightPosition = UnityLedgeGrabResources.RootTargetLocalPosition(right);

        Assert.Equal(-7.5f, leftPosition.x);
        Assert.Equal(12.25f, leftPosition.y);
        Assert.Equal(0f, leftPosition.z);
        Assert.Equal(0f, rightPosition.x);
        Assert.Equal(-4.75f, rightPosition.y);
        Assert.Equal(0f, rightPosition.z);
        Assert.NotEqual(leftPosition.x, left.OffsetX + 0.15625f * left.SizeX);
        Assert.NotEqual(rightPosition.y, right.OffsetY - 1.59375f * right.SizeY);
    }

    [Fact]
    public void PartlyExplicitAnchorPlanMapsFinalAndAutomaticallyDerivedAxesTogether()
    {
        LedgeGrabSidePlan left = LedgeGrabSidePlan.Create(
            LedgeGrabSide.Left,
            2f,
            4f,
            1f,
            -2f,
            null,
            0f);
        LedgeGrabSidePlan right = LedgeGrabSidePlan.Create(
            LedgeGrabSide.Right,
            4f,
            3f,
            1f,
            -2f,
            6.5f,
            null);

        var leftPosition = UnityLedgeGrabResources.RootTargetLocalPosition(left);
        var rightPosition = UnityLedgeGrabResources.RootTargetLocalPosition(right);

        Assert.Equal(1.3125f, leftPosition.x);
        Assert.Equal(0f, leftPosition.y);
        Assert.Equal(0f, leftPosition.z);
        Assert.Equal(6.5f, rightPosition.x);
        Assert.Equal(-2f - 1.59375f * 3f, rightPosition.y);
        Assert.Equal(0f, rightPosition.z);
    }

    [Fact]
    public void NativeRootTargetLocalPositionRequiresASidePlan()
    {
        Assert.Throws<ArgumentNullException>(
            () => UnityLedgeGrabResources.RootTargetLocalPosition(null!));
    }
}
