using BepInEx.Configuration;
using DoW4.SuperUltrawide.Core;

namespace DoW4.SuperUltrawide.Plugin;

/// <summary>
/// El aspecto objetivo y un interruptor por funcionalidad, leídos de
/// BepInEx/config/DoW4.SuperUltrawide.cfg.
/// </summary>
internal sealed class PluginConfig
{
    private const string EnabledKey = "Enabled";

    private readonly ConfigEntry<bool> _cinematics;
    private readonly ConfigEntry<string> _targetAspect;
    private readonly Dictionary<UiFeature, ConfigEntry<bool>> _features;

    public PluginConfig(ConfigFile file)
    {
        _cinematics = file.Bind("Cinematics", EnabledKey, true,
            "Muestra los vídeos pregrabados completos, con barras laterales, en vez de recortados.");
        _targetAspect = file.Bind("Interface", "TargetAspect", TargetAspect.Default,
            "Aspecto del área centrada en la que se coloca la interfaz: una proporción (21:9, 16:9, "
            + "3440:1440) o un número (2.37). Con un valor inválido la interfaz queda como en el juego.");
        _features = new Dictionary<UiFeature, ConfigEntry<bool>>
        {
            [UiFeature.Hud] = file.Bind("Hud", EnabledKey, true,
                "Coloca el HUD de partida dentro del área centrada."),
            [UiFeature.Menus] = file.Bind("Menus", EnabledKey, true,
                "Coloca los menús dentro del área centrada."),
            [UiFeature.ArmyPainter] = file.Bind("ArmyPainter", EnabledKey, true,
                "Coloca la interfaz del pintor de ejércitos dentro del área centrada."),
        };
    }

    public bool CinematicsEnabled => _cinematics.Value;

    /// <summary>El aspecto tal como lo ha escrito el usuario, para poder citarlo en el log.</summary>
    public string AspectText => _targetAspect.Value;

    public float Aspect => TargetAspect.Parse(_targetAspect.Value);

    /// <summary>Con el aspecto inválido o todo apagado no hay nada que centrar ni que enganchar.</summary>
    public bool CentersInterface => TargetAspect.IsValid(Aspect) && _features.Values.Any(entry => entry.Value);

    public bool IsEnabled(UiFeature feature)
    {
        return _features.TryGetValue(feature, out var entry) && entry.Value;
    }
}
