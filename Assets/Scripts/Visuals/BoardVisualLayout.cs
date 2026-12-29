using UnityEngine;

public static class BoardVisualLayout
{
    public const int BackplateSortingOrder = -2;
    public const int TileSortingOrder = 0;
    public const int GemSortingOrder = 1;
    public const int FrameSortingOrder = 2;
    public const int EffectsSortingOrder = 20;

    public const string RootName = "BoardVisuals";
    public const string BackplateName = "Backplate";
    public const string TilesName = "Tiles";
    public const string FrameName = "Frame";

    public static bool IsAlternateTile(int x, int y)
    {
        return ((x + y) & 1) == 1;
    }

    public static Vector2 GetPlayableSize(int width, int height, float cellSize)
    {
        return new Vector2(Mathf.Max(1, width) * cellSize, Mathf.Max(1, height) * cellSize);
    }

    public static Vector3 GetBoardCenter(int width, int height, float cellSize)
    {
        Vector3 first = GetCellLocalPosition(0, 0, width, height, cellSize);
        Vector3 last = GetCellLocalPosition(width - 1, height - 1, width, height, cellSize);
        return (first + last) * 0.5f;
    }

    public static Vector3 GetCellLocalPosition(int x, int y, int width, int height, float cellSize)
    {
        return new Vector3(
            (x - (width - 1) / 2f) * cellSize,
            (y - (height - 1) / 2f) * cellSize,
            0f);
    }

    public static float GetUniformScaleForVisibleSize(Sprite sprite, float widthFraction, float heightFraction, float targetSize)
    {
        if (sprite == null || targetSize <= 0f)
        {
            return 1f;
        }

        float visibleWidth = sprite.bounds.size.x * PositiveOrOne(widthFraction);
        float visibleHeight = sprite.bounds.size.y * PositiveOrOne(heightFraction);
        float visibleMax = Mathf.Max(visibleWidth, visibleHeight);
        return visibleMax > 0f ? targetSize / visibleMax : 1f;
    }

    public static float GetCoverScale(Sprite sprite, float widthFraction, float heightFraction, Vector2 requiredSize)
    {
        if (sprite == null)
        {
            return 1f;
        }

        float visibleWidth = sprite.bounds.size.x * PositiveOrOne(widthFraction);
        float visibleHeight = sprite.bounds.size.y * PositiveOrOne(heightFraction);
        float scaleX = visibleWidth > 0f ? requiredSize.x / visibleWidth : 1f;
        float scaleY = visibleHeight > 0f ? requiredSize.y / visibleHeight : 1f;
        return Mathf.Max(scaleX, scaleY);
    }

    public static float GetFrameScale(BoardVisualLibrary library, int width, int height, float cellSize)
    {
        if (library == null || library.Frame == null)
        {
            return 1f;
        }

        Vector2 playable = GetPlayableSize(width, height, cellSize);
        Vector2 requiredOpening = playable + Vector2.one * (library.FrameClearance * 2f);
        return GetCoverScale(
            library.Frame,
            library.FrameOpeningWidthFraction,
            library.FrameOpeningHeightFraction,
            requiredOpening);
    }

    public static float GetBackplateScale(BoardVisualLibrary library, int width, int height, float cellSize)
    {
        if (library == null || library.Backplate == null)
        {
            return 1f;
        }

        Vector2 playable = GetPlayableSize(width, height, cellSize);
        Vector2 required = playable + Vector2.one * (library.BackplatePadding * 2f);
        return GetCoverScale(
            library.Backplate,
            library.BackplateWidthFraction,
            library.BackplateHeightFraction,
            required);
    }

    public static float GetTileScale(BoardVisualLibrary library, Sprite sprite, bool alternate, float cellSize)
    {
        if (library == null || sprite == null)
        {
            return 1f;
        }

        float widthFraction = alternate ? library.TileAltWidthFraction : library.TileWidthFraction;
        float heightFraction = alternate ? library.TileAltHeightFraction : library.TileHeightFraction;
        return GetUniformScaleForVisibleSize(sprite, widthFraction, heightFraction, cellSize * library.TileFill);
    }

    public static Vector2 GetVisibleWorldSize(Sprite sprite, float widthFraction, float heightFraction, float scale)
    {
        if (sprite == null)
        {
            return Vector2.zero;
        }

        return new Vector2(
            sprite.bounds.size.x * PositiveOrOne(widthFraction) * scale,
            sprite.bounds.size.y * PositiveOrOne(heightFraction) * scale);
    }

    public static string GetTileName(int x, int y)
    {
        return $"VisualTile_{x}_{y}";
    }

    private static float PositiveOrOne(float value)
    {
        return value > 0f ? value : 1f;
    }
}
