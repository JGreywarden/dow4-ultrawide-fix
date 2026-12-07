using HarmonyLib;
using KingArt.RTSCamera.Internal;
using UnityEngine;

namespace DoW4.SuperUltrawide.Plugin.Cameras;

/// <summary>
/// La cámara del planeta, que hace de fondo del menú principal y de mapa de campaña, encaja el ancho
/// de su sensor, así que en pantallas muy anchas se ve ampliada. Este parche le aplica hor+.
/// </summary>
// se engancha al método con el que el juego activa esa cámara, que tiene cuerpo propio
[HarmonyPatch(typeof(CameraManager), nameof(CameraManager.EnableWorldMapCamera))]
internal static class WorldMapCameraPatch
{
    private static HorPlusLens? _lens;

    public static void Install(Harmony harmony, HorPlusLens lens)
    {
        _lens = lens;
        harmony.PatchAll(typeof(WorldMapCameraPatch));
    }

    // __0 es la cámara que recibe el método: se toma por posición para no depender del nombre del parámetro
    [HarmonyPostfix]
    private static void AfterEnable(Camera __0)
    {
        _lens?.Fit(() => __0);
    }
}
