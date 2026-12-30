using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public enum MenuScreen
{
    None = 0,
    MainMenu = 1,
    LevelMap = 2,
    Gameplay = 3
}

public static partial class GameSession
{
    [AutoStaticsCleanup] private static int selectedLevelId;
    [AutoStaticsCleanup] private static int lastProductionLevelId = ProductionProgress.FirstLevelId;
    [AutoStaticsCleanup] private static MenuScreen currentScreen;
    [AutoStaticsCleanup] private static bool navigating;
    [AutoStaticsCleanup] private static bool hasExplicitSelection;

    public static int SelectedLevelId => selectedLevelId;
    public static int LastProductionLevelId => lastProductionLevelId;
    public static MenuScreen CurrentScreen => currentScreen;
    public static bool IsNavigating => navigating;
    public static bool HasExplicitSelection => hasExplicitSelection;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        ResetForTests();
    }

    public static void ResetForTests()
    {
        selectedLevelId = 0;
        lastProductionLevelId = ProductionProgress.FirstLevelId;
        currentScreen = MenuScreen.None;
        navigating = false;
        hasExplicitSelection = false;
    }

    public static void RememberProductionLevel(int levelId)
    {
        if (ProductionProgress.IsProductionLevel(levelId))
        {
            lastProductionLevelId = levelId;
        }
    }

    public static bool SelectLevel(int levelId, ProgressData progress)
    {
        if (!ProductionProgress.CanStart(levelId, progress))
        {
            return false;
        }

        selectedLevelId = levelId;
        hasExplicitSelection = true;
        RememberProductionLevel(levelId);
        return true;
    }

    public static int ResolveGameplayStartLevel(ProgressData progress)
    {
        if (hasExplicitSelection && ProductionProgress.CanStart(selectedLevelId, progress))
        {
            return selectedLevelId;
        }

        return ProductionProgress.GetContinueLevel(progress);
    }

    public static bool TryBeginNavigation(MenuScreen target)
    {
        if (navigating)
        {
            return false;
        }

        if (target == MenuScreen.None)
        {
            return false;
        }

        if (currentScreen == target && Application.isPlaying)
        {
            return false;
        }

        navigating = true;
        return true;
    }

    public static void CompleteNavigation(MenuScreen screen)
    {
        currentScreen = screen;
        navigating = false;
    }

    public static void CancelNavigation()
    {
        navigating = false;
    }

    public static void MarkScreen(MenuScreen screen)
    {
        currentScreen = screen;
        navigating = false;
    }
}
