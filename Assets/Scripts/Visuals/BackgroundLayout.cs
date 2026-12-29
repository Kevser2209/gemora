using UnityEngine;

public static class BackgroundLayout
{
    public const int SortingOrder = -100;
    public const string ObjectName = "EnchantedKingdomBackground";
    public const string SpriteAssetPath = "Assets/Art/Backgrounds/background_enchanted_kingdom.png";

    public static readonly Vector2 SpritePixelSize = new Vector2(1024f, 1536f);

    public static Vector2 GetViewportWorldSize(float orthographicSize, float aspect)
    {
        float height = Mathf.Max(0.0001f, orthographicSize) * 2f;
        float width = height * Mathf.Max(0.0001f, aspect);
        return new Vector2(width, height);
    }

    public static Vector2 GetViewportWorldSize(int screenWidth, int screenHeight, float orthographicSize)
    {
        float aspect = screenHeight > 0 ? screenWidth / (float)screenHeight : 1f;
        return GetViewportWorldSize(orthographicSize, aspect);
    }

    public static float GetCoverScale(Vector2 spriteSize, Vector2 viewportSize)
    {
        if (spriteSize.x <= 0f || spriteSize.y <= 0f || viewportSize.x <= 0f || viewportSize.y <= 0f)
        {
            return 1f;
        }

        return Mathf.Max(viewportSize.x / spriteSize.x, viewportSize.y / spriteSize.y);
    }

    public static Vector2 GetCoverSize(Vector2 spriteSize, Vector2 viewportSize)
    {
        float scale = GetCoverScale(spriteSize, viewportSize);
        return spriteSize * scale;
    }

    public static bool CoversViewport(Vector2 scaledSize, Vector2 viewportSize)
    {
        return scaledSize.x + 0.0001f >= viewportSize.x && scaledSize.y + 0.0001f >= viewportSize.y;
    }

    public static bool PreservesAspect(Vector2 originalSize, Vector2 scaledSize)
    {
        if (originalSize.x <= 0f || originalSize.y <= 0f || scaledSize.x <= 0f || scaledSize.y <= 0f)
        {
            return false;
        }

        float originalAspect = originalSize.x / originalSize.y;
        float scaledAspect = scaledSize.x / scaledSize.y;
        return Mathf.Abs(originalAspect - scaledAspect) <= 0.0001f;
    }
}
