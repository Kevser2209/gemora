using UnityEngine;

public static class HudLayout
{
    public const string CanvasName = "GemoraHudCanvas";
    public const string EventSystemName = "GemoraEventSystem";
    public const string SafeAreaName = "SafeArea";
    public const string HudRootName = "GameplayHud";
    public static readonly Vector2 ReferenceResolution = new Vector2(1080f, 1920f);
    public const float TopBarHeight = 280f;
    public const float BottomBarHeight = 300f;
    public const float SidePadding = 28f;
    public const float BarHorizontalMargin = 48f;

    public static readonly Color Navy = new Color(0.07f, 0.12f, 0.24f, 0.92f);
    public static readonly Color NavyDeep = new Color(0.04f, 0.07f, 0.16f, 0.96f);
    public static readonly Color Gold = new Color(0.86f, 0.70f, 0.32f, 1f);
    public static readonly Color GoldSoft = new Color(0.93f, 0.82f, 0.48f, 1f);
    public static readonly Color TextPrimary = new Color(0.97f, 0.95f, 0.90f, 1f);
    public static readonly Color Overlay = new Color(0.02f, 0.04f, 0.10f, 0.72f);

    public static int PreviewStars(int score, int starScore1, int starScore2, int starScore3)
    {
        if (score >= starScore3)
        {
            return 3;
        }

        if (score >= starScore2)
        {
            return 2;
        }

        if (score >= starScore1)
        {
            return 1;
        }

        return 0;
    }

    public static int PreviewStars(int score, LevelDefinition level)
    {
        if (level == null)
        {
            return 0;
        }

        return PreviewStars(score, level.starScore1, level.starScore2, level.starScore3);
    }

    public static void GetSafeAreaAnchors(Rect safeArea, Vector2 screenSize, out Vector2 anchorMin, out Vector2 anchorMax)
    {
        float width = Mathf.Max(1f, screenSize.x);
        float height = Mathf.Max(1f, screenSize.y);
        anchorMin = new Vector2(safeArea.xMin / width, safeArea.yMin / height);
        anchorMax = new Vector2(safeArea.xMax / width, safeArea.yMax / height);
        anchorMin.x = Mathf.Clamp01(anchorMin.x);
        anchorMin.y = Mathf.Clamp01(anchorMin.y);
        anchorMax.x = Mathf.Clamp01(anchorMax.x);
        anchorMax.y = Mathf.Clamp01(anchorMax.y);
    }

    public static bool SupportsPortraitAspect(float aspect)
    {
        return aspect <= (9f / 16f) + 0.02f && aspect >= (9f / 20f) - 0.02f;
    }
}
