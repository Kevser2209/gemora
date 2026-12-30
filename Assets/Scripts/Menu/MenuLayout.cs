using UnityEngine;

public static class MenuLayout
{
    public const string MainMenuSceneName = "MainMenu";
    public const string LevelMapSceneName = "LevelMap";
    public const string GameplaySceneName = "Gameplay";
    public const string MainMenuScenePath = "Assets/Scenes/MainMenu.unity";
    public const string LevelMapScenePath = "Assets/Scenes/LevelMap.unity";
    public const string GameplayScenePath = "Assets/Scenes/Gameplay.unity";

    public const string MainMenuCanvasName = "GemoraMainMenuCanvas";
    public const string LevelMapCanvasName = "GemoraLevelMapCanvas";
    public const string EventSystemName = "GemoraEventSystem";
    public const string SafeAreaName = "SafeArea";
    public const string MainMenuRootName = "MainMenuRoot";
    public const string LevelMapRootName = "LevelMapRoot";
    public const string SessionObjectName = "GemoraGameSession";

    public static readonly Vector2 ReferenceResolution = new Vector2(1080f, 1920f);
    public static readonly Vector2 BackgroundPixelSize = new Vector2(941f, 1672f);

    public static readonly Color NavyDeep = new Color(0.04f, 0.07f, 0.16f, 1f);
    public static readonly Color Gold = new Color(0.86f, 0.70f, 0.32f, 1f);
    public static readonly Color GoldSoft = new Color(0.93f, 0.82f, 0.48f, 1f);
    public static readonly Color TextPrimary = new Color(0.97f, 0.95f, 0.90f, 1f);
    public static readonly Color LockedTint = new Color(0.72f, 0.72f, 0.78f, 1f);

    public static readonly Vector2 LevelNodeSize = new Vector2(164f, 164f);
    public static readonly Vector2 LevelNodeStarSize = new Vector2(34f, 34f);
    public static readonly Vector2 PlayButtonSize = new Vector2(790f, 214f);
    public static readonly Vector2 LevelsButtonSize = new Vector2(710f, 194f);
    public static readonly Vector2 SettingsButtonSize = new Vector2(140f, 140f);
    public static readonly Vector2 LogoMaxSize = new Vector2(820f, 410f);
    public const float LogoAnchorY = 0.75f;
    public const float PlayButtonAnchorY = 0.355f;
    public const float LevelsButtonAnchorY = 0.248f;

    public static readonly Vector2[] LevelNodeNormalizedPositions =
    {
        new Vector2(0.55f, 0.090f),
        new Vector2(0.32f, 0.190f),
        new Vector2(0.53f, 0.320f),
        new Vector2(0.32f, 0.450f),
        new Vector2(0.54f, 0.515f),
        new Vector2(0.41f, 0.592f),
        new Vector2(0.49f, 0.682f),
        new Vector2(0.72f, 0.688f),
        new Vector2(0.84f, 0.770f),
        new Vector2(0.66f, 0.792f)
    };

    public static Vector2 CoverSize(Vector2 spriteSize, Vector2 viewportSize)
    {
        if (spriteSize.x <= 0f || spriteSize.y <= 0f || viewportSize.x <= 0f || viewportSize.y <= 0f)
        {
            return viewportSize;
        }

        float scale = Mathf.Max(viewportSize.x / spriteSize.x, viewportSize.y / spriteSize.y);
        return spriteSize * scale;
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

    public static Vector2 FitInside(Vector2 spriteSize, Vector2 maxSize)
    {
        if (spriteSize.x <= 0f || spriteSize.y <= 0f)
        {
            return maxSize;
        }

        float scale = Mathf.Min(maxSize.x / spriteSize.x, maxSize.y / spriteSize.y);
        return spriteSize * scale;
    }
}
