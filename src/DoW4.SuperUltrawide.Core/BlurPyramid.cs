namespace DoW4.SuperUltrawide.Core;

/// <summary>
/// Tamaños por los que pasa una imagen para difuminarse sin un sombreador propio: se reduce a la
/// mitad varias veces, lo que promedia sus píxeles, y se amplía unas pocas para suavizar el resultado.
/// </summary>
public static class BlurPyramid
{
    /// <summary>Alto a partir del cual la imagen deja de reducirse: cuanto menor, más difuminada.</summary>
    public const float CoarsestHeight = 160f;

    /// <summary>Ampliaciones finales, para que no se distingan los píxeles de la imagen más pequeña.</summary>
    public const int SmoothingSteps = 2;

    private const float Half = 0.5f;
    private const float Twice = 2f;
    private const float SmallestSide = 1f;

    /// <summary>
    /// Devuelve los tamaños en el orden en que se recorren; el último es el de la imagen difuminada.
    /// Ninguno si el tamaño de partida no es válido.
    /// </summary>
    public static IReadOnlyList<Size> Sizes(Size source)
    {
        var sizes = new List<Size>();
        if (!source.IsValid)
        {
            return sizes;
        }

        var current = source;
        while (current.Height > CoarsestHeight)
        {
            sizes.Add(current = Scaled(current, Half));
        }

        for (var step = 0; step < SmoothingSteps; step++)
        {
            sizes.Add(current = Scaled(current, Twice));
        }

        return sizes;
    }

    // las texturas miden píxeles enteros y al menos uno por lado
    private static Size Scaled(Size size, float factor)
    {
        return new Size(WholePixels(size.Width * factor), WholePixels(size.Height * factor));
    }

    private static float WholePixels(float length)
    {
        return Math.Max(SmallestSide, (float)Math.Floor(length));
    }
}
