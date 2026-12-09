namespace DoW4.SuperUltrawide.Core.Tests;

public class UiWindowsTests
{
    private static readonly string[] NavigationBarParts =
    {
        "MenuBackground/Buttons", "MenuBackground/QuitSettingsVersionModule",
    };

    private static readonly string[] LoadingScreenParts =
    {
        "LoreSectionContainer", "MenuModule_LoadingBar", "ParticipatingPlayers",
    };

    [Theory]
    [InlineData("InGameHud", UiFeature.Hud)]
    [InlineData("PauseFeature", UiFeature.Hud)]
    [InlineData("MainMenu", UiFeature.Menus)]
    [InlineData("MainMenuNavigation", UiFeature.Menus)]
    [InlineData("MenuFooter", UiFeature.Menus)]
    [InlineData("PartyLobby", UiFeature.Menus)]
    [InlineData("SettingsWindow", UiFeature.Menus)]
    [InlineData("ScenarioSelection", UiFeature.Menus)]
    [InlineData("ScenarioSetup", UiFeature.Menus)]
    [InlineData("LoadSaveGameWindow", UiFeature.Menus)]
    [InlineData("SaveGameWindow", UiFeature.Menus)]
    [InlineData("LastStandLobbyBrowser", UiFeature.Menus)]
    [InlineData("MultiplayerLobbyBrowser", UiFeature.Menus)]
    [InlineData("MultiplayerLobby", UiFeature.Menus)]
    [InlineData("CampaignMissionSelection", UiFeature.Menus)]
    [InlineData("Leaderboard", UiFeature.Menus)]
    [InlineData("TLSLeaderboard", UiFeature.Menus)]
    [InlineData("Profile", UiFeature.Menus)]
    [InlineData("ProfileBadges", UiFeature.Menus)]
    [InlineData("Credits", UiFeature.Menus)]
    [InlineData("LastStand", UiFeature.Menus)]
    [InlineData("LastStandResult", UiFeature.Menus)]
    [InlineData("CoOpLobby", UiFeature.Menus)]
    [InlineData("MatchResult", UiFeature.Menus)]
    [InlineData("ArmyPainter", UiFeature.ArmyPainter)]
    [InlineData("LoadingMenu", UiFeature.LoadingScreens)]
    [InlineData("LoadingCrusadeMenu", UiFeature.LoadingScreens)]
    [InlineData("Crusade", UiFeature.CampaignMap)]
    [InlineData("CrusadeSelection", UiFeature.CampaignMap)]
    [InlineData("CrusadeInGameMenu", UiFeature.CampaignMap)]
    public void KnownWindowBelongsToItsFeature(string windowId, UiFeature expected)
    {
        Assert.Equal(expected, UiWindows.LayoutOf(windowId)?.Feature);
    }

    [Theory]
    [InlineData("InGameHud")]
    [InlineData("MainMenu")]
    [InlineData("SettingsWindow")]
    [InlineData("ArmyPainter")]
    public void WindowIsCenteredWholeByDefault(string windowId)
    {
        Assert.True(UiWindows.LayoutOf(windowId)?.IsWhole);
    }

    [Fact]
    public void NavigationBarKeepsItsFullWidthAndCentersOnlyItsButtons()
    {
        var layout = UiWindows.LayoutOf("MainMenuNavigation");

        Assert.NotNull(layout);
        Assert.False(layout.IsWhole);
        Assert.Equal(NavigationBarParts, layout.Parts);
    }

    [Theory]
    [InlineData("LoadingMenu")]
    [InlineData("LoadingCrusadeMenu")]
    public void LoadingScreenCentersItsTextAndBarAndShowsItsIllustrationWhole(string windowId)
    {
        var layout = UiWindows.LayoutOf(windowId);

        Assert.NotNull(layout);
        Assert.False(layout.IsWhole);
        Assert.Equal(LoadingScreenParts, layout.Parts);
        Assert.Equal("BackgroundImage", layout.WholeImage);
    }

    [Fact]
    public void LoadingScreenBackgroundsBelongToItsCenteredParts()
    {
        var layout = UiWindows.LayoutOf("LoadingMenu");

        Assert.NotNull(layout);
        Assert.NotEmpty(layout.Backgrounds);
        Assert.All(layout.Backgrounds, path => Assert.Contains(path.Split('/')[0], layout.Parts));
    }

    [Fact]
    public void WindowsCenteredWholeHaveNoBackgroundsToExtend()
    {
        Assert.Empty(UiWindows.LayoutOf("InGameHud")!.Backgrounds);
    }

    [Theory]
    [InlineData("InGameHud")]
    [InlineData("MainMenuNavigation")]
    [InlineData("ArmyPainter")]
    public void OtherWindowsHaveNoImageToShowWhole(string windowId)
    {
        Assert.Null(UiWindows.LayoutOf(windowId)?.WholeImage);
    }

    // ventanas a pantalla completa, ancladas al mundo o que siguen al cursor: centrarlas las rompería
    [Theory]
    [InlineData("BlackScreen")]
    [InlineData("FadeAndWaitOverlay")]
    [InlineData("BlackScreenMessage")]
    [InlineData("SplashScreen")]
    [InlineData("MoviePlayerWindow")]
    [InlineData("DynamicOverheadInfoWindow")]
    [InlineData("DynamicTutorialMarker")]
    [InlineData("BaseTooltip")]
    [InlineData("CrusadeWorld")]
    [InlineData("Crusade3DWorld")]
    public void FullScreenAndWorldWindowsAreNeverTouched(string windowId)
    {
        Assert.Null(UiWindows.LayoutOf(windowId));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("WindowRoot(Clone)")]
    [InlineData("ingamehud")]
    [InlineData(" InGameHud")]
    [InlineData("VentanaDesconocida")]
    public void UnknownWindowIsNotTouched(string? windowId)
    {
        Assert.Null(UiWindows.LayoutOf(windowId));
    }
}
