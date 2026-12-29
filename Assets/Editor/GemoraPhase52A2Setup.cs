using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class GemoraPhase52A2Setup
{
    private const string GameplayScenePath = "Assets/Scenes/Gameplay.unity";
    private const string VisualLibraryFolder = "Assets/ScriptableObjects/Visuals";
    private const string VisualLibraryPath = "Assets/ScriptableObjects/Visuals/ObstacleVisualLibrary.asset";
    private const int ContentAlphaThreshold = 16;

    private static readonly string[] IceArtworkPaths =
    {
        "Assets/Art/Obstacles/ice_layer_1.png",
        "Assets/Art/Obstacles/ice_layer_2.png",
        "Assets/Art/Obstacles/ice_layer_3.png",
        "Assets/Art/Obstacles/ice_shard.png"
    };

    private static readonly string[] GemArtworkPaths =
    {
        "Assets/Art/Gems/gem_red.png",
        "Assets/Art/Gems/gem_blue.png",
        "Assets/Art/Gems/gem_green.png",
        "Assets/Art/Gems/gem_yellow.png",
        "Assets/Art/Gems/gem_purple.png",
        "Assets/Art/Gems/gem_orange.png"
    };

    [MenuItem("Gemora/Phase 5.2A.2/Setup Frozen Tile Visuals")]
    public static void SetupFrozenTileVisuals()
    {
        if (Application.isPlaying)
        {
            Debug.LogWarning("Exit Play Mode before running Phase 5.2A.2 setup.");
            return;
        }

        string[] originalGuids = CaptureGuids();
        ObstacleVisualLibrary library = null;
        bool artworkAssigned = false;
        try
        {
            ConfigureAndReimportArtwork();
            VerifyGuidsPreserved(originalGuids);
            ReimportGemArtwork();

            if (!TryMeasureIceBounds(
                    out float ice1Width, out float ice1Height,
                    out float ice2Width, out float ice2Height,
                    out float ice3Width, out float ice3Height))
            {
                Debug.LogError("Gemora Phase 5.2A.2 setup failed while measuring ice alpha bounds.");
                return;
            }

            RestoreObstacleImportSettings();
            VerifyGuidsPreserved(originalGuids);

            library = LoadOrCreateVisualLibrary();
            if (!AssignArtwork(library, ice1Width, ice1Height, ice2Width, ice2Height, ice3Width, ice3Height))
            {
                Debug.LogError("Gemora Phase 5.2A.2 setup failed while assigning ice sprites.");
                return;
            }

            artworkAssigned = true;
            AssignSceneReferences(library);

            EditorUtility.SetDirty(library);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            if (!library.HasIceSprites || !library.HasIceShard || !library.HasMeasuredIceBounds)
            {
                Debug.LogError("Gemora Phase 5.2A.2 setup finished with missing ice sprite mappings.");
                return;
            }

            Debug.Log("Gemora Phase 5.2A.2 frozen tile visual setup completed.");
        }
        finally
        {
            RestoreObstacleImportSettings();
            if (artworkAssigned && library != null)
            {
                ReloadAssignedIceSprites(library);
                AssignSceneReferences(library);
                EditorUtility.SetDirty(library);
                AssetDatabase.SaveAssets();
            }

            VerifyGuidsPreserved(originalGuids);
        }
    }

    [MenuItem("Gemora/Phase 5.2A.2/Reimport Obstacle Artwork")]
    public static void ReimportObstacleArtwork()
    {
        if (Application.isPlaying)
        {
            Debug.LogWarning("Exit Play Mode before reimporting obstacle artwork.");
            return;
        }

        string[] originalGuids = CaptureGuids();
        ConfigureAndReimportArtwork();
        VerifyGuidsPreserved(originalGuids);
        Debug.Log("Gemora Phase 5.2A.2 obstacle artwork reimport completed.");
    }

    private static void ConfigureAndReimportArtwork()
    {
        for (int i = 0; i < IceArtworkPaths.Length; i++)
        {
            string path = IceArtworkPaths[i];
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
            {
                Debug.LogError($"Missing TextureImporter for {path}.");
                continue;
            }

            ObstacleSpriteImportProcessor.ApplyObstacleSpriteSettings(importer);
            importer.SaveAndReimport();
        }
    }

    private static void ReimportGemArtwork()
    {
        for (int i = 0; i < GemArtworkPaths.Length; i++)
        {
            string path = GemArtworkPaths[i];
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
            {
                Debug.LogError($"Missing TextureImporter for {path}.");
                continue;
            }

            GemSpriteImportProcessor.ApplyGemSpriteSettings(importer);
            importer.SaveAndReimport();
        }
    }

    private static ObstacleVisualLibrary LoadOrCreateVisualLibrary()
    {
        EnsureFolder("Assets/ScriptableObjects");
        EnsureFolder(VisualLibraryFolder);

        ObstacleVisualLibrary library = AssetDatabase.LoadAssetAtPath<ObstacleVisualLibrary>(VisualLibraryPath);
        if (library != null)
        {
            return library;
        }

        library = ScriptableObject.CreateInstance<ObstacleVisualLibrary>();
        AssetDatabase.CreateAsset(library, VisualLibraryPath);
        return library;
    }

    private static bool TryMeasureIceBounds(
        out float ice1Width, out float ice1Height,
        out float ice2Width, out float ice2Height,
        out float ice3Width, out float ice3Height)
    {
        ice1Width = ice1Height = ice2Width = ice2Height = ice3Width = ice3Height = 0f;
        return TryMeasureContentFractions("Assets/Art/Obstacles/ice_layer_1.png", out ice1Width, out ice1Height) &&
               TryMeasureContentFractions("Assets/Art/Obstacles/ice_layer_2.png", out ice2Width, out ice2Height) &&
               TryMeasureContentFractions("Assets/Art/Obstacles/ice_layer_3.png", out ice3Width, out ice3Height);
    }

    private static bool AssignArtwork(
        ObstacleVisualLibrary library,
        float ice1Width, float ice1Height,
        float ice2Width, float ice2Height,
        float ice3Width, float ice3Height)
    {
        if (!TryCreateIceVisual("Assets/Art/Obstacles/ice_layer_1.png", ice1Width, ice1Height, out ObstacleVisualLibrary.IceVisual ice1) ||
            !TryCreateIceVisual("Assets/Art/Obstacles/ice_layer_2.png", ice2Width, ice2Height, out ObstacleVisualLibrary.IceVisual ice2) ||
            !TryCreateIceVisual("Assets/Art/Obstacles/ice_layer_3.png", ice3Width, ice3Height, out ObstacleVisualLibrary.IceVisual ice3))
        {
            return false;
        }

        Sprite shard = LoadSprite("Assets/Art/Obstacles/ice_shard.png");
        if (shard == null)
        {
            return false;
        }

        library.SetIceVisuals(ice1, ice2, ice3, shard);
        return true;
    }

    private static void ReloadAssignedIceSprites(ObstacleVisualLibrary library)
    {
        ObstacleVisualLibrary.IceVisual ice1 = library.GetIceVisual(1);
        ObstacleVisualLibrary.IceVisual ice2 = library.GetIceVisual(2);
        ObstacleVisualLibrary.IceVisual ice3 = library.GetIceVisual(3);
        ice1.sprite = LoadSprite("Assets/Art/Obstacles/ice_layer_1.png");
        ice2.sprite = LoadSprite("Assets/Art/Obstacles/ice_layer_2.png");
        ice3.sprite = LoadSprite("Assets/Art/Obstacles/ice_layer_3.png");
        library.SetIceVisuals(ice1, ice2, ice3, LoadSprite("Assets/Art/Obstacles/ice_shard.png"));
    }

    private static bool TryCreateIceVisual(
        string assetPath,
        float widthFraction,
        float heightFraction,
        out ObstacleVisualLibrary.IceVisual visual)
    {
        visual = default;
        if (widthFraction <= 0f || heightFraction <= 0f)
        {
            return false;
        }

        Sprite sprite = LoadSprite(assetPath);
        if (sprite == null)
        {
            return false;
        }

        visual = new ObstacleVisualLibrary.IceVisual
        {
            sprite = sprite,
            contentWidthFraction = widthFraction,
            contentHeightFraction = heightFraction
        };
        return true;
    }

    private static Sprite LoadSprite(string assetPath)
    {
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
        if (sprite == null)
        {
            Debug.LogError($"Missing ice sprite at {assetPath}.");
        }

        return sprite;
    }

    private static bool TryMeasureContentFractions(string assetPath, out float widthFraction, out float heightFraction)
    {
        widthFraction = 0f;
        heightFraction = 0f;
        if (!TryLoadPixelsFromPng(assetPath, out int width, out int height, out Color32[] pixels))
        {
            return false;
        }

        int minX = width;
        int minY = height;
        int maxX = -1;
        int maxY = -1;
        for (int y = 0; y < height; y++)
        {
            int row = y * width;
            for (int x = 0; x < width; x++)
            {
                if (pixels[row + x].a < ContentAlphaThreshold)
                {
                    continue;
                }

                if (x < minX) minX = x;
                if (y < minY) minY = y;
                if (x > maxX) maxX = x;
                if (y > maxY) maxY = y;
            }
        }

        if (maxX < minX || maxY < minY)
        {
            Debug.LogError($"No visible pixels found in {assetPath} at alpha >= {ContentAlphaThreshold}.");
            return false;
        }

        widthFraction = (maxX - minX + 1) / (float)width;
        heightFraction = (maxY - minY + 1) / (float)height;
        return widthFraction > 0f && heightFraction > 0f;
    }

    private static bool TryLoadPixelsFromPng(string assetPath, out int width, out int height, out Color32[] pixels)
    {
        width = 0;
        height = 0;
        pixels = null;

        string fullPath = Path.GetFullPath(assetPath);
        if (!File.Exists(fullPath))
        {
            Debug.LogError($"Artwork file not found: {assetPath}");
            return false;
        }

        byte[] bytes = File.ReadAllBytes(fullPath);
        Texture2D texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        if (!texture.LoadImage(bytes, false))
        {
            Object.DestroyImmediate(texture);
            Debug.LogError($"Artwork could not be decoded: {assetPath}");
            return false;
        }

        width = texture.width;
        height = texture.height;
        pixels = texture.GetPixels32();
        Object.DestroyImmediate(texture);
        return pixels != null && pixels.Length == width * height;
    }

    private static void RestoreObstacleImportSettings()
    {
        for (int i = 0; i < IceArtworkPaths.Length; i++)
        {
            TextureImporter importer = AssetImporter.GetAtPath(IceArtworkPaths[i]) as TextureImporter;
            if (importer == null)
            {
                continue;
            }

            ObstacleSpriteImportProcessor.ApplyObstacleSpriteSettings(importer);
            importer.SaveAndReimport();
        }
    }

    private static void AssignSceneReferences(ObstacleVisualLibrary library)
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != GameplayScenePath)
        {
            scene = EditorSceneManager.OpenScene(GameplayScenePath, OpenSceneMode.Single);
        }

        BoardManager boardManager = Object.FindAnyObjectByType<BoardManager>();
        if (boardManager == null)
        {
            Debug.LogError("Gameplay scene is missing BoardManager.");
            return;
        }

        ObstacleVisualRenderer renderer = boardManager.GetComponent<ObstacleVisualRenderer>();
        if (renderer == null)
        {
            renderer = boardManager.gameObject.AddComponent<ObstacleVisualRenderer>();
        }

        renderer.BindLibrary(library);
        SerializedObject serializedRenderer = new SerializedObject(renderer);
        SerializedProperty libraryProperty = serializedRenderer.FindProperty("library");
        if (libraryProperty != null)
        {
            libraryProperty.objectReferenceValue = library;
            serializedRenderer.ApplyModifiedPropertiesWithoutUndo();
        }

        VisualEffectsController visualEffects = boardManager.GetComponent<VisualEffectsController>();
        if (visualEffects != null)
        {
            visualEffects.BindIceShardSprite(library.IceShard);
            SerializedObject serializedEffects = new SerializedObject(visualEffects);
            SerializedProperty shardProperty = serializedEffects.FindProperty("iceShardSprite");
            if (shardProperty != null)
            {
                shardProperty.objectReferenceValue = library.IceShard;
                serializedEffects.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    private static string[] CaptureGuids()
    {
        string[] guids = new string[IceArtworkPaths.Length];
        for (int i = 0; i < IceArtworkPaths.Length; i++)
        {
            guids[i] = AssetDatabase.AssetPathToGUID(IceArtworkPaths[i]);
        }

        return guids;
    }

    private static void VerifyGuidsPreserved(string[] originalGuids)
    {
        for (int i = 0; i < IceArtworkPaths.Length; i++)
        {
            string current = AssetDatabase.AssetPathToGUID(IceArtworkPaths[i]);
            if (current != originalGuids[i])
            {
                Debug.LogError($"GUID changed for {IceArtworkPaths[i]}.");
            }
        }
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path))
        {
            return;
        }

        string parent = Path.GetDirectoryName(path)?.Replace("\\", "/");
        string name = Path.GetFileName(path);
        if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(parent))
        {
            EnsureFolder(parent);
        }

        AssetDatabase.CreateFolder(parent, name);
    }
}
