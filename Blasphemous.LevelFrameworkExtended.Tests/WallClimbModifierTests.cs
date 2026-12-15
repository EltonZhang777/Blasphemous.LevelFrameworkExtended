using Blasphemous.LevelFrameworkExtended.ObjectModifiers;
using UnityEngine;
using Xunit;

namespace Blasphemous.LevelFrameworkExtended.WallClimbModifierTests;

/// <summary>
/// Covers the configuration plumbing of <see cref="WallClimbModifier"/>: which size and offset
/// each instance carries after construction.
/// </summary>
/// <remarks>
/// This suite deliberately does NOT cover the hitbox write. <see cref="WallClimbModifier.Apply"/>
/// assigns the layer, the trigger flag, <c>collider.size</c> and <c>collider.offset</c> on a
/// <see cref="UnityEngine.GameObject"/> and <see cref="UnityEngine.BoxCollider2D"/> taken from a live
/// scene, and no such object can exist in this process: the only UnityEngine available here is the
/// reference-assembly stubs shipped by <c>Blasphemous.GameLibs</c>, whose constructors throw at run
/// time. The hitbox write is therefore only verifiable in game, and nothing in this file proves the
/// hitbox exists.
/// </remarks>
public class WallClimbModifierTests
{
    // The expected values are declared here and nowhere in production code. The parameterless
    // constructor carries the geometry measured from the game's navigation wall (issue #160). A swap,
    // a dropped assignment, or a shared default would fail an assertion.
    private const float DefaultSizeX = 1f;
    private const float DefaultSizeY = 1.96875f;
    private const float DefaultOffsetX = 0.5f;
    private const float DefaultOffsetY = -0.984375f;

    // Every configured value is distinct from the other seven and from the defaults, so a size
    // leaking into an offset — or into the other instance — breaks an assertion rather than
    // coincidentally matching one.
    private const float QuarterTurn = 90f;

    private const float FirstSizeX = 2f;
    private const float FirstSizeY = 0.7f;
    private const float FirstOffsetX = -0.5f;
    private const float FirstOffsetY = 1.25f;

    private const float SecondSizeX = 5.5f;
    private const float SecondSizeY = 3.25f;
    private const float SecondOffsetX = 0.25f;
    private const float SecondOffsetY = -2f;

    private const float ArtOffsetX = 1.75f;
    private const float ArtOffsetY = 0.375f;

    [Fact]
    public void ParameterlessConstructorYieldsTheDocumentedDefaults()
    {
        WallClimbModifier modifier = new();

        Assert.Equal(DefaultSizeX, modifier.Size.x);
        Assert.Equal(DefaultSizeY, modifier.Size.y);
        Assert.Equal(DefaultOffsetX, modifier.Offset.x);
        Assert.Equal(DefaultOffsetY, modifier.Offset.y);
    }

    [Fact]
    public void ParameterlessConstructorLeavesTheArtUpright()
    {
        WallClimbModifier modifier = new();

        Assert.Equal(0f, modifier.ArtRotation);
    }

    [Fact]
    public void RotationConstructorTurnsTheArtAndKeepsTheDefaultHitbox()
    {
        WallClimbModifier modifier = new(QuarterTurn);

        Assert.Equal(QuarterTurn, modifier.ArtRotation);
        Assert.Equal(DefaultSizeX, modifier.Size.x);
        Assert.Equal(DefaultSizeY, modifier.Size.y);
        Assert.Equal(DefaultOffsetX, modifier.Offset.x);
        Assert.Equal(DefaultOffsetY, modifier.Offset.y);
    }

    [Fact]
    public void ConfiguredConstructorLeavesTheArtUpright()
    {
        WallClimbModifier modifier = new(
            StubVector(FirstSizeX, FirstSizeY),
            StubVector(FirstOffsetX, FirstOffsetY));

        Assert.Equal(0f, modifier.ArtRotation);
    }

    [Fact]
    public void ConfiguredConstructorYieldsTheGivenSizeAndOffset()
    {
        WallClimbModifier modifier = new(
            StubVector(FirstSizeX, FirstSizeY),
            StubVector(FirstOffsetX, FirstOffsetY));

        Assert.Equal(FirstSizeX, modifier.Size.x);
        Assert.Equal(FirstSizeY, modifier.Size.y);
        Assert.Equal(FirstOffsetX, modifier.Offset.x);
        Assert.Equal(FirstOffsetY, modifier.Offset.y);
    }

    [Fact]
    public void TwoInstancesKeepTheirOwnSizeAndOffset()
    {
        WallClimbModifier first = new(
            StubVector(FirstSizeX, FirstSizeY),
            StubVector(FirstOffsetX, FirstOffsetY));
        WallClimbModifier second = new(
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
    public void ConstructorsWithoutAnArtOffsetCentreTheArtOnTheHitbox()
    {
        WallClimbModifier defaults = new();
        WallClimbModifier rotated = new(
            StubVector(FirstSizeX, FirstSizeY),
            StubVector(FirstOffsetX, FirstOffsetY),
            QuarterTurn);

        Assert.False(defaults.HasArtOffset);
        Assert.False(rotated.HasArtOffset);
    }

    [Fact]
    public void ArtOffsetConstructorKeepsTheArtOffTheHitbox()
    {
        WallClimbModifier modifier = new(
            StubVector(FirstSizeX, FirstSizeY),
            StubVector(FirstOffsetX, FirstOffsetY),
            QuarterTurn,
            StubVector(ArtOffsetX, ArtOffsetY));

        Assert.True(modifier.HasArtOffset);
        Assert.Equal(ArtOffsetX, modifier.ArtOffset.x);
        Assert.Equal(ArtOffsetY, modifier.ArtOffset.y);
        Assert.Equal(FirstSizeX, modifier.Size.x);
        Assert.Equal(FirstSizeY, modifier.Size.y);
        Assert.Equal(FirstOffsetX, modifier.Offset.x);
        Assert.Equal(FirstOffsetY, modifier.Offset.y);
        Assert.Equal(QuarterTurn, modifier.ArtRotation);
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
