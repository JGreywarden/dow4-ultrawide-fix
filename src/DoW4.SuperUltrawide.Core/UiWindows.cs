namespace DoW4.SuperUltrawide.Core;

/// <summary>
/// Reparte las ventanas del juego entre las funcionalidades de interfaz centrada. Es una lista
/// blanca: fundidos, vídeos, marcadores sobre las unidades, tooltips y cualquier
/// ventana que no esté en ella se quedan como están.
/// </summary>
public static class UiWindows
{
    // el fondo negro debe seguir tapando toda la pantalla: solo se centran el texto, la barra de
    // progreso y la lista de jugadores; la ilustración se muestra entera y los degradados que
    // oscurecen el texto y la barra siguen llegando a los bordes de la pantalla
    private static readonly WindowLayout LoadingScreen = new WindowLayout(UiFeature.LoadingScreens,
            "LoreSectionContainer", "MenuModule_LoadingBar", "ParticipatingPlayers")
        .ShowingWhole("BackgroundImage")
        .WithBackgrounds("LoreSectionContainer", "LoreSectionContainer/Shading 2", "MenuModule_LoadingBar");

    // ids con los que el juego registra cada ventana (el nombre de su raíz bajo WindowContainer)
    private static readonly Dictionary<string, WindowLayout> Layouts = new(StringComparer.Ordinal)
    {
        ["InGameHud"] = new(UiFeature.Hud),
        ["PauseFeature"] = new(UiFeature.Hud),
        ["MainMenu"] = new(UiFeature.Menus),
        // la barra superior cruza la pantalla de lado a lado: solo se centran sus botones
        ["MainMenuNavigation"] = new(UiFeature.Menus,
            "MenuBackground/Buttons", "MenuBackground/QuitSettingsVersionModule"),
        ["MenuFooter"] = new(UiFeature.Menus),
        ["PartyLobby"] = new(UiFeature.Menus),
        ["SettingsWindow"] = new(UiFeature.Menus),
        ["ScenarioSelection"] = new(UiFeature.Menus),
        ["ScenarioSetup"] = new(UiFeature.Menus),
        ["LoadSaveGameWindow"] = new(UiFeature.Menus),
        ["SaveGameWindow"] = new(UiFeature.Menus),
        ["LastStandLobbyBrowser"] = new(UiFeature.Menus),
        ["MultiplayerLobbyBrowser"] = new(UiFeature.Menus),
        ["MultiplayerLobby"] = new(UiFeature.Menus),
        ["CampaignMissionSelection"] = new(UiFeature.Menus),
        ["Leaderboard"] = new(UiFeature.Menus),
        ["TLSLeaderboard"] = new(UiFeature.Menus),
        ["Profile"] = new(UiFeature.Menus),
        ["ProfileBadges"] = new(UiFeature.Menus),
        ["Credits"] = new(UiFeature.Menus),
        ["MatchResult"] = new(UiFeature.Menus),
        // sin captura que las confirme (piden otro jugador o acabar una partida): se centran por
        // seguir el mismo montaje que las demás; si alguna no lo sigue, el parche la deja como está
        ["LastStand"] = new(UiFeature.Menus),
        ["LastStandResult"] = new(UiFeature.Menus),
        ["CoOpLobby"] = new(UiFeature.Menus),
        ["ArmyPainter"] = new(UiFeature.ArmyPainter),
        ["LoadingMenu"] = LoadingScreen,
        // mapa de campaña ("crusade" en el código): no se ha visto en el juego. sus paneles y su
        // pantalla de carga se tratan como los demás y, si no siguen el mismo montaje, el parche los
        // deja como están; las vistas que siguen al mapa en 3d (CrusadeWorld, Crusade3DWorld) no se tocan
        ["LoadingCrusadeMenu"] = LoadingScreen,
        ["Crusade"] = new(UiFeature.CampaignMap),
        ["CrusadeSelection"] = new(UiFeature.CampaignMap),
        ["CrusadeInGameMenu"] = new(UiFeature.CampaignMap),
    };

    /// <summary>Devuelve null si la ventana no pertenece a ninguna funcionalidad y no se toca.</summary>
    public static WindowLayout? LayoutOf(string? windowId)
    {
        return windowId is not null && Layouts.TryGetValue(windowId, out var layout) ? layout : null;
    }
}
