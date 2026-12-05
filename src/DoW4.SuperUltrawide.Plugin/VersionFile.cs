using BepInEx;

namespace DoW4.SuperUltrawide.Plugin;

internal static class VersionFile
{
    private const string Name = "version.txt";

    /// <summary>Contenido de version.txt, o null si no se puede leer.</summary>
    public static string? Read()
    {
        // el archivo está en la raíz de la instalación, un nivel por encima del ejecutable
        var path = Path.Combine(Paths.GameRootPath, "..", Name);
        try
        {
            return File.ReadAllText(path);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }
}
