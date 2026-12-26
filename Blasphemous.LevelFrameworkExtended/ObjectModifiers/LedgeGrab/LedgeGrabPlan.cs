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
/// Immutable geometry and anchor for one native grab side. The values are final platform-root
/// local coordinates; the native anchor's z coordinate is always zero and is not configurable.
/// </summary>
internal sealed class LedgeGrabSidePlan
{
    private const float DefaultSizeX = 1f;
    private const float DefaultSizeY = 1f;
    private const float DefaultOffsetX = 0f;
    private const float DefaultOffsetY = -0.5f;
    private const float AnchorXFactor = 0.15625f;
    private const float AnchorYFactor = -1.59375f;

    private LedgeGrabSidePlan(LedgeGrabSide side)
    {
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

        Side = side;
        SizeX = DefaultSizeX;
        SizeY = DefaultSizeY;
        OffsetX = DefaultOffsetX;
        OffsetY = DefaultOffsetY;
        AnchorX = OffsetX + direction * AnchorXFactor * SizeX;
        AnchorY = OffsetY + AnchorYFactor * SizeY;
    }

    internal LedgeGrabSide Side { get; }
    internal float SizeX { get; }
    internal float SizeY { get; }
    internal float OffsetX { get; }
    internal float OffsetY { get; }
    internal float AnchorX { get; }
    internal float AnchorY { get; }

    internal static LedgeGrabSidePlan CreateDefault(LedgeGrabSide side) => new(side);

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

    internal static LedgeGrabPlan CreateDefaultLeft()
    {
        return new(new[] { LedgeGrabSidePlan.CreateDefaultLeft() });
    }

    internal static LedgeGrabPlan CreateDefaultRight()
    {
        return new(new[] { LedgeGrabSidePlan.CreateDefaultRight() });
    }

    internal static LedgeGrabPlan CreateDefaultBoth()
    {
        return new(new[]
        {
            LedgeGrabSidePlan.CreateDefaultLeft(),
            LedgeGrabSidePlan.CreateDefaultRight(),
        });
    }
}
