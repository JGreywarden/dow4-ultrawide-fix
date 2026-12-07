using HarmonyLib;
using KingArt.RTSCamera.Internal;

namespace DoW4.SuperUltrawide.Plugin.Cameras;

/// <summary>
/// La cámara que enseña la unidad en el pintor de ejércitos encaja el ancho de su sensor, así que en
/// pantallas muy anchas la unidad sale ampliada y cortada. Este parche le aplica hor+.
/// </summary>
// se engancha al método con el que el juego activa esa cámara al entrar en el pintor: tiene cuerpo
// propio y, como el zoom del pintor mueve la cámara sin tocar su óptica, basta con ajustarla ahí
[HarmonyPatch(typeof(CameraManager), nameof(CameraManager.EnableArmyPainterCamera))]
internal static class ArmyPainterCameraPatch
{
    private static HorPlusLens? _lens;

    public static void Install(Harmony harmony, HorPlusLens lens)
    {
        _lens = lens;
        harmony.PatchAll(typeof(ArmyPainterCameraPatch));
    }

    [HarmonyPostfix]
    private static void AfterEnable(CameraManager __instance)
    {
        _lens?.Fit(() => __instance.ArmyPainterCamera?.Camera);
    }
}
