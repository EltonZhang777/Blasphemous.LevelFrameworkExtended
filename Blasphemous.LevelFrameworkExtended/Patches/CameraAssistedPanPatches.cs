using Com.LuisPedroFonseca.ProCamera2D;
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
        CameraManager ____cameraManager,
        ProCamera2D ____proCamera2D,
        CameraPlayerOffset ____cameraPlayerOffset)
    {
        return ____cameraManager != null
            && ____proCamera2D != null
            && ____cameraPlayerOffset != null;
    }
}