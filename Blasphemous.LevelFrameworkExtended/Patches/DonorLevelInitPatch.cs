using Blasphemous.LevelFrameworkExtended.ObjectLoaders;
using HarmonyLib;
using Tools.Level.Layout;

namespace Blasphemous.LevelFrameworkExtended.Patches;

/// <summary>Skips level initialization while a temporary donor scene is open.</summary>
/// <remarks>
/// The framework's own patch only covers its <c>SceneLoader</c>. A donor scene loads additively
/// too, and its <see cref="LevelInitializer"/> must not configure the real level; the donor loader
/// raises <see cref="DonorLoader.IsLoadingDonorScene"/> for exactly that window.
/// </remarks>
[HarmonyPatch(typeof(LevelInitializer), "Awake")]
internal static class DonorLevelInitPatch
{
    /// <summary>Runs the original initialization only outside a donor scene load.</summary>
    [HarmonyPrefix]
    private static bool Prefix() => !DonorLoader.IsLoadingDonorScene;
}
