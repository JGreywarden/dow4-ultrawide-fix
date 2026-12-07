using System.Globalization;

namespace DoW4.SuperUltrawide.Core;

/// <summary>Lee el aspecto objetivo que el usuario escribe en la configuración.</summary>
public static class TargetAspect
{
    public const string Default = "21:9";

    /// <summary>Valor que devuelve <see cref="Parse"/> cuando el texto no es un aspecto.</summary>
    public const float Invalid = 0f;

    private const char RatioSeparator = ':';
    private const int RatioParts = 2;

    /// <summary>
    /// Admite una proporción ("21:9", "3440:1440") o un número ("2.37"). Si el texto no es un aspecto
    /// devuelve <see cref="Invalid"/>, con el que <see cref="Framing"/> deja la pantalla entera: un
    /// valor mal escrito equivale a no tocar nada.
    /// </summary>
    public static float Parse(string? text)
    {
        var parts = (text ?? string.Empty).Split(RatioSeparator);
        if (parts.Length > RatioParts)
        {
            return Invalid;
        }

        var aspect = Number(parts[0]) / (parts.Length == RatioParts ? Number(parts[1]) : 1f);
        return IsValid(aspect) ? aspect : Invalid;
    }

    public static bool IsValid(float aspect)
    {
        return float.IsFinite(aspect) && aspect > 0;
    }

    // la coma decimal se admite porque es lo natural al escribir el número en español
    private static float Number(string text)
    {
        var normalized = text.Trim().Replace(',', '.');
        var parsed = float.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out var value);
        return parsed && value > 0 ? value : float.NaN;
    }
}
