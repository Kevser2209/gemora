using UnityEngine;

public static class ObstacleVisualLayout
{
    // Tiles 0, gems 1, frame 2. Ice sits above gems so durability art stays readable.
    public const int ObstacleSortingOrder = 3;
    public const int IceShardSortingOrder = 20;
    public const float CellFill = 0.92f;

    public const string RootName = "ObstacleVisuals";
    public const string IceShardRootName = "IceShardEffects";

    public static readonly Color IceLevel1Color = new Color(0.55f, 0.82f, 1f, 0.28f);
    public static readonly Color IceLevel2Color = new Color(0.38f, 0.70f, 1f, 0.42f);
    public static readonly Color IceLevel3Color = new Color(0.22f, 0.55f, 0.98f, 0.58f);

    public static string GetIceName(int x, int y)
    {
        return $"Ice_{x}_{y}";
    }

    public static Color GetTemporaryIceColor(int durability)
    {
        switch (durability)
        {
            case 1:
                return IceLevel1Color;
            case 2:
                return IceLevel2Color;
            case 3:
                return IceLevel3Color;
            default:
                return Color.clear;
        }
    }

    public static Color GetAuthoredIceColor(int durability)
    {
        switch (durability)
        {
            case 1:
                return new Color(1f, 1f, 1f, 0.58f);
            case 2:
                return new Color(1f, 1f, 1f, 0.70f);
            case 3:
                return new Color(1f, 1f, 1f, 0.82f);
            default:
                return Color.clear;
        }
    }

    public static float GetVisualScale(Sprite sprite, float cellSize)
    {
        return GetVisualScale(sprite, cellSize, 1f, 1f);
    }

    public static float GetVisualScale(Sprite sprite, float cellSize, float contentWidthFraction, float contentHeightFraction)
    {
        float target = cellSize * CellFill;
        if (sprite == null)
        {
            return target;
        }

        float widthFraction = contentWidthFraction > 0f ? contentWidthFraction : 1f;
        float heightFraction = contentHeightFraction > 0f ? contentHeightFraction : 1f;
        float visibleSize = Mathf.Max(sprite.bounds.size.x * widthFraction, sprite.bounds.size.y * heightFraction);
        return visibleSize > 0f ? target / visibleSize : target;
    }
}
