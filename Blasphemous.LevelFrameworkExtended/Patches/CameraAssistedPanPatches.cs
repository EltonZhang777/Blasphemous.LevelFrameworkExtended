using Gameplay.GameControllers.Camera;
using HarmonyLib;

namespace Blasphemous.LevelFrameworkExtended.Patches;

/// <summary>
/// Temporary scene objects can be destroyed before their Start method initializes the camera.
/// </summary>
[HarmonyPatch(typeof(CameraAssistedPan), "OnDestroy")]
internal static class CameraAssistedPan_DestroyBeforeStart_Patch
{
    private static bool Prefix(
        object ____cameraManager,
        object ____proCamera2D,
        object ____cameraPlayerOffset)
    {
        return ____cameraManager != null
            && ____proCamera2D != null
            && ____cameraPlayerOffset != null;
    }
}
