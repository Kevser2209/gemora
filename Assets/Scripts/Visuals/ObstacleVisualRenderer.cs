using UnityEngine;

public sealed class ObstacleVisualRenderer : MonoBehaviour
{
    [SerializeField] private ObstacleVisualLibrary library;

    private Transform visualRoot;
    private Sprite temporarySprite;
    private Texture2D temporaryTexture;
    private ObstacleBoard boundObstacles;
    private int builtWidth;
    private int builtHeight;
    private float builtCellSize;

    public ObstacleVisualLibrary Library => library;
    public Transform VisualRoot => visualRoot;

    public void BindLibrary(ObstacleVisualLibrary visualLibrary)
    {
        library = visualLibrary;
    }

    public void Rebuild(BoardManager board)
    {
        if (board == null)
        {
            return;
        }

        Rebuild(board.Obstacles, board.Width, board.Height, board.CellSize, board.transform);
    }

    public void Rebuild(ObstacleBoard obstacles, int width, int height, float cellSize, Transform boardRoot)
    {
        boundObstacles = obstacles;
        builtWidth = width;
        builtHeight = height;
        builtCellSize = cellSize;

        Transform parent = boardRoot != null ? boardRoot : transform;
        EnsureRoot(parent);
        StripDecorativeColliders(visualRoot);
        RefreshAll();
        StripDecorativeColliders(visualRoot);
    }

    public void RefreshAll()
    {
        if (visualRoot == null || boundObstacles == null)
        {
            return;
        }

        for (int i = visualRoot.childCount - 1; i >= 0; i--)
        {
            Transform child = visualRoot.GetChild(i);
            if (!IsCurrentIceName(child.name))
            {
                DestroyChild(child.gameObject);
            }
        }

        for (int x = 0; x < builtWidth; x++)
        {
            for (int y = 0; y < builtHeight; y++)
            {
                RefreshCell(x, y);
            }
        }
    }

    public void RefreshCell(int x, int y)
    {
        if (visualRoot == null || boundObstacles == null)
        {
            return;
        }

        int durability = boundObstacles.GetDurability(x, y);
        string iceName = ObstacleVisualLayout.GetIceName(x, y);
        Transform iceTransform = visualRoot.Find(iceName);

        if (durability <= 0 || boundObstacles.GetObstacleType(x, y) != ObstacleType.Ice)
        {
            if (iceTransform != null)
            {
                DestroyChild(iceTransform.gameObject);
            }

            return;
        }

        SpriteRenderer renderer = EnsureIceRenderer(iceName);
        Sprite sprite = ResolveSprite(durability);
        ObstacleVisualLibrary.IceVisual visual = library != null ? library.GetIceVisual(durability) : default;
        bool authored = visual.sprite != null;
        renderer.sprite = sprite;
        renderer.color = authored
            ? ObstacleVisualLayout.GetAuthoredIceColor(durability)
            : ObstacleVisualLayout.GetTemporaryIceColor(durability);
        renderer.sortingOrder = ObstacleVisualLayout.ObstacleSortingOrder;
        float scale = ObstacleVisualLayout.GetVisualScale(
            sprite,
            builtCellSize,
            authored ? visual.ResolvedWidthFraction : 1f,
            authored ? visual.ResolvedHeightFraction : 1f);
        renderer.transform.localPosition = BoardVisualLayout.GetCellLocalPosition(x, y, builtWidth, builtHeight, builtCellSize);
        renderer.transform.localRotation = Quaternion.identity;
        renderer.transform.localScale = new Vector3(scale, scale, 1f);
        renderer.enabled = true;
    }

    public void Clear()
    {
        boundObstacles = null;
        if (visualRoot == null)
        {
            visualRoot = transform.Find(ObstacleVisualLayout.RootName);
        }

        if (visualRoot == null)
        {
            return;
        }

        for (int i = visualRoot.childCount - 1; i >= 0; i--)
        {
            DestroyChild(visualRoot.GetChild(i).gameObject);
        }
    }

    public int CountDecorativeColliders()
    {
        if (visualRoot == null)
        {
            visualRoot = transform.Find(ObstacleVisualLayout.RootName);
        }

        return visualRoot != null ? visualRoot.GetComponentsInChildren<Collider2D>(true).Length : 0;
    }

    private void OnDestroy()
    {
        if (temporarySprite != null)
        {
            DestroyOwned(temporarySprite);
            temporarySprite = null;
        }

        if (temporaryTexture != null)
        {
            DestroyOwned(temporaryTexture);
            temporaryTexture = null;
        }
    }

    private Sprite ResolveSprite(int durability)
    {
        Sprite authored = library != null ? library.GetIceSprite(durability) : null;
        return authored != null ? authored : GetTemporarySprite();
    }

    private Sprite GetTemporarySprite()
    {
        if (temporarySprite != null)
        {
            return temporarySprite;
        }

        temporaryTexture = new Texture2D(8, 8, TextureFormat.RGBA32, false);
        temporaryTexture.name = "TemporaryIceTexture";
        Color32[] pixels = new Color32[64];
        for (int i = 0; i < pixels.Length; i++)
        {
            pixels[i] = new Color32(255, 255, 255, 255);
        }

        temporaryTexture.SetPixels32(pixels);
        temporaryTexture.Apply();
        temporarySprite = Sprite.Create(temporaryTexture, new Rect(0f, 0f, 8f, 8f), new Vector2(0.5f, 0.5f), 8f);
        temporarySprite.name = "TemporaryIceSprite";
        return temporarySprite;
    }

    private void EnsureRoot(Transform parent)
    {
        visualRoot = parent.Find(ObstacleVisualLayout.RootName);
        if (visualRoot == null)
        {
            GameObject rootObject = new GameObject(ObstacleVisualLayout.RootName);
            visualRoot = rootObject.transform;
            visualRoot.SetParent(parent, false);
        }

        visualRoot.localPosition = Vector3.zero;
        visualRoot.localRotation = Quaternion.identity;
        visualRoot.localScale = Vector3.one;
        visualRoot.SetAsLastSibling();
    }

    private SpriteRenderer EnsureIceRenderer(string iceName)
    {
        Transform iceTransform = visualRoot.Find(iceName);
        if (iceTransform == null)
        {
            GameObject iceObject = new GameObject(iceName);
            iceTransform = iceObject.transform;
            iceTransform.SetParent(visualRoot, false);
        }

        SpriteRenderer renderer = iceTransform.GetComponent<SpriteRenderer>();
        if (renderer == null)
        {
            renderer = iceTransform.gameObject.AddComponent<SpriteRenderer>();
        }

        return renderer;
    }

    private bool IsCurrentIceName(string objectName)
    {
        for (int x = 0; x < builtWidth; x++)
        {
            for (int y = 0; y < builtHeight; y++)
            {
                if (objectName == ObstacleVisualLayout.GetIceName(x, y))
                {
                    return true;
                }
            }
        }

        return false;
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

    private static void DestroyOwned(Object owned)
    {
        if (Application.isPlaying)
        {
            Object.Destroy(owned);
        }
        else
        {
            Object.DestroyImmediate(owned);
        }
    }
}
