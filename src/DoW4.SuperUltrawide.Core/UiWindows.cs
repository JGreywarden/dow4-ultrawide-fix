namespace DoW4.SuperUltrawide.Core;

/// <summary>
/// Reparte las ventanas del juego entre las funcionalidades de interfaz centrada. Es una lista
/// blanca: fundidos, pantallas de carga, vídeos, marcadores sobre las unidades, tooltips y cualquier
/// ventana que no esté en ella se quedan como están.
/// </summary>
public static class UiWindows
{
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
        // sin captura que las confirme (piden otro jugador o acabar una partida): se centran por
        // seguir el mismo montaje que las demás; si alguna no lo sigue, el parche la deja como está
        ["LastStand"] = new(UiFeature.Menus),
        ["LastStandResult"] = new(UiFeature.Menus),
        ["CoOpLobby"] = new(UiFeature.Menus),
        ["MatchResult"] = new(UiFeature.Menus),
        ["ArmyPainter"] = new(UiFeature.ArmyPainter),
    };

    /// <summary>Devuelve null si la ventana no pertenece a ninguna funcionalidad y no se toca.</summary>
    public static WindowLayout? LayoutOf(string? windowId)
    {
        return windowId is not null && Layouts.TryGetValue(windowId, out var layout) ? layout : null;
    }
}
