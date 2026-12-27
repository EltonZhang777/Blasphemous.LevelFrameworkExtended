#nullable enable
using System;
using System.Collections.Generic;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers.LedgeGrab;

/// <summary>Native grab sides that can receive their own independent side resources.</summary>
internal enum LedgeGrabSide
{
    /// <summary>The platform's left side, represented by <c>CliffLede.CliffLedeSide.Left</c>.</summary>
    Left,

    /// <summary>The platform's right side, represented by <c>CliffLede.CliffLedeSide.Right</c>.</summary>
    Right,
}

/// <summary>
/// Immutable geometry and anchor recipe for one native grab side. An explicit anchor axis is a
/// final platform-root local coordinate. An automatic axis is relative to the native side root,
/// whose position depends on the configured solid. The native anchor's z coordinate is always zero.
/// </summary>
internal sealed class LedgeGrabSidePlan
{
    private const float DefaultSizeX = 1f;
    private const float DefaultSizeY = 1f;
    private const float DefaultOffsetX = 0f;
    private const float DefaultOffsetY = -0.5f;
    private const float AnchorXFactor = 0.15625f;
    private const float AnchorYFactor = -1.59375f;

    private LedgeGrabSidePlan(
        LedgeGrabSide side,
        float sizeX,
        float sizeY,
        float offsetX,
        float offsetY,
        float anchorX,
        float anchorY,
        bool anchorXIsExplicit,
        bool anchorYIsExplicit)
    {
        Side = side;
        SizeX = sizeX;
        SizeY = sizeY;
        OffsetX = offsetX;
        OffsetY = offsetY;
        AnchorX = anchorX;
        AnchorY = anchorY;
        AnchorXIsExplicit = anchorXIsExplicit;
        AnchorYIsExplicit = anchorYIsExplicit;
    }

    internal LedgeGrabSide Side { get; }
    internal float SizeX { get; }
    internal float SizeY { get; }
    internal float OffsetX { get; }
    internal float OffsetY { get; }
    internal float AnchorX { get; }
    internal float AnchorY { get; }
    internal bool AnchorXIsExplicit { get; }
    internal bool AnchorYIsExplicit { get; }

    /// <summary>
    /// Builds one side only when both planned anchors are finite Unity floats. A supplied explicit
    /// anchor is the final platform-root local coordinate for that axis and is kept unchanged; the
    /// installer subtracts the resolved side origin. Each omitted axis uses the approved float
    /// arithmetic relative to that origin whenever it produces a finite result. If a float
    /// intermediate overflows, the same formula is evaluated with double intermediates so a
    /// cancelling offset may still produce a finite, correctly rounded anchor. An automatic anchor
    /// that rounds to infinity is reported as out of range instead of being installed.
    /// </summary>
    internal static bool TryCreate(
        LedgeGrabSide side,
        float? sizeX,
        float? sizeY,
        float? offsetX,
        float? offsetY,
        out LedgeGrabSidePlan? plan,
        out bool anchorXOutOfRange,
        out bool anchorYOutOfRange)
    {
        return TryCreate(
            side,
            sizeX,
            sizeY,
            offsetX,
            offsetY,
            null,
            null,
            out plan,
            out anchorXOutOfRange,
            out anchorYOutOfRange);
    }

    internal static bool TryCreate(
        LedgeGrabSide side,
        float? sizeX,
        float? sizeY,
        float? offsetX,
        float? offsetY,
        float? explicitAnchorX,
        float? explicitAnchorY,
        out LedgeGrabSidePlan? plan,
        out bool anchorXOutOfRange,
        out bool anchorYOutOfRange)
    {
        float resolvedSizeX = sizeX ?? DefaultSizeX;
        float resolvedSizeY = sizeY ?? DefaultSizeY;
        float resolvedOffsetX = offsetX ?? DefaultOffsetX;
        float resolvedOffsetY = offsetY ?? DefaultOffsetY;
        float direction;
        switch (side)
        {
            case LedgeGrabSide.Left:
                direction = 1f;
                break;
            case LedgeGrabSide.Right:
                direction = -1f;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(side), side, "Unsupported ledge-grab side.");
        }

        float anchorX;
        if (explicitAnchorX.HasValue)
        {
            anchorX = explicitAnchorX.Value;
            anchorXOutOfRange = float.IsNaN(anchorX) || float.IsInfinity(anchorX);
        }
        else
        {
            float floatAnchorX = resolvedOffsetX + direction * AnchorXFactor * resolvedSizeX;
            double accurateAnchorX =
                (double)resolvedOffsetX + (double)direction * (double)AnchorXFactor * (double)resolvedSizeX;
            anchorXOutOfRange = !TryResolveAnchor(floatAnchorX, accurateAnchorX, out anchorX);
        }
        float anchorY;
        if (explicitAnchorY.HasValue)
        {
            anchorY = explicitAnchorY.Value;
            anchorYOutOfRange = float.IsNaN(anchorY) || float.IsInfinity(anchorY);
        }
        else
        {
            float floatAnchorY = resolvedOffsetY + AnchorYFactor * resolvedSizeY;
            double accurateAnchorY = (double)resolvedOffsetY + (double)AnchorYFactor * (double)resolvedSizeY;
            anchorYOutOfRange = !TryResolveAnchor(floatAnchorY, accurateAnchorY, out anchorY);
        }
        if (anchorXOutOfRange || anchorYOutOfRange)
        {
            plan = null;
            return false;
        }

        plan = new LedgeGrabSidePlan(
            side,
            resolvedSizeX,
            resolvedSizeY,
            resolvedOffsetX,
            resolvedOffsetY,
            anchorX,
            anchorY,
            explicitAnchorX.HasValue,
            explicitAnchorY.HasValue);
        return true;
    }

    internal static LedgeGrabSidePlan Create(
        LedgeGrabSide side,
        float? sizeX,
        float? sizeY,
        float? offsetX,
        float? offsetY)
    {
        return Create(side, sizeX, sizeY, offsetX, offsetY, null, null);
    }

    internal static LedgeGrabSidePlan Create(
        LedgeGrabSide side,
        float? sizeX,
        float? sizeY,
        float? offsetX,
        float? offsetY,
        float? explicitAnchorX,
        float? explicitAnchorY)
    {
        if (TryCreate(
                side,
                sizeX,
                sizeY,
                offsetX,
                offsetY,
                explicitAnchorX,
                explicitAnchorY,
                out LedgeGrabSidePlan? plan,
                out bool anchorXOutOfRange,
                out bool anchorYOutOfRange))
        {
            return plan!;
        }

        bool explicitXOutOfRange = explicitAnchorX.HasValue && anchorXOutOfRange;
        bool explicitYOutOfRange = explicitAnchorY.HasValue && anchorYOutOfRange;
        if (explicitXOutOfRange || explicitYOutOfRange)
        {
            string explicitAnchors = explicitXOutOfRange && explicitYOutOfRange
                ? "anchor_x and anchor_y"
                : explicitXOutOfRange
                    ? "anchor_x"
                    : "anchor_y";
            throw new ArgumentOutOfRangeException(
                explicitXOutOfRange ? nameof(explicitAnchorX) : nameof(explicitAnchorY),
                $"The explicit {explicitAnchors} must be finite Unity floats.");
        }

        string anchors = anchorXOutOfRange && anchorYOutOfRange
            ? "anchor_x and anchor_y are"
            : anchorXOutOfRange
                ? "anchor_x is"
                : anchorYOutOfRange
                    ? "anchor_y is"
                    : "an anchor is";
        throw new ArgumentOutOfRangeException(
            nameof(sizeX),
            $"The derived {anchors} outside the finite Unity float range.");
    }

    private static bool TryResolveAnchor(float floatResult, double accurateResult, out float anchor)
    {
        if (!float.IsNaN(floatResult) && !float.IsInfinity(floatResult))
        {
            anchor = floatResult;
            return true;
        }
        if (double.IsNaN(accurateResult) || double.IsInfinity(accurateResult))
        {
            anchor = 0f;
            return false;
        }

        float rounded = (float)accurateResult;
        if (float.IsNaN(rounded) || float.IsInfinity(rounded))
        {
            anchor = 0f;
            return false;
        }
        anchor = rounded;
        return true;
    }

    internal static LedgeGrabSidePlan CreateDefault(LedgeGrabSide side)
    {
        return Create(side, null, null, null, null);
    }

    internal static LedgeGrabSidePlan CreateDefaultLeft()
    {
        return CreateDefault(LedgeGrabSide.Left);
    }

    internal static LedgeGrabSidePlan CreateDefaultRight()
    {
        return CreateDefault(LedgeGrabSide.Right);
    }
}

/// <summary>The final native sides to install for one accepted configuration.</summary>
internal sealed class LedgeGrabPlan
{
    private LedgeGrabPlan(IList<LedgeGrabSidePlan> sides)
    {
        Sides = new List<LedgeGrabSidePlan>(sides);
    }

    internal IList<LedgeGrabSidePlan> Sides { get; }

    internal static LedgeGrabPlan Create(IList<LedgeGrabSidePlan> sides)
    {
        if (sides == null)
        {
            throw new ArgumentNullException(nameof(sides));
        }
        return new LedgeGrabPlan(sides);
    }

    internal static LedgeGrabPlan CreateDefaultLeft()
    {
        return Create(new[] { LedgeGrabSidePlan.CreateDefaultLeft() });
    }

    internal static LedgeGrabPlan CreateDefaultRight()
    {
        return Create(new[] { LedgeGrabSidePlan.CreateDefaultRight() });
    }

    internal static LedgeGrabPlan CreateDefaultBoth()
    {
        return Create(new[]
        {
            LedgeGrabSidePlan.CreateDefaultLeft(),
            LedgeGrabSidePlan.CreateDefaultRight(),
        });
    }
}
