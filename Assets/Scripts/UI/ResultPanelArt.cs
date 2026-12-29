using System.IO;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public static partial class ResultPanelArt
{
    public const string VictoryPath = "Assets/Art/UI/Results/victory_panel.png";
    public const string DefeatSourcePath = "Assets/Art/UI/Results/defeat_panel.png";
    public const string DefeatUiPath = "Assets/Art/UI/Results/defeat_panel_transparent.png";
    public const float ArtworkWidth = 1199f;
    public const float ArtworkHeight = 1312f;
    public const float ArtworkAspect = ArtworkWidth / ArtworkHeight;

    public static Vector2 FitPanelSize(Vector2 safeSize)
    {
        float maxWidth = Mathf.Min(920f, Mathf.Max(320f, safeSize.x - 48f));
        float maxHeight = Mathf.Min(1480f, Mathf.Max(480f, safeSize.y - 80f));
        float width = maxWidth;
        float height = width / ArtworkAspect;
        if (height > maxHeight)
        {
            height = maxHeight;
            width = height * ArtworkAspect;
        }

        return new Vector2(width, height);
    }

    public static Sprite LoadVictorySprite()
    {
        return LoadSprite(VictoryPath);
    }

    public static Sprite LoadDefeatSprite()
    {
        Sprite sprite = LoadSprite(DefeatUiPath);
        return sprite != null ? sprite : LoadSprite(DefeatSourcePath);
    }

    [AutoStaticsCleanup]
    private static Sprite victoryFallback;

    [AutoStaticsCleanup]
    private static Sprite defeatFallback;

    private static Sprite LoadSprite(string assetPath)
    {
#if UNITY_EDITOR
        Sprite sprite = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
        if (sprite != null)
        {
            return sprite;
        }

        return LoadSpriteFromPng(assetPath);
#else
        return null;
#endif
    }

#if UNITY_EDITOR
    private static Sprite LoadSpriteFromPng(string assetPath)
    {
        bool victory = assetPath == VictoryPath;
        Sprite cached = victory ? victoryFallback : defeatFallback;
        if (cached != null && cached.texture != null)
        {
            return cached;
        }

        if (!File.Exists(assetPath))
        {
            return null;
        }

        byte[] bytes = File.ReadAllBytes(assetPath);
        Texture2D texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        if (!texture.LoadImage(bytes))
        {
            Object.DestroyImmediate(texture);
            return null;
        }

        texture.name = Path.GetFileNameWithoutExtension(assetPath);
        texture.wrapMode = TextureWrapMode.Clamp;
        texture.filterMode = FilterMode.Bilinear;
        texture.hideFlags = HideFlags.HideAndDontSave;
        Sprite sprite = Sprite.Create(
            texture,
            new Rect(0f, 0f, texture.width, texture.height),
            new Vector2(0.5f, 0.5f),
            100f);
        sprite.name = texture.name;
        sprite.hideFlags = HideFlags.HideAndDontSave;
        if (victory)
        {
            victoryFallback = sprite;
        }
        else
        {
            defeatFallback = sprite;
        }

        return sprite;
    }
#endif
}
