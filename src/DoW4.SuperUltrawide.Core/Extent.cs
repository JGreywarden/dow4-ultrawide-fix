namespace DoW4.SuperUltrawide.Core;

/// <summary>Tramo de una dimensión en fracciones de su longitud: 0 es el inicio y 1 el final.</summary>
public readonly struct Extent
{
    public Extent(float start, float end)
    {
        Start = start;
        End = end;
    }

    /// <summary>La dimensión entera.</summary>
    public static Extent Full { get; } = new(0, 1);

    public float Start { get; }

    public float End { get; }

    public bool IsFull => Start <= Full.Start && End >= Full.End;

    /// <summary>
    /// Este tramo expresado dentro de un área: su 0 pasa a ser el inicio del área y su 1, el final.
    /// Así conserva su sitio, ya dentro del área centrada, una pieza anclada a un borde de la
    /// pantalla, estirada entre los dos o centrada. Con datos inválidos devuelve el tramo sin cambios.
    /// </summary>
    public Extent Within(Extent area)
    {
        var length = area.End - area.Start;
        var placed = new Extent(area.Start + (Start * length), area.Start + (End * length));
        return float.IsFinite(placed.Start) && float.IsFinite(placed.End) ? placed : this;
    }

    /// <summary>
    /// Este tramo, el de una pieza ya colocada en el área, alargado hasta el borde de la pantalla
    /// por cada lado en el que el juego la había anclado a él. Es el sitio del fondo de la pieza,
    /// que debe seguir llegando al borde aunque su contenido se quede en el área centrada.
    /// </summary>
    public Extent ReachingEdgesOf(Extent original)
    {
        return new Extent(
            original.Start <= Full.Start ? Full.Start : Start,
            original.End >= Full.End ? Full.End : End);
    }
}
