
using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class BoardManager : MonoBehaviour
{
    [Header("Board Settings")]
    [SerializeField] private int width = 8;
    [SerializeField] private int height = 8;
    [SerializeField] private float cellSize = 0.6f;

    [Header("Prefabs")]
    [SerializeField] private GameObject tilePrefab;
    [SerializeField] private GameObject gemPrefab;

    private Gem[,] gems;
    private Gem selectedGem;
    private bool isBusy = false;

    private void Start()
    {
        InitializeBoard();
    }

    private void InitializeBoard()
    {
        gems = new Gem[width, height];

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector2 position = new Vector2(
                    (x - (width - 1) / 2f) * cellSize,
                    (y - (height - 1) / 2f) * cellSize
                );

                GameObject tile = Instantiate(
                    tilePrefab,
                    position,
                    Quaternion.identity,
                    transform
                );

                tile.name = $"Tile_{x}_{y}";

                GameObject gemObject = Instantiate(
                    gemPrefab,
                    position,
                    Quaternion.identity,
                    transform
                );

                gemObject.name = $"Gem_{x}_{y}";

                Gem gem = gemObject.GetComponent<Gem>();

                Gem.GemType randomType =
                    GetValidGemType(x, y);

                gem.Initialize(x, y, randomType);

                gems[x, y] = gem;
            }
        }

        Debug.Log("Gemora Board Initialized!");
    }

    private Gem.GemType GetValidGemType(int x, int y)
    {
        Gem.GemType type;

        do
        {
            type = (Gem.GemType)Random.Range(0, 6);
        }
        while (CreatesMatch(x, y, type));

        return type;
    }

    private bool CreatesMatch(
        int x, int y, Gem.GemType type)
    {
        if (x >= 2 &&
            gems[x - 1, y].Type == type &&
            gems[x - 2, y].Type == type)
        {
            return true;
        }

        if (y >= 2 &&
            gems[x, y - 1].Type == type &&
            gems[x, y - 2].Type == type)
        {
            return true;
        }

        return false;
    }

    public void SelectGem(Gem gem)
    {
        if (isBusy || gem == null)
            return;

        if (selectedGem == null)
        {
            selectedGem = gem;
            selectedGem.SetSelected(true);
            return;
        }

        if (selectedGem == gem)
        {
            selectedGem.SetSelected(false);
            selectedGem = null;
            return;
        }

        if (AreAdjacent(selectedGem, gem))
        {
            Gem first = selectedGem;

            selectedGem.SetSelected(false);
            selectedGem = null;

            isBusy = true;

            StartCoroutine(HandleSwap(first, gem));
            return;
        }

        selectedGem.SetSelected(false);
        selectedGem = gem;
        selectedGem.SetSelected(true);
    }

    private IEnumerator HandleSwap(Gem first, Gem second)
    {
        yield return StartCoroutine(
            SwapGems(first, second)
        );

        HashSet<Gem> matches = FindMatches();

        if (matches.Count == 0)
        {
            yield return StartCoroutine(
                SwapGems(first, second)
            );

            Debug.Log("Invalid move! Gems returned.");
        }
        else
        {
           yield return StartCoroutine(ResolveMatches());
        }

        isBusy = false;
    }

    private bool AreAdjacent(Gem first, Gem second)
    {
        int xDifference = Mathf.Abs(first.X - second.X);
        int yDifference = Mathf.Abs(first.Y - second.Y);

        return xDifference + yDifference == 1;
    }

    private IEnumerator SwapGems(Gem first, Gem second)
    {
        int firstX = first.X;
        int firstY = first.Y;

        int secondX = second.X;
        int secondY = second.Y;

        Vector3 firstPosition = first.transform.position;
        Vector3 secondPosition = second.transform.position;

        Coroutine firstMove = StartCoroutine(
            first.MoveTo(secondPosition, 0.2f)
        );

        Coroutine secondMove = StartCoroutine(
            second.MoveTo(firstPosition, 0.2f)
        );

        yield return firstMove;
        yield return secondMove;

        gems[firstX, firstY] = second;
        gems[secondX, secondY] = first;

        first.SetPosition(secondX, secondY);
        second.SetPosition(firstX, firstY);

        Debug.Log("Gems swapped!");
    }

    private HashSet<Gem> FindMatches()
    {
        HashSet<Gem> matches = new HashSet<Gem>();

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Gem current = gems[x, y];

                if (current == null)
                    continue;

                // Horizontal match
                if (x < width - 2)
                {
                    Gem next = gems[x + 1, y];
                    Gem third = gems[x + 2, y];

                    if (next != null && third != null &&
                        current.Type == next.Type &&
                        current.Type == third.Type)
                    {
                        matches.Add(current);
                        matches.Add(next);
                        matches.Add(third);
                    }
                }

                // Vertical match
                if (y < height - 2)
                {
                    Gem next = gems[x, y + 1];
                    Gem third = gems[x, y + 2];

                    if (next != null && third != null &&
                        current.Type == next.Type &&
                        current.Type == third.Type)
                    {
                        matches.Add(current);
                        matches.Add(next);
                        matches.Add(third);
                    }
                }
            }
        }

        return matches;
    }


private IEnumerator DestroyMatches(HashSet<Gem> matches)
{
    List<Coroutine> animations = new List<Coroutine>();

    foreach (Gem gem in matches)
    {
        animations.Add(StartCoroutine(
            gem.PopAnimation()
        ));
    }

    foreach (Coroutine animation in animations)
    {
        yield return animation;
    }

    foreach (Gem gem in matches)
    {
        gems[gem.X, gem.Y] = null;
        Destroy(gem.gameObject);
    }

    Debug.Log($"Destroyed gems: {matches.Count}");
}


   
private IEnumerator ApplyGravity()
{
    List<Coroutine> movements = new List<Coroutine>();

    for (int x = 0; x < width; x++)
    {
        int emptyY = 0;

        for (int y = 0; y < height; y++)
        {
            if (gems[x, y] != null)
            {
                if (y != emptyY)
                {
                    Gem gem = gems[x, y];

                    gems[x, emptyY] = gem;
                    gems[x, y] = null;

                    gem.SetPosition(x, emptyY);

                    Vector3 targetPosition = new Vector3(
                        (x - (width - 1) / 2f) * cellSize,
                        (emptyY - (height - 1) / 2f) * cellSize,
                        gem.transform.position.z
                    );

                    movements.Add(StartCoroutine(
                        gem.MoveTo(targetPosition, 0.25f)
                    ));
                }

                emptyY++;
            }
        }
    }

    foreach (Coroutine movement in movements)
    {
        yield return movement;
    }

    Debug.Log("Gravity animation completed!");
}


    
private IEnumerator RefillBoard()
{
    List<Coroutine> movements = new List<Coroutine>();

    for (int x = 0; x < width; x++)
    {
        int spawnY = height;

        for (int y = 0; y < height; y++)
        {
            if (gems[x, y] == null)
            {
                Vector3 targetPosition = new Vector3(
                    (x - (width - 1) / 2f) * cellSize,
                    (y - (height - 1) / 2f) * cellSize,
                    0f
                );

                Vector3 spawnPosition = new Vector3(
                    targetPosition.x,
                    (spawnY - (height - 1) / 2f) * cellSize,
                    0f
                );

                GameObject gemObject = Instantiate(
                    gemPrefab,
                    spawnPosition,
                    Quaternion.identity,
                    transform
                );

                Gem gem = gemObject.GetComponent<Gem>();

                Gem.GemType type =
                    (Gem.GemType)Random.Range(0, 6);

                gem.Initialize(x, y, type);

                gems[x, y] = gem;

                gemObject.name = $"Gem_{x}_{y}";

                movements.Add(StartCoroutine(
                    gem.MoveTo(targetPosition, 0.35f)
                ));

                spawnY++;
            }
        }
    }

    foreach (Coroutine movement in movements)
    {
        yield return movement;
    }

    Debug.Log("Refill animation completed!");
}


 
private IEnumerator ResolveMatches()
{
    HashSet<Gem> matches = FindMatches();

    while (matches.Count > 0)
    {
        yield return StartCoroutine(DestroyMatches(matches));

        yield return new WaitForSeconds(0.1f);

        yield return StartCoroutine(ApplyGravity());

        yield return StartCoroutine(RefillBoard());

        yield return new WaitForSeconds(0.15f);

        matches = FindMatches();
    }

    Debug.Log("All matches resolved!");
}


}

