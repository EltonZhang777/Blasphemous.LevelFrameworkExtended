using Blasphemous.LevelFrameworkExtended.ObjectModifiers;
using UnityEngine;
using Xunit;

namespace Blasphemous.LevelFrameworkExtended.LiquidModifierTests;

/// <summary>
/// Covers the configuration plumbing of <see cref="LiquidModifier"/>: which size and offset each
/// instance carries after construction.
/// </summary>
/// <remarks>
/// This suite deliberately does NOT cover the collider write. <see cref="LiquidModifier.Apply"/>
/// assigns <c>collider.size</c> and <c>collider.offset</c> on a <see cref="UnityEngine.BoxCollider2D"/>
/// taken from a live <see cref="GameObject"/>, and no such object can exist in this process: the only
/// UnityEngine available here is the reference-assembly stubs shipped by <c>Blasphemous.GameLibs</c>,
/// whose constructors throw at run time. The collider write is therefore only verifiable in game, and
/// nothing in this file proves the collider was sized or offset.
/// </remarks>
public class LiquidModifierTests
{
    // The expected values are declared here and nowhere in production code, so a swap, a dropped
    // assignment, or shared state between instances cannot satisfy the assertions below. Every value
    // is distinct from the other seven, so a size leaking into an offset — or into the other instance —
    // breaks an assertion rather than coincidentally matching one.
    private const float FirstSizeX = 2f;
    private const float FirstSizeY = 0.7f;
    private const float FirstOffsetX = -0.5f;
    private const float FirstOffsetY = 1.25f;

    private const float SecondSizeX = 5.5f;
    private const float SecondSizeY = 3.25f;
    private const float SecondOffsetX = 0.25f;
    private const float SecondOffsetY = -2f;

    [Fact]
    public void TwoInstancesKeepTheirOwnSizeAndOffset()
    {
        LiquidModifier first = new(
            StubVector(FirstSizeX, FirstSizeY),
            StubVector(FirstOffsetX, FirstOffsetY));
        LiquidModifier second = new(
            StubVector(SecondSizeX, SecondSizeY),
            StubVector(SecondOffsetX, SecondOffsetY));

        Assert.Equal(FirstSizeX, first.Size.x);
        Assert.Equal(FirstSizeY, first.Size.y);
        Assert.Equal(FirstOffsetX, first.Offset.x);
        Assert.Equal(FirstOffsetY, first.Offset.y);

        Assert.Equal(SecondSizeX, second.Size.x);
        Assert.Equal(SecondSizeY, second.Size.y);
        Assert.Equal(SecondOffsetX, second.Offset.x);
        Assert.Equal(SecondOffsetY, second.Offset.y);
    }

    [Fact]
    public void OneArgumentConstructorYieldsZeroOffset()
    {
        LiquidModifier modifier = new(StubVector(FirstSizeX, FirstSizeY));

        Assert.Equal(FirstSizeX, modifier.Size.x);
        Assert.Equal(FirstSizeY, modifier.Size.y);
        Assert.Equal(0f, modifier.Offset.x);
        Assert.Equal(0f, modifier.Offset.y);
    }

    /// <summary>
    /// Builds a <see cref="Vector2"/> without running any code from the UnityEngine stubs.
    /// </summary>
    /// <remarks>
    /// The <c>Blasphemous.GameLibs</c> UnityEngine assemblies are reference-assembly stubs whose
    /// <c>Vector2(float, float)</c> constructor body is <c>ldnull; throw</c>, so <c>new Vector2(x, y)</c>
    /// fails at run time with <see cref="System.NullReferenceException"/>; <c>Vector2.Equals</c> and
    /// <c>op_Equality</c> throw for the same reason, so the assertions compare <c>x</c> and <c>y</c>
    /// separately instead of comparing whole vectors. Constructing a struct through its implicit
    /// parameterless constructor is a metadata <c>initobj</c> that executes no stub code, so the public
    /// <c>x</c>/<c>y</c> fields can be assigned and read directly.
    /// </remarks>
    private static Vector2 StubVector(float x, float y)
    {
        Vector2 value = default;
        value.x = x;
        value.y = y;
        return value;
    }
}
