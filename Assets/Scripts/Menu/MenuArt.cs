using System.IO;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public static partial class MenuArt
{
    public const string Folder = "Assets/Art/UI/MainMenu/";
    public const string MainMenuBackgroundPath = Folder + "main_menu_background.png";
    public const string LevelMapBackgroundPath = Folder + "level_map_background.png";
    public const string LogoSourcePath = Folder + "gemora_logo.png";
    public const string LogoUiPath = Folder + "gemora_logo_ui.png";
    public const string MenuButtonSourcePath = Folder + "menu_button.png";
    public const string MenuButtonUiPath = Folder + "menu_button_ui.png";
    public const string LevelNodeSourcePath = Folder + "level_node.png";
    public const string LevelNodeUiPath = Folder + "level_node_ui.png";
    public const string LevelNodeLockedSourcePath = Folder + "level_node_locked.png";
    public const string LevelNodeLockedUiPath = Folder + "level_node_locked_ui.png";
    public const string SettingsSourcePath = Folder + "settings_button.png";
    public const string SettingsUiPath = Folder + "settings_button_ui.png";
    public const string HomeSourcePath = Folder + "home_button.png";
    public const string HomeUiPath = Folder + "home_button_ui.png";

    [AutoStaticsCleanup] private static Sprite mainMenuBackground;
    [AutoStaticsCleanup] private static Sprite levelMapBackground;
    [AutoStaticsCleanup] private static Sprite logo;
    [AutoStaticsCleanup] private static Sprite menuButton;
    [AutoStaticsCleanup] private static Sprite levelNode;
    [AutoStaticsCleanup] private static Sprite levelNodeLocked;
    [AutoStaticsCleanup] private static Sprite settingsButton;
    [AutoStaticsCleanup] private static Sprite homeButton;

    public static readonly string[] OriginalArtworkPaths =
    {
        MainMenuBackgroundPath,
        LogoSourcePath,
        LevelMapBackgroundPath,
        MenuButtonSourcePath,
        LevelNodeSourcePath,
        LevelNodeLockedSourcePath,
        SettingsSourcePath,
        HomeSourcePath
    };

    public static readonly string[] UiArtworkPaths =
    {
        MainMenuBackgroundPath,
        LogoUiPath,
        LevelMapBackgroundPath,
        MenuButtonUiPath,
        LevelNodeUiPath,
        LevelNodeLockedUiPath,
        SettingsUiPath,
        HomeUiPath
    };

    public static Sprite LoadMainMenuBackground() => Load(ref mainMenuBackground, MainMenuBackgroundPath, MainMenuBackgroundPath);
    public static Sprite LoadLevelMapBackground() => Load(ref levelMapBackground, LevelMapBackgroundPath, LevelMapBackgroundPath);
    public static Sprite LoadLogo() => Load(ref logo, LogoUiPath, LogoSourcePath);
    public static Sprite LoadMenuButton() => Load(ref menuButton, MenuButtonUiPath, MenuButtonSourcePath);
    public static Sprite LoadLevelNode() => Load(ref levelNode, LevelNodeUiPath, LevelNodeSourcePath);
    public static Sprite LoadLevelNodeLocked() => Load(ref levelNodeLocked, LevelNodeLockedUiPath, LevelNodeLockedSourcePath);
    public static Sprite LoadSettingsButton() => Load(ref settingsButton, SettingsUiPath, SettingsSourcePath);
    public static Sprite LoadHomeButton() => Load(ref homeButton, HomeUiPath, HomeSourcePath);

    private static Sprite Load(ref Sprite cache, string preferredPath, string fallbackPath)
    {
        if (cache != null && cache.texture != null)
        {
            return cache;
        }

        cache = LoadSprite(preferredPath);
        if (cache == null && preferredPath != fallbackPath)
        {
            cache = LoadSprite(fallbackPath);
        }

        return cache;
    }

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
        Sprite sprite = Sprite.Create(
            texture,
            new Rect(0f, 0f, texture.width, texture.height),
            new Vector2(0.5f, 0.5f),
            100f,
            0,
            SpriteMeshType.FullRect);
        sprite.name = texture.name;
        return sprite;
    }
#endif
}
