using UnityEngine;

public static class ResultScreenLayout
{
    public const float ArtworkWidth = 1199f;
    public const float ArtworkHeight = 1312f;

    public static readonly Rect VictoryRibbon = new Rect(0.168f, 0.614f, 0.664f, 0.066f);
    public static readonly Rect DefeatRibbon = new Rect(0.170f, 0.614f, 0.660f, 0.068f);
    public static readonly Rect VictoryContent = new Rect(0.168f, 0.168f, 0.664f, 0.418f);
    public static readonly Rect DefeatContent = new Rect(0.170f, 0.168f, 0.660f, 0.418f);

    public const float VictoryRibbonCenterY = 0.647f;
    public const float DefeatRibbonCenterY = 0.649f;
    public const float VictoryDividerY = 0.345f;
    public const float DefeatDividerY = 0.347f;
    public const float InnerBottomY = 0.132f;

    public const float VictoryStarsY = 0.528f;
    public const float VictoryScoreLabelY = 0.458f;
    public const float VictoryScoreValueY = 0.404f;
    public const float VictoryButtonY = 0.250f;
    public const float VictoryRestoreY = 0.198f;
    public const float VictoryMainMenuY = 0.164f;
    public const float VictoryMainMenuRestoreY = 0.154f;

    public const float DefeatDetailY = 0.538f;
    public const float DefeatObjectivesY = 0.448f;
    public const float DefeatButtonY = 0.246f;
    public const float DefeatRestoreY = 0.196f;
    public const float DefeatMainMenuY = 0.162f;
    public const float DefeatMainMenuRestoreY = 0.154f;

    public static Rect GetSpriteRect(Rect panelRect, Sprite sprite)
    {
        if (sprite == null || panelRect.width < 1f || panelRect.height < 1f)
        {
            return panelRect;
        }

        float spriteAspect = sprite.rect.width / Mathf.Max(1f, sprite.rect.height);
        float panelAspect = panelRect.width / panelRect.height;
        if (Mathf.Abs(panelAspect - spriteAspect) < 0.001f)
        {
            return panelRect;
        }

        if (panelAspect > spriteAspect)
        {
            float width = panelRect.height * spriteAspect;
            float x = panelRect.x + (panelRect.width - width) * 0.5f;
            return new Rect(x, panelRect.y, width, panelRect.height);
        }

        float height = panelRect.width / spriteAspect;
        float y = panelRect.y + (panelRect.height - height) * 0.5f;
        return new Rect(panelRect.x, y, panelRect.width, height);
    }

    public static Vector2 NormalizedToPanel(Rect spriteRect, Rect panelRect, float nx, float ny)
    {
        float x = spriteRect.x + spriteRect.width * nx;
        float y = spriteRect.y + spriteRect.height * ny;
        return new Vector2(
            (x - panelRect.x) / Mathf.Max(1f, panelRect.width),
            (y - panelRect.y) / Mathf.Max(1f, panelRect.height));
    }
}
