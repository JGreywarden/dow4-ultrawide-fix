namespace DoW4.SuperUltrawide.Core;

/// <summary>Conversión de campo de visión Hor+: al ensanchar la pantalla se ve más por los lados.</summary>
public static class HorPlus
{
    private const float StraightAngle = 180f;
    private const double DegreesToHalfRadians = Math.PI / 360.0;

    /// <summary>
    /// Ensancha un campo de visión pensado para el aspecto de referencia hasta el que le corresponde
    /// en el aspecto real. Sirve en los dos casos que se dan: un fov horizontal fijo que debe
    /// crecer, y un fov vertical que el juego encogió al ensanchar la pantalla. Si la pantalla no es
    /// más ancha que la referencia, o algún dato es inválido, devuelve el fov sin cambios.
    /// </summary>
    public static float WidenFov(float fovDegrees, float referenceAspect, float actualAspect)
    {
        var widening = actualAspect / referenceAspect;
        if (!IsFov(fovDegrees) || !IsWidening(referenceAspect, widening))
        {
            return fovDegrees;
        }

        var halfTangent = Math.Tan(fovDegrees * DegreesToHalfRadians) * widening;
        return (float)(Math.Atan(halfTangent) / DegreesToHalfRadians);
    }

    /// <summary>
    /// Sensor para una cámara que encaja el ancho de su sensor en la pantalla y por eso pierde imagen
    /// por arriba y por abajo cuando la pantalla se ensancha. El devuelto conserva el ancho y toma el
    /// aspecto de referencia: con un encaje que meta el sensor entero en la imagen, la cámara se ve
    /// igual hasta ese aspecto y, en pantallas más anchas, mantiene el encuadre vertical y gana imagen
    /// por los lados. Con datos inválidos devuelve el sensor sin cambios.
    /// </summary>
    public static Size ReferenceSensor(Size sensor, float referenceAspect)
    {
        var reference = new Size(sensor.Width, sensor.Width / referenceAspect);
        return sensor.IsValid && referenceAspect > 0 && reference.IsValid ? reference : sensor;
    }

    private static bool IsFov(float degrees)
    {
        return degrees > 0 && degrees < StraightAngle;
    }

    // una referencia positiva y un cociente finito mayor que uno implican dos aspectos válidos
    private static bool IsWidening(float referenceAspect, float widening)
    {
        return referenceAspect > 0 && widening > 1 && !float.IsInfinity(widening);
    }
}
