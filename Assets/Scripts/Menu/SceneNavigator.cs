using UnityEngine;
using UnityEngine.SceneManagement;

public static class SceneNavigator
{
    public static bool GoToMainMenu()
    {
        return Load(MenuScreen.MainMenu, MenuLayout.MainMenuSceneName);
    }

    public static bool GoToLevelMap()
    {
        return Load(MenuScreen.LevelMap, MenuLayout.LevelMapSceneName);
    }

    public static bool GoToGameplay(int levelId, ProgressData progress)
    {
        if (!GameSession.SelectLevel(levelId, progress))
        {
            return false;
        }

        return Load(MenuScreen.Gameplay, MenuLayout.GameplaySceneName);
    }

    public static bool ContinueToGameplay(ProgressData progress)
    {
        int levelId = ProductionProgress.GetContinueLevel(progress);
        return GoToGameplay(levelId, progress);
    }

    private static bool Load(MenuScreen screen, string sceneName)
    {
        if (!GameSession.TryBeginNavigation(screen))
        {
            return false;
        }

        AudioManager.Ensure()?.PlayMusic();

        if (!Application.isPlaying)
        {
            GameSession.CompleteNavigation(screen);
            return true;
        }

        try
        {
            SceneManager.LoadScene(sceneName);
            GameSession.CompleteNavigation(screen);
            return true;
        }
        catch (System.Exception)
        {
            GameSession.CancelNavigation();
            return false;
        }
    }
}
