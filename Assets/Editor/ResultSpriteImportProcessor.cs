using UnityEditor;
using UnityEngine;

public sealed class ResultSpriteImportProcessor : AssetPostprocessor
{
    public const int MaxTextureSize = 2048;
    public const float PixelsPerUnit = 100f;
    public const string ResultsFolder = "Assets/Art/UI/Results/";

    private void OnPreprocessTexture()
    {
        if (!IsResultArtwork(assetPath))
        {
            return;
        }

        TextureImporter importer = (TextureImporter)assetImporter;
        ApplyResultSpriteSettings(importer);
    }

    public static bool IsResultArtwork(string path)
    {
        if (string.IsNullOrEmpty(path))
        {
            return false;
        }

        string normalized = path.Replace("\\", "/");
        return normalized.StartsWith(ResultsFolder) && normalized.EndsWith(".png");
    }

    public static void ApplyResultSpriteSettings(TextureImporter importer)
    {
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = PixelsPerUnit;
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;
        importer.isReadable = false;
        importer.filterMode = FilterMode.Bilinear;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.npotScale = TextureImporterNPOTScale.None;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.maxTextureSize = MaxTextureSize;
        importer.spritePivot = new Vector2(0.5f, 0.5f);

        TextureImporterSettings settings = new TextureImporterSettings();
        importer.ReadTextureSettings(settings);
        settings.textureType = TextureImporterType.Sprite;
        settings.spriteMode = (int)SpriteImportMode.Single;
        settings.spritePixelsPerUnit = PixelsPerUnit;
        settings.spriteMeshType = SpriteMeshType.FullRect;
        settings.spriteAlignment = (int)SpriteAlignment.Center;
        settings.spritePivot = new Vector2(0.5f, 0.5f);
        settings.mipmapEnabled = false;
        settings.alphaIsTransparency = true;
        settings.readable = false;
        settings.filterMode = FilterMode.Bilinear;
        settings.wrapMode = TextureWrapMode.Clamp;
        importer.SetTextureSettings(settings);

        ApplyPlatform(importer, "DefaultTexturePlatform");
        ApplyPlatform(importer, "Standalone");
        ApplyPlatform(importer, "Android");
        ApplyPlatform(importer, "iPhone");
        ApplyPlatform(importer, "WebGL");
    }

    private static void ApplyPlatform(TextureImporter importer, string platform)
    {
        TextureImporterPlatformSettings platformSettings = importer.GetPlatformTextureSettings(platform);
        platformSettings.name = platform;
        platformSettings.overridden = platform != "DefaultTexturePlatform";
        platformSettings.maxTextureSize = MaxTextureSize;
        platformSettings.textureCompression = TextureImporterCompression.Uncompressed;
        platformSettings.format = TextureImporterFormat.RGBA32;
        importer.SetPlatformTextureSettings(platformSettings);
    }
}
