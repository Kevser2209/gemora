using UnityEngine;

public static class BoardViewportLayout
{
    public const float HorizontalPaddingFraction = 0.045f;
    public const float MinHorizontalPaddingFraction = 0.04f;
    public const float MaxHorizontalPaddingFraction = 0.05f;
    public const float DefaultOrthographicSize = 5f;
    public const float DefaultCameraZ = -10f;
    public const int DefaultBoardWidth = 8;
    public const int DefaultBoardHeight = 8;
    public const float DefaultCellSize = 0.6f;

    public static Vector2 GetDecorativeBoardSize(BoardVisualLibrary library, int width, int height, float cellSize)
    {
        Vector2 playable = BoardVisualLayout.GetPlayableSize(width, height, cellSize);
        Vector2 size = playable;

        if (library == null)
        {
            return size + Vector2.one * (BoardVisualLibrary.DefaultFrameClearance * 2f);
        }

        if (library.Frame != null)
        {
            float frameScale = BoardVisualLayout.GetFrameScale(library, width, height, cellSize);
            size = MaxSize(size, library.Frame.bounds.size * frameScale);
        }

        if (library.Backplate != null)
        {
            float backplateScale = BoardVisualLayout.GetBackplateScale(library, width, height, cellSize);
            size = MaxSize(size, library.Backplate.bounds.size * backplateScale);
        }

        return size;
    }

    public static Vector2 GetVisibleBoardSize(BoardVisualLibrary library, int width, int height, float cellSize)
    {
        Vector2 playable = BoardVisualLayout.GetPlayableSize(width, height, cellSize);
        Vector2 size = playable;

        if (library == null)
        {
            return size;
        }

        if (library.Frame != null)
        {
            float frameScale = BoardVisualLayout.GetFrameScale(library, width, height, cellSize);
            size = MaxSize(
                size,
                BoardVisualLayout.GetVisibleWorldSize(
                    library.Frame,
                    library.FrameWidthFraction,
                    library.FrameHeightFraction,
                    frameScale));
        }

        if (library.Backplate != null)
        {
            float backplateScale = BoardVisualLayout.GetBackplateScale(library, width, height, cellSize);
            size = MaxSize(
                size,
                BoardVisualLayout.GetVisibleWorldSize(
                    library.Backplate,
                    library.BackplateWidthFraction,
                    library.BackplateHeightFraction,
                    backplateScale));
        }

        return size;
    }

    public static float GetScreenWidthOccupancy(float worldWidth, float orthographicSize, Vector2 screenSize)
    {
        float height = Mathf.Max(1f, screenSize.y);
        float aspect = Mathf.Max(1f, screenSize.x) / height;
        float viewportWidth = BackgroundLayout.GetViewportWorldSize(orthographicSize, aspect).x;
        return viewportWidth > 0f ? worldWidth / viewportWidth : 0f;
    }

    public static float GetCanvasScale(Vector2 screenSize)
    {
        float width = Mathf.Max(1f, screenSize.x);
        return width / HudLayout.ReferenceResolution.x;
    }

    public static Rect GetAvailableScreenRect(Rect safeArea, Vector2 screenSize)
    {
        float width = Mathf.Max(1f, screenSize.x);
        float height = Mathf.Max(1f, screenSize.y);
        float canvasScale = GetCanvasScale(screenSize);
        float padding = width * HorizontalPaddingFraction;

        float left = Mathf.Max(safeArea.xMin, padding);
        float right = Mathf.Min(safeArea.xMax, width - padding);
        float bottom = safeArea.yMin + HudLayout.BottomBarHeight * canvasScale;
        float top = safeArea.yMax - HudLayout.TopBarHeight * canvasScale;

        if (right < left)
        {
            float mid = (left + right) * 0.5f;
            left = mid;
            right = mid;
        }

        if (top < bottom)
        {
            float mid = (top + bottom) * 0.5f;
            top = mid;
            bottom = mid;
        }

        left = Mathf.Clamp(left, 0f, width);
        right = Mathf.Clamp(right, 0f, width);
        bottom = Mathf.Clamp(bottom, 0f, height);
        top = Mathf.Clamp(top, 0f, height);
        return Rect.MinMaxRect(left, bottom, right, top);
    }

    public static float GetOrthographicSize(Vector2 boardSize, Rect availableScreen, Vector2 screenSize)
    {
        float width = Mathf.Max(1f, screenSize.x);
        float height = Mathf.Max(1f, screenSize.y);
        float aspect = width / height;
        float availableWidthFraction = Mathf.Max(0.0001f, availableScreen.width / width);
        float availableHeightFraction = Mathf.Max(0.0001f, availableScreen.height / height);
        float sizeForWidth = Mathf.Max(0.0001f, boardSize.x) / (2f * aspect * availableWidthFraction);
        float sizeForHeight = Mathf.Max(0.0001f, boardSize.y) / (2f * availableHeightFraction);
        return Mathf.Max(sizeForWidth, sizeForHeight);
    }

    public static Vector3 GetCameraPosition(Rect availableScreen, Vector2 screenSize, float orthographicSize, float cameraZ)
    {
        float width = Mathf.Max(1f, screenSize.x);
        float height = Mathf.Max(1f, screenSize.y);
        float aspect = width / height;
        Vector2 viewport = BackgroundLayout.GetViewportWorldSize(orthographicSize, aspect);
        float playCenterX = (availableScreen.xMin + availableScreen.xMax) * 0.5f;
        float playCenterY = (availableScreen.yMin + availableScreen.yMax) * 0.5f;
        float offsetX = (playCenterX - width * 0.5f) / width * viewport.x;
        float offsetY = (playCenterY - height * 0.5f) / height * viewport.y;
        return new Vector3(-offsetX, -offsetY, cameraZ);
    }

    public static Vector2 WorldToScreenPoint(
        Vector3 world,
        Vector3 cameraPosition,
        float orthographicSize,
        float aspect,
        Vector2 screenSize)
    {
        Vector2 viewport = BackgroundLayout.GetViewportWorldSize(orthographicSize, aspect);
        float nx = viewport.x > 0f ? (world.x - cameraPosition.x) / viewport.x + 0.5f : 0.5f;
        float ny = viewport.y > 0f ? (world.y - cameraPosition.y) / viewport.y + 0.5f : 0.5f;
        return new Vector2(nx * screenSize.x, ny * screenSize.y);
    }

    public static bool ContainsBoard(
        Vector2 boardSize,
        Vector3 cameraPosition,
        float orthographicSize,
        Rect availableScreen,
        Vector2 screenSize)
    {
        float aspect = screenSize.y > 0f ? screenSize.x / screenSize.y : 1f;
        Vector2 half = boardSize * 0.5f;
        Vector2 bottomLeft = WorldToScreenPoint(new Vector3(-half.x, -half.y, 0f), cameraPosition, orthographicSize, aspect, screenSize);
        Vector2 topRight = WorldToScreenPoint(new Vector3(half.x, half.y, 0f), cameraPosition, orthographicSize, aspect, screenSize);
        const float epsilon = 0.51f;
        return bottomLeft.x + epsilon >= availableScreen.xMin &&
               topRight.x - epsilon <= availableScreen.xMax &&
               bottomLeft.y + epsilon >= availableScreen.yMin &&
               topRight.y - epsilon <= availableScreen.yMax;
    }

    public static float GetHorizontalPaddingFraction(
        Vector2 boardSize,
        Vector3 cameraPosition,
        float orthographicSize,
        Vector2 screenSize,
        bool leftSide)
    {
        float aspect = screenSize.y > 0f ? screenSize.x / screenSize.y : 1f;
        float halfWidth = boardSize.x * 0.5f;
        Vector3 edge = new Vector3(leftSide ? -halfWidth : halfWidth, 0f, 0f);
        Vector2 screen = WorldToScreenPoint(edge, cameraPosition, orthographicSize, aspect, screenSize);
        float width = Mathf.Max(1f, screenSize.x);
        return leftSide ? screen.x / width : (width - screen.x) / width;
    }

    public static bool PaddingIsWithinTarget(float paddingFraction)
    {
        return paddingFraction + 0.0001f >= MinHorizontalPaddingFraction;
    }

    private static Vector2 MaxSize(Vector2 a, Vector2 b)
    {
        return new Vector2(Mathf.Max(a.x, b.x), Mathf.Max(a.y, b.y));
    }
}
