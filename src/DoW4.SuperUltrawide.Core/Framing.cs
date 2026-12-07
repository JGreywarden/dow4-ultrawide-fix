namespace DoW4.SuperUltrawide.Core;

/// <summary>
/// Cálculo de marcos centrados. Ante datos inválidos devuelve la superficie entera, que equivale
/// a no tocar nada: el mod nunca debe empeorar lo que hace el juego.
/// </summary>
public static class Framing
{
    private const float Half = 0.5f;

    /// <summary>
    /// Mayor marco con el aspecto objetivo, centrado en la pantalla. Si la pantalla no es más ancha
    /// que el objetivo se devuelve entera, porque estrechar la interfaz no aporta nada.
    /// </summary>
    public static Frame Centered(Size screen, float targetAspect)
    {
        var target = new Size(targetAspect, 1);
        if (!screen.IsValid || !target.IsValid || screen.Aspect <= targetAspect)
        {
            return Frame.Covering(screen);
        }

        return Fit(target, screen);
    }

    /// <summary>
    /// Tramo horizontal de la pantalla que ocupa el marco de <see cref="Centered"/>, en fracciones de
    /// su ancho: la forma en que una interfaz anclada a la pantalla expresa ese marco. Con datos
    /// inválidos o una pantalla no más ancha que el objetivo es el ancho entero.
    /// </summary>
    public static Extent CenteredExtent(Size screen, float targetAspect)
    {
        if (!screen.IsValid)
        {
            return Extent.Full;
        }

        var frame = Centered(screen, targetAspect);
        return new Extent(frame.X / screen.Width, (frame.X + frame.Width) / screen.Width);
    }

    /// <summary>
    /// Encaja el contenido entero en el contenedor, sin recortarlo, al mayor tamaño posible y
    /// centrado. Lo que sobra queda como barras a los lados o arriba y abajo.
    /// </summary>
    public static Frame Fit(Size content, Size container)
    {
        if (!content.IsValid || !container.IsValid)
        {
            return Frame.Covering(container);
        }

        var scale = Math.Min(container.Width / content.Width, container.Height / content.Height);
        var fitted = new Size(content.Width * scale, content.Height * scale);
        var x = (container.Width - fitted.Width) * Half;
        var y = (container.Height - fitted.Height) * Half;
        return new Frame(x, y, fitted);
    }
}
