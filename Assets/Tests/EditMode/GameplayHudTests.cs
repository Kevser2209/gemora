using System;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

public class GameplayHudTests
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
    public void Localization_TurkishIsDefaultAndContainsRequiredKeys()
    {
        Assert.AreEqual(GameLanguage.Turkish, GameLocalization.CurrentLanguage);
        Assert.AreEqual("Bölüm", GameLocalization.Get(LocKeys.Level));
        Assert.AreEqual("Kalan Hamle", GameLocalization.Get(LocKeys.Moves));
        Assert.AreEqual("Skor", GameLocalization.Get(LocKeys.Score));
        Assert.AreEqual("En Yüksek Skor", GameLocalization.Get(LocKeys.BestScore));
        Assert.AreEqual("Hedefler", GameLocalization.Get(LocKeys.Objectives));
        Assert.AreEqual("Buzları Kır", GameLocalization.Get(LocKeys.ClearIce));
        Assert.AreEqual("Kombo", GameLocalization.Get(LocKeys.Combo));
        Assert.AreEqual("Bölüm Tamamlandı", GameLocalization.Get(LocKeys.LevelComplete));
        Assert.AreEqual("Bölüm Başarısız", GameLocalization.Get(LocKeys.LevelFailed));
        Assert.AreEqual("Hamlen Kalmadı", GameLocalization.Get(LocKeys.NoMovesLeft));
        Assert.AreEqual("Tekrar Oyna", GameLocalization.Get(LocKeys.Restart));
        Assert.AreEqual("Sonraki Bölüm", GameLocalization.Get(LocKeys.NextLevel));
        Assert.AreEqual("Ayarlar", GameLocalization.Get(LocKeys.Settings));
        Assert.AreEqual("Devam Et", GameLocalization.Get(LocKeys.Continue));
        Assert.AreEqual("Ana Menü", GameLocalization.Get(LocKeys.MainMenu));
        Assert.IsTrue(GameLocalization.ContainsTurkishCharacters(GameLocalization.Get(LocKeys.Level)));
        Assert.IsTrue(GameLocalization.ContainsTurkishCharacters("çÇğĞıİöÖşŞüÜ"));
    }

    [Test]
    public void Localization_TranslatesLevelDisplayNamesWithoutChangingIds()
    {
        LevelDefinition level = DefaultLevelLibrary.Create(1);
        Assert.AreEqual(1, level.levelId);
        Assert.AreEqual("First Spark", level.levelName);
        Assert.AreEqual("İlk Kıvılcım", GameLocalization.GetLevelDisplayName(level.levelId, level.levelName));
        Assert.AreEqual("Taht Sınavı", GameLocalization.GetLevelDisplayName(10, "Throne Trial"));
        Assert.AreEqual("Buz Karosu Testi", GameLocalization.GetLevelDisplayName(FrozenTileTestLibrary.DevelopmentLevelId, "Frozen Tile Test"));
    }

    [Test]
    public void Hud_BindsLevelMovesScoreAndBestScore()
    {
        GameManager gameManager = CreateGameManagerWithBoard();
        gameManager.StartDevelopmentLevel(DefaultLevelLibrary.Create(1));
        GameplayHud hud = CreateHud(gameManager);

        Assert.AreEqual(gameManager.Board.RemainingMoves, hud.DisplayedMoves);
        Assert.AreEqual(gameManager.Board.Score, hud.DisplayedScore);
        Assert.AreEqual(gameManager.BestScore, hud.DisplayedBestScore);
        Assert.AreEqual("İlk Kıvılcım", hud.DisplayedLevelName);
        Assert.Greater(hud.DisplayedObjectiveCount, 0);
    }

    [Test]
    public void Hud_UpdatesRemainingMovesImmediately()
    {
        GameManager gameManager = CreateGameManagerWithBoard();
        gameManager.StartDevelopmentLevel(DefaultLevelLibrary.Create(1));
        GameplayHud hud = CreateHud(gameManager);
        int startMoves = hud.DisplayedMoves;

        Assert.IsTrue(gameManager.Session.Score.TryConsumeMove());
        Assert.AreEqual(startMoves - 1, hud.DisplayedMoves);
        Assert.AreEqual(gameManager.Board.RemainingMoves, hud.DisplayedMoves);
    }

    [Test]
    public void Hud_UpdatesScoreImmediately()
    {
        GameManager gameManager = CreateGameManagerWithBoard();
        gameManager.StartDevelopmentLevel(DefaultLevelLibrary.Create(1));
        GameplayHud hud = CreateHud(gameManager);

        gameManager.Session.Score.RegisterClear(4, 1, 0);
        Assert.AreEqual(gameManager.Board.Score, hud.DisplayedScore);
        Assert.Greater(hud.DisplayedScore, 0);
    }

    [Test]
    public void Hud_ShowsMultipleObjectives()
    {
        GameManager gameManager = CreateGameManagerWithBoard();
        gameManager.StartDevelopmentLevel(DefaultLevelLibrary.Create(3));
        GameplayHud hud = CreateHud(gameManager);

        Assert.AreEqual(2, hud.DisplayedObjectiveCount);
        Assert.AreEqual(20, hud.GetObjectiveRemaining(0));
        Assert.AreEqual(15, hud.GetObjectiveRemaining(1));
        Assert.IsFalse(hud.IsObjectiveComplete(0));
        Assert.IsFalse(hud.IsObjectiveComplete(1));
    }

    [Test]
    public void Hud_MarksCompletedObjectives()
    {
        GameManager gameManager = CreateGameManagerWithBoard();
        gameManager.StartDevelopmentLevel(DefaultLevelLibrary.Create(2));
        GameplayHud hud = CreateHud(gameManager);

        for (int i = 0; i < 20; i++)
        {
            gameManager.Session.Objectives.RegisterCollectedGem(i, Gem.GemType.Red);
        }

        Assert.IsTrue(hud.IsObjectiveComplete(0));
        Assert.AreEqual(0, hud.GetObjectiveRemaining(0));
    }

    [Test]
    public void Hud_StarProgressUsesActualLevelThresholds()
    {
        LevelDefinition level = DefaultLevelLibrary.Create(1);
        Assert.AreEqual(0, HudLayout.PreviewStars(level.starScore1 - 1, level));
        Assert.AreEqual(1, HudLayout.PreviewStars(level.starScore1, level));
        Assert.AreEqual(2, HudLayout.PreviewStars(level.starScore2, level));
        Assert.AreEqual(3, HudLayout.PreviewStars(level.starScore3, level));

        GameManager gameManager = CreateGameManagerWithBoard();
        gameManager.StartDevelopmentLevel(DefaultLevelLibrary.Create(1));
        GameplayHud hud = CreateHud(gameManager);
        gameManager.Session.Score.RegisterClear(50, 1, 0);
        Assert.AreEqual(HudLayout.PreviewStars(gameManager.Board.Score, level), hud.DisplayedStars);
    }

    [Test]
    public void SafeArea_AppliesNormalizedAnchorsForPortraitScreens()
    {
        HudLayout.GetSafeAreaAnchors(new Rect(0f, 80f, 1080f, 1760f), new Vector2(1080f, 1920f), out Vector2 min, out Vector2 max);
        Assert.AreEqual(0f, min.x, 0.0001f);
        Assert.AreEqual(80f / 1920f, min.y, 0.0001f);
        Assert.AreEqual(1f, max.x, 0.0001f);
        Assert.AreEqual(1840f / 1920f, max.y, 0.0001f);
        Assert.IsTrue(HudLayout.SupportsPortraitAspect(9f / 16f));
        Assert.IsTrue(HudLayout.SupportsPortraitAspect(9f / 19.5f));
        Assert.IsTrue(HudLayout.SupportsPortraitAspect(9f / 20f));
    }

    [Test]
    public void HudFactory_EnsureIsIdempotent()
    {
        GameplayHud first = HudFactory.Ensure();
        GameplayHud second = HudFactory.Ensure();
        ownedObjects.Add(first.gameObject);
        Assert.AreSame(first, second);
        Assert.AreEqual(1, HudFactory.CountNamed(HudLayout.CanvasName));
        Assert.AreEqual(1, HudFactory.CountNamed(HudLayout.HudRootName));
        Assert.AreEqual(1, HudFactory.CountNamed(HudLayout.EventSystemName));
    }

    [Test]
    public void Hud_UnsubscribesWhenDestroyed()
    {
        GameManager gameManager = CreateGameManagerWithBoard();
        gameManager.StartDevelopmentLevel(DefaultLevelLibrary.Create(1));
        GameplayHud hud = CreateHud(gameManager);
        Assert.IsTrue(hud.IsBound);

        Object.DestroyImmediate(hud.gameObject);
        Assert.DoesNotThrow(() =>
        {
            gameManager.Session.Score.RegisterClear(3, 1, 0);
            gameManager.Session.Score.TryConsumeMove();
        });
        Assert.IsTrue(hud == null);
        Assert.IsFalse(HasHudSubscriber(gameManager.Board, "ComboChanged"));
        Assert.IsFalse(HasHudSubscriber(gameManager.Board, "ScoreChanged"));
        Assert.IsFalse(HasHudSubscriber(gameManager.Board, "MovesChanged"));
        Assert.IsFalse(HasHudSubscriber(gameManager.Session, "StateChanged"));
        Assert.IsFalse(HasHudSubscriber(gameManager.Session.Objectives, "ProgressChanged"));
    }

    [Test]
    public void Hud_UnsubscribesWhenDisabled()
    {
        GameManager gameManager = CreateGameManagerWithBoard();
        gameManager.StartDevelopmentLevel(DefaultLevelLibrary.Create(1));
        GameplayHud hud = CreateHud(gameManager);
        Assert.IsTrue(hud.IsBound);

        hud.gameObject.SetActive(false);
        Assert.IsFalse(hud.IsBound);
        Assert.DoesNotThrow(() =>
        {
            gameManager.Session.Score.RegisterClear(3, 1, 0);
            gameManager.Session.Score.TryConsumeMove();
        });
        Assert.IsFalse(HasHudSubscriber(gameManager.Board, "ComboChanged"));
        Assert.IsFalse(HasHudSubscriber(gameManager.Session, "StateChanged"));
    }

    [Test]
    public void Hud_StarImagesUseStarSprites()
    {
        GameManager gameManager = CreateGameManagerWithBoard();
        gameManager.StartDevelopmentLevel(DefaultLevelLibrary.Create(1));
        GameplayHud hud = CreateHud(gameManager);

        Assert.IsTrue(hud.StarIconsUseSprites);
        Assert.AreEqual(0, hud.DisplayedStars);
        Assert.IsFalse(hud.IsStarEarned(0));
        Assert.IsFalse(hud.IsStarEarned(1));
        Assert.IsFalse(hud.IsStarEarned(2));
    }

    [Test]
    public void Hud_HidesUnusedObjectiveSlotsAndCentersActiveOnes()
    {
        GameManager gameManager = CreateGameManagerWithBoard();
        gameManager.StartDevelopmentLevel(DefaultLevelLibrary.Create(1));
        GameplayHud hud = CreateHud(gameManager);

        Assert.AreEqual(1, hud.DisplayedObjectiveCount);
        Assert.AreEqual(1, hud.VisibleObjectiveSlotCount);
        Assert.IsTrue(hud.IsObjectiveSlotVisible(0));
        Assert.IsFalse(hud.IsObjectiveSlotVisible(1));
        Assert.IsFalse(hud.IsObjectiveSlotVisible(2));
        Assert.IsFalse(hud.IsObjectiveSlotVisible(3));
        Assert.AreEqual(0f, hud.GetObjectiveSlotAnchoredX(0), 0.01f);

        gameManager.StartDevelopmentLevel(DefaultLevelLibrary.Create(3));
        hud.Bind(gameManager);
        Assert.AreEqual(2, hud.DisplayedObjectiveCount);
        Assert.AreEqual(2, hud.VisibleObjectiveSlotCount);
        Assert.IsTrue(hud.IsObjectiveSlotVisible(0));
        Assert.IsTrue(hud.IsObjectiveSlotVisible(1));
        Assert.IsFalse(hud.IsObjectiveSlotVisible(2));
        Assert.AreEqual(-115f, hud.GetObjectiveSlotAnchoredX(0), 0.01f);
        Assert.AreEqual(115f, hud.GetObjectiveSlotAnchoredX(1), 0.01f);
    }

    [Test]
    public void Hud_CompletedObjectiveUsesGlyphSafeMark()
    {
        GameManager gameManager = CreateGameManagerWithBoard();
        gameManager.StartDevelopmentLevel(DefaultLevelLibrary.Create(2));
        GameplayHud hud = CreateHud(gameManager);

        Assert.IsFalse(hud.IsCompletionMarkVisible(0));
        Assert.AreEqual("20", hud.GetObjectiveCountLabel(0));

        for (int i = 0; i < 20; i++)
        {
            gameManager.Session.Objectives.RegisterCollectedGem(i, Gem.GemType.Red);
        }

        Assert.IsTrue(hud.IsObjectiveComplete(0));
        Assert.IsTrue(hud.IsCompletionMarkVisible(0));
        Assert.AreNotEqual("✓", hud.GetObjectiveCountLabel(0));
        Assert.IsFalse(hud.GetObjectiveCountLabel(0).Contains("✓"));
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
        GameObject host = new GameObject("HudTestGameManager");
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
        GameObject tile = new GameObject("HudTestTile");
        tile.AddComponent<SpriteRenderer>();
        ownedObjects.Add(tile);

        GameObject gem = new GameObject("HudTestGem");
        gem.AddComponent<SpriteRenderer>();
        gem.AddComponent<CircleCollider2D>();
        gem.AddComponent<Gem>();
        ownedObjects.Add(gem);

        GameObject gemPopEffect = new GameObject("HudTestPop");
        gemPopEffect.AddComponent<ParticleSystem>();
        gemPopEffect.AddComponent<PooledParticleEffect>();
        ownedObjects.Add(gemPopEffect);

        GameObject host = new GameObject("HudTestBoard");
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

    private static bool HasHudSubscriber(object target, string eventName)
    {
        FieldInfo field = target.GetType().GetField(eventName, BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.IsNotNull(field, eventName);
        Delegate handlers = field.GetValue(target) as Delegate;
        if (handlers == null)
        {
            return false;
        }

        Delegate[] invocationList = handlers.GetInvocationList();
        for (int i = 0; i < invocationList.Length; i++)
        {
            if (invocationList[i].Target is GameplayHud)
            {
                return true;
            }
        }

        return false;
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
