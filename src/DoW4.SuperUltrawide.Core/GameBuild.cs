namespace DoW4.SuperUltrawide.Core;

/// <summary>Identifica la build del juego y dice si el mod se ha probado con ella.</summary>
public static class GameBuild
{
    private const char Separator = '.';
    private const int IdSegments = 2;

    /// <summary>Builds con las que se ha pasado la lista de comprobación manual.</summary>
    public static IReadOnlyList<string> Tested { get; } = new[] { "7015.119086", "7037.119288", "7087.119646", "7153.120364" };

    /// <summary>
    /// Extrae la build del contenido de version.txt, cuya primera línea tiene la forma
    /// "7015.119086.2026-12-04T13-33-01": los dos primeros números la identifican. Devuelve null
    /// si el texto no tiene esa forma.
    /// </summary>
    public static string? Parse(string? versionText)
    {
        var firstLine = (versionText ?? string.Empty).Split('\n')[0].Trim();
        var segments = firstLine.Split(Separator);
        if (segments.Length < IdSegments || !segments.Take(IdSegments).All(IsNumber))
        {
            return null;
        }

        return string.Join(Separator, segments.Take(IdSegments));
    }

    public static bool IsTested(string? build)
    {
        return build is not null && Tested.Contains(build);
    }

    private static bool IsNumber(string text)
    {
        return text.Length > 0 && text.All(character => character is >= '0' and <= '9');
    }
}
