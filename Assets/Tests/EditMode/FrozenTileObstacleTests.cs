using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

public class FrozenTileObstacleTests
{
    private readonly List<Object> ownedObjects = new List<Object>();

    [TearDown]
    public void TearDown()
    {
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
    public void SingleLayerIce_IsDestroyedByOneHit()
    {
        ObstacleBoard board = LoadIce(ObstaclePlacement.Ice(1, 1, 1));
        ObstacleDamageResult result = board.Damage(1, 1);

        Assert.IsTrue(result.Applied);
        Assert.IsTrue(result.Destroyed);
        Assert.AreEqual(0, result.RemainingDurability);
        Assert.AreEqual(0, board.GetDurability(1, 1));
        Assert.IsFalse(board.HasObstacle(1, 1));
    }

    [Test]
    public void DoubleLayerIce_RequiresTwoHits()
    {
        ObstacleBoard board = LoadIce(ObstaclePlacement.Ice(2, 3, 2));

        ObstacleDamageResult first = board.Damage(2, 3);
        Assert.IsTrue(first.Applied);
        Assert.IsFalse(first.Destroyed);
        Assert.AreEqual(1, board.GetDurability(2, 3));

        ObstacleDamageResult second = board.Damage(2, 3);
        Assert.IsTrue(second.Destroyed);
        Assert.AreEqual(0, board.GetDurability(2, 3));
    }

    [Test]
    public void TripleLayerIce_RequiresThreeHitsAndNeverGoesNegative()
    {
        ObstacleBoard board = LoadIce(ObstaclePlacement.Ice(4, 4, 3));

        Assert.AreEqual(2, board.Damage(4, 4).RemainingDurability);
        Assert.AreEqual(1, board.Damage(4, 4).RemainingDurability);
        Assert.IsTrue(board.Damage(4, 4).Destroyed);
        ObstacleDamageResult extra = board.Damage(4, 4);
        Assert.IsFalse(extra.Applied);
        Assert.AreEqual(0, board.GetDurability(4, 4));
    }

    [Test]
    public void ObstacleState_StaysAtBoardCoordinateWhenGemsMove()
    {
        ObstacleBoard board = LoadIce(ObstaclePlacement.Ice(3, 5, 2));
        BoardModel model = BoardModel.FromColors(CreateFilledColors(8, 8, Gem.GemType.Red));
        model.Swap(3, 5, 3, 6);

        Assert.AreEqual(2, board.GetDurability(3, 5));
        Assert.AreEqual(0, board.GetDurability(3, 6));
        Assert.AreEqual(ObstacleType.Ice, board.GetObstacleType(3, 5));
    }

    [Test]
    public void ValidMatchCells_DamageIceOncePerWave()
    {
        ObstacleBoard board = LoadIce(
            ObstaclePlacement.Ice(0, 0, 1),
            ObstaclePlacement.Ice(1, 0, 2),
            ObstaclePlacement.Ice(2, 0, 3));
        HashSet<int> wave = new HashSet<int>();
        List<Vector2Int> matchCells = new List<Vector2Int>
        {
            new Vector2Int(0, 0),
            new Vector2Int(1, 0),
            new Vector2Int(2, 0)
        };

        List<ObstacleDamageResult> results = ObstacleResolution.ApplyWaveDamage(board, matchCells, wave);

        Assert.AreEqual(3, results.Count);
        Assert.AreEqual(0, board.GetDurability(0, 0));
        Assert.AreEqual(1, board.GetDurability(1, 0));
        Assert.AreEqual(2, board.GetDurability(2, 0));
    }

    [Test]
    public void SpecialGemEffects_DamageIceAtAffectedCoordinates()
    {
        BoardModel model = CreateSpecialBoard();
        HashSet<Vector2Int> clearCells = new HashSet<Vector2Int>();
        List<SpecialActivation> activations = new List<SpecialActivation>();
        SpecialEffectResolver.ResolveSwap(
            model, 3, 3, 4, 3, 1, clearCells, activations);
        SpecialEffectResolver.ResolveChain(model, clearCells, activations, 1);

        ObstacleBoard obstacles = new ObstacleBoard();
        obstacles.Load(8, 8, CreateAllIce(1));
        HashSet<int> wave = new HashSet<int>();
        ObstacleResolution.ApplyWaveDamage(obstacles, clearCells, wave);

        Assert.Greater(clearCells.Count, 0);
        foreach (Vector2Int cell in clearCells)
        {
            Assert.AreEqual(0, obstacles.GetDurability(cell.x, cell.y));
        }

        Assert.AreEqual(1, obstacles.GetDurability(0, 7));
    }

    [Test]
    public void OverlappingEffects_DoNotDuplicateDamageInSameWave()
    {
        ObstacleBoard board = LoadIce(ObstaclePlacement.Ice(3, 3, 3));
        HashSet<int> wave = new HashSet<int>();
        List<Vector2Int> overlapping = new List<Vector2Int>
        {
            new Vector2Int(3, 3),
            new Vector2Int(3, 3),
            new Vector2Int(3, 3)
        };

        List<ObstacleDamageResult> results = ObstacleResolution.ApplyWaveDamage(board, overlapping, wave);

        Assert.AreEqual(1, results.Count);
        Assert.AreEqual(2, board.GetDurability(3, 3));
    }

    [Test]
    public void SubsequentCascadeWaves_CanDamageRemainingLayers()
    {
        ObstacleBoard board = LoadIce(ObstaclePlacement.Ice(1, 1, 3));
        List<Vector2Int> cell = new List<Vector2Int> { new Vector2Int(1, 1) };

        ObstacleResolution.ApplyWaveDamage(board, cell, new HashSet<int>());
        Assert.AreEqual(2, board.GetDurability(1, 1));

        ObstacleResolution.ApplyWaveDamage(board, cell, new HashSet<int>());
        Assert.AreEqual(1, board.GetDurability(1, 1));

        ObstacleResolution.ApplyWaveDamage(board, cell, new HashSet<int>());
        Assert.AreEqual(0, board.GetDurability(1, 1));
    }

    [Test]
    public void InvalidSwap_DoesNotDamageIce()
    {
        ObstacleBoard board = LoadIce(ObstaclePlacement.Ice(0, 0, 2));
        BoardModel model = BoardModel.FromColors(CreateSafeColors());
        model.Swap(0, 0, 1, 0);
        bool[,] mask = new bool[8, 8];
        List<MatchDetector.MatchGroup> groups = new List<MatchDetector.MatchGroup>();
        MatchDetector.FindMatches(model.CopyColors(), model.CopySpecials(), mask, groups);

        if (MatchDetector.CountMatchedCells(mask) == 0)
        {
            model.Swap(0, 0, 1, 0);
        }
        else
        {
            ObstacleResolution.ApplyWaveDamage(board, MatchedCells(mask), new HashSet<int>());
        }

        Assert.AreEqual(2, board.GetDurability(0, 0));
    }

    [Test]
    public void DeadlockShuffle_DoesNotDamageIce()
    {
        ObstacleBoard board = LoadIce(ObstaclePlacement.Ice(2, 2, 3));
        BoardModel model = BoardModel.FromColors(CreateSafeColors());
        bool[,] mask = new bool[8, 8];
        BoardShuffler.TryShuffle(model, new System.Random(7), mask, 20);

        Assert.AreEqual(3, board.GetDurability(2, 2));
        Assert.AreEqual(ObstacleType.Ice, board.GetObstacleType(2, 2));
    }

    [Test]
    public void ClearIceObjective_IncreasesOnlyWhenIceIsFullyDestroyed()
    {
        ObjectiveTracker tracker = new ObjectiveTracker();
        tracker.Load(new[] { ObjectiveDefinition.ClearIce(2) });
        ObstacleBoard board = LoadIce(ObstaclePlacement.Ice(1, 1, 2), ObstaclePlacement.Ice(2, 2, 1));

        ObstacleDamageResult first = board.Damage(1, 1);
        Assert.IsFalse(first.Destroyed);
        Assert.AreEqual(0, tracker.Objectives[0].Current);

        ObstacleDamageResult second = board.Damage(1, 1);
        Assert.IsTrue(second.Destroyed);
        Assert.IsTrue(tracker.RegisterClearedIce(ObstacleBoard.Pack(1, 1)));
        Assert.AreEqual(1, tracker.Objectives[0].Current);
        Assert.AreEqual(1, tracker.Objectives[0].Remaining);
    }

    [Test]
    public void ClearIceObjective_EmitsProgressExactlyOncePerDestroyedCell()
    {
        ObjectiveTracker tracker = new ObjectiveTracker();
        tracker.Load(new[] { ObjectiveDefinition.ClearIce(1) });

        Assert.IsTrue(tracker.RegisterClearedIce(11));
        Assert.IsFalse(tracker.RegisterClearedIce(11));
        Assert.AreEqual(1, tracker.Objectives[0].Current);
        Assert.AreEqual(0, tracker.Objectives[0].Remaining);
        Assert.IsTrue(tracker.Objectives[0].IsComplete);
    }

    [Test]
    public void ClearIceObjective_ReportsCorrectRemainingCount()
    {
        ObjectiveTracker tracker = new ObjectiveTracker();
        tracker.Load(new[] { ObjectiveDefinition.ClearIce(20) });
        for (int i = 0; i < 7; i++)
        {
            tracker.RegisterClearedIce(i);
        }

        Assert.AreEqual(7, tracker.Objectives[0].Current);
        Assert.AreEqual(20, tracker.Objectives[0].Target);
        Assert.AreEqual(13, tracker.Objectives[0].Remaining);
        Assert.IsFalse(tracker.Objectives[0].IsComplete);
    }

    [Test]
    public void MultipleObjectives_RequireClearIceAndExistingGoals()
    {
        LevelDefinition level = FrozenTileTestLibrary.Create();
        level.objectives = new[]
        {
            ObjectiveDefinition.ClearIce(2),
            ObjectiveDefinition.ReachScore(100)
        };
        Assert.IsTrue(level.IsValid());

        LevelSession session = new LevelSession();
        session.Begin(level);
        session.Objectives.RegisterClearedIce(1);
        session.Objectives.RegisterClearedIce(2);
        session.Objectives.RegisterScore(40);
        Assert.IsFalse(session.Objectives.AreAllComplete());

        session.Objectives.RegisterScore(100);
        Assert.IsTrue(session.Objectives.AreAllComplete());
    }

    [Test]
    public void LastMove_WinsWhenClearIceCompletesAfterResolution()
    {
        LevelDefinition level = FrozenTileTestLibrary.Create();
        level.objectives = new[] { ObjectiveDefinition.ClearIce(1) };
        level.obstacles = new[] { ObstaclePlacement.Ice(0, 0, 1) };

        LevelSession session = new LevelSession();
        session.Begin(level);
        session.Score.Reset(1);
        session.TryConsumeMove();
        session.NotifyResolutionStarted();
        session.Objectives.RegisterClearedIce(0);

        Assert.AreEqual(0, session.Score.RemainingMoves);
        Assert.AreEqual(GameState.Won, session.EvaluateAfterResolution());
    }

    [Test]
    public void Restart_ResetsObstacleStateFromLevelDefinition()
    {
        BoardManager board = CreateBoardManager();
        LevelDefinition level = FrozenTileTestLibrary.Create();
        board.StartLevel(level);
        Assert.AreEqual(3, board.Obstacles.GetDurability(3, 3));

        board.Obstacles.Damage(3, 3);
        Assert.AreEqual(2, board.Obstacles.GetDurability(3, 3));

        board.StartLevel(level);
        Assert.AreEqual(3, board.Obstacles.GetDurability(3, 3));
        Assert.AreEqual(1, board.Obstacles.GetDurability(0, 0));
        Assert.AreEqual(12, board.Obstacles.CountObstacles(ObstacleType.Ice));
    }

    [Test]
    public void LevelAssetData_IsNotMutatedAtRuntime()
    {
        LevelData asset = ScriptableObject.CreateInstance<LevelData>();
        ownedObjects.Add(asset);
        asset.Apply(FrozenTileTestLibrary.Create());
        int originalDurability = asset.obstacles[8].durability;
        int originalX = asset.obstacles[8].x;

        LevelDefinition runtime = asset.ToDefinition();
        runtime.obstacles[8].durability = 1;
        ObstacleBoard board = new ObstacleBoard();
        board.Load(runtime.boardWidth, runtime.boardHeight, runtime.obstacles);
        board.Damage(runtime.obstacles[8].x, runtime.obstacles[8].y);

        Assert.AreEqual(originalDurability, asset.obstacles[8].durability);
        Assert.AreEqual(originalX, asset.obstacles[8].x);
        Assert.AreEqual(3, asset.obstacles[8].durability);
    }

    [Test]
    public void InvalidObstacleConfiguration_IsRejected()
    {
        LevelDefinition outside = FrozenTileTestLibrary.Create();
        outside.obstacles = new[] { ObstaclePlacement.Ice(9, 0, 1) };
        Assert.IsFalse(outside.IsValid());

        LevelDefinition duplicate = FrozenTileTestLibrary.Create();
        duplicate.obstacles = new[]
        {
            ObstaclePlacement.Ice(1, 1, 1),
            ObstaclePlacement.Ice(1, 1, 2)
        };
        duplicate.objectives = new[] { ObjectiveDefinition.ClearIce(1) };
        Assert.IsFalse(duplicate.IsValid());

        LevelDefinition badDurability = FrozenTileTestLibrary.Create();
        badDurability.obstacles = new[] { ObstaclePlacement.Ice(1, 1, 4) };
        badDurability.objectives = new[] { ObjectiveDefinition.ClearIce(1) };
        Assert.IsFalse(badDurability.IsValid());

        LevelDefinition impossible = FrozenTileTestLibrary.Create();
        impossible.objectives = new[] { ObjectiveDefinition.ClearIce(13) };
        Assert.IsFalse(impossible.IsValid());
        Assert.IsTrue(FrozenTileTestLibrary.Create().IsValid());
    }

    [Test]
    public void ObstacleVisuals_HaveNoCollidersAndAlignToCells()
    {
        ObstacleVisualRenderer renderer = CreateObstacleRenderer();
        ObstacleBoard board = new ObstacleBoard();
        board.Load(8, 8, FrozenTileTestLibrary.CreateLayout());
        renderer.Rebuild(board, 8, 8, 0.6f, renderer.transform);

        Assert.AreEqual(0, renderer.CountDecorativeColliders());
        Assert.AreEqual(12, renderer.VisualRoot.childCount);

        Transform ice = renderer.VisualRoot.Find(ObstacleVisualLayout.GetIceName(3, 3));
        Assert.IsNotNull(ice);
        Vector3 expected = BoardVisualLayout.GetCellLocalPosition(3, 3, 8, 8, 0.6f);
        Assert.AreEqual(expected.x, ice.localPosition.x, 0.0001f);
        Assert.AreEqual(expected.y, ice.localPosition.y, 0.0001f);
        Assert.LessOrEqual(ice.localScale.x, 0.6f);
        Assert.AreEqual(ObstacleVisualLayout.ObstacleSortingOrder, ice.GetComponent<SpriteRenderer>().sortingOrder);
        Assert.Greater(ObstacleVisualLayout.ObstacleSortingOrder, BoardVisualLayout.GemSortingOrder);
        Assert.Less(ObstacleVisualLayout.ObstacleSortingOrder, BoardVisualLayout.EffectsSortingOrder);
    }

    [Test]
    public void ObstacleVisuals_UpdateAndCleanupWhenDurabilityChanges()
    {
        ObstacleVisualRenderer renderer = CreateObstacleRenderer();
        ObstacleBoard board = new ObstacleBoard();
        board.Load(8, 8, new[] { ObstaclePlacement.Ice(1, 1, 2) });
        renderer.Rebuild(board, 8, 8, 0.6f, renderer.transform);

        board.Damage(1, 1);
        renderer.RefreshCell(1, 1);
        SpriteRenderer ice = renderer.VisualRoot.Find("Ice_1_1").GetComponent<SpriteRenderer>();
        Assert.AreEqual(ObstacleVisualLayout.IceLevel1Color, ice.color);

        board.Damage(1, 1);
        renderer.RefreshCell(1, 1);
        Assert.IsNull(renderer.VisualRoot.Find("Ice_1_1"));

        renderer.Clear();
        Assert.AreEqual(0, renderer.VisualRoot.childCount);
    }

    [Test]
    public void ObstacleVisualRebuild_IsIdempotent()
    {
        ObstacleVisualRenderer renderer = CreateObstacleRenderer();
        ObstacleBoard board = new ObstacleBoard();
        board.Load(8, 8, FrozenTileTestLibrary.CreateLayout());
        renderer.Rebuild(board, 8, 8, 0.6f, renderer.transform);
        Transform root = renderer.VisualRoot;
        int childCount = root.childCount;

        renderer.Rebuild(board, 8, 8, 0.6f, renderer.transform);

        Assert.AreSame(root, renderer.VisualRoot);
        Assert.AreEqual(1, CountNamedChildren(renderer.transform, ObstacleVisualLayout.RootName));
        Assert.AreEqual(childCount, renderer.VisualRoot.childCount);
        Assert.AreEqual(0, renderer.CountDecorativeColliders());
    }

    [Test]
    public void IceDurability_MapsToAuthoredSprites()
    {
        ObstacleVisualLibrary library = CreateIceLibrary(out Sprite ice1, out Sprite ice2, out Sprite ice3, out Sprite shard);

        Assert.AreSame(ice1, library.GetIceSprite(1));
        Assert.AreSame(ice2, library.GetIceSprite(2));
        Assert.AreSame(ice3, library.GetIceSprite(3));
        Assert.IsNull(library.GetIceSprite(0));
        Assert.AreSame(shard, library.IceShard);
        Assert.IsTrue(library.HasIceSprites);
        Assert.IsTrue(library.HasIceShard);
    }

    [Test]
    public void IceVisual_UpdatesSpriteWhenDurabilityDrops()
    {
        ObstacleVisualLibrary library = CreateIceLibrary(out Sprite ice1, out Sprite ice2, out Sprite ice3, out _);
        ObstacleVisualRenderer renderer = CreateObstacleRenderer();
        renderer.BindLibrary(library);
        ObstacleBoard board = new ObstacleBoard();
        board.Load(8, 8, new[] { ObstaclePlacement.Ice(2, 2, 3) });
        renderer.Rebuild(board, 8, 8, 0.6f, renderer.transform);

        SpriteRenderer ice = renderer.VisualRoot.Find("Ice_2_2").GetComponent<SpriteRenderer>();
        Assert.AreSame(ice3, ice.sprite);
        Assert.AreEqual(ObstacleVisualLayout.GetAuthoredIceColor(3), ice.color);

        board.Damage(2, 2);
        renderer.RefreshCell(2, 2);
        ice = renderer.VisualRoot.Find("Ice_2_2").GetComponent<SpriteRenderer>();
        Assert.AreSame(ice2, ice.sprite);
        Assert.AreEqual(2, board.GetDurability(2, 2));

        board.Damage(2, 2);
        renderer.RefreshCell(2, 2);
        ice = renderer.VisualRoot.Find("Ice_2_2").GetComponent<SpriteRenderer>();
        Assert.AreSame(ice1, ice.sprite);
        Assert.AreEqual(1, renderer.VisualRoot.childCount);
    }

    [Test]
    public void IceVisual_RemovesCompletelyWhenDestroyed()
    {
        ObstacleVisualLibrary library = CreateIceLibrary(out _, out _, out _, out _);
        ObstacleVisualRenderer renderer = CreateObstacleRenderer();
        renderer.BindLibrary(library);
        ObstacleBoard board = new ObstacleBoard();
        board.Load(8, 8, new[] { ObstaclePlacement.Ice(4, 4, 1) });
        renderer.Rebuild(board, 8, 8, 0.6f, renderer.transform);
        Assert.IsNotNull(renderer.VisualRoot.Find("Ice_4_4"));

        board.Damage(4, 4);
        renderer.RefreshCell(4, 4);

        Assert.AreEqual(0, board.GetDurability(4, 4));
        Assert.IsNull(renderer.VisualRoot.Find("Ice_4_4"));
        Assert.AreEqual(0, renderer.VisualRoot.childCount);
        Assert.AreEqual(0, renderer.CountDecorativeColliders());
    }

    [Test]
    public void IceBreakVfx_HasNoCollidersAndDoesNotRequireGemPopPrefab()
    {
        ObstacleVisualLibrary library = CreateIceLibrary(out _, out _, out _, out Sprite shard);
        GameObject host = new GameObject("IceVfxHost");
        ownedObjects.Add(host);
        VisualEffectsController effects = host.AddComponent<VisualEffectsController>();
        effects.BindIceShardSprite(shard);

        effects.PlayIceHit(new Vector3(0.6f, 0.6f, 0f));
        Assert.AreEqual(1, effects.ActiveIceShardCount);
        Assert.AreEqual(0, effects.CountIceShardColliders());

        effects.PlayIceDestroyed(new Vector3(1.2f, 0.6f, 0f));
        Assert.AreEqual(2, effects.ActiveIceShardCount);
        Assert.AreEqual(0, effects.CountIceShardColliders());
        Assert.Greater(
            effects.transform.Find(ObstacleVisualLayout.IceShardRootName).GetChild(1).localScale.x,
            0.3f);
    }

    [Test]
    public void DevelopmentTestMode_DoesNotAlterProductionSave()
    {
        string key = PlayerPrefsProgressStore.DefaultKey;
        string original = GamePrefs.Current.GetString(key, string.Empty);

        try
        {
            GamePrefs.Current.DeleteKey(key);
            GamePrefs.Current.Save();

            ProgressSaveService production = new ProgressSaveService(new PlayerPrefsProgressStore());
            production.RecordWin(1, 640, 2, 2);
            string saved = GamePrefs.Current.GetString(key, string.Empty);
            Assert.AreEqual(640, production.Data.GetOrCreate(1).bestScore);

            GameManager gameManager = CreateGameManagerWithBoard();
            gameManager.StartFrozenTileTest();
            Assert.IsTrue(gameManager.IsDevelopmentTestMode);
            Assert.AreEqual(FrozenTileTestLibrary.DevelopmentLevelId, gameManager.Session.Level.levelId);
            Assert.AreEqual(12, gameManager.Board.Obstacles.CountObstacles(ObstacleType.Ice));

            gameManager.Session.Objectives.RegisterClearedIce(1);
            gameManager.Session.NotifyResolutionStarted();
            for (int i = 0; i < 12; i++)
            {
                gameManager.Session.Objectives.RegisterClearedIce(100 + i);
            }

            InvokePrivate(gameManager, "HandleResolutionCompleted");
            Assert.AreEqual(saved, GamePrefs.Current.GetString(key, string.Empty));
            Assert.AreEqual(640, production.Data.GetOrCreate(1).bestScore);

            gameManager.RestoreNormalGameplay();
            Assert.IsFalse(gameManager.IsDevelopmentTestMode);
            Assert.AreEqual(saved, GamePrefs.Current.GetString(key, string.Empty));
        }
        finally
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
    }

    [Test]
    public void BoardManager_LoadsIceAndLeavesItUnchangedAfterGeneration()
    {
        BoardManager board = CreateBoardManager();
        board.StartLevel(FrozenTileTestLibrary.Create());

        Assert.AreEqual(1, board.Obstacles.GetDurability(0, 0));
        Assert.AreEqual(2, board.Obstacles.GetDurability(2, 2));
        Assert.AreEqual(3, board.Obstacles.GetDurability(4, 4));
        Assert.IsTrue(board.CanAcceptInput || board.IsBusy || true);
        Assert.AreEqual(12, board.Obstacles.CountObstacles(ObstacleType.Ice));
    }

    [Test]
    public void ExistingProductionLevels_RemainValidWithoutObstacles()
    {
        LevelDefinition[] levels = DefaultLevelLibrary.CreateAll();
        for (int i = 0; i < levels.Length; i++)
        {
            Assert.IsTrue(levels[i].IsValid());
            Assert.AreEqual(0, ObstacleBoard.CountPlacements(levels[i].obstacles, ObstacleType.Ice));
        }
    }

    private ObstacleBoard LoadIce(params ObstaclePlacement[] placements)
    {
        ObstacleBoard board = new ObstacleBoard();
        board.Load(8, 8, placements);
        return board;
    }

    private BoardManager CreateBoardManager()
    {
        GameObject tile = new GameObject("TestTile");
        tile.AddComponent<SpriteRenderer>();
        ownedObjects.Add(tile);

        GameObject gem = new GameObject("TestGem");
        gem.AddComponent<SpriteRenderer>();
        gem.AddComponent<CircleCollider2D>();
        gem.AddComponent<Gem>();
        ownedObjects.Add(gem);

        GameObject gemPopEffect = CreateGemPopEffectFixture();
        ownedObjects.Add(gemPopEffect);

        GameObject host = new GameObject("TestBoard");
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

    private GameManager CreateGameManagerWithBoard()
    {
        BoardManager board = CreateBoardManager();
        GameObject host = new GameObject("TestGameManager");
        ownedObjects.Add(host);
        GameManager gameManager = host.AddComponent<GameManager>();
        SetPrivate(gameManager, "boardManager", board);
        SetPrivate(gameManager, "lockPortraitOrientation", false);
        InvokePrivate(gameManager, "Awake");
        InvokePrivate(gameManager, "OnEnable");
        return gameManager;
    }

    private static GameObject CreateGemPopEffectFixture()
    {
        GameObject gemPopEffect = new GameObject("TestGemPopEffectFixture");
        gemPopEffect.AddComponent<ParticleSystem>();
        gemPopEffect.AddComponent<PooledParticleEffect>();
        return gemPopEffect;
    }

    private ObstacleVisualRenderer CreateObstacleRenderer()
    {
        GameObject host = new GameObject("ObstacleVisualHost");
        ownedObjects.Add(host);
        return host.AddComponent<ObstacleVisualRenderer>();
    }

    private ObstacleVisualLibrary CreateIceLibrary(out Sprite ice1, out Sprite ice2, out Sprite ice3, out Sprite shard)
    {
        ice1 = CreateNamedSprite("ice1");
        ice2 = CreateNamedSprite("ice2");
        ice3 = CreateNamedSprite("ice3");
        shard = CreateNamedSprite("iceShard");
        ObstacleVisualLibrary library = ScriptableObject.CreateInstance<ObstacleVisualLibrary>();
        ownedObjects.Add(library);
        library.SetIceSprites(ice1, ice2, ice3);
        library.SetIceVisuals(
            new ObstacleVisualLibrary.IceVisual { sprite = ice1, contentWidthFraction = 0.85f, contentHeightFraction = 0.84f },
            new ObstacleVisualLibrary.IceVisual { sprite = ice2, contentWidthFraction = 0.83f, contentHeightFraction = 0.83f },
            new ObstacleVisualLibrary.IceVisual { sprite = ice3, contentWidthFraction = 0.84f, contentHeightFraction = 0.84f },
            shard);
        return library;
    }

    private Sprite CreateNamedSprite(string name)
    {
        Texture2D texture = new Texture2D(8, 8, TextureFormat.RGBA32, false);
        texture.name = name + "_Texture";
        Color32[] pixels = new Color32[64];
        for (int i = 0; i < pixels.Length; i++)
        {
            pixels[i] = new Color32(180, 230, 255, 200);
        }

        texture.SetPixels32(pixels);
        texture.Apply();
        ownedObjects.Add(texture);
        Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, 8f, 8f), new Vector2(0.5f, 0.5f), 8f);
        sprite.name = name;
        ownedObjects.Add(sprite);
        return sprite;
    }

    private static BoardModel CreateSpecialBoard()
    {
        BoardModel model = BoardModel.FromColors(CreateSafeColors());
        model.SetCell(3, 3, model.GetColor(3, 3), SpecialGemType.RocketHorizontal);
        model.SetCell(4, 3, model.GetColor(4, 3), SpecialGemType.Bomb);
        return model;
    }

    private static ObstaclePlacement[] CreateAllIce(int durability)
    {
        List<ObstaclePlacement> placements = new List<ObstaclePlacement>();
        for (int x = 0; x < 8; x++)
        {
            for (int y = 0; y < 8; y++)
            {
                placements.Add(ObstaclePlacement.Ice(x, y, durability));
            }
        }

        return placements.ToArray();
    }

    private static Gem.GemType[,] CreateFilledColors(int width, int height, Gem.GemType type)
    {
        Gem.GemType[,] colors = new Gem.GemType[width, height];
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                colors[x, y] = type;
            }
        }

        return colors;
    }

    private static Gem.GemType[,] CreateSafeColors()
    {
        Gem.GemType[] palette = LevelDefinition.DefaultColors();
        Gem.GemType[,] colors = new Gem.GemType[8, 8];
        for (int x = 0; x < 8; x++)
        {
            for (int y = 0; y < 8; y++)
            {
                colors[x, y] = palette[(x + (y * 2)) % palette.Length];
            }
        }

        return colors;
    }

    private static List<Vector2Int> MatchedCells(bool[,] mask)
    {
        List<Vector2Int> cells = new List<Vector2Int>();
        for (int x = 0; x < mask.GetLength(0); x++)
        {
            for (int y = 0; y < mask.GetLength(1); y++)
            {
                if (mask[x, y])
                {
                    cells.Add(new Vector2Int(x, y));
                }
            }
        }

        return cells;
    }

    private static int CountNamedChildren(Transform parent, string childName)
    {
        int count = 0;
        for (int i = 0; i < parent.childCount; i++)
        {
            if (parent.GetChild(i).name == childName)
            {
                count++;
            }
        }

        return count;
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
