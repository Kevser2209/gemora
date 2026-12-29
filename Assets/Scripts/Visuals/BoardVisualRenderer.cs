using UnityEngine;

public sealed class BoardVisualRenderer : MonoBehaviour
{
    [SerializeField] private BoardVisualLibrary library;

    private Transform visualRoot;
    private SpriteRenderer backplateRenderer;
    private SpriteRenderer frameRenderer;
    private Transform tilesRoot;
    private int builtWidth;
    private int builtHeight;

    public BoardVisualLibrary Library => library;
    public Transform VisualRoot => visualRoot;
    public int BuiltWidth => builtWidth;
    public int BuiltHeight => builtHeight;

    public void BindLibrary(BoardVisualLibrary visualLibrary)
    {
        library = visualLibrary;
    }

    public void Rebuild(BoardManager board)
    {
        if (board == null)
        {
            return;
        }

        Rebuild(board.Width, board.Height, board.CellSize, board.transform);
        if (library != null && library.HasCompleteMapping)
        {
            HidePlaceholderTiles(board.transform);
        }
    }

    public void Rebuild(int width, int height, float cellSize)
    {
        Rebuild(width, height, cellSize, transform);
    }

    public void Rebuild(int width, int height, float cellSize, Transform boardRoot)
    {
        if (library == null || !library.HasCompleteMapping || width <= 0 || height <= 0 || cellSize <= 0f)
        {
            return;
        }

        Transform parent = boardRoot != null ? boardRoot : transform;
        EnsureHierarchy(parent);
        StripDecorativeColliders(visualRoot);

        Vector3 center = BoardVisualLayout.GetBoardCenter(width, height, cellSize);
        ApplyBackplate(width, height, cellSize, center);
        ApplyTiles(width, height, cellSize);
        ApplyFrame(width, height, cellSize, center);

        builtWidth = width;
        builtHeight = height;
        StripDecorativeColliders(visualRoot);
    }

    public int CountDecorativeColliders()
    {
        if (visualRoot == null)
        {
            visualRoot = transform.Find(BoardVisualLayout.RootName);
        }

        return visualRoot != null ? visualRoot.GetComponentsInChildren<Collider2D>(true).Length : 0;
    }

    private void EnsureHierarchy(Transform parent)
    {
        visualRoot = parent.Find(BoardVisualLayout.RootName);
        if (visualRoot == null)
        {
            GameObject rootObject = new GameObject(BoardVisualLayout.RootName);
            visualRoot = rootObject.transform;
            visualRoot.SetParent(parent, false);
        }

        visualRoot.localPosition = Vector3.zero;
        visualRoot.localRotation = Quaternion.identity;
        visualRoot.localScale = Vector3.one;

        backplateRenderer = EnsureSpriteChild(visualRoot, BoardVisualLayout.BackplateName, BoardVisualLayout.BackplateSortingOrder);
        tilesRoot = EnsureChild(visualRoot, BoardVisualLayout.TilesName);
        frameRenderer = EnsureSpriteChild(visualRoot, BoardVisualLayout.FrameName, BoardVisualLayout.FrameSortingOrder);
    }

    private void ApplyBackplate(int width, int height, float cellSize, Vector3 center)
    {
        float scale = BoardVisualLayout.GetBackplateScale(library, width, height, cellSize);
        backplateRenderer.sprite = library.Backplate;
        backplateRenderer.color = Color.white;
        backplateRenderer.sortingOrder = BoardVisualLayout.BackplateSortingOrder;
        backplateRenderer.transform.localPosition = center;
        backplateRenderer.transform.localRotation = Quaternion.identity;
        backplateRenderer.transform.localScale = new Vector3(scale, scale, 1f);
    }

    private void ApplyFrame(int width, int height, float cellSize, Vector3 center)
    {
        float scale = BoardVisualLayout.GetFrameScale(library, width, height, cellSize);
        frameRenderer.sprite = library.Frame;
        frameRenderer.color = Color.white;
        frameRenderer.sortingOrder = BoardVisualLayout.FrameSortingOrder;
        frameRenderer.transform.localPosition = center;
        frameRenderer.transform.localRotation = Quaternion.identity;
        frameRenderer.transform.localScale = new Vector3(scale, scale, 1f);
    }

    private void ApplyTiles(int width, int height, float cellSize)
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                SpriteRenderer renderer = EnsureTileRenderer(x, y);
                bool alternate = BoardVisualLayout.IsAlternateTile(x, y);
                Sprite sprite = library.GetTileSprite(x, y);
                float scale = BoardVisualLayout.GetTileScale(library, sprite, alternate, cellSize);

                renderer.sprite = sprite;
                renderer.color = Color.white;
                renderer.sortingOrder = BoardVisualLayout.TileSortingOrder;
                renderer.transform.localPosition = BoardVisualLayout.GetCellLocalPosition(x, y, width, height, cellSize);
                renderer.transform.localRotation = Quaternion.identity;
                renderer.transform.localScale = new Vector3(scale, scale, 1f);
            }
        }

        for (int i = tilesRoot.childCount - 1; i >= 0; i--)
        {
            Transform child = tilesRoot.GetChild(i);
            if (!IsCurrentTileName(child.name, width, height))
            {
                DestroyChild(child.gameObject);
            }
        }
    }

    private static bool IsCurrentTileName(string tileName, int width, int height)
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (tileName == BoardVisualLayout.GetTileName(x, y))
                {
                    return true;
                }
            }
        }

        return false;
    }

    private SpriteRenderer EnsureTileRenderer(int x, int y)
    {
        string tileName = BoardVisualLayout.GetTileName(x, y);
        Transform tileTransform = tilesRoot.Find(tileName);
        if (tileTransform == null)
        {
            GameObject tileObject = new GameObject(tileName);
            tileTransform = tileObject.transform;
            tileTransform.SetParent(tilesRoot, false);
        }

        SpriteRenderer renderer = tileTransform.GetComponent<SpriteRenderer>();
        if (renderer == null)
        {
            renderer = tileTransform.gameObject.AddComponent<SpriteRenderer>();
        }

        return renderer;
    }

    private static SpriteRenderer EnsureSpriteChild(Transform parent, string childName, int sortingOrder)
    {
        Transform child = EnsureChild(parent, childName);
        SpriteRenderer renderer = child.GetComponent<SpriteRenderer>();
        if (renderer == null)
        {
            renderer = child.gameObject.AddComponent<SpriteRenderer>();
        }

        renderer.sortingOrder = sortingOrder;
        return renderer;
    }

    private static Transform EnsureChild(Transform parent, string childName)
    {
        Transform child = parent.Find(childName);
        if (child != null)
        {
            return child;
        }

        GameObject childObject = new GameObject(childName);
        child = childObject.transform;
        child.SetParent(parent, false);
        child.localPosition = Vector3.zero;
        child.localRotation = Quaternion.identity;
        child.localScale = Vector3.one;
        return child;
    }

    private static void HidePlaceholderTiles(Transform boardRoot)
    {
        if (boardRoot == null)
        {
            return;
        }

        for (int i = 0; i < boardRoot.childCount; i++)
        {
            Transform child = boardRoot.GetChild(i);
            if (!child.name.StartsWith("Tile_"))
            {
                continue;
            }

            SpriteRenderer renderer = child.GetComponent<SpriteRenderer>();
            if (renderer != null)
            {
                renderer.enabled = false;
            }
        }
    }

    private static void StripDecorativeColliders(Transform root)
    {
        if (root == null)
        {
            return;
        }

        Collider2D[] colliders = root.GetComponentsInChildren<Collider2D>(true);
        for (int i = 0; i < colliders.Length; i++)
        {
            if (colliders[i] != null)
            {
                DestroyCollider(colliders[i]);
            }
        }
    }

    private static void DestroyCollider(Collider2D collider)
    {
        if (Application.isPlaying)
        {
            Object.Destroy(collider);
        }
        else
        {
            Object.DestroyImmediate(collider);
        }
    }

    private static void DestroyChild(GameObject child)
    {
        if (Application.isPlaying)
        {
            Object.Destroy(child);
        }
        else
        {
            Object.DestroyImmediate(child);
        }
    }
}
