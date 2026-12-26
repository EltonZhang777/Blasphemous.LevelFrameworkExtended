#nullable enable
using System.Collections.Generic;

namespace Blasphemous.LevelFrameworkExtended.ObjectModifiers.LedgeGrab;

/// <summary>Native grab sides understood by this slice of the configurable grab feature.</summary>
internal enum LedgeGrabSide
{
    /// <summary>The platform's left side, represented by <c>CliffLede.CliffLedeSide.Left</c>.</summary>
    Left,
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
    private const float LeftAnchorXFactor = 0.15625f;
    private const float AnchorYFactor = -1.59375f;

    private LedgeGrabSidePlan()
    {
        Side = LedgeGrabSide.Left;
        SizeX = DefaultSizeX;
        SizeY = DefaultSizeY;
        OffsetX = DefaultOffsetX;
        OffsetY = DefaultOffsetY;
        AnchorX = DefaultOffsetX + LeftAnchorXFactor * DefaultSizeX;
        AnchorY = DefaultOffsetY + AnchorYFactor * DefaultSizeY;
    }

    internal LedgeGrabSide Side { get; }
    internal float SizeX { get; }
    internal float SizeY { get; }
    internal float OffsetX { get; }
    internal float OffsetY { get; }
    internal float AnchorX { get; }
    internal float AnchorY { get; }

    internal static LedgeGrabSidePlan CreateDefaultLeft() => new();
}

/// <summary>The final native sides to install for one accepted configuration.</summary>
internal sealed class LedgeGrabPlan
{
    private LedgeGrabPlan(IList<LedgeGrabSidePlan> sides)
    {
        Sides = sides;
    }

    internal IList<LedgeGrabSidePlan> Sides { get; }

    internal static LedgeGrabPlan CreateDefaultLeft()
    {
        return new(new[] { LedgeGrabSidePlan.CreateDefaultLeft() });
    }
}
