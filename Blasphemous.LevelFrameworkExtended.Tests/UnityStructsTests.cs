using UnityEngine;
using Xunit;

namespace Blasphemous.LevelFrameworkExtended.Tests;

/// <summary>
/// Asserts that the stub-safe struct factory produces the same values the Unity constructors
/// would, without executing a Unity reference-assembly body.
/// </summary>
public class UnityStructsTests
{
    /// <summary>The factory assigns both Vector2 components.</summary>
    [Fact]
    public void Vector2FactoryAssignsBothComponents()
    {
        Vector2 value = UnityStructs.Vector2(1.25f, -2.5f);

        Assert.Equal(1.25f, value.x);
        Assert.Equal(-2.5f, value.y);
    }

    /// <summary>The factory assigns the four Rect backing values, not a zeroed struct.</summary>
    [Fact]
    public void RectFactoryAssignsPositionAndSize()
    {
        Rect value = UnityStructs.Rect(1.25f, -2.5f, 3.75f, 4.5f);

        Assert.Equal(1.25f, value.m_XMin);
        Assert.Equal(-2.5f, value.m_YMin);
        Assert.Equal(3.75f, value.m_Width);
        Assert.Equal(4.5f, value.m_Height);
    }
}
