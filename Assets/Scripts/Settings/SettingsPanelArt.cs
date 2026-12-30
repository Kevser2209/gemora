using System.IO;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public static partial class SettingsPanelArt
{
    public const string SourcePath = "Assets/Art/UI/Settings/settings_panel.png";
    public const string UiPath = "Assets/Art/UI/Settings/settings_panel_ui.png";
    public const float ArtworkWidth = 1024f;
    public const float ArtworkHeight = 1536f;
    public const float ArtworkAspect = ArtworkWidth / ArtworkHeight;

    public static Vector2 FitPanelSize(Vector2 safeSize)
    {
        float maxWidth = Mathf.Min(920f, Mathf.Max(320f, safeSize.x - 48f));
        float maxHeight = Mathf.Min(1480f, Mathf.Max(480f, safeSize.y - 64f));
        float width = maxWidth;
        float height = width / ArtworkAspect;
        if (height > maxHeight)
        {
            height = maxHeight;
            width = height * ArtworkAspect;
        }

        return new Vector2(width, height);
    }

    public static Sprite LoadPanelSprite()
    {
        Sprite sprite = LoadSprite(UiPath);
        return sprite != null ? sprite : LoadSprite(SourcePath);
    }

    [AutoStaticsCleanup]
    private static Sprite panelFallback;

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
        if (panelFallback != null && panelFallback.texture != null && panelFallback.name == Path.GetFileNameWithoutExtension(assetPath))
        {
            return panelFallback;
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
            100f,
            0,
            SpriteMeshType.FullRect);
        sprite.name = texture.name;
        sprite.hideFlags = HideFlags.HideAndDontSave;
        panelFallback = sprite;
        return sprite;
    }
#endif
}
