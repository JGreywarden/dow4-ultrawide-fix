using BepInEx;
using BepInEx.Unity.IL2CPP;
using DoW4.SuperUltrawide.Core;
using DoW4.SuperUltrawide.Plugin.Cinematics;
using DoW4.SuperUltrawide.Plugin.Ui;
using HarmonyLib;

namespace DoW4.SuperUltrawide.Plugin;

[BepInPlugin(Id, Name, PluginVersion.Value)]
public sealed class SuperUltrawidePlugin : BasePlugin
{
    private const string Id = "DoW4.SuperUltrawide";
    private const string Name = "DoW4 Super Ultrawide";
    private const string UnknownBuild = "desconocida";

    public override void Load()
    {
        var build = GameBuild.Parse(VersionFile.Read());
        Log.LogInfo($"{Name} {PluginVersion.Value}; build del juego: {build ?? UnknownBuild}");
        WarnIfUntested(build);

        var config = new PluginConfig(Config);
        var harmony = new Harmony(Id);
        Log.LogInfo($"cinemáticas: {(config.CinematicsEnabled ? "activadas" : "desactivadas")}");
        if (config.CinematicsEnabled)
        {
            TryInstall("cinemáticas", () => WholeVideoPatch.Install(harmony, Log));
        }

        ReportInterface(config);
        if (config.CentersInterface)
        {
            TryInstall("interfaz centrada", () => CenteredWindowsPatch.Install(harmony, Log, config));
        }
    }

    // fallo seguro: si el juego ha cambiado y el parche no encuentra su objetivo, se avisa y se sigue
    private void TryInstall(string feature, Action install)
    {
        try
        {
            install();
        }
        catch (Exception error)
        {
            Log.LogWarning($"{feature} desactivada: {error.GetType().Name}: {error.Message}");
        }
    }

    private void ReportInterface(PluginConfig config)
    {
        if (!TargetAspect.IsValid(config.Aspect))
        {
            Log.LogWarning($"aspecto objetivo inválido (\"{config.AspectText}\"): la interfaz queda como en el juego");
        }

        Log.LogInfo($"interfaz centrada en {config.AspectText}; hud: {State(config, UiFeature.Hud)}; "
            + $"menús: {State(config, UiFeature.Menus)}; pintor: {State(config, UiFeature.ArmyPainter)}");
    }

    private static string State(PluginConfig config, UiFeature feature)
    {
        return config.IsEnabled(feature) ? "activado" : "desactivado";
    }

    private void WarnIfUntested(string? build)
    {
        if (GameBuild.IsTested(build))
        {
            return;
        }

        var tested = string.Join(", ", GameBuild.Tested);
        Log.LogWarning($"build del juego no probada con este mod (probadas: {tested}); puede fallar algo");
    }
}
