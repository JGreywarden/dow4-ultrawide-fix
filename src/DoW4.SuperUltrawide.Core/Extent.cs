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
}
