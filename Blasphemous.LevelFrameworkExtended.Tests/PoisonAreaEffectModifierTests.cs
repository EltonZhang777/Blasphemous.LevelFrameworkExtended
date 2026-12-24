using Blasphemous.LevelFrameworkExtended.ObjectModifiers;
using Xunit;

namespace Blasphemous.LevelFrameworkExtended.PoisonAreaEffectModifierTests;

/// <summary>
/// Covers the vanilla configuration surface of <see cref="PoisonAreaEffectModifier"/>: the values
/// its <c>Apply</c> writes onto a <c>PoisonAreaEffect</c> and its trigger collider.
/// </summary>
/// <remarks>
/// This suite deliberately does NOT cover the component writes. <c>Apply</c> adds and configures
/// Unity components on a live <see cref="UnityEngine.GameObject"/>, and no such object can exist
/// in this process: the only UnityEngine available here is the reference-assembly stubs shipped by
/// <c>Blasphemous.GameLibs</c>, whose constructors throw at run time. It also cannot prove that
/// damage ticks or that the level-ready gate opens; those are in-game checks. The expected values
/// are declared here from the vanilla object at <c>D01Z05S08_LOGIC/TRAPS/PoisonAreaEffect</c>, not
/// read back from the production constants, so a changed constant fails an assertion.
/// </remarks>
public class PoisonAreaEffectModifierTests
{
    [Fact]
    public void DamageAmountMatchesVanilla()
    {
        Assert.Equal(28f, PoisonAreaEffectModifier.DamageAmount);
    }

    [Fact]
    public void EffectLapseMatchesVanilla()
    {
        Assert.Equal(1f, PoisonAreaEffectModifier.EffectLapse);
    }

    [Fact]
    public void AffectedMaskTargetsOnlyThePenitentLayer()
    {
        Assert.Equal(18, PoisonAreaEffectModifier.AffectedLayer);
        Assert.Equal(1 << 18, PoisonAreaEffectModifier.AffectedLayerMask);
        Assert.Equal(262144, PoisonAreaEffectModifier.AffectedLayerMask);
    }

    [Fact]
    public void DamageAudioEffectMatchesVanilla()
    {
        Assert.Equal(
            "event:/SFX/Penitent/Damage/PenitentMagicDamage",
            PoisonAreaEffectModifier.DamageAudioEffect);
    }

    [Fact]
    public void DamageEffectMaterialMatchesVanilla()
    {
        Assert.Equal("AcidDamage", PoisonAreaEffectModifier.DamageEffectMaterialName);
    }

    [Fact]
    public void ContactColliderIsATrigger()
    {
        Assert.True(PoisonAreaEffectModifier.ColliderIsTrigger);
    }

    /// <summary>
    /// The first fog frame <c>PoisonFog_0</c> is a tight mesh in the 600 x 450 sheet's 150 px cells.
    /// Its 30 serialized vertex positions (field <c>m_VertexData._typelessdata</c> of
    /// <c>Assets/Sprite/PoisonFog_0.asset</c>) span (-2.25, -0.90625) to (2.3125, 1.15625) units:
    /// 4.5625 x 2.0625, while the untrimmed cell that the old sizing used is 4.6875 x 4.6875.
    /// </summary>
    [Fact]
    public void TheFogContactRectangleUsesTheSpriteMeshInsteadOfTheUntrimmedCell()
    {
        float[] vertices =
        {
            -2.25f, -0.03125f, -2.25f, 0.40625f, -2.1875f, -0.0625f,
            -2.1875f, 0.8125f, -2.09375f, -0.6875f, -2.0625f, -0.1875f,
            -1.96875f, -0.5f, -1.84375f, -0.3125f, -1.8125f, -0.3125f,
            -1.78125f, -0.90625f, -1.75f, -0.3125f, -1.75f, 1.15625f,
            -1.59375f, -0.3125f, -1.34375f, -0.25f, -0.96875f, -0.625f,
            -0.9375f, -0.46875f, 1.0f, -0.65625f, 1.03125f, -0.6875f,
            1.125f, -0.625f, 1.15625f, -0.59375f, 1.40625f, 1.15625f,
            1.5625f, -0.34375f, 1.8125f, -0.3125f, 1.90625f, -0.90625f,
            1.96875f, -0.71875f, 1.96875f, -0.25f, 2.0f, -0.09375f,
            2.03125f, -0.1875f, 2.3125f, 0.21875f, 2.3125f, 0.40625f,
        };

        bool computed = PoisonAreaEffectModifier.TryGetMeshBounds(
            vertices, out float minX, out float minY, out float maxX, out float maxY);

        Assert.True(computed);
        Assert.Equal(-2.25f, minX);
        Assert.Equal(-0.90625f, minY);
        Assert.Equal(2.3125f, maxX);
        Assert.Equal(1.15625f, maxY);
        Assert.Equal(4.5625f, maxX - minX);
        Assert.Equal(2.0625f, maxY - minY);
        Assert.Equal(0.03125f, (maxX + minX) * 0.5f);
        Assert.Equal(0.125f, (maxY + minY) * 0.5f);
        Assert.True(maxX - minX < 4.6875f);
        Assert.True(maxY - minY < 2.5f);
    }

    [Fact]
    public void TheMeshBoundsIgnoreDecorativeInteriorPointsAndRejectEmptyInput()
    {
        float[] interior = { 0f, 0f, -2.25f, -0.90625f, 2.3125f, 1.15625f, 1f, 0.5f };

        Assert.True(PoisonAreaEffectModifier.TryGetMeshBounds(
            interior, out float minX, out float minY, out float maxX, out float maxY));
        Assert.Equal(-2.25f, minX);
        Assert.Equal(-0.90625f, minY);
        Assert.Equal(2.3125f, maxX);
        Assert.Equal(1.15625f, maxY);

        Assert.False(PoisonAreaEffectModifier.TryGetMeshBounds(null!, out _, out _, out _, out _));
        Assert.False(PoisonAreaEffectModifier.TryGetMeshBounds(new float[0], out _, out _, out _, out _));
        Assert.False(PoisonAreaEffectModifier.TryGetMeshBounds(new[] { 1f }, out _, out _, out _, out _));
        Assert.False(PoisonAreaEffectModifier.TryGetMeshBounds(new[] { 1f, 1f, float.NaN, float.NaN }, out _, out _, out _, out _));
    }

    /// <summary>
    /// The 12/21 live hitbox screenshot is 572 x 347 px at 96 px per world unit with the sprite
    /// pivot at pixel (333.5, 196.5). The wanted red rectangle's stroke centre lines at x 158 and
    /// 481.5 and y 105.5 and 262.5 map to sprite-local x -1.828..1.542 and y -0.688..0.948
    /// (3.37 x 1.64 units). The contact rectangle derived from the PoisonFog_0 mesh bounds above
    /// must reproduce that box instead of the larger 4.5625 x 2.0625 mesh.
    /// </summary>
    [Fact]
    public void TheContactRectangleMatchesTheReviewedRedBox()
    {
        bool computed = PoisonAreaEffectModifier.TryGetContactRect(
            -2.25f, -0.90625f, 2.3125f, 1.15625f,
            out float minX, out float minY, out float maxX, out float maxY);

        Assert.True(computed);
        Assert.InRange(minX, -1.829f, -1.827f);
        Assert.InRange(minY, -0.689f, -0.686f);
        Assert.InRange(maxX, 1.540f, 1.543f);
        Assert.InRange(maxY, 0.947f, 0.949f);
        Assert.InRange(maxX - minX, 3.36f, 3.38f);
        Assert.InRange(maxY - minY, 1.63f, 1.64f);
        Assert.InRange((maxX + minX) * 0.5f, -0.145f, -0.142f);
        Assert.InRange((maxY + minY) * 0.5f, 0.129f, 0.132f);
        Assert.True(maxX - minX < 4.5625f);
        Assert.True(maxY - minY < 2.0625f);
    }

    [Fact]
    public void TheContactRectangleRejectsAMeshSmallerThanItsInsets()
    {
        Assert.False(PoisonAreaEffectModifier.TryGetContactRect(
            0f, 0f, 0.5f, 0.5f, out _, out _, out _, out _));
    }
}
