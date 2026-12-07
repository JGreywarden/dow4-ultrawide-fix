using BepInEx.Logging;
using DoW4.SuperUltrawide.Core;
using UnityEngine;
using Size = DoW4.SuperUltrawide.Core.Size;

namespace DoW4.SuperUltrawide.Plugin.Cameras;

/// <summary>
/// Algunas cámaras del juego encajan el ancho de su sensor en la pantalla, así que en pantallas muy
/// anchas pierden imagen por arriba y por abajo y todo se ve ampliado. Esta clase les da el sensor del
/// aspecto objetivo y el encaje de unity que lo mete entero en la imagen: hasta ese aspecto se ven
/// igual y, en pantallas más anchas, conservan el encuadre vertical y ganan imagen por los lados.
/// </summary>
internal sealed class HorPlusLens
{
    private const Camera.GateFitMode KeepsHeight = Camera.GateFitMode.Overscan;

    private readonly string _feature;
    private readonly float _referenceAspect;
    private readonly ManualLogSource _log;
    private bool _disabled;

    public HorPlusLens(string feature, float referenceAspect, ManualLogSource log)
    {
        _feature = feature;
        _referenceAspect = referenceAspect;
        _log = log;
    }

    /// <summary>Ajusta la cámara que devuelva la búsqueda; si algo falla, avisa y no vuelve a intentarlo.</summary>
    public void Fit(Func<Camera?> findCamera)
    {
        if (_disabled)
        {
            return;
        }

        try
        {
            Fit(findCamera());
        }
        catch (Exception error)
        {
            // una excepción dentro de un parche puede tirar el juego: se avisa una vez y se deja de intentar
            Disable($"{error.GetType().Name}: {error.Message}");
        }
    }

    private void Fit(Camera? camera)
    {
        // con ese encaje ya conserva el encuadre vertical: la ajustó el mod o el juego la trae así
        if (camera == null || camera.gateFit == KeepsHeight)
        {
            return;
        }

        if (!camera.usePhysicalProperties || camera.gateFit != Camera.GateFitMode.Horizontal)
        {
            Disable($"la cámara {camera.name} no tiene el montaje esperado");
            return;
        }

        var sensor = camera.sensorSize;
        var reference = HorPlus.ReferenceSensor(new Size(sensor.x, sensor.y), _referenceAspect);
        camera.sensorSize = new Vector2(reference.Width, reference.Height);
        camera.gateFit = KeepsHeight;
        _log.LogInfo($"{_feature}: {camera.name} conserva el encuadre vertical del aspecto objetivo");
    }

    private void Disable(string reason)
    {
        _disabled = true;
        _log.LogWarning($"{_feature} desactivada: {reason}");
    }
}
