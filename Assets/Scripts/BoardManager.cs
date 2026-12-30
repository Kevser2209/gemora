using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoardManager : MonoBehaviour
{
    [Header("Board Settings")]
    [SerializeField] private int width = 8;
    [SerializeField] private int height = 8;
    [SerializeField] private float cellSize = 0.6f;

    [Header("Prefabs")]
    [SerializeField] private GameObject tilePrefab;
    [SerializeField] private GameObject gemPrefab;
    [SerializeField] private GameObject gemPopEffectPrefab;

    [Header("Timing")]
    [SerializeField] private float swapDuration = 0.2f;
    [SerializeField] private float fallDuration = 0.25f;
    [SerializeField] private float refillDuration = 0.35f;
    [SerializeField] private float postClearDelay = 0.1f;
    [SerializeField] private float postRefillDelay = 0.15f;
    [SerializeField] private float hintDelay = 5f;

    [Header("Specials")]
    [SerializeField] private int bombRadius = SpecialEffectResolver.DefaultBombRadius;
    [SerializeField] private int maxCascadeWaves = 40;
    [SerializeField] private int maxShuffleAttempts = BoardShuffler.DefaultMaxAttempts;

    [Header("Scoring")]
    [SerializeField] private ScoreConfig scoreConfig = new ScoreConfig();

    public int Width => width;
    public int Height => height;
    public float CellSize => cellSize;
    public bool IsBusy => isBusy;
    public bool CanAcceptInput => boardReady && !isBusy && !sessionInputLocked;
    public int Score => scoreModel != null ? scoreModel.Score : 0;
    public int Combo => scoreModel != null ? scoreModel.Combo : 0;
    public int RemainingMoves => scoreModel != null ? scoreModel.RemainingMoves : 0;
    public Gem.GemType?[,] TypeGrid => typeGrid;
    public ObstacleBoard Obstacles => obstacleBoard;

    public event Action<int> MatchesCleared;
    public event Action BoardSettled;
    public event Action<int> ScoreChanged;
    public event Action<int> ComboChanged;
    public event Action<int> MovesChanged;
    public event Action<int, Gem.GemType> GemCollected;
    public event Action<int, SpecialGemType> SpecialGemActivated;
    public event Action ClearWaveStarted;
    public event Action SuccessfulActionStarted;
    public event Action ResolutionCompleted;
    public event Action<int, int> IceDamaged;
    public event Action<int> IceDestroyed;
    public event Action GemSelected;
    public event Action SwapStarted;
    public event Action InvalidSwap;
    public event Action SpecialCombinationActivated;
    public event Action LevelStarted;

    private Gem[,] gems;
    private Gem.GemType?[,] typeGrid;
    private SpecialGemType[,] specialGrid;
    private bool[,] matchMask;
    private BoardModel boardModel;
    private Gem selectedGem;
    private bool isBusy;
    private bool boardReady;
    private System.Random random;
    private ObjectPool<Gem> gemPool;
    private Transform gemPoolRoot;
    private VisualEffectsController visualEffects;
    private BoardInput boardInput;
    private DebugHud debugHud;
    private BoardVisualRenderer boardVisualRenderer;
    private ObstacleVisualRenderer obstacleVisualRenderer;
    private readonly ObstacleBoard obstacleBoard = new ObstacleBoard();
    private ObstaclePlacement[] obstaclePlacements = System.Array.Empty<ObstaclePlacement>();
    private readonly System.Collections.Generic.HashSet<int> obstacleWaveDamage = new System.Collections.Generic.HashSet<int>();
    private ScoreModel scoreModel;
    private Gem.GemType[] availableColors = LevelDefinition.DefaultColors();
    private bool boardObjectsCreated;
    private bool sessionInputLocked;
    private float idleTimer;
    private Gem hintFirst;
    private Gem hintSecond;
    private readonly List<Coroutine> routineBuffer = new List<Coroutine>(64);
    private readonly List<Gem> matchedGemBuffer = new List<Gem>(64);
    private readonly List<MatchDetector.MatchGroup> matchGroups = new List<MatchDetector.MatchGroup>(16);
    private readonly List<SpecialCreation> specialCreations = new List<SpecialCreation>(8);
    private readonly HashSet<Vector2Int> clearCells = new HashSet<Vector2Int>();
    private readonly HashSet<int> scoredCells = new HashSet<int>();
    private readonly List<SpecialActivation> activations = new List<SpecialActivation>(16);
    private readonly HashSet<int> activatedSpecials = new HashSet<int>();

    public IReadOnlyList<MatchDetector.MatchGroup> LastMatchGroups => matchGroups;

    private void Awake()
    {
        random = new System.Random(Environment.TickCount);
        BindScoreModel(new ScoreModel(scoreConfig));
        EnsureRuntimeCollaborators();
    }

    private void Start()
    {
        if (FindAnyObjectByType<GameManager>() != null)
        {
            return;
        }

        StartLevel(DefaultLevelLibrary.Create(1));
    }

    private void Update()
    {
        if (!boardReady || isBusy || sessionInputLocked)
        {
            return;
        }

        idleTimer += Time.deltaTime;
        if (idleTimer >= hintDelay && hintFirst == null)
        {
            TryShowHint();
        }
    }

    private void OnDisable()
    {
        ReleaseInputLock();
        ClearSelection();
        ClearHint();
    }

    public Vector3 GetCellWorldPosition(int x, int y, float z = 0f)
    {
        return new Vector3(
            (x - (width - 1) / 2f) * cellSize,
            (y - (height - 1) / 2f) * cellSize,
            z);
    }

    public Gem GetGem(int x, int y)
    {
        if (!IsInside(x, y) || gems == null)
        {
            return null;
        }

        return gems[x, y];
    }

    public void NotifyPlayerInteraction()
    {
        idleTimer = 0f;
        ClearHint();
    }

    public void SetSessionInputLocked(bool locked)
    {
        sessionInputLocked = locked;
        if (locked)
        {
            ClearSelection();
            ClearHint();
        }
    }

    public void ReplaceScoreModel(ScoreModel model)
    {
        BindScoreModel(model ?? new ScoreModel(scoreConfig));
    }

    public void StartLevel(LevelDefinition level)
    {
        if (level == null)
        {
            level = DefaultLevelLibrary.Create(1);
        }

        width = Mathf.Max(1, level.boardWidth);
        height = Mathf.Max(1, level.boardHeight);
        availableColors = level.availableColors != null && level.availableColors.Length > 0
            ? level.availableColors
            : LevelDefinition.DefaultColors();
        obstaclePlacements = ObstacleBoard.ClonePlacements(level.obstacles);
        random = level.useDeterministicSeed
            ? new System.Random(level.seed)
            : new System.Random(Environment.TickCount);

        if (scoreModel != null)
        {
            scoreModel.Reset(level.startingMoves);
        }

        RebuildBoard();
        LevelStarted?.Invoke();
    }

    public void SelectGem(Gem gem)
    {
        if (isBusy || sessionInputLocked || gem == null || !boardReady)
        {
            return;
        }

        NotifyPlayerInteraction();

        if (selectedGem == null)
        {
            selectedGem = gem;
            selectedGem.SetSelected(true);
            GemSelected?.Invoke();
            return;
        }

        if (selectedGem == gem)
        {
            ClearSelection();
            return;
        }

        if (MatchDetector.AreAdjacent(selectedGem.X, selectedGem.Y, gem.X, gem.Y))
        {
            Gem first = selectedGem;
            ClearSelection();
            StartCoroutine(HandleSwap(first, gem));
            return;
        }

        selectedGem.SetSelected(false);
        selectedGem = gem;
        selectedGem.SetSelected(true);
        GemSelected?.Invoke();
    }

    public void TrySwipeSwap(Gem gem, Vector2Int direction)
    {
        if (isBusy || sessionInputLocked || gem == null || !boardReady)
        {
            return;
        }

        NotifyPlayerInteraction();

        int targetX = gem.X + direction.x;
        int targetY = gem.Y + direction.y;
        Gem neighbor = GetGem(targetX, targetY);
        if (neighbor == null)
        {
            return;
        }

        ClearSelection();
        StartCoroutine(HandleSwap(gem, neighbor));
    }

    public void ClearSelection()
    {
        if (selectedGem != null)
        {
            selectedGem.SetSelected(false);
            selectedGem = null;
        }
    }

    private void EnsureRuntimeCollaborators()
    {
        visualEffects = GetComponent<VisualEffectsController>();
        if (visualEffects == null)
        {
            visualEffects = gameObject.AddComponent<VisualEffectsController>();
        }

        boardInput = GetComponent<BoardInput>();
        if (boardInput == null)
        {
            boardInput = gameObject.AddComponent<BoardInput>();
        }

        debugHud = GetComponent<DebugHud>();
        if (debugHud == null)
        {
            debugHud = gameObject.AddComponent<DebugHud>();
        }

        boardVisualRenderer = GetComponent<BoardVisualRenderer>();
        obstacleVisualRenderer = GetComponent<ObstacleVisualRenderer>();

        BoardCameraFitter cameraFitter = GetComponent<BoardCameraFitter>();
        if (cameraFitter == null)
        {
            cameraFitter = gameObject.AddComponent<BoardCameraFitter>();
        }

        cameraFitter.Bind(this, Camera.main);
        if (Application.isPlaying)
        {
            cameraFitter.Apply();
        }

        boardInput.Bind(this, Camera.main);
        visualEffects.Initialize(gemPopEffectPrefab);
        visualEffects.BindBoardMetrics(width, height, cellSize);
        if (obstacleVisualRenderer != null && obstacleVisualRenderer.Library != null)
        {
            visualEffects.BindIceShardSprite(obstacleVisualRenderer.Library.IceShard);
        }

        debugHud.Bind(this);
    }

    private void BindScoreModel(ScoreModel model)
    {
        scoreModel = model;
        scoreModel.ScoreChanged += value => ScoreChanged?.Invoke(value);
        scoreModel.ComboChanged += value => ComboChanged?.Invoke(value);
        scoreModel.MovesChanged += value => MovesChanged?.Invoke(value);
    }

    private void RebuildBoard()
    {
        if (tilePrefab == null || gemPrefab == null)
        {
            Debug.LogError("BoardManager is missing tile or gem prefab references.");
            return;
        }

        boardReady = false;
        visualEffects?.ClearActiveEffects();
        visualEffects?.BindBoardMetrics(width, height, cellSize);
        EnsureBoardObjects();
        RecycleActiveGems();

        Gem.GemType[,] generated = BoardGenerator.Generate(width, height, random, availableColors);
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector3 position = GetCellWorldPosition(x, y);
                Gem gem = SpawnGem(x, y, generated[x, y], SpecialGemType.None, position);
                gems[x, y] = gem;
            }
        }

        SyncModelFromGems();
        EnsurePlayableBoard();
        obstacleBoard.Load(width, height, obstaclePlacements);
        RefreshBoardVisuals();
        RefreshObstacleVisuals();
        boardReady = true;
        BoardSettled?.Invoke();
    }

    private void RefreshBoardVisuals()
    {
        if (boardVisualRenderer == null)
        {
            boardVisualRenderer = GetComponent<BoardVisualRenderer>();
        }

        if (boardVisualRenderer != null)
        {
            boardVisualRenderer.Rebuild(this);
        }
    }

    private void RefreshObstacleVisuals()
    {
        if (obstacleVisualRenderer == null)
        {
            obstacleVisualRenderer = GetComponent<ObstacleVisualRenderer>();
        }

        if (obstacleVisualRenderer != null)
        {
            obstacleVisualRenderer.Rebuild(this);
        }
    }

    private void EnsureBoardObjects()
    {
        if (boardObjectsCreated && gems != null && gems.GetLength(0) == width && gems.GetLength(1) == height)
        {
            return;
        }

        gems = new Gem[width, height];
        typeGrid = new Gem.GemType?[width, height];
        specialGrid = new SpecialGemType[width, height];
        matchMask = new bool[width, height];
        boardModel = new BoardModel(width, height);

        CreateGemPool();

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector3 position = GetCellWorldPosition(x, y);
                GameObject tile = Instantiate(tilePrefab, position, Quaternion.identity, transform);
                tile.name = $"Tile_{x}_{y}";
            }
        }

        boardObjectsCreated = true;
    }

    private void RecycleActiveGems()
    {
        if (gems == null)
        {
            return;
        }

        for (int x = 0; x < gems.GetLength(0); x++)
        {
            for (int y = 0; y < gems.GetLength(1); y++)
            {
                Gem gem = gems[x, y];
                if (gem == null)
                {
                    continue;
                }

                RecycleGem(gem);
                gems[x, y] = null;
            }
        }
    }

    private void CreateGemPool()
    {
        if (gemPoolRoot == null)
        {
            GameObject root = new GameObject("GemPool");
            gemPoolRoot = root.transform;
            gemPoolRoot.SetParent(transform, false);
        }

        Gem gemPrefabComponent = gemPrefab.GetComponent<Gem>();
        if (gemPrefabComponent == null)
        {
            Debug.LogError("Gem prefab is missing the Gem component.");
            return;
        }

        gemPool = new ObjectPool<Gem>(gemPrefabComponent, gemPoolRoot, width * height + height);
    }

    private Gem SpawnGem(int x, int y, Gem.GemType type, SpecialGemType special, Vector3 position)
    {
        Gem gem = gemPool.Get();
        gem.transform.SetParent(transform, false);
        gem.transform.position = position;
        gem.transform.rotation = Quaternion.identity;
        gem.Initialize(x, y, type, special);
        return gem;
    }

    private IEnumerator HandleSwap(Gem first, Gem second)
    {
        if (first == null || second == null)
        {
            yield break;
        }

        isBusy = true;
        bool successfulAction = false;
        SwapStarted?.Invoke();

        try
        {
            int firstX = first.X;
            int firstY = first.Y;
            int secondX = second.X;
            int secondY = second.Y;

            yield return SwapGems(first, second);
            SyncModelFromGems();

            bool specialSwap = SpecialEffectResolver.IsSpecialSwap(first.Special, second.Special);
            bool combinationSwap = first.IsSpecial && second.IsSpecial;
            SpecialGemType firstSpecial = first.Special;
            SpecialGemType secondSpecial = second.Special;
            RefreshMatchData();

            if (!specialSwap && MatchDetector.CountMatchedCells(matchMask) == 0)
            {
                yield return SwapGems(first, second);
                SyncModelFromGems();
                first.PlayInvalidFeedback();
                second.PlayInvalidFeedback();
                InvalidSwap?.Invoke();
            }
            else
            {
                successfulAction = true;
                SuccessfulActionStarted?.Invoke();
                scoreModel.TryConsumeMove();
                int cascadeStart = 1;
                if (specialSwap)
                {
                    if (combinationSwap)
                    {
                        SpecialCombinationActivated?.Invoke();
                        if (visualEffects != null)
                        {
                            visualEffects.PlayCombination(
                                GetCellWorldPosition(secondX, secondY),
                                firstSpecial,
                                secondSpecial);
                        }
                    }

                    yield return ResolveSpecialSwap(firstX, firstY, secondX, secondY);
                    cascadeStart = 2;
                }

                yield return ResolveMatches(
                    specialSwap ? (Vector2Int?)null : new Vector2Int(first.X, first.Y),
                    specialSwap ? (Vector2Int?)null : new Vector2Int(second.X, second.Y),
                    cascadeStart);
                yield return EnsurePlayableBoardRoutine();
            }
        }
        finally
        {
            scoreModel.ResetCombo();
            ClearSelection();
            idleTimer = 0f;
            if (successfulAction && ResolutionCompleted != null)
            {
                ResolutionCompleted.Invoke();
            }
            else
            {
                ReleaseInputLock();
            }
        }
    }

    private IEnumerator SwapGems(Gem first, Gem second)
    {
        int firstX = first.X;
        int firstY = first.Y;
        int secondX = second.X;
        int secondY = second.Y;

        Vector3 firstPosition = first.transform.position;
        Vector3 secondPosition = second.transform.position;

        Coroutine firstMove = StartCoroutine(first.MoveTo(secondPosition, swapDuration));
        Coroutine secondMove = StartCoroutine(second.MoveTo(firstPosition, swapDuration));

        yield return firstMove;
        yield return secondMove;

        gems[firstX, firstY] = second;
        gems[secondX, secondY] = first;

        first.SetPosition(secondX, secondY);
        second.SetPosition(firstX, firstY);
    }

    private IEnumerator ResolveSpecialSwap(int firstX, int firstY, int secondX, int secondY)
    {
        // After the swap, the original first gem is at second position.
        SpecialEffectResolver.ResolveSwap(
            boardModel,
            secondX,
            secondY,
            firstX,
            firstY,
            bombRadius,
            clearCells,
            activations);

        yield return ClearResolvedCells(1);
        yield return new WaitForSeconds(postClearDelay);
        yield return ApplyGravity();
        yield return RefillBoard();
        yield return new WaitForSeconds(postRefillDelay);
        SyncModelFromGems();
    }

    private IEnumerator ResolveMatches(Vector2Int? preferredA, Vector2Int? preferredB, int cascadeStart)
    {
        int waves = 0;
        RefreshMatchData();

        while (MatchDetector.CountMatchedCells(matchMask) > 0 && waves < maxCascadeWaves)
        {
            waves++;
            int cascadeIndex = cascadeStart + waves - 1;
            SpecialMatchAnalyzer.Analyze(
                boardModel,
                matchMask,
                matchGroups,
                waves == 1 ? preferredA : null,
                waves == 1 ? preferredB : null,
                specialCreations);

            yield return DestroyMatchesAndCreateSpecials(cascadeIndex);
            if (visualEffects != null)
            {
                visualEffects.PlayCascadeFeedback(GetBoardCenter(), cascadeIndex);
            }
            yield return new WaitForSeconds(postClearDelay);
            yield return ApplyGravity();
            yield return RefillBoard();
            yield return new WaitForSeconds(postRefillDelay);
            SyncModelFromGems();
            RefreshMatchData();
        }

        BoardSettled?.Invoke();
    }

    private IEnumerator DestroyMatchesAndCreateSpecials(int cascadeIndex)
    {
        HashSet<int> reserved = new HashSet<int>();
        for (int i = 0; i < specialCreations.Count; i++)
        {
            SpecialCreation creation = specialCreations[i];
            reserved.Add(Pack(creation.X, creation.Y));
            Gem gem = gems[creation.X, creation.Y];
            if (gem != null)
            {
                gem.SetSpecial(creation.Special);
            }
        }

        clearCells.Clear();
        activations.Clear();
        activatedSpecials.Clear();

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (!matchMask[x, y] || reserved.Contains(Pack(x, y)))
                {
                    continue;
                }

                clearCells.Add(new Vector2Int(x, y));
                Gem gem = gems[x, y];
                if (gem != null && gem.IsSpecial)
                {
                    activations.Add(new SpecialActivation(
                        x,
                        y,
                        gem.Special,
                        gem.Special == SpecialGemType.RoyalOrb ? gem.Type : (Gem.GemType?)null));
                }
            }
        }

        SpecialEffectResolver.ResolveChain(boardModel, clearCells, activations, bombRadius);
        yield return ClearResolvedCells(cascadeIndex);
    }

    private IEnumerator ClearResolvedCells(int cascadeIndex)
    {
        matchedGemBuffer.Clear();
        routineBuffer.Clear();
        scoredCells.Clear();
        obstacleWaveDamage.Clear();
        ClearWaveStarted?.Invoke();
        ApplyObstacleWaveDamage();
        int specialBonus = 0;

        for (int i = 0; i < activations.Count; i++)
        {
            SpecialActivation activation = activations[i];
            int key = Pack(activation.X, activation.Y);
            if (!activatedSpecials.Add(key))
            {
                continue;
            }

            specialBonus += scoreModel.GetSpecialBonus(activation.Special);
            SpecialGemActivated?.Invoke(Pack(activation.X, activation.Y), activation.Special);
            Gem specialGem = GetGem(activation.X, activation.Y);
            if (visualEffects != null && specialGem != null)
            {
                visualEffects.PlaySpecialActivation(
                    specialGem.transform.position,
                    activation.Special,
                    GemPalette.GetColor(specialGem.Type));
                if (activation.Special == SpecialGemType.RoyalOrb)
                {
                    CollectOrbBeamTargets(specialGem.transform.position);
                    visualEffects.PlayRoyalOrbBeams(specialGem.transform.position, visualEffects.BeamTargetBuffer);
                }
            }
        }

        foreach (Vector2Int cell in clearCells)
        {
            Gem gem = GetGem(cell.x, cell.y);
            if (gem == null)
            {
                continue;
            }

            int key = Pack(cell.x, cell.y);
            if (!scoredCells.Add(key))
            {
                continue;
            }

            matchedGemBuffer.Add(gem);
            GemCollected?.Invoke(key, gem.Type);
            if (visualEffects != null)
            {
                visualEffects.PlayGemPop(gem.transform.position, GemPalette.GetColor(gem.Type));
            }

            routineBuffer.Add(StartCoroutine(gem.PopAnimation()));
        }

        int clearedCount = matchedGemBuffer.Count;
        scoreModel.RegisterClear(clearedCount, cascadeIndex, specialBonus);

        for (int i = 0; i < routineBuffer.Count; i++)
        {
            yield return routineBuffer[i];
        }

        for (int i = 0; i < matchedGemBuffer.Count; i++)
        {
            Gem gem = matchedGemBuffer[i];
            if (gem == null)
            {
                continue;
            }

            if (gems[gem.X, gem.Y] == gem)
            {
                gems[gem.X, gem.Y] = null;
            }

            RecycleGem(gem);
        }

        SyncModelFromGems();
        MatchesCleared?.Invoke(clearedCount);
    }

    private void ApplyObstacleWaveDamage()
    {
        System.Collections.Generic.List<ObstacleDamageResult> results =
            ObstacleResolution.ApplyWaveDamage(obstacleBoard, clearCells, obstacleWaveDamage);

        for (int i = 0; i < results.Count; i++)
        {
            ObstacleDamageResult result = results[i];
            IceDamaged?.Invoke(Pack(result.X, result.Y), result.RemainingDurability);
            if (obstacleVisualRenderer != null)
            {
                obstacleVisualRenderer.RefreshCell(result.X, result.Y);
            }

            if (visualEffects != null)
            {
                Vector3 icePosition = GetCellWorldPosition(result.X, result.Y);
                if (result.Destroyed)
                {
                    visualEffects.PlayIceDestroyed(icePosition);
                }
                else
                {
                    visualEffects.PlayIceHit(icePosition);
                }
            }

            if (result.Destroyed)
            {
                IceDestroyed?.Invoke(Pack(result.X, result.Y));
            }
        }
    }

    private IEnumerator ApplyGravity()
    {
        routineBuffer.Clear();

        for (int x = 0; x < width; x++)
        {
            int emptyY = 0;

            for (int y = 0; y < height; y++)
            {
                if (gems[x, y] == null)
                {
                    continue;
                }

                if (y != emptyY)
                {
                    Gem gem = gems[x, y];
                    gems[x, emptyY] = gem;
                    gems[x, y] = null;
                    gem.SetPosition(x, emptyY);

                    Vector3 targetPosition = GetCellWorldPosition(x, emptyY, gem.transform.position.z);
                    routineBuffer.Add(StartCoroutine(gem.FallTo(targetPosition, fallDuration)));
                }

                emptyY++;
            }
        }

        for (int i = 0; i < routineBuffer.Count; i++)
        {
            yield return routineBuffer[i];
        }

        SyncModelFromGems();
    }

    private IEnumerator RefillBoard()
    {
        routineBuffer.Clear();

        for (int x = 0; x < width; x++)
        {
            int spawnY = height;

            for (int y = 0; y < height; y++)
            {
                if (gems[x, y] != null)
                {
                    continue;
                }

                Vector3 targetPosition = GetCellWorldPosition(x, y);
                Vector3 spawnPosition = new Vector3(
                    targetPosition.x,
                    GetCellWorldPosition(x, spawnY).y,
                    0f);

                Gem.GemType type = BoardGenerator.NextRandomType(random, availableColors);
                Gem gem = SpawnGem(x, y, type, SpecialGemType.None, spawnPosition);
                gems[x, y] = gem;
                routineBuffer.Add(StartCoroutine(gem.FallTo(targetPosition, refillDuration)));
                spawnY++;
            }
        }

        for (int i = 0; i < routineBuffer.Count; i++)
        {
            yield return routineBuffer[i];
        }

        SyncModelFromGems();
    }

    private IEnumerator EnsurePlayableBoardRoutine()
    {
        if (EnsurePlayableBoard())
        {
            yield return null;
        }
    }

    private bool EnsurePlayableBoard()
    {
        SyncModelFromGems();
        RefreshMatchData();

        int safety = 0;
        while ((MatchDetector.CountMatchedCells(matchMask) > 0 ||
                ValidMoveFinder.IsDeadlocked(boardModel, matchMask)) &&
               safety < 8)
        {
            safety++;
            if (!BoardShuffler.TryShuffle(boardModel, random, matchMask, maxShuffleAttempts) &&
                !TryRebuildPlayableBoard())
            {
                ApplyModelToGems();
                RefreshMatchData();
                return BoardShuffler.IsPlayable(boardModel, matchMask);
            }

            ApplyModelToGems();
            RefreshMatchData();
        }

        return BoardShuffler.IsPlayable(boardModel, matchMask);
    }

    private bool TryRebuildPlayableBoard()
    {
        for (int attempt = 0; attempt < maxShuffleAttempts; attempt++)
        {
            Gem.GemType[,] generated = BoardGenerator.Generate(width, height, random, availableColors);
            boardModel = BoardModel.FromColors(generated);
            if (BoardShuffler.IsPlayable(boardModel, matchMask))
            {
                return true;
            }

            if (BoardShuffler.TryShuffle(boardModel, random, matchMask, maxShuffleAttempts) &&
                BoardShuffler.IsPlayable(boardModel, matchMask))
            {
                return true;
            }
        }

        return false;
    }

    private void TryShowHint()
    {
        SyncModelFromGems();
        if (!ValidMoveFinder.TryFindMove(boardModel, matchMask, out BoardMove move))
        {
            return;
        }

        hintFirst = GetGem(move.From.x, move.From.y);
        hintSecond = GetGem(move.To.x, move.To.y);
        if (hintFirst != null)
        {
            hintFirst.SetHint(true);
        }

        if (hintSecond != null)
        {
            hintSecond.SetHint(true);
        }
    }

    private void ClearHint()
    {
        if (hintFirst != null)
        {
            hintFirst.SetHint(false);
            hintFirst = null;
        }

        if (hintSecond != null)
        {
            hintSecond.SetHint(false);
            hintSecond = null;
        }
    }

    private void RecycleGem(Gem gem)
    {
        gem.PrepareForPool();
        gemPool.Release(gem);
    }

    private void RefreshMatchData()
    {
        MatchDetector.FindMatches(typeGrid, specialGrid, matchMask, matchGroups);
    }

    private void SyncModelFromGems()
    {
        if (boardModel == null)
        {
            boardModel = new BoardModel(width, height);
        }

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Gem gem = gems[x, y];
                if (gem == null)
                {
                    typeGrid[x, y] = null;
                    specialGrid[x, y] = SpecialGemType.None;
                    boardModel.ClearCell(x, y);
                }
                else
                {
                    typeGrid[x, y] = gem.Type;
                    specialGrid[x, y] = gem.Special;
                    boardModel.SetCell(x, y, gem.Type, gem.Special);
                }
            }
        }
    }

    private void ApplyModelToGems()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Gem.GemType? color = boardModel.GetColor(x, y);
                SpecialGemType special = boardModel.GetSpecial(x, y);
                Gem gem = gems[x, y];
                if (gem == null || !color.HasValue)
                {
                    continue;
                }

                gem.Initialize(x, y, color.Value, special);
                gem.transform.position = GetCellWorldPosition(x, y);
            }
        }

        SyncModelFromGems();
    }

    public void ReleaseInputLock()
    {
        isBusy = false;
    }

    private bool IsInside(int x, int y)
    {
        return x >= 0 && y >= 0 && x < width && y < height;
    }

    private int Pack(int x, int y)
    {
        return y * width + x;
    }

    private Vector3 GetBoardCenter()
    {
        return new Vector3(0f, 0.15f, 0f);
    }

    private void CollectOrbBeamTargets(Vector3 origin)
    {
        if (visualEffects == null)
        {
            return;
        }

        List<Vector3> targets = visualEffects.BeamTargetBuffer;
        targets.Clear();
        foreach (Vector2Int cell in clearCells)
        {
            if (targets.Count >= VfxLayout.MaxOrbBeams)
            {
                break;
            }

            Vector3 position = GetCellWorldPosition(cell.x, cell.y);
            if ((position - origin).sqrMagnitude < 0.0001f)
            {
                continue;
            }

            targets.Add(position);
        }
    }
}
