using BepInEx.Configuration;

namespace DoW4.SuperUltrawide.Plugin;

/// <summary>Un interruptor por funcionalidad, leído de BepInEx/config/DoW4.SuperUltrawide.cfg.</summary>
internal sealed class PluginConfig
{
    private const string EnabledKey = "Enabled";

    private readonly ConfigEntry<bool> _cinematics;

    public PluginConfig(ConfigFile file)
    {
        _cinematics = file.Bind("Cinematics", EnabledKey, true,
            "Muestra los vídeos pregrabados completos, con barras laterales, en vez de recortados.");
    }

    public bool CinematicsEnabled => _cinematics.Value;
}
