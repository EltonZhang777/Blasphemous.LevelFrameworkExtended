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
}
