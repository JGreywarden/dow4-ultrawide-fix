using BepInEx.Logging;
using DoW4.SuperUltrawide.Core;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;
using Size = DoW4.SuperUltrawide.Core.Size;

namespace DoW4.SuperUltrawide.Plugin.Ui;

/// <summary>
/// El juego ancla la interfaz de cada ventana a los bordes de la pantalla, así que en pantallas muy
/// anchas acaba en los extremos. Este parche estrecha el contenido de las ventanas de las
/// funcionalidades activadas al área centrada del aspecto objetivo.
/// </summary>
// se engancha a canvasscaler.handle porque unity lo llama en cada fotograma para cada canvas activo,
// lo que repone el ajuste si cambia la resolución, y porque tiene cuerpo propio: il2cpp comparte el
// código nativo de los métodos triviales y un enganche en uno de ellos salta con objetos ajenos
[HarmonyPatch(typeof(CanvasScaler), nameof(CanvasScaler.Handle))]
internal static class CenteredWindowsPatch
{
    private const float AnchorTolerance = 0.0001f;

    private static readonly Dictionary<IntPtr, GameWindow> Windows = new();

    private static ManualLogSource? _log;
    private static PluginConfig? _config;
    private static bool _disabled;

    public static void Install(Harmony harmony, ManualLogSource log, PluginConfig config)
    {
        _log = log;
        _config = config;
        harmony.PatchAll(typeof(CenteredWindowsPatch));
    }

    [HarmonyPostfix]
    private static void AfterHandle(CanvasScaler __instance)
    {
        if (_disabled || _config == null)
        {
            return;
        }

        try
        {
            Center(WindowOf(__instance), _config);
        }
        catch (Exception error)
        {
            // una excepción dentro de un parche puede tirar el juego: se avisa una vez y se deja de intentar
            _disabled = true;
            _log?.LogWarning($"interfaz centrada desactivada: {error.GetType().Name}: {error.Message}");
        }
    }

    private static GameWindow WindowOf(CanvasScaler scaler)
    {
        if (!Windows.TryGetValue(scaler.Pointer, out var window))
        {
            ForgetDestroyedWindows();
            window = new GameWindow(scaler);
            Windows[scaler.Pointer] = window;
        }

        return window;
    }

    // los canvas de cada partida se destruyen al acabarla; se sueltan cuando aparece uno nuevo
    private static void ForgetDestroyedWindows()
    {
        foreach (var key in Windows.Where(entry => !entry.Value.IsAlive).Select(entry => entry.Key).ToList())
        {
            Windows.Remove(key);
        }
    }

    private static void Center(GameWindow window, PluginConfig config)
    {
        if (!window.Refresh())
        {
            return;
        }

        if (window.IsNew)
        {
            Arrange(window, config);
        }

        if (window.Centered.Count > 0)
        {
            Apply(window, Framing.CenteredExtent(new Size(Screen.width, Screen.height), config.Aspect));
        }
    }

    private static void Arrange(GameWindow window, PluginConfig config)
    {
        var id = window.Id;
        var layout = UiWindows.LayoutOf(id);
        var enabled = layout != null && config.IsEnabled(layout.Feature) && window.IsInContainer;
        window.Centered = enabled ? PartsOf(window, layout!) : Array.Empty<RectTransform>();
        window.IsWhole = enabled && layout!.IsWhole;
        if (enabled)
        {
            _log?.LogInfo(window.Centered.Count > 0
                ? $"ventana {id}: interfaz centrada"
                : $"la ventana {id} no tiene el montaje esperado y no se centra");
        }
    }

    // solo se centran piezas estiradas a lo ancho, que es el montaje comprobado en el juego; si falta
    // alguna o el juego la ha cambiado, la ventana entera se deja como está
    private static RectTransform[] PartsOf(GameWindow window, WindowLayout layout)
    {
        var parts = layout.IsWhole ? new[] { window.Content } : layout.Parts.Select(window.Find).ToArray();
        return parts.All(part => part != null && Spans(part, Extent.Full))
            ? parts.Select(part => part!).ToArray()
            : Array.Empty<RectTransform>();
    }

    private static void Apply(GameWindow window, Extent extent)
    {
        var changed = false;
        foreach (var part in window.Centered)
        {
            changed |= Apply(part, extent);
        }

        if (changed && window.IsWhole)
        {
            window.SetClipping(!extent.IsFull);
        }
    }

    private static bool Apply(RectTransform part, Extent extent)
    {
        if (Spans(part, extent))
        {
            return false;
        }

        part.anchorMin = new Vector2(extent.Start, part.anchorMin.y);
        part.anchorMax = new Vector2(extent.End, part.anchorMax.y);
        return true;
    }

    private static bool Spans(RectTransform part, Extent extent)
    {
        return Math.Abs(part.anchorMin.x - extent.Start) < AnchorTolerance
            && Math.Abs(part.anchorMax.x - extent.End) < AnchorTolerance;
    }
}
