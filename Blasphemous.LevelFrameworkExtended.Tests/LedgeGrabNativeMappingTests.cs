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
    private static UnityEngine.Vector3 Vec(float x, float y)
    {
        return new UnityEngine.Vector3
        {
            x = x,
            y = y,
            z = 0f,
        };
    }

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
    public void ExplicitAnchorPlanIsTranslatedFromPlatformRootToSideRootCoordinates()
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

        var leftOrigin = Vec(3f, 0.5125f);
        var rightOrigin = Vec(-3f, 0.5125f);
        var leftPosition = UnityLedgeGrabResources.RootTargetLocalPosition(left, leftOrigin);
        var rightPosition = UnityLedgeGrabResources.RootTargetLocalPosition(right, rightOrigin);

        Assert.Equal(-10.5f, leftPosition.x);
        Assert.Equal(11.7375f, leftPosition.y);
        Assert.Equal(0f, leftPosition.z);
        Assert.Equal(3f, rightPosition.x);
        Assert.Equal(-5.2625f, rightPosition.y);
        Assert.Equal(0f, rightPosition.z);
        Assert.Equal(-7.5f, leftOrigin.x + leftPosition.x);
        Assert.Equal(12.25f, leftOrigin.y + leftPosition.y);
        Assert.Equal(0f, rightOrigin.x + rightPosition.x);
        Assert.Equal(-4.75f, rightOrigin.y + rightPosition.y);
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

        var leftOrigin = Vec(3f, 0.5125f);
        var rightOrigin = Vec(-3f, 0.5125f);
        var leftPosition = UnityLedgeGrabResources.RootTargetLocalPosition(left, leftOrigin);
        var rightPosition = UnityLedgeGrabResources.RootTargetLocalPosition(right, rightOrigin);

        Assert.Equal(1.3125f, leftPosition.x);
        Assert.Equal(-0.5125f, leftPosition.y);
        Assert.Equal(0f, leftPosition.z);
        Assert.Equal(9.5f, rightPosition.x);
        Assert.Equal(-2f - 1.59375f * 3f, rightPosition.y);
        Assert.Equal(0f, rightPosition.z);
    }

    private static UnityEngine.Vector3[] AxisAlignedTopCorners(float halfWidth, float topY, float bottomY)
    {
        return new[]
        {
            Vec(-halfWidth, topY),
            Vec(halfWidth, bottomY),
            Vec(halfWidth, topY),
            Vec(-halfWidth, bottomY),
        };
    }

    private static UnityEngine.Vector3[] RotatedCorners(
        float width,
        float height,
        float offsetX,
        float offsetY,
        float degrees)
    {
        double radians = degrees * Math.PI / 180.0;
        float cosine = (float)Math.Cos(radians);
        float sine = (float)Math.Sin(radians);
        float halfWidth = width * 0.5f;
        float halfHeight = height * 0.5f;
        var corners = new UnityEngine.Vector3[4];
        int index = 0;
        for (int xSign = -1; xSign <= 1; xSign += 2)
        {
            for (int ySign = -1; ySign <= 1; ySign += 2)
            {
                float localX = xSign * halfWidth + offsetX;
                float localY = ySign * halfHeight + offsetY;
                float rotatedX = localX * cosine - localY * sine;
                float rotatedY = localX * sine + localY * cosine;
                corners[index++] = Vec(rotatedX, rotatedY);
            }
        }
        return corners;
    }

    private static UnityEngine.Vector3[] RotateCorners(float[] coordinates, float offsetX, float offsetY, float degrees)
    {
        double radians = degrees * Math.PI / 180.0;
        float cosine = (float)Math.Cos(radians);
        float sine = (float)Math.Sin(radians);
        var corners = new UnityEngine.Vector3[coordinates.Length / 2];
        for (int index = 0; index < corners.Length; index++)
        {
            float x = coordinates[index * 2] + offsetX;
            float y = coordinates[index * 2 + 1] + offsetY;
            corners[index] = Vec(x * cosine - y * sine, x * sine + y * cosine);
        }
        return corners;
    }

    [Fact]
    public void ActualSolidCornersSelectTopVertexOnEachLateralBoundary()
    {
        UnityEngine.Vector3[] corners = AxisAlignedTopCorners(3f, 0.5125f, -1.1125f);

        UnityEngine.Vector3 leftSelected = UnityLedgeGrabResources.SelectSideOrigin(corners, LedgeGrabSide.Left);
        UnityEngine.Vector3 rightSelected = UnityLedgeGrabResources.SelectSideOrigin(corners, LedgeGrabSide.Right);
        Assert.Equal(3f, leftSelected.x);
        Assert.Equal(0.5125f, leftSelected.y);
        Assert.Equal(0f, leftSelected.z);
        Assert.Equal(-3f, rightSelected.x);
        Assert.Equal(0.5125f, rightSelected.y);
        Assert.Equal(0f, rightSelected.z);
        Assert.Throws<NotSupportedException>(
            () => UnityLedgeGrabResources.SelectSideOrigin(corners, (LedgeGrabSide)999));
    }

    [Fact]
    public void RotatedSolidUsesActualVerticesRatherThanCombinedAxisAlignedBoundsExtrema()
    {
        // Same local box shape as ColliderModifier's rotated child for the registered slope platform:
        // size (2.5,0.5), offset (0,0.22), z=-28 degrees. Corners are ordered (-x,-y), (-x,+y),
        // (+x,-y), (+x,+y). Offset and vertex are rotated together, as TransformPoint does for the
        // collider's local geometry. This computes the solid's own vertices without calling Unity,
        // then exercises the production vertex-selection rule.
        UnityEngine.Vector3[] corners = RotatedCorners(2.5f, 0.5f, 0f, 0.22f, -28f);
        UnityEngine.Vector3 rightmost = corners[3];
        UnityEngine.Vector3 leftmost = corners[0];
        Assert.True(rightmost.x > leftmost.x + 2f, "The fixture must span both lateral boundaries.");
        Assert.True(rightmost.y < 0f && leftmost.y > 0f, "The tilted lateral vertices must have distinct y values.");
        Assert.InRange(rightmost.x, 1.324f, 1.325f);
        Assert.InRange(rightmost.y, -0.172f, -0.171f);
        Assert.InRange(leftmost.x, -1.118f, -1.117f);
        Assert.InRange(leftmost.y, 0.560f, 0.561f);

        UnityEngine.Vector3 leftSelected = UnityLedgeGrabResources.SelectSideOrigin(corners, LedgeGrabSide.Left);
        UnityEngine.Vector3 rightSelected = UnityLedgeGrabResources.SelectSideOrigin(corners, LedgeGrabSide.Right);

        Assert.Equal(rightmost.x, leftSelected.x);
        Assert.Equal(rightmost.y, leftSelected.y);
        Assert.Equal(0f, leftSelected.z);
        Assert.Equal(leftmost.x, rightSelected.x);
        Assert.Equal(leftmost.y, rightSelected.y);
        Assert.Equal(0f, rightSelected.z);
        Assert.NotEqual(rightmost.y, leftmost.y);
        Assert.NotEqual(leftSelected.y, rightSelected.y);
    }

    [Fact]
    public void RotatedSilhouetteUsesTheExtremalVertexWhenItsNeighbourHasHigherY()
    {
        // A steep -60 degree box puts its rightmost and leftmost vertices on opposite ends of the
        // tilted silhouette. The lateral origin must follow those vertices, not max.y from another
        // corner or the rectangle formed by the world-AABB extrema.
        UnityEngine.Vector3[] corners = RotateCorners(
            new[] { -1f, -0.25f, -1f, 0.25f, 1f, -0.25f, 1f, 0.25f },
            0.1f,
            -0.2f,
            -60f);
        UnityEngine.Vector3 rightmost = corners[3];
        UnityEngine.Vector3 leftmost = corners[0];
        Assert.Equal(4, corners.Length);

        UnityEngine.Vector3 leftSelected = UnityLedgeGrabResources.SelectSideOrigin(corners, LedgeGrabSide.Left);
        UnityEngine.Vector3 rightSelected = UnityLedgeGrabResources.SelectSideOrigin(corners, LedgeGrabSide.Right);
        Assert.Equal(rightmost.x, leftSelected.x);
        Assert.Equal(rightmost.y, leftSelected.y);
        Assert.Equal(leftmost.x, rightSelected.x);
        Assert.Equal(leftmost.y, rightSelected.y);
        Assert.True(leftSelected.y < rightSelected.y);
    }

    [Fact]
    public void DefaultAutomaticAnchorsStayRelativeToBothTopCornerSideRoots()
    {
        var rightOrigin = Vec(3f, 0.5125f);
        var leftOrigin = Vec(-3f, 0.5125f);

        var leftPosition = UnityLedgeGrabResources.RootTargetLocalPosition(
            LedgeGrabSidePlan.CreateDefaultLeft(),
            rightOrigin);
        var rightPosition = UnityLedgeGrabResources.RootTargetLocalPosition(
            LedgeGrabSidePlan.CreateDefaultRight(),
            leftOrigin);

        Assert.Equal(0.15625f, leftPosition.x);
        Assert.Equal(-2.09375f, leftPosition.y);
        Assert.Equal(0f, leftPosition.z);
        Assert.Equal(-0.15625f, rightPosition.x);
        Assert.Equal(-2.09375f, rightPosition.y);
        Assert.Equal(0f, rightPosition.z);
        Assert.Equal(3.15625f, rightOrigin.x + leftPosition.x);
        Assert.Equal(-1.58125f, rightOrigin.y + leftPosition.y);
        Assert.Equal(-3.15625f, leftOrigin.x + rightPosition.x);
        Assert.Equal(-1.58125f, leftOrigin.y + rightPosition.y);
    }

    [Fact]
    public void NativeRootTargetMappingRejectsAnIncompleteSideOrigin()
    {
        LedgeGrabSidePlan side = LedgeGrabSidePlan.CreateDefaultLeft();

        Assert.Throws<InvalidOperationException>(
            () => UnityLedgeGrabResources.RootTargetLocalPosition(
                side,
                Vec(float.NaN, 0f)));
        Assert.Throws<InvalidOperationException>(
            () => UnityLedgeGrabResources.SelectSideOrigin(
                new[] { Vec(float.PositiveInfinity, 0f), Vec(-3f, 0f), Vec(3f, -1f) },
                LedgeGrabSide.Left));
        Assert.Throws<InvalidOperationException>(
            () => UnityLedgeGrabResources.SelectSideOrigin(
                new[] { Vec(-3f, 0f), Vec(float.NaN, 0f), Vec(3f, -1f) },
                LedgeGrabSide.Right));
        Assert.Throws<ArgumentNullException>(
            () => UnityLedgeGrabResources.SelectSideOrigin(null!, LedgeGrabSide.Left));
        Assert.Throws<ArgumentException>(
            () => UnityLedgeGrabResources.SelectSideOrigin(new UnityEngine.Vector3[0], LedgeGrabSide.Left));

        LedgeGrabSidePlan farExplicit = LedgeGrabSidePlan.Create(
            LedgeGrabSide.Left,
            1f,
            1f,
            0f,
            -0.5f,
            float.MaxValue,
            0f);
        Assert.Throws<InvalidOperationException>(
            () => UnityLedgeGrabResources.RootTargetLocalPosition(
                farExplicit,
                Vec(-float.MaxValue, 0f)));
    }

    [Fact]
    public void NativeRootTargetLocalPositionRequiresASidePlan()
    {
        Assert.Throws<ArgumentNullException>(
            () => UnityLedgeGrabResources.RootTargetLocalPosition(null!, Vec(0f, 0f)));
    }
}
