using System.Collections.Generic;
using System.IO;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

public class ResultScreenTests
{
    private readonly List<Object> ownedObjects = new List<Object>();
    private bool hadLanguage;
    private int originalLanguage;

    [SetUp]
    public void SetUp()
    {
        hadLanguage = GamePrefs.Current.HasKey(GameLocalization.LanguageKey);
        originalLanguage = GamePrefs.Current.GetInt(GameLocalization.LanguageKey, (int)GameLanguage.Turkish);
        GameLocalization.SetLanguage(GameLanguage.Turkish);
    }

    [TearDown]
    public void TearDown()
    {
        RestoreLanguage();
        for (int i = ownedObjects.Count - 1; i >= 0; i--)
        {
            if (ownedObjects[i] != null)
            {
                Object.DestroyImmediate(ownedObjects[i]);
            }
        }

        ownedObjects.Clear();
        DestroyNamed(HudLayout.CanvasName);
        DestroyNamed(HudLayout.EventSystemName);
        DestroyNamed(HudLayout.HudRootName);
    }

    [Test]
    public void ResultArtwork_VictoryAndDefeatUiSpritesHaveTransparentBackgrounds()
    {
        AssertPng(ResultPanelArt.VictoryPath, 1199, 1312, true);
        AssertPng(ResultPanelArt.DefeatSourcePath, 1199, 1312, false);
        AssertPng(ResultPanelArt.DefeatUiPath, 1199, 1312, true);

        Vector2 fitted = ResultPanelArt.FitPanelSize(new Vector2(1080f, 1920f));
        Assert.AreEqual(ResultPanelArt.ArtworkAspect, fitted.x / fitted.y, 0.0001f);
        Assert.LessOrEqual(fitted.x, 1080f);
        Assert.LessOrEqual(fitted.y, 1920f);

        Vector2 tall = ResultPanelArt.FitPanelSize(new Vector2(1080f, 2340f));
        Assert.AreEqual(ResultPanelArt.ArtworkAspect, tall.x / tall.y, 0.0001f);
        Vector2 taller = ResultPanelArt.FitPanelSize(new Vector2(1080f, 2400f));
        Assert.AreEqual(ResultPanelArt.ArtworkAspect, taller.x / taller.y, 0.0001f);
    }

    [Test]
    public void VictoryScreen_ShowsStarsScoreBestScoreAndArtwork()
    {
        GameManager gameManager = CreateGameManagerWithBoard();
        gameManager.StartDevelopmentLevel(DefaultLevelLibrary.Create(1));
        GameplayHud hud = CreateHud(gameManager);

        CompleteLevelOne(gameManager, 90);
        ForceOutcome(gameManager);
        hud.Refresh();

        Assert.AreEqual(GameState.Won, gameManager.State);
        Assert.IsTrue(hud.IsResultVisible);
        Assert.IsTrue(hud.IsVictoryResult);
        Assert.AreEqual("Bölüm Tamamlandı!", hud.DisplayedResultTitle);
        Assert.AreEqual("Skor", hud.DisplayedResultScoreLabel);
        Assert.AreEqual("En Yüksek Skor", hud.DisplayedResultBestScoreLabel);
        Assert.AreEqual("Tekrar Oyna", hud.DisplayedRestartLabel);
        Assert.AreEqual("Sonraki Bölüm", hud.DisplayedNextLevelLabel);
        Assert.AreEqual(gameManager.Session.AwardedStars, hud.DisplayedResultStars);
        Assert.GreaterOrEqual(hud.DisplayedResultStars, 1);
        Assert.LessOrEqual(hud.DisplayedResultStars, 3);
        Assert.AreEqual(gameManager.Board.Score, hud.DisplayedResultScore);
        Assert.GreaterOrEqual(hud.DisplayedResultBestScore, hud.DisplayedResultScore);
        Assert.IsTrue(hud.IsRestartButtonVisible);
        Assert.IsTrue(hud.IsNextLevelButtonVisible);
        Assert.IsTrue(hud.ResultArtworkUsesSprite);
        Assert.IsTrue(hud.ResultArtworkPreservesAspect);
        Assert.AreEqual(1, hud.ResultOverlayCount);
    }

    [Test]
    public void VictoryScreen_UsesAwardedStarsFromSession()
    {
        GameManager gameManager = CreateGameManagerWithBoard();
        gameManager.StartDevelopmentLevel(DefaultLevelLibrary.Create(1));
        GameplayHud hud = CreateHud(gameManager);

        CompleteLevelOne(gameManager, 50);
        ForceOutcome(gameManager);
        hud.Refresh();
        Assert.AreEqual(1, gameManager.Session.AwardedStars);
        Assert.AreEqual(1, hud.DisplayedResultStars);

        gameManager.StartDevelopmentLevel(DefaultLevelLibrary.Create(1));
        hud.Refresh();
        CompleteLevelOne(gameManager, 140);
        ForceOutcome(gameManager);
        hud.Refresh();
        Assert.AreEqual(3, gameManager.Session.AwardedStars);
        Assert.AreEqual(3, hud.DisplayedResultStars);
    }

    [Test]
    public void DefeatScreen_ShowsObjectiveProgressWithoutFakeRewards()
    {
        GameManager gameManager = CreateGameManagerWithBoard();
        gameManager.StartDevelopmentLevel(DefaultLevelLibrary.Create(2));
        GameplayHud hud = CreateHud(gameManager);

        for (int i = 0; i < 7; i++)
        {
            gameManager.Session.Objectives.RegisterCollectedGem(i, Gem.GemType.Red);
        }

        while (gameManager.Session.Score.TryConsumeMove())
        {
        }

        ForceOutcome(gameManager);
        hud.Refresh();

        Assert.AreEqual(GameState.Lost, gameManager.State);
        Assert.IsTrue(hud.IsResultVisible);
        Assert.IsFalse(hud.IsVictoryResult);
        Assert.AreEqual("Bölüm Başarısız", hud.DisplayedResultTitle);
        Assert.AreEqual("Hamlen Kalmadı", hud.DisplayedResultDetail);
        Assert.AreEqual("Tekrar Oyna", hud.DisplayedRestartLabel);
        Assert.IsTrue(hud.DisplayedResultObjectives.Contains("Kırmızı Topla"));
        Assert.IsTrue(hud.DisplayedResultObjectives.Contains("7/20"));
        Assert.IsFalse(hud.DisplayedResultObjectives.Contains("Can"));
        Assert.IsFalse(hud.DisplayedResultTitle.Contains("Satın"));
        Assert.IsTrue(hud.IsRestartButtonVisible);
        Assert.IsFalse(hud.IsNextLevelButtonVisible);
        Assert.IsTrue(hud.ResultArtworkUsesSprite);
        Assert.AreEqual(1, hud.ResultOverlayCount);
    }

    [Test]
    public void ResultScreens_UseTurkishAndEnglishLocalization()
    {
        GameManager gameManager = CreateGameManagerWithBoard();
        gameManager.StartDevelopmentLevel(DefaultLevelLibrary.Create(1));
        GameplayHud hud = CreateHud(gameManager);

        CompleteLevelOne(gameManager, 50);
        ForceOutcome(gameManager);
        hud.Refresh();
        Assert.AreEqual("Bölüm Tamamlandı!", hud.DisplayedResultTitle);
        Assert.AreEqual("Tekrar Oyna", hud.DisplayedRestartLabel);
        Assert.AreEqual("Sonraki Bölüm", hud.DisplayedNextLevelLabel);

        GameLocalization.SetLanguage(GameLanguage.English);
        hud.Refresh();
        Assert.AreEqual("Level Complete!", hud.DisplayedResultTitle);
        Assert.AreEqual("Score", hud.DisplayedResultScoreLabel);
        Assert.AreEqual("Best Score", hud.DisplayedResultBestScoreLabel);
        Assert.AreEqual("Restart", hud.DisplayedRestartLabel);
        Assert.AreEqual("Next Level", hud.DisplayedNextLevelLabel);

        GameLocalization.SetLanguage(GameLanguage.Turkish);
        gameManager.StartDevelopmentLevel(DefaultLevelLibrary.Create(1));
        hud.Refresh();
        while (gameManager.Session.Score.TryConsumeMove())
        {
        }

        ForceOutcome(gameManager);
        hud.Refresh();
        Assert.AreEqual("Bölüm Başarısız", hud.DisplayedResultTitle);
        Assert.AreEqual("Hamlen Kalmadı", hud.DisplayedResultDetail);

        GameLocalization.SetLanguage(GameLanguage.English);
        hud.Refresh();
        Assert.AreEqual("Level Failed", hud.DisplayedResultTitle);
        Assert.AreEqual("No Moves Left", hud.DisplayedResultDetail);
        Assert.AreEqual("Restart", hud.DisplayedRestartLabel);
    }

    [Test]
    public void VictoryScreen_RestartRestoresPlayableLevel()
    {
        GameManager gameManager = CreateGameManagerWithBoard();
        gameManager.StartDevelopmentLevel(DefaultLevelLibrary.Create(1));
        GameplayHud hud = CreateHud(gameManager);

        CompleteLevelOne(gameManager, 50);
        ForceOutcome(gameManager);
        hud.Refresh();
        Assert.IsTrue(hud.IsResultVisible);

        hud.InvokeResultRestart();
        Assert.AreEqual(GameState.Playing, gameManager.State);
        Assert.IsFalse(hud.IsResultVisible);
        Assert.AreEqual(0, gameManager.Board.Score);
        Assert.IsTrue(gameManager.Board.CanAcceptInput);
    }

    [Test]
    public void VictoryScreen_NextLevelStartsUnlockedFollowingLevel()
    {
        string key = PlayerPrefsProgressStore.DefaultKey;
        string original = GamePrefs.Current.GetString(key, string.Empty);
        try
        {
            GamePrefs.Current.DeleteKey(key);
            GamePrefs.Current.Save();

            GameManager gameManager = CreateGameManagerWithBoard();
            gameManager.StartLevel(1);
            GameplayHud hud = CreateHud(gameManager);

            CompleteLevelOne(gameManager, 50);
            gameManager.Session.NotifyResolutionStarted();
            InvokePrivate(gameManager, "HandleResolutionCompleted");
            hud.Refresh();

            Assert.AreEqual(GameState.Won, gameManager.State);
            Assert.IsTrue(hud.IsNextLevelButtonVisible);

            hud.InvokeResultNextLevel();
            Assert.AreEqual(2, gameManager.CurrentLevelId);
            Assert.AreEqual(GameState.Playing, gameManager.State);
            Assert.IsFalse(hud.IsResultVisible);
        }
        finally
        {
            RestoreProgress(key, original);
        }
    }

    [Test]
    public void VictoryScreen_HidesNextLevelOnFinalAvailableLevel()
    {
        GameManager gameManager = CreateGameManagerWithBoard();
        gameManager.StartDevelopmentLevel(DefaultLevelLibrary.Create(10));
        GameplayHud hud = CreateHud(gameManager);

        gameManager.Session.Score.RegisterClear(400, 1, 0);
        for (int i = 0; i < 35; i++)
        {
            gameManager.Session.Objectives.RegisterCollectedGem(i, Gem.GemType.Red);
        }

        ForceOutcome(gameManager);
        hud.Refresh();

        Assert.AreEqual(GameState.Won, gameManager.State);
        Assert.AreEqual(10, gameManager.Session.Level.levelId);
        Assert.IsTrue(hud.IsResultVisible);
        Assert.IsFalse(hud.IsNextLevelButtonVisible);
        Assert.IsTrue(hud.IsRestartButtonVisible);

        hud.InvokeResultNextLevel();
        Assert.AreEqual(10, gameManager.Session.Level.levelId);
        Assert.AreEqual(GameState.Won, gameManager.State);
        Assert.IsTrue(hud.IsResultVisible);
    }

    [Test]
    public void ResultScreen_PreventsDuplicateOverlaysAndCallbacks()
    {
        GameManager gameManager = CreateGameManagerWithBoard();
        gameManager.StartDevelopmentLevel(DefaultLevelLibrary.Create(1));
        GameplayHud hud = CreateHud(gameManager);

        CompleteLevelOne(gameManager, 50);
        ForceOutcome(gameManager);
        hud.Refresh();
        hud.Refresh();
        hud.Bind(gameManager);
        hud.Rebuild();
        hud.Refresh();

        Assert.AreEqual(1, hud.ResultOverlayCount);
        Assert.AreEqual(1, HudFactory.CountNamed("ResultOverlay"));
        Assert.AreEqual(3, hud.ResultCallbackCount);

        hud.InvokeResultRestart();
        Assert.AreEqual(GameState.Playing, gameManager.State);
        Assert.IsFalse(hud.IsResultVisible);
        Assert.AreEqual(1, hud.ResultOverlayCount);
    }

    [Test]
    public void ResultScreen_BlocksBoardInputWhileVisible()
    {
        GameManager gameManager = CreateGameManagerWithBoard();
        gameManager.StartDevelopmentLevel(DefaultLevelLibrary.Create(1));
        GameplayHud hud = CreateHud(gameManager);
        Assert.IsTrue(gameManager.Board.CanAcceptInput);

        CompleteLevelOne(gameManager, 50);
        ForceOutcome(gameManager);
        hud.Refresh();

        Assert.IsTrue(hud.IsResultVisible);
        Assert.IsFalse(gameManager.Board.CanAcceptInput);

        hud.InvokeResultRestart();
        Assert.IsFalse(hud.IsResultVisible);
        Assert.IsTrue(gameManager.Board.CanAcceptInput);
    }

    [Test]
    public void ResultScreen_CleansUpWhenHudDestroyed()
    {
        GameManager gameManager = CreateGameManagerWithBoard();
        gameManager.StartDevelopmentLevel(DefaultLevelLibrary.Create(1));
        GameplayHud hud = CreateHud(gameManager);

        CompleteLevelOne(gameManager, 50);
        ForceOutcome(gameManager);
        hud.Refresh();
        Assert.IsTrue(hud.IsResultVisible);

        Object.DestroyImmediate(hud.gameObject);
        Assert.AreEqual(0, HudFactory.CountNamed("ResultOverlay"));
        Assert.DoesNotThrow(() =>
        {
            gameManager.Session.Score.RegisterClear(3, 1, 0);
            gameManager.RestartLevel();
        });
        Assert.IsFalse(HasHudSubscriber(gameManager.Board, "ScoreChanged"));
        Assert.IsFalse(HasHudSubscriber(gameManager.Session, "StateChanged"));
    }

    private GameplayHud CreateHud(GameManager gameManager)
    {
        GameplayHud hud = HudFactory.Ensure();
        hud.Bind(gameManager);
        return hud;
    }

    private GameManager CreateGameManagerWithBoard()
    {
        BoardManager board = CreateBoardManager();
        GameObject host = new GameObject("ResultTestGameManager");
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
        GameObject tile = new GameObject("ResultTestTile");
        tile.AddComponent<SpriteRenderer>();
        ownedObjects.Add(tile);

        GameObject gem = new GameObject("ResultTestGem");
        gem.AddComponent<SpriteRenderer>();
        gem.AddComponent<CircleCollider2D>();
        gem.AddComponent<Gem>();
        ownedObjects.Add(gem);

        GameObject gemPopEffect = new GameObject("ResultTestPop");
        gemPopEffect.AddComponent<ParticleSystem>();
        gemPopEffect.AddComponent<PooledParticleEffect>();
        ownedObjects.Add(gemPopEffect);

        GameObject host = new GameObject("ResultTestBoard");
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

    private static void CompleteLevelOne(GameManager gameManager, int gemCount)
    {
        gameManager.Session.Score.RegisterClear(gemCount, 1, 0);
        gameManager.Session.Objectives.RegisterScore(gameManager.Session.Score.Score);
    }

    private static void ForceOutcome(GameManager gameManager)
    {
        gameManager.Session.NotifyResolutionStarted();
        gameManager.Session.EvaluateAfterResolution();
        gameManager.Board.SetSessionInputLocked(gameManager.State == GameState.Won || gameManager.State == GameState.Lost);
    }

    private void AssertPng(string path, int width, int height, bool expectTransparentCorners)
    {
        Assert.IsTrue(File.Exists(path), path);
        byte[] bytes = File.ReadAllBytes(path);
        Texture2D texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        ownedObjects.Add(texture);
        Assert.IsTrue(texture.LoadImage(bytes), path);
        Assert.AreEqual(width, texture.width, path);
        Assert.AreEqual(height, texture.height, path);

        Color32[] pixels = texture.GetPixels32();
        int transparent = 0;
        for (int i = 0; i < pixels.Length; i++)
        {
            if (pixels[i].a == 0)
            {
                transparent++;
            }
        }

        Color32 corner = texture.GetPixel(0, 0);
        if (expectTransparentCorners)
        {
            Assert.AreEqual(0, corner.a, path);
            Assert.Greater(transparent, pixels.Length / 10, path);
        }
        else
        {
            Assert.AreEqual(255, corner.a, path);
            Assert.AreEqual(0, transparent, path);
        }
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

    private static void RestoreProgress(string key, string original)
    {
        if (string.IsNullOrEmpty(original))
        {
            GamePrefs.Current.DeleteKey(key);
        }
        else
        {
            GamePrefs.Current.SetString(key, original);
        }

        GamePrefs.Current.Save();
    }

    private static bool HasHudSubscriber(object target, string eventName)
    {
        FieldInfo field = target.GetType().GetField(eventName, BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.IsNotNull(field, eventName);
        System.Delegate handlers = field.GetValue(target) as System.Delegate;
        if (handlers == null)
        {
            return false;
        }

        System.Delegate[] invocationList = handlers.GetInvocationList();
        for (int i = 0; i < invocationList.Length; i++)
        {
            if (invocationList[i].Target is GameplayHud)
            {
                return true;
            }
        }

        return false;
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
