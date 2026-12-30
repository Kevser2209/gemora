using UnityEditor;
using UnityEngine;

public sealed class AppIconImportProcessor : AssetPostprocessor
{
    public const string AppIconFolder = "Assets/Art/AppIcon/";

    private void OnPreprocessTexture()
    {
        if (!IsAppIcon(assetPath))
        {
            return;
        }

        TextureImporter importer = (TextureImporter)assetImporter;
        ApplyIconSettings(importer, assetPath);
    }

    public static bool IsAppIcon(string path)
    {
        if (string.IsNullOrEmpty(path))
        {
            return false;
        }

        string normalized = path.Replace("\\", "/");
        return normalized.StartsWith(AppIconFolder) && normalized.EndsWith(".png");
    }

    public static void ApplyIconSettings(TextureImporter importer, string path)
    {
        importer.textureType = TextureImporterType.Default;
        importer.mipmapEnabled = false;
        importer.npotScale = TextureImporterNPOTScale.None;
        importer.filterMode = FilterMode.Bilinear;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.alphaIsTransparency = path.Contains("legacy") || path.Contains("adaptive_fg");
        importer.isReadable = true;
        importer.maxTextureSize = 1024;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
    }

    private static void OnPostprocessAllAssets(
        string[] importedAssets,
        string[] deletedAssets,
        string[] movedAssets,
        string[] movedFromAssetPaths)
    {
        for (int i = 0; i < importedAssets.Length; i++)
        {
            if (IsAppIcon(importedAssets[i]))
            {
                EditorApplication.delayCall += ApplyPhase82Setup;
                return;
            }
        }
    }

    private static void ApplyPhase82Setup()
    {
        GemoraPhase82Setup.ApplyIdentityAndIconsInternal(false);
    }
}
