using BepInEx.Logging;
using HarmonyLib;
using KingArt.UI.DataBindingItems.InGameHud.MVVM;
using UnityEngine.Video;

namespace DoW4.SuperUltrawide.Plugin.Cinematics;

/// <summary>
/// Los vídeos a pantalla completa vienen ajustados al ancho, así que en pantallas más anchas que el
/// vídeo se recortan por arriba y por abajo. Este parche los deja en el modo de unity que muestra el
/// vídeo entero, al mayor tamaño posible y con barras.
/// </summary>
// se engancha a lateupdate porque el motor lo llama siempre (play no llega a dispararse) y porque
// así el ajuste se repone si el juego lo restablece al empezar otro vídeo
[HarmonyPatch(typeof(VideoPlayerBinding), nameof(VideoPlayerBinding.LateUpdate))]
internal static class WholeVideoPatch
{
    private const VideoAspectRatio WholeVideo = VideoAspectRatio.FitInside;

    private static ManualLogSource? _log;
    private static bool _disabled;

    public static void Install(Harmony harmony, ManualLogSource log)
    {
        _log = log;
        harmony.PatchAll(typeof(WholeVideoPatch));
    }

    [HarmonyPostfix]
    private static void AfterLateUpdate(VideoPlayerBinding __instance)
    {
        if (_disabled)
        {
            return;
        }

        try
        {
            ShowWholeVideo(__instance._videoPlayer);
        }
        catch (Exception error)
        {
            // una excepción dentro de un parche puede tirar el juego: se avisa una vez y se deja de intentar
            _disabled = true;
            _log?.LogWarning($"cinemáticas desactivadas: {error.GetType().Name}: {error.Message}");
        }
    }

    private static void ShowWholeVideo(VideoPlayer? player)
    {
        if (player == null || !DrawsOnCamera(player) || player.aspectRatio == WholeVideo)
        {
            return;
        }

        var previous = player.aspectRatio;
        player.aspectRatio = WholeVideo;
        _log?.LogInfo($"vídeo a pantalla completa ajustado para verse entero ({previous} -> {WholeVideo})");
    }

    // los vídeos de tutoriales y ajustes van a una textura dentro de su ventana y no se tocan
    private static bool DrawsOnCamera(VideoPlayer player)
    {
        return player.renderMode is VideoRenderMode.CameraNearPlane or VideoRenderMode.CameraFarPlane;
    }
}
