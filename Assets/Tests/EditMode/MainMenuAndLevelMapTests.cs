using System.Collections.Generic;
using System.IO;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

public class MainMenuAndLevelMapTests
{
    private readonly List<Object> ownedObjects = new List<Object>();
    private string originalProgress;
    private bool hadLanguage;
    private int originalLanguage;

    [SetUp]
    public void SetUp()
    {
        hadLanguage = GamePrefs.Current.HasKey(GameLocalization.LanguageKey);
        originalLanguage = GamePrefs.Current.GetInt(GameLocalization.LanguageKey, (int)GameLanguage.Turkish);
        GameLocalization.SetLanguage(GameLanguage.Turkish);
        GameSession.ResetForTests();
        MenuSettingsHook.ResetForTests();
        originalProgress = GamePrefs.Current.GetString(PlayerPrefsProgressStore.DefaultKey, string.Empty);
        GamePrefs.Current.DeleteKey(PlayerPrefsProgressStore.DefaultKey);
        GamePrefs.Current.Save();
    }

    [TearDown]
    public void TearDown()
    {
        RestoreLanguage();
        GameSession.ResetForTests();
        MenuSettingsHook.ResetForTests();
        RestoreProgress(originalProgress);
        for (int i = ownedObjects.Count - 1; i >= 0; i--)
        {
            if (ownedObjects[i] != null)
            {
                Object.DestroyImmediate(ownedObjects[i]);
            }
        }

        ownedObjects.Clear();
        DestroyNamed(MenuLayout.MainMenuCanvasName);
        DestroyNamed(MenuLayout.LevelMapCanvasName);
        DestroyNamed(MenuLayout.EventSystemName);
        DestroyNamed(HudLayout.CanvasName);
        DestroyNamed(HudLayout.EventSystemName);
        DestroyNamed("MainMenuController");
        DestroyNamed("LevelMapController");
        DestroyNamed("MenuCamera");
        DestroyNamed(SettingsLayout.PanelName);
        DestroyNamed(AudioLayout.ManagerObjectName);
    }

    [Test]
    public void NewPlayer_StartsLevelOne()
    {
        ProgressData data = ProgressData.CreateDefault();
        Assert.AreEqual(1, ProductionProgress.GetContinueLevel(data));
        Assert.AreEqual(1, GameSession.ResolveGameplayStartLevel(data));
        Assert.IsTrue(ProductionProgress.CanStart(1, data));
        Assert.IsFalse(ProductionProgress.CanStart(2, data));
    }

    [Test]
    public void Continue_SelectsLatestUnlockedLevel()
    {
        ProgressData data = ProgressData.CreateDefault();
        data.RecordWin(1, 800, 2, 2);
        data.RecordWin(2, 900, 3, 3);
        Assert.AreEqual(3, ProductionProgress.GetContinueLevel(data));
        Assert.AreEqual(3, GameSession.ResolveGameplayStartLevel(data));

        Assert.IsTrue(GameSession.SelectLevel(2, data));
        Assert.AreEqual(2, GameSession.ResolveGameplayStartLevel(data));
    }

    [Test]
    public void LockedLevel_IsRejected()
    {
        GamePrefs.Current.DeleteKey(PlayerPrefsProgressStore.DefaultKey);
        GamePrefs.Current.Save();
        ProgressData data = ProgressData.CreateDefault();
        Assert.IsFalse(ProductionProgress.CanStart(4, data));
        Assert.IsFalse(GameSession.SelectLevel(4, data));
        Assert.IsFalse(SceneNavigator.GoToGameplay(4, data));
        Assert.AreNotEqual(MenuScreen.Gameplay, GameSession.CurrentScreen);

        GameObject host = new GameObject("LevelMapController");
        ownedObjects.Add(host);
        LevelMapController map = host.AddComponent<LevelMapController>();
        map.BuildIfNeeded();
        Assert.IsFalse(map.TryStartLevel(4));
        LevelNodeView locked = map.GetNode(4);
        Assert.IsNotNull(locked);
        Assert.IsFalse(locked.IsUnlocked);
        Assert.IsFalse(locked.IsInteractable);
        Assert.IsTrue(locked.UsesLockedArtwork);
        Assert.AreEqual("4", locked.DisplayedNumber);
    }

    [Test]
    public void CompletedLevel_CanBeReplayed()
    {
        ProgressData data = ProgressData.CreateDefault();
        data.RecordWin(1, 1200, 3, 2);
        Assert.IsTrue(ProductionProgress.IsCompleted(data, 1));
        Assert.IsTrue(ProductionProgress.CanStart(1, data));
        Assert.IsTrue(GameSession.SelectLevel(1, data));
        Assert.AreEqual(1, GameSession.SelectedLevelId);
    }

    [Test]
    public void LevelMap_ShowsRealStarsOutOfThirty()
    {
        GamePrefs.Current.DeleteKey(PlayerPrefsProgressStore.DefaultKey);
        ProgressSaveService save = new ProgressSaveService(new PlayerPrefsProgressStore());
        save.RecordWin(1, 1400, 3, 2);
        save.RecordWin(2, 800, 2, 3);

        GameObject host = new GameObject("LevelMapController");
        ownedObjects.Add(host);
        LevelMapController map = host.AddComponent<LevelMapController>();
        map.Rebuild();
        map.Refresh();

        Assert.AreEqual(10, map.VisibleNodeCount);
        Assert.AreEqual(5, map.DisplayedTotalStars);
        Assert.AreEqual("5 / 30", map.DisplayedStars);
        Assert.AreEqual(3, map.GetNode(1).DisplayedStars);
        Assert.AreEqual(2, map.GetNode(2).DisplayedStars);
        Assert.AreEqual(0, map.GetNode(3).DisplayedStars);
        Assert.AreEqual("1", map.GetNode(1).DisplayedNumber);
        Assert.AreEqual(3, map.HighlightedLevelId);
        Assert.IsTrue(map.GetNode(3).IsHighlighted);
        Assert.AreEqual(ProductionProgress.MaxTotalStars, 30);
    }

    [Test]
    public void ProgressPersistence_RestoresStarsAndUnlocks()
    {
        MemoryProgressStore store = new MemoryProgressStore();
        ProgressSaveService writer = new ProgressSaveService(store);
        writer.RecordWin(1, 1500, 3, 2);
        writer.RecordWin(2, 1100, 2, 3);

        ProgressSaveService reader = new ProgressSaveService(store);
        Assert.AreEqual(3, ProductionProgress.GetContinueLevel(reader.Data));
        Assert.AreEqual(5, ProductionProgress.GetTotalStars(reader.Data));
        Assert.AreEqual(3, ProductionProgress.GetBestStars(reader.Data, 1));
        Assert.AreEqual(2, ProductionProgress.GetBestStars(reader.Data, 2));
        Assert.IsTrue(ProductionProgress.CanStart(3, reader.Data));
        Assert.IsFalse(ProductionProgress.CanStart(4, reader.Data));
    }

    [Test]
    public void ProductionFilter_ExcludesDevelopmentLevel9001()
    {
        int[] ids = ProductionProgress.GetProductionLevelIds();
        Assert.AreEqual(10, ids.Length);
        CollectionAssert.DoesNotContain(ids, FrozenTileTestLibrary.DevelopmentLevelId);
        Assert.IsFalse(ProductionProgress.IsProductionLevel(9001));
        Assert.IsTrue(ProductionProgress.IsDevelopmentLevel(9001));
        Assert.IsFalse(ProductionProgress.CanStart(9001, ProgressData.CreateDefault()));

        ProgressData data = ProgressData.CreateDefault();
        data.highestUnlockedLevelId = 10;
        Assert.AreEqual(10, ProductionProgress.GetContinueLevel(data));
        Assert.AreNotEqual(9001, GameSession.ResolveGameplayStartLevel(data));
    }

    [Test]
    public void NavigationState_TracksScreensAndRejectsDuplicates()
    {
        Assert.AreEqual(MenuScreen.None, GameSession.CurrentScreen);
        Assert.IsTrue(SceneNavigator.GoToMainMenu());
        Assert.AreEqual(MenuScreen.MainMenu, GameSession.CurrentScreen);
        Assert.IsFalse(GameSession.IsNavigating);

        Assert.IsTrue(GameSession.TryBeginNavigation(MenuScreen.LevelMap));
        Assert.IsTrue(GameSession.IsNavigating);
        Assert.IsFalse(GameSession.TryBeginNavigation(MenuScreen.Gameplay));
        Assert.IsFalse(SceneNavigator.GoToLevelMap());
        GameSession.CompleteNavigation(MenuScreen.LevelMap);
        Assert.AreEqual(MenuScreen.LevelMap, GameSession.CurrentScreen);

        Assert.IsTrue(SceneNavigator.GoToMainMenu());
        Assert.AreEqual(MenuScreen.MainMenu, GameSession.CurrentScreen);
    }

    [Test]
    public void RestartRouting_ReplaysActualCurrentLevelAndKeepsDevelopmentIsolated()
    {
        GameManager gameManager = CreateGameManagerWithBoard();
        GamePrefs.Current.DeleteKey(PlayerPrefsProgressStore.DefaultKey);
        GamePrefs.Current.Save();
        gameManager.StartLevel(1);
        Assert.AreEqual(1, gameManager.CurrentLevelId);
        gameManager.RestartLevel();
        Assert.AreEqual(1, gameManager.CurrentLevelId);
        Assert.AreEqual(1, gameManager.Session.Level.levelId);
        Assert.IsFalse(gameManager.IsDevelopmentTestMode);

        gameManager.StartDevelopmentLevel(DefaultLevelLibrary.Create(1));
        gameManager.RestartLevel();
        Assert.AreEqual(1, gameManager.Session.Level.levelId);
        Assert.AreNotEqual(FrozenTileTestLibrary.DevelopmentLevelId, gameManager.Session.Level.levelId);

        gameManager.StartFrozenTileTest();
        Assert.AreEqual(FrozenTileTestLibrary.DevelopmentLevelId, gameManager.Session.Level.levelId);
        gameManager.RestartLevel();
        Assert.AreEqual(FrozenTileTestLibrary.DevelopmentLevelId, gameManager.Session.Level.levelId);
        Assert.IsTrue(gameManager.IsDevelopmentTestMode);

        gameManager.RestoreNormalGameplay();
        Assert.IsFalse(gameManager.IsDevelopmentTestMode);
        Assert.AreEqual(1, gameManager.CurrentLevelId);
        Assert.AreEqual(1, gameManager.Session.Level.levelId);

        Assert.AreEqual(1, ProductionProgress.ResolveReplayLevel(9001, 1, ProgressData.CreateDefault()));
    }

    [Test]
    public void SetupBuilders_PreventDuplicateMenuObjects()
    {
        GameObject menuHost = new GameObject("MainMenuController");
        ownedObjects.Add(menuHost);
        MainMenuController menu = menuHost.AddComponent<MainMenuController>();
        menu.Rebuild();
        menu.Rebuild();
        Assert.AreEqual(1, MainMenuController.CountControllers());
        Assert.AreEqual(1, MenuUiFactory.CountNamed(MenuLayout.MainMenuCanvasName));
        Assert.AreEqual(1, MenuUiFactory.CountNamed("PlayButton"));
        Assert.AreEqual(1, MenuUiFactory.CountNamed("LevelsButton"));
        Assert.AreEqual(1, MenuUiFactory.CountNamed("SettingsButton"));
        Assert.AreEqual("OYNA", menu.DisplayedPlayLabel);
        Assert.AreEqual("SEVİYELER", menu.DisplayedLevelsLabel);
        Assert.IsTrue(menu.HasSettingsHook);

        Object.DestroyImmediate(menuHost);
        DestroyNamed(MenuLayout.MainMenuCanvasName);

        GameObject mapHost = new GameObject("LevelMapController");
        ownedObjects.Add(mapHost);
        LevelMapController map = mapHost.AddComponent<LevelMapController>();
        map.Rebuild();
        map.Rebuild();
        Assert.AreEqual(1, LevelMapController.CountControllers());
        Assert.AreEqual(1, MenuUiFactory.CountNamed(MenuLayout.LevelMapCanvasName));
        Assert.AreEqual(1, MenuUiFactory.CountNamed("HomeButton"));
        Assert.AreEqual(1, MenuUiFactory.CountNamed("LevelNode1"));
        Assert.AreEqual(1, MenuUiFactory.CountNamed("LevelNode10"));
        Assert.AreEqual(0, MenuUiFactory.CountNamed("LevelNode9001"));
        Assert.AreEqual("KRALLIK YOLCULUĞU", map.DisplayedTitle);
    }

    [Test]
    public void Localization_SupportsTurkishAndEnglishMenuLabels()
    {
        GameLocalization.SetLanguage(GameLanguage.Turkish);
        Assert.AreEqual("OYNA", GameLocalization.Get(LocKeys.Play));
        Assert.AreEqual("SEVİYELER", GameLocalization.Get(LocKeys.Levels));
        Assert.AreEqual("KRALLIK YOLCULUĞU", GameLocalization.Get(LocKeys.KingdomJourney));
        Assert.AreEqual("ANA MENÜ", GameLocalization.Get(LocKeys.MainMenu).ToUpperInvariant());
        Assert.AreEqual("Ana Menü", GameLocalization.Get(LocKeys.MainMenu));

        GameLocalization.SetLanguage(GameLanguage.English);
        Assert.AreEqual("PLAY", GameLocalization.Get(LocKeys.Play));
        Assert.AreEqual("LEVELS", GameLocalization.Get(LocKeys.Levels));
        Assert.AreEqual("KINGDOM JOURNEY", GameLocalization.Get(LocKeys.KingdomJourney));
        Assert.AreEqual("Main Menu", GameLocalization.Get(LocKeys.MainMenu));
    }

    [Test]
    public void MenuArtwork_OriginalsExistAndUiCopiesHaveTransparentCorners()
    {
        for (int i = 0; i < MenuArt.OriginalArtworkPaths.Length; i++)
        {
            Assert.IsTrue(File.Exists(MenuArt.OriginalArtworkPaths[i]), MenuArt.OriginalArtworkPaths[i]);
        }

        AssertTransparentCorners(MenuArt.LogoUiPath);
        AssertTransparentCorners(MenuArt.MenuButtonUiPath);
        AssertTransparentCorners(MenuArt.LevelNodeUiPath);
        AssertTransparentCorners(MenuArt.LevelNodeLockedUiPath);
        AssertTransparentCorners(MenuArt.SettingsUiPath);
        AssertTransparentCorners(MenuArt.HomeUiPath);

        Vector2 cover = MenuLayout.CoverSize(MenuLayout.BackgroundPixelSize, new Vector2(1080f, 1920f));
        Assert.IsTrue(MenuLayout.PreservesAspect(MenuLayout.BackgroundPixelSize, cover));
        Assert.GreaterOrEqual(cover.x, 1080f);
        Assert.GreaterOrEqual(cover.y, 1920f);
        Assert.AreEqual(10, MenuLayout.LevelNodeNormalizedPositions.Length);
        Assert.Less(MenuLayout.LevelNodeNormalizedPositions[0].y, MenuLayout.LevelNodeNormalizedPositions[9].y);
    }

    [Test]
    public void MenuPolish_KeepsLogoLayoutAndLockedNumbersReadable()
    {
        Assert.AreEqual(new Vector2(820f, 410f), MenuLayout.LogoMaxSize);
        Assert.Greater(MenuLayout.LogoAnchorY, 0.70f);
        Assert.Greater(MenuLayout.PlayButtonSize.x, MenuLayout.LevelsButtonSize.x);
        Assert.Greater(MenuLayout.PlayButtonSize.y, MenuLayout.LevelsButtonSize.y);
        Assert.Greater(MenuLayout.LevelNodeSize.x, 148f);

        float minDistance = float.MaxValue;
        for (int i = 0; i < MenuLayout.LevelNodeNormalizedPositions.Length; i++)
        {
            for (int j = i + 1; j < MenuLayout.LevelNodeNormalizedPositions.Length; j++)
            {
                Vector2 a = MenuLayout.LevelNodeNormalizedPositions[i];
                Vector2 b = MenuLayout.LevelNodeNormalizedPositions[j];
                float dx = (a.x - b.x) * MenuLayout.ReferenceResolution.x;
                float dy = (a.y - b.y) * MenuLayout.ReferenceResolution.y;
                minDistance = Mathf.Min(minDistance, Mathf.Sqrt(dx * dx + dy * dy));
            }
        }

        Assert.Greater(minDistance, MenuLayout.LevelNodeSize.x);

        GameObject menuHost = new GameObject("MainMenuController");
        ownedObjects.Add(menuHost);
        MainMenuController menu = menuHost.AddComponent<MainMenuController>();
        menu.Rebuild();
        Transform logo = GameObject.Find("GemoraLogo")?.transform;
        Assert.IsNotNull(logo);
        Assert.AreEqual(MenuLayout.LogoAnchorY, logo.GetComponent<RectTransform>().anchorMin.y, 0.001f);
        CanvasGroup logoGroup = logo.GetComponent<CanvasGroup>();
        Assert.IsNotNull(logoGroup);
        Assert.AreEqual(1f, logoGroup.alpha, 0.001f);

        GamePrefs.Current.DeleteKey(PlayerPrefsProgressStore.DefaultKey);
        GamePrefs.Current.Save();
        GameObject mapHost = new GameObject("LevelMapController");
        ownedObjects.Add(mapHost);
        LevelMapController map = mapHost.AddComponent<LevelMapController>();
        map.Rebuild();
        Assert.AreEqual(1, MenuUiFactory.CountNamed("MapStarIcon"));
        Assert.AreEqual("4", map.GetNode(4).DisplayedNumber);
        Assert.IsFalse(map.GetNode(4).IsInteractable);
        Assert.AreEqual("KRALLIK YOLCULUĞU", map.DisplayedTitle);
    }

    private void AssertTransparentCorners(string path)
    {
        Assert.IsTrue(File.Exists(path), path);
        byte[] bytes = File.ReadAllBytes(path);
        Texture2D texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        ownedObjects.Add(texture);
        Assert.IsTrue(texture.LoadImage(bytes), path);
        Assert.AreEqual(0, texture.GetPixel(0, 0).a, path);
        Assert.AreEqual(0, texture.GetPixel(texture.width - 1, 0).a, path);
        Assert.AreEqual(0, texture.GetPixel(0, texture.height - 1).a, path);
        Assert.AreEqual(0, texture.GetPixel(texture.width - 1, texture.height - 1).a, path);
    }

    private GameManager CreateGameManagerWithBoard()
    {
        BoardManager board = CreateBoardManager();
        GameObject host = new GameObject("MenuTestGameManager");
        ownedObjects.Add(host);
        GameManager gameManager = host.AddComponent<GameManager>();
        SetPrivate(gameManager, "boardManager", board);
        SetPrivate(gameManager, "lockPortraitOrientation", false);
        InvokePrivate(gameManager, "Awake");
        InvokePrivate(gameManager, "OnEnable");
        return gameManager;
    }

    private BoardManager CreateBoardManager()
    {
        GameObject tile = new GameObject("MenuTestTile");
        tile.AddComponent<SpriteRenderer>();
        ownedObjects.Add(tile);

        GameObject gem = new GameObject("MenuTestGem");
        gem.AddComponent<SpriteRenderer>();
        gem.AddComponent<CircleCollider2D>();
        gem.AddComponent<Gem>();
        ownedObjects.Add(gem);

        GameObject gemPopEffect = new GameObject("MenuTestPop");
        gemPopEffect.AddComponent<ParticleSystem>();
        gemPopEffect.AddComponent<PooledParticleEffect>();
        ownedObjects.Add(gemPopEffect);

        GameObject host = new GameObject("MenuTestBoard");
        host.SetActive(false);
        ownedObjects.Add(host);
        BoardManager board = host.AddComponent<BoardManager>();
        VisualEffectsController visualEffects = host.AddComponent<VisualEffectsController>();
        visualEffects.GemPopEffectPrefab = gemPopEffect;
        SetPrivate(board, "tilePrefab", tile);
        SetPrivate(board, "gemPrefab", gem);
        SetPrivate(board, "gemPopEffectPrefab", gemPopEffect);
        SetPrivate(board, "swapDuration", 0f);
        SetPrivate(board, "fallDuration", 0f);
        SetPrivate(board, "refillDuration", 0f);
        SetPrivate(board, "postClearDelay", 0f);
        SetPrivate(board, "postRefillDelay", 0f);
        host.SetActive(true);
        InvokePrivate(board, "Awake");
        return board;
    }

    private void RestoreLanguage()
    {
        if (hadLanguage)
        {
            GamePrefs.Current.SetInt(GameLocalization.LanguageKey, originalLanguage);
        }
        else
        {
            GamePrefs.Current.DeleteKey(GameLocalization.LanguageKey);
        }

        GamePrefs.Current.Save();
        GameLocalization.LoadSavedLanguage();
    }

    private static void RestoreProgress(string original)
    {
        if (string.IsNullOrEmpty(original))
        {
            GamePrefs.Current.DeleteKey(PlayerPrefsProgressStore.DefaultKey);
        }
        else
        {
            GamePrefs.Current.SetString(PlayerPrefsProgressStore.DefaultKey, original);
        }

        GamePrefs.Current.Save();
    }

    private static void DestroyNamed(string objectName)
    {
        GameObject[] objects = Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include);
        for (int i = 0; i < objects.Length; i++)
        {
            if (objects[i] != null && objects[i].name == objectName)
            {
                Object.DestroyImmediate(objects[i]);
            }
        }
    }

    private static void SetPrivate(object target, string fieldName, object value)
    {
        FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.IsNotNull(field, fieldName);
        field.SetValue(target, value);
    }

    private static void InvokePrivate(object target, string methodName)
    {
        MethodInfo method = target.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.IsNotNull(method, methodName);
        method.Invoke(target, null);
    }
}
