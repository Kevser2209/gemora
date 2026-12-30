using UnityEngine;

[DisallowMultipleComponent]
public sealed class BoardCameraFitter : MonoBehaviour
{
    [SerializeField] private Camera targetCamera;
    [SerializeField] private BoardManager boardManager;

    private int lastScreenWidth;
    private int lastScreenHeight;
    private Rect lastSafeArea;
    private float lastCellSize;
    private int lastBoardWidth;
    private int lastBoardHeight;
    private BoardVisualLibrary lastLibrary;

    public Camera TargetCamera => targetCamera;
    public float AppliedOrthographicSize { get; private set; }
    public Vector3 AppliedCameraPosition { get; private set; }
    public Vector2 AppliedBoardSize { get; private set; }

    public void Bind(BoardManager board, Camera camera)
    {
        boardManager = board;
        targetCamera = camera;
    }

    private void LateUpdate()
    {
        if (!Application.isPlaying)
        {
            return;
        }

        if (!NeedsRefresh())
        {
            return;
        }

        Apply();
    }

    public void Apply()
    {
        Apply(Screen.safeArea, new Vector2(Screen.width, Screen.height));
    }

    public void Apply(Rect safeArea, Vector2 screenSize)
    {
        Camera camera = ResolveCamera();
        if (camera == null || screenSize.x <= 1f || screenSize.y <= 1f)
        {
            return;
        }

        BoardVisualLibrary library = ResolveLibrary();
        int width = boardManager != null ? boardManager.Width : BoardViewportLayout.DefaultBoardWidth;
        int height = boardManager != null ? boardManager.Height : BoardViewportLayout.DefaultBoardHeight;
        float cellSize = boardManager != null ? boardManager.CellSize : BoardViewportLayout.DefaultCellSize;
        Vector2 boardSize = BoardViewportLayout.GetVisibleBoardSize(library, width, height, cellSize);
        Rect available = BoardViewportLayout.GetAvailableScreenRect(safeArea, screenSize);
        float orthographicSize = BoardViewportLayout.GetOrthographicSize(boardSize, available, screenSize);
        Vector3 cameraPosition = BoardViewportLayout.GetCameraPosition(
            available,
            screenSize,
            orthographicSize,
            camera.transform.position.z);

        camera.orthographic = true;
        camera.orthographicSize = orthographicSize;
        camera.transform.position = cameraPosition;

        AppliedOrthographicSize = orthographicSize;
        AppliedCameraPosition = cameraPosition;
        AppliedBoardSize = boardSize;
        lastScreenWidth = Mathf.RoundToInt(screenSize.x);
        lastScreenHeight = Mathf.RoundToInt(screenSize.y);
        lastSafeArea = safeArea;
        lastCellSize = cellSize;
        lastBoardWidth = width;
        lastBoardHeight = height;
        lastLibrary = library;
    }

    private bool NeedsRefresh()
    {
        BoardVisualLibrary library = ResolveLibrary();
        int width = boardManager != null ? boardManager.Width : BoardViewportLayout.DefaultBoardWidth;
        int height = boardManager != null ? boardManager.Height : BoardViewportLayout.DefaultBoardHeight;
        float cellSize = boardManager != null ? boardManager.CellSize : BoardViewportLayout.DefaultCellSize;
        return Screen.width != lastScreenWidth ||
               Screen.height != lastScreenHeight ||
               Screen.safeArea != lastSafeArea ||
               width != lastBoardWidth ||
               height != lastBoardHeight ||
               !Mathf.Approximately(cellSize, lastCellSize) ||
               library != lastLibrary;
    }

    private Camera ResolveCamera()
    {
        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }

        return targetCamera;
    }

    private BoardVisualLibrary ResolveLibrary()
    {
        if (boardManager == null)
        {
            boardManager = GetComponent<BoardManager>();
        }

        BoardVisualRenderer renderer = boardManager != null
            ? boardManager.GetComponent<BoardVisualRenderer>()
            : GetComponent<BoardVisualRenderer>();
        return renderer != null ? renderer.Library : lastLibrary;
    }
}
