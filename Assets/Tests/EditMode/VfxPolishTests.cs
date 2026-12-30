using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

public class VfxPolishTests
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
    }

    [Test]
    public void ComboFeedback_UsesTurkishCascadeLabels()
    {
        Assert.AreEqual(string.Empty, ComboFeedback.GetLabel(1));
        Assert.AreEqual("Harika!", ComboFeedback.GetLabel(2));
        Assert.AreEqual("Muhteşem!", ComboFeedback.GetLabel(3));
        Assert.AreEqual("İnanılmaz!", ComboFeedback.GetLabel(4));
        Assert.AreEqual("İnanılmaz!", ComboFeedback.GetLabel(7));
        Assert.IsTrue(GameLocalization.ContainsTurkishCharacters(ComboFeedback.GetLabel(3)));
        Assert.IsTrue(GameLocalization.ContainsTurkishCharacters(ComboFeedback.GetLabel(4)));

        GameLocalization.SetLanguage(GameLanguage.English);
        Assert.AreEqual("Great!", ComboFeedback.GetLabel(2));
        Assert.AreEqual("Amazing!", ComboFeedback.GetLabel(3));
        Assert.AreEqual("Incredible!", ComboFeedback.GetLabel(4));
    }

    [Test]
    public void GemPop_ReusesPooledEffectsAndCapsBurstCount()
    {
        VisualEffectsController effects = CreateEffects();
        int ownedAfterInit = effects.OwnedParticleEffectCount;
        Assert.GreaterOrEqual(ownedAfterInit, 24);

        effects.PlayGemPop(Vector3.zero, GemPalette.GetColor(Gem.GemType.Red));
        effects.PlayGemPop(Vector3.right, GemPalette.GetColor(Gem.GemType.Blue));
        Assert.AreEqual(2, effects.ActivePooledEffectCount);
        Assert.AreEqual(ownedAfterInit, effects.OwnedParticleEffectCount);
        Assert.LessOrEqual(effects.GemPopBurstLimit, VfxLayout.GemPopBurstCount);
        Assert.AreEqual(0, effects.CountEffectColliders());

        effects.ClearActiveEffects();
        Assert.AreEqual(0, effects.ActivePooledEffectCount);

        effects.PlayGemPop(Vector3.up, GemPalette.GetColor(Gem.GemType.Green));
        Assert.AreEqual(1, effects.ActivePooledEffectCount);
        Assert.AreEqual(ownedAfterInit, effects.OwnedParticleEffectCount);
    }

    [Test]
    public void SpecialEffects_PlayWithoutCollidersAndKeepIceBursts()
    {
        VisualEffectsController effects = CreateEffects();
        Sprite shard = CreateSprite("shard");
        effects.BindIceShardSprite(shard);
        effects.BindBoardMetrics(8, 8, 0.6f);

        effects.PlaySpecialActivation(Vector3.zero, SpecialGemType.RocketHorizontal, GemPalette.GetColor(Gem.GemType.Yellow));
        effects.PlaySpecialActivation(Vector3.right, SpecialGemType.Bomb, GemPalette.GetColor(Gem.GemType.Purple));
        effects.PlayRoyalOrbBeams(Vector3.up, new[] { Vector3.zero, Vector3.right, Vector3.left });
        effects.PlayCombination(Vector3.one, SpecialGemType.RocketHorizontal, SpecialGemType.Bomb);
        effects.PlayIceHit(new Vector3(0.6f, 0.6f, 0f));
        effects.PlayIceDestroyed(new Vector3(1.2f, 0.6f, 0f));

        Assert.Greater(effects.ActivePooledEffectCount, 0);
        Assert.Greater(effects.ActiveSpriteBurstCount, 0);
        Assert.AreEqual(2, effects.ActiveIceShardCount);
        Assert.AreEqual(0, effects.CountIceShardColliders());
        Assert.AreEqual(0, effects.CountEffectColliders());
        Assert.LessOrEqual(VfxLayout.MaxOrbBeams, 8);
        Assert.LessOrEqual(VfxLayout.ConfettiBurstCount, 24);
    }

    [Test]
    public void CascadeBanner_PoolsAndShowsLocalizedLabel()
    {
        VisualEffectsController effects = CreateEffects();
        effects.PlayCascadeFeedback(Vector3.zero, 1);
        Assert.AreEqual(0, effects.ActiveCascadeBannerCount);
        Assert.AreEqual(string.Empty, effects.LastCascadeLabel);

        effects.PlayCascadeFeedback(Vector3.zero, 2);
        Assert.AreEqual(1, effects.ActiveCascadeBannerCount);
        Assert.AreEqual("Harika!", effects.LastCascadeLabel);
        Assert.AreEqual(0, effects.CountEffectColliders());

        effects.ClearActiveEffects();
        Assert.AreEqual(0, effects.ActiveCascadeBannerCount);
        effects.PlayCascadeFeedback(Vector3.zero, 3);
        Assert.AreEqual("Muhteşem!", effects.LastCascadeLabel);
        Assert.AreEqual(1, effects.ActiveCascadeBannerCount);
    }

    [Test]
    public void SelectionGlow_HasNoColliderAndPreservesGemScale()
    {
        GameObject gemObject = new GameObject("GlowGem");
        ownedObjects.Add(gemObject);
        gemObject.AddComponent<SpriteRenderer>();
        gemObject.AddComponent<CircleCollider2D>();
        Gem gem = gemObject.AddComponent<Gem>();
        gem.Initialize(1, 1, Gem.GemType.Red, SpecialGemType.None);

        Assert.IsFalse(gem.HasSelectionGlow);
        gem.SetSelected(true);
        Assert.IsTrue(gem.IsSelected);
        Assert.IsTrue(gem.HasSelectionGlow);
        Assert.AreEqual(Gem.SelectedScale, gem.transform.localScale.x, 0.001f);

        Transform glow = gem.transform.Find(Gem.SelectionGlowChildName);
        Assert.IsNotNull(glow);
        Assert.IsNull(glow.GetComponent<Collider2D>());
        Assert.AreEqual(0, glow.GetComponents<Collider2D>().Length);

        gem.PrepareForPool();
        Assert.IsFalse(gem.HasSelectionGlow);
        Assert.AreEqual(Gem.RestScale, gem.transform.localScale.x, 0.001f);
        Assert.AreEqual(SpecialGemType.None, gem.Special);
    }

    [Test]
    public void VisualEffects_DoNotChangeScoreMovesOrCombo()
    {
        ScoreModel score = new ScoreModel(new ScoreConfig());
        score.Reset(25);
        int startScore = score.Score;
        int startMoves = score.RemainingMoves;
        int startCombo = score.Combo;

        VisualEffectsController effects = CreateEffects();
        effects.PlayGemPop(Vector3.zero, Color.red);
        effects.PlayBombExplosion(Vector3.one);
        effects.PlayCascadeFeedback(Vector3.zero, 4);
        effects.PlayVictoryCelebration();
        effects.PlayDefeatTransition();
        effects.PlayStarSparkle(Vector3.up);
        effects.ClearActiveEffects();

        Assert.AreEqual(startScore, score.Score);
        Assert.AreEqual(startMoves, score.RemainingMoves);
        Assert.AreEqual(startCombo, score.Combo);
        Assert.AreEqual(0, effects.ActivePooledEffectCount);
        Assert.AreEqual(0, effects.ActiveSpriteBurstCount);
        Assert.AreEqual(0, effects.ActiveCascadeBannerCount);
    }

    [Test]
    public void StartLevel_ClearsActiveEffectsWithoutBlockingInputState()
    {
        BoardManager board = CreateBoardManager();
        board.StartLevel(DefaultLevelLibrary.Create(1));
        VisualEffectsController effects = board.GetComponent<VisualEffectsController>();
        Assert.IsNotNull(effects);

        effects.PlayGemPop(board.GetCellWorldPosition(0, 0), Color.cyan);
        effects.PlayCascadeFeedback(Vector3.zero, 2);
        effects.PlayBombExplosion(board.GetCellWorldPosition(3, 3));
        Assert.Greater(effects.ActivePooledEffectCount, 0);

        int score = board.Score;
        int moves = board.RemainingMoves;
        board.StartLevel(DefaultLevelLibrary.Create(1));

        Assert.AreEqual(0, effects.ActivePooledEffectCount);
        Assert.AreEqual(0, effects.ActiveSpriteBurstCount);
        Assert.AreEqual(0, effects.ActiveCascadeBannerCount);
        Assert.AreEqual(0, effects.ActiveIceShardCount);
        Assert.AreEqual(score, board.Score);
        Assert.AreEqual(DefaultLevelLibrary.Create(1).startingMoves, board.RemainingMoves);
        Assert.AreEqual(moves, DefaultLevelLibrary.Create(1).startingMoves);
        Assert.IsFalse(board.IsBusy);
        Assert.IsTrue(board.CanAcceptInput);
        Assert.AreEqual(0, effects.CountEffectColliders());
    }

    [Test]
    public void InvalidSwapFeedback_DoesNotConsumeMovesOrScore()
    {
        BoardManager board = CreateBoardManager();
        board.StartLevel(DefaultLevelLibrary.Create(1));
        int moves = board.RemainingMoves;
        int score = board.Score;

        Gem gem = board.GetGem(0, 0);
        Assert.IsNotNull(gem);
        gem.PlayInvalidFeedback();
        gem.PlayLandingBounce();

        Assert.AreEqual(moves, board.RemainingMoves);
        Assert.AreEqual(score, board.Score);
        Assert.AreEqual(0, gem.X);
        Assert.AreEqual(0, gem.Y);
        Assert.IsTrue(board.CanAcceptInput);
    }

    private VisualEffectsController CreateEffects()
    {
        GameObject prefab = new GameObject("VfxPopPrefab");
        prefab.AddComponent<ParticleSystem>();
        prefab.AddComponent<PooledParticleEffect>();
        ownedObjects.Add(prefab);

        GameObject host = new GameObject("VfxHost");
        ownedObjects.Add(host);
        VisualEffectsController effects = host.AddComponent<VisualEffectsController>();
        effects.GemPopEffectPrefab = prefab;
        effects.Initialize(prefab);
        return effects;
    }

    private BoardManager CreateBoardManager()
    {
        GameObject tile = new GameObject("VfxTestTile");
        tile.AddComponent<SpriteRenderer>();
        ownedObjects.Add(tile);

        GameObject gem = new GameObject("VfxTestGem");
        gem.AddComponent<SpriteRenderer>();
        gem.AddComponent<CircleCollider2D>();
        gem.AddComponent<Gem>();
        ownedObjects.Add(gem);

        GameObject gemPopEffect = new GameObject("VfxTestPop");
        gemPopEffect.AddComponent<ParticleSystem>();
        gemPopEffect.AddComponent<PooledParticleEffect>();
        ownedObjects.Add(gemPopEffect);

        GameObject host = new GameObject("VfxTestBoard");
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

    private Sprite CreateSprite(string name)
    {
        Texture2D texture = new Texture2D(8, 8, TextureFormat.RGBA32, false);
        texture.name = name + "_tex";
        ownedObjects.Add(texture);
        Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, 8f, 8f), new Vector2(0.5f, 0.5f), 8f);
        sprite.name = name;
        ownedObjects.Add(sprite);
        return sprite;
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
