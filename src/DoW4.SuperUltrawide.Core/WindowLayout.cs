namespace DoW4.SuperUltrawide.Core;

/// <summary>Cómo se coloca una ventana del juego dentro del área centrada.</summary>
public sealed class WindowLayout
{
    public WindowLayout(UiFeature feature, params string[] parts)
    {
        Feature = feature;
        Parts = parts;
    }

    public UiFeature Feature { get; }

    /// <summary>
    /// Rutas, relativas al contenido de la ventana, de las piezas que se centran mientras el resto
    /// sigue ocupando toda la pantalla. Si no hay ninguna, se centra el contenido entero.
    /// </summary>
    public IReadOnlyList<string> Parts { get; }

    /// <summary>
    /// La ventana entera vive en el área centrada, como si la pantalla acabara en sus bordes: lo que
    /// el juego esconde deslizándolo fuera de la pantalla debe recortarse ahí.
    /// </summary>
    public bool IsWhole => Parts.Count == 0;
}
