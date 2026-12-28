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

    public int Width => width;
    public int Height => height;
    public float CellSize => cellSize;
    public bool IsBusy => isBusy;
    public Gem.GemType?[,] TypeGrid => typeGrid;

    public event Action<int> MatchesCleared;
    public event Action BoardSettled;

    private Gem[,] gems;
    private Gem.GemType?[,] typeGrid;
    private bool[,] matchMask;
    private Gem selectedGem;
    private bool isBusy;
    private bool boardReady;
    private System.Random random;
    private ObjectPool<Gem> gemPool;
    private Transform gemPoolRoot;
    private VisualEffectsController visualEffects;
    private BoardInput boardInput;
    private readonly List<Coroutine> routineBuffer = new List<Coroutine>(64);
    private readonly List<Gem> matchedGemBuffer = new List<Gem>(64);
    private readonly List<MatchDetector.MatchGroup> matchGroups = new List<MatchDetector.MatchGroup>(16);

    public IReadOnlyList<MatchDetector.MatchGroup> LastMatchGroups => matchGroups;

    private void Awake()
    {
        random = new System.Random(Environment.TickCount);
        EnsureRuntimeCollaborators();
    }

    private void Start()
    {
        InitializeBoard();
    }

    private void OnDisable()
    {
        ReleaseInputLock();
        ClearSelection();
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

    public void SelectGem(Gem gem)
    {
        if (isBusy || gem == null || !boardReady)
        {
            return;
        }

        if (selectedGem == null)
        {
            selectedGem = gem;
            selectedGem.SetSelected(true);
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
    }

    public void TrySwipeSwap(Gem gem, Vector2Int direction)
    {
        if (isBusy || gem == null || !boardReady)
        {
            return;
        }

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

        boardInput.Bind(this, Camera.main);
        visualEffects.Initialize(gemPopEffectPrefab);
    }

    private void InitializeBoard()
    {
        if (tilePrefab == null || gemPrefab == null)
        {
            Debug.LogError("BoardManager is missing tile or gem prefab references.");
            return;
        }

        gems = new Gem[width, height];
        typeGrid = new Gem.GemType?[width, height];
        matchMask = new bool[width, height];

        CreateGemPool();

        Gem.GemType[,] generated = BoardGenerator.Generate(width, height, random);

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector3 position = GetCellWorldPosition(x, y);

                GameObject tile = Instantiate(tilePrefab, position, Quaternion.identity, transform);
                tile.name = $"Tile_{x}_{y}";

                Gem gem = SpawnGem(x, y, generated[x, y], position);
                gems[x, y] = gem;
                typeGrid[x, y] = generated[x, y];
            }
        }

        boardReady = true;
        BoardSettled?.Invoke();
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

        int prewarmCount = width * height + height;
        gemPool = new ObjectPool<Gem>(gemPrefabComponent, gemPoolRoot, prewarmCount);
    }

    private Gem SpawnGem(int x, int y, Gem.GemType type, Vector3 position)
    {
        Gem gem = gemPool.Get();
        gem.transform.SetParent(transform, false);
        gem.transform.position = position;
        gem.transform.rotation = Quaternion.identity;
        gem.Initialize(x, y, type);
        return gem;
    }

    private IEnumerator HandleSwap(Gem first, Gem second)
    {
        if (first == null || second == null)
        {
            yield break;
        }

        isBusy = true;

        try
        {
            yield return SwapGems(first, second);

            RefreshTypeGrid();
            MatchDetector.FindMatches(typeGrid, matchMask, matchGroups);

            if (MatchDetector.CountMatchedCells(matchMask) == 0)
            {
                yield return SwapGems(first, second);
            }
            else
            {
                yield return ResolveMatches();
            }
        }
        finally
        {
            ReleaseInputLock();
            ClearSelection();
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

        typeGrid[firstX, firstY] = second.Type;
        typeGrid[secondX, secondY] = first.Type;
    }

    private IEnumerator DestroyMatches()
    {
        matchedGemBuffer.Clear();
        routineBuffer.Clear();

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (!matchMask[x, y] || gems[x, y] == null)
                {
                    continue;
                }

                Gem gem = gems[x, y];
                matchedGemBuffer.Add(gem);

                if (visualEffects != null)
                {
                    visualEffects.PlayGemPop(gem.transform.position, GemPalette.GetColor(gem.Type));
                }

                routineBuffer.Add(StartCoroutine(gem.PopAnimation()));
            }
        }

        int clearedCount = matchedGemBuffer.Count;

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

            gems[gem.X, gem.Y] = null;
            typeGrid[gem.X, gem.Y] = null;
            RecycleGem(gem);
        }

        MatchesCleared?.Invoke(clearedCount);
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
                    typeGrid[x, emptyY] = gem.Type;
                    typeGrid[x, y] = null;
                    gem.SetPosition(x, emptyY);

                    Vector3 targetPosition = GetCellWorldPosition(x, emptyY, gem.transform.position.z);
                    routineBuffer.Add(StartCoroutine(gem.MoveTo(targetPosition, fallDuration)));
                }

                emptyY++;
            }
        }

        for (int i = 0; i < routineBuffer.Count; i++)
        {
            yield return routineBuffer[i];
        }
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

                Gem.GemType type = BoardGenerator.NextRandomType(random);
                Gem gem = SpawnGem(x, y, type, spawnPosition);
                gems[x, y] = gem;
                typeGrid[x, y] = type;

                routineBuffer.Add(StartCoroutine(gem.MoveTo(targetPosition, refillDuration)));
                spawnY++;
            }
        }

        for (int i = 0; i < routineBuffer.Count; i++)
        {
            yield return routineBuffer[i];
        }
    }

    private IEnumerator ResolveMatches()
    {
        RefreshTypeGrid();
        MatchDetector.FindMatches(typeGrid, matchMask, matchGroups);

        while (MatchDetector.CountMatchedCells(matchMask) > 0)
        {
            yield return DestroyMatches();
            yield return new WaitForSeconds(postClearDelay);
            yield return ApplyGravity();
            yield return RefillBoard();
            yield return new WaitForSeconds(postRefillDelay);

            RefreshTypeGrid();
            MatchDetector.FindMatches(typeGrid, matchMask, matchGroups);
        }

        BoardSettled?.Invoke();
    }

    private void RecycleGem(Gem gem)
    {
        gem.PrepareForPool();
        gemPool.Release(gem);
    }

    private void RefreshTypeGrid()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                typeGrid[x, y] = gems[x, y] != null ? gems[x, y].Type : (Gem.GemType?)null;
            }
        }
    }

    private void ReleaseInputLock()
    {
        isBusy = false;
    }

    private bool IsInside(int x, int y)
    {
        return x >= 0 && y >= 0 && x < width && y < height;
    }
}
