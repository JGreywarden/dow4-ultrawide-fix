using BepInEx;
using BepInEx.Unity.IL2CPP;
using DoW4.SuperUltrawide.Core;
using DoW4.SuperUltrawide.Plugin.Cameras;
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
    private const string Cinematics = "cinemáticas";
    private const string CenteredInterface = "interfaz centrada";
    private const string ArmyPainterCamera = "cámara del pintor";
    private const string WorldMapCamera = "cámara del menú y del mapa de campaña";

    public override void Load()
    {
        var build = GameBuild.Parse(VersionFile.Read());
        Log.LogInfo($"{Name} {PluginVersion.Value}; build del juego: {build ?? UnknownBuild}");
        WarnIfUntested(build);

        var config = new PluginConfig(Config);
        var harmony = new Harmony(Id);
        WarnIfAspectInvalid(config);
        InstallCinematics(config, harmony);
        InstallInterface(config, harmony);
        InstallCameras(config, harmony);
    }

    private void InstallCinematics(PluginConfig config, Harmony harmony)
    {
        Log.LogInfo($"{Cinematics}: {State(config.CinematicsEnabled)}");
        if (config.CinematicsEnabled)
        {
            TryInstall(Cinematics, () => WholeVideoPatch.Install(harmony, Log));
        }
    }

    private void InstallInterface(PluginConfig config, Harmony harmony)
    {
        Log.LogInfo($"{CenteredInterface} en {config.AspectText}; hud: {State(config.IsEnabled(UiFeature.Hud))}; "
            + $"menús: {State(config.IsEnabled(UiFeature.Menus))}; pintor: {State(config.IsEnabled(UiFeature.ArmyPainter))}; "
            + $"pantallas de carga: {State(config.IsEnabled(UiFeature.LoadingScreens))}; "
            + $"mapa de campaña: {State(config.IsEnabled(UiFeature.CampaignMap))}");
        if (config.CentersInterface)
        {
            TryInstall(CenteredInterface, () => CenteredWindowsPatch.Install(harmony, Log, config));
        }
    }

    private void InstallCameras(PluginConfig config, Harmony harmony)
    {
        Log.LogInfo($"hor+ respecto a {config.AspectText}; {ArmyPainterCamera}: {State(config.ArmyPainterCameraEnabled)}; "
            + $"{WorldMapCamera}: {State(config.WorldMapCameraEnabled)}");
        if (config.IsAspectValid && config.ArmyPainterCameraEnabled)
        {
            TryInstall(ArmyPainterCamera, () => ArmyPainterCameraPatch.Install(harmony, Lens(ArmyPainterCamera, config)));
        }

        if (config.IsAspectValid && config.WorldMapCameraEnabled)
        {
            TryInstall(WorldMapCamera, () => WorldMapCameraPatch.Install(harmony, Lens(WorldMapCamera, config)));
        }
    }

    private HorPlusLens Lens(string feature, PluginConfig config)
    {
        return new HorPlusLens(feature, config.Aspect, Log);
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
            // harmony envuelve en su propia excepción la causa real, que es la que dice qué ha cambiado
            var cause = error.GetBaseException();
            Log.LogWarning($"{feature}: sin efecto, no se ha podido instalar ({cause.GetType().Name}: {cause.Message})");
        }
    }

    // sí y no valen para cualquier funcionalidad, sea cual sea el género de su nombre
    private static string State(bool enabled)
    {
        return enabled ? "sí" : "no";
    }

    private void WarnIfAspectInvalid(PluginConfig config)
    {
        if (!config.IsAspectValid)
        {
            Log.LogWarning($"aspecto objetivo inválido (\"{config.AspectText}\"): "
                + "la interfaz y las cámaras quedan como en el juego");
        }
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
