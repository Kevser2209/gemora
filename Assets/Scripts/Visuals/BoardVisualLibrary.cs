using UnityEngine;

[CreateAssetMenu(fileName = "BoardVisualLibrary", menuName = "Gemora/Board Visual Library")]
public class BoardVisualLibrary : ScriptableObject
{
    public const float DefaultTileFill = 0.9f;
    public const float DefaultBackplatePadding = 0.1f;
    public const float DefaultFrameClearance = 0.05f;

    [Header("Sprites")]
    [SerializeField] private Sprite backplate;
    [SerializeField] private Sprite frame;
    [SerializeField] private Sprite tile;
    [SerializeField] private Sprite tileAlt;

    [Header("Visible Content Fractions")]
    [SerializeField] private float backplateWidthFraction = 1049f / 1312f;
    [SerializeField] private float backplateHeightFraction = 1004f / 1199f;
    [SerializeField] private float frameWidthFraction = 1085f / 1261f;
    [SerializeField] private float frameHeightFraction = 1070f / 1247f;
    [SerializeField] private float frameOpeningWidthFraction = 1017f / 1261f;
    [SerializeField] private float frameOpeningHeightFraction = 999f / 1247f;
    [SerializeField] private float tileWidthFraction = 830f / 1261f;
    [SerializeField] private float tileHeightFraction = 840f / 1247f;
    [SerializeField] private float tileAltWidthFraction = 918f / 1265f;
    [SerializeField] private float tileAltHeightFraction = 871f / 1243f;

    [Header("Layout")]
    [SerializeField] private float tileFill = DefaultTileFill;
    [SerializeField] private float backplatePadding = DefaultBackplatePadding;
    [SerializeField] private float frameClearance = DefaultFrameClearance;

    public Sprite Backplate => backplate;
    public Sprite Frame => frame;
    public Sprite Tile => tile;
    public Sprite TileAlt => tileAlt;

    public float BackplateWidthFraction => PositiveOrOne(backplateWidthFraction);
    public float BackplateHeightFraction => PositiveOrOne(backplateHeightFraction);
    public float FrameWidthFraction => PositiveOrOne(frameWidthFraction);
    public float FrameHeightFraction => PositiveOrOne(frameHeightFraction);
    public float FrameOpeningWidthFraction => PositiveOrOne(frameOpeningWidthFraction);
    public float FrameOpeningHeightFraction => PositiveOrOne(frameOpeningHeightFraction);
    public float TileWidthFraction => PositiveOrOne(tileWidthFraction);
    public float TileHeightFraction => PositiveOrOne(tileHeightFraction);
    public float TileAltWidthFraction => PositiveOrOne(tileAltWidthFraction);
    public float TileAltHeightFraction => PositiveOrOne(tileAltHeightFraction);

    public float TileFill => tileFill > 0f ? tileFill : DefaultTileFill;
    public float BackplatePadding => backplatePadding >= 0f ? backplatePadding : DefaultBackplatePadding;
    public float FrameClearance => frameClearance >= 0f ? frameClearance : DefaultFrameClearance;

    public bool HasCompleteMapping =>
        backplate != null &&
        frame != null &&
        tile != null &&
        tileAlt != null;

    public Sprite GetTileSprite(int x, int y)
    {
        return BoardVisualLayout.IsAlternateTile(x, y) ? tileAlt : tile;
    }

    public void SetSprites(Sprite backplateSprite, Sprite frameSprite, Sprite tileSprite, Sprite tileAltSprite)
    {
        backplate = backplateSprite;
        frame = frameSprite;
        tile = tileSprite;
        tileAlt = tileAltSprite;
    }

    public void SetContentFractions(
        float backplateWidth,
        float backplateHeight,
        float frameWidth,
        float frameHeight,
        float openingWidth,
        float openingHeight,
        float tileWidth,
        float tileHeight,
        float tileAltWidth,
        float tileAltHeight)
    {
        backplateWidthFraction = backplateWidth;
        backplateHeightFraction = backplateHeight;
        frameWidthFraction = frameWidth;
        frameHeightFraction = frameHeight;
        frameOpeningWidthFraction = openingWidth;
        frameOpeningHeightFraction = openingHeight;
        tileWidthFraction = tileWidth;
        tileHeightFraction = tileHeight;
        tileAltWidthFraction = tileAltWidth;
        tileAltHeightFraction = tileAltHeight;
    }

    public void SetLayout(float fill, float padding, float clearance)
    {
        tileFill = fill;
        backplatePadding = padding;
        frameClearance = clearance;
    }

    private static float PositiveOrOne(float value)
    {
        return value > 0f ? value : 1f;
    }
}
