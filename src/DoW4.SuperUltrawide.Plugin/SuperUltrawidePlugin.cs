using BepInEx;
using BepInEx.Unity.IL2CPP;
using DoW4.SuperUltrawide.Core;
using DoW4.SuperUltrawide.Plugin.Cinematics;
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
        Log.LogInfo($"cinemáticas: {(config.CinematicsEnabled ? "activadas" : "desactivadas")}");
        if (config.CinematicsEnabled)
        {
            InstallCinematics();
        }
    }

    // fallo seguro: si el juego ha cambiado y el parche no encuentra su objetivo, se avisa y se sigue
    private void InstallCinematics()
    {
        try
        {
            WholeVideoPatch.Install(new Harmony(Id), Log);
        }
        catch (Exception error)
        {
            Log.LogWarning($"cinemáticas desactivadas: {error.GetType().Name}: {error.Message}");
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
