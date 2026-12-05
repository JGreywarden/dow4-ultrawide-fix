namespace DoW4.SuperUltrawide.Core;

/// <summary>Ancho y alto de una pantalla, un vídeo o cualquier superficie rectangular.</summary>
public readonly struct Size
{
    public Size(float width, float height)
    {
        Width = width;
        Height = height;
    }

    public float Width { get; }

    public float Height { get; }

    public float Aspect => Width / Height;

    // una ventana minimizada o un vídeo sin cargar pueden informar de tamaños nulos
    public bool IsValid => IsPositive(Width) && IsPositive(Height);

    private static bool IsPositive(float value)
    {
        return float.IsFinite(value) && value > 0;
    }
}
