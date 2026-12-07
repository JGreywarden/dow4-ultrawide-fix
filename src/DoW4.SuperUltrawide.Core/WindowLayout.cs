namespace DoW4.SuperUltrawide.Core;

/// <summary>Cómo se coloca una ventana del juego dentro del área centrada.</summary>
public sealed class WindowLayout
{
    public WindowLayout(UiFeature feature, params string[] parts)
        : this(feature, parts, null)
    {
    }

    private WindowLayout(UiFeature feature, IReadOnlyList<string> parts, string? wholeImage)
    {
        Feature = feature;
        Parts = parts;
        WholeImage = wholeImage;
    }

    public UiFeature Feature { get; }

    /// <summary>
    /// Rutas, relativas al contenido de la ventana, de las piezas que se llevan al área centrada
    /// mientras el resto sigue ocupando toda la pantalla. Si no hay ninguna, se centra el contenido entero.
    /// </summary>
    public IReadOnlyList<string> Parts { get; }

    /// <summary>
    /// Ruta de la imagen que el juego agranda hasta cubrir la pantalla, recortándola, y que debe verse
    /// entera, con barras a los lados. Null si la ventana no tiene ninguna.
    /// </summary>
    public string? WholeImage { get; }

    /// <summary>
    /// La ventana entera vive en el área centrada, como si la pantalla acabara en sus bordes: lo que
    /// el juego esconde deslizándolo fuera de la pantalla debe recortarse ahí.
    /// </summary>
    public bool IsWhole => Parts.Count == 0;

    /// <summary>El mismo reparto, con una imagen que debe verse entera.</summary>
    public WindowLayout ShowingWhole(string imagePath)
    {
        return new WindowLayout(Feature, Parts, imagePath);
    }
}
