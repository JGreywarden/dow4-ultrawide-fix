using BepInEx.Logging;
using DoW4.SuperUltrawide.Core;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;
using Size = DoW4.SuperUltrawide.Core.Size;

namespace DoW4.SuperUltrawide.Plugin.Ui;

/// <summary>
/// El juego ancla la interfaz de cada ventana a los bordes de la pantalla, así que en pantallas muy
/// anchas acaba en los extremos. Este parche lleva el contenido de las ventanas de las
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
    private static bool _backdropDisabled;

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
            Windows[key].ReleaseBackdrop();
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
            RefreshDecoration(window);
        }
    }

    // los fondos son un adorno: si fallan, se renuncia a ellos sin dejar de centrar la interfaz
    private static void RefreshDecoration(GameWindow window)
    {
        if (_backdropDisabled)
        {
            return;
        }

        try
        {
            window.RefreshDecoration();
        }
        catch (Exception error)
        {
            _backdropDisabled = true;
            _log?.LogWarning($"fondos de las pantallas de carga desactivados: {error.GetType().Name}: {error.Message}");
        }
    }

    private static void Arrange(GameWindow window, PluginConfig config)
    {
        var id = window.Id;
        var layout = UiWindows.LayoutOf(id);
        var enabled = layout != null && config.IsEnabled(layout.Feature) && window.IsInContainer;
        window.Centered = enabled ? PartsOf(window, layout!) : Array.Empty<CenteredPart>();
        window.IsWhole = enabled && layout!.IsWhole;
        window.BackgroundPaths = enabled ? layout!.Backgrounds : Array.Empty<string>();
        if (enabled)
        {
            _log?.LogInfo(window.Centered.Count > 0
                ? $"ventana {id}: interfaz centrada"
                : $"la ventana {id} no tiene el montaje esperado y no se centra");
        }
    }

    // el montaje comprobado en el juego: están todas las piezas, el contenido que se centra entero
    // está estirado a lo ancho y la imagen que debe verse entera existe; si no, la ventana se deja como está
    private static CenteredPart[] PartsOf(GameWindow window, WindowLayout layout)
    {
        var parts = layout.IsWhole ? new[] { window.Content } : layout.Parts.Select(window.Find).ToArray();
        var expected = parts.All(part => part != null)
            && (!layout.IsWhole || Spans(parts[0]!, Extent.Full))
            && (layout.WholeImage == null || window.TrackImage(layout.WholeImage));
        return expected
            ? parts.Select(part => new CenteredPart(part!, AnchorsOf(part!))).ToArray()
            : Array.Empty<CenteredPart>();
    }

    private static void Apply(GameWindow window, Extent area)
    {
        var changed = false;
        foreach (var part in window.Centered)
        {
            changed |= Apply(part.Rect, part.Original.Within(area));
        }

        if (!changed)
        {
            return;
        }

        window.SetImageWhole(!area.IsFull);
        if (window.IsWhole)
        {
            window.SetClipping(!area.IsFull);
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
        var anchors = AnchorsOf(part);
        return Math.Abs(anchors.Start - extent.Start) < AnchorTolerance
            && Math.Abs(anchors.End - extent.End) < AnchorTolerance;
    }

    private static Extent AnchorsOf(RectTransform part)
    {
        return new Extent(part.anchorMin.x, part.anchorMax.x);
    }
}
