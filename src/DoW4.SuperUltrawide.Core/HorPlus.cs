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
