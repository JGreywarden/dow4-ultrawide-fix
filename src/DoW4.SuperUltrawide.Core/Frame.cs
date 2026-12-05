namespace DoW4.SuperUltrawide.Core;

/// <summary>Rectángulo dentro de una superficie, con el origen en una de sus esquinas.</summary>
public readonly struct Frame
{
    public Frame(float x, float y, Size size)
    {
        X = x;
        Y = y;
        Size = size;
    }

    public float X { get; }

    public float Y { get; }

    public Size Size { get; }

    public float Width => Size.Width;

    public float Height => Size.Height;

    public static Frame Covering(Size surface)
    {
        return new Frame(0, 0, surface);
    }
}
