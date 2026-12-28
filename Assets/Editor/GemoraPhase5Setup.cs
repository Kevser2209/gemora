using System.IO;
using UnityEditor;
using UnityEngine;

public static class GemoraPhase5Setup
{
    private const string LibraryFolder = "Assets/ScriptableObjects/Visuals";
    private const string LibraryPath = "Assets/ScriptableObjects/Visuals/GemVisualLibrary.asset";
    private const string GemPrefabPath = "Assets/Prefabs/Gem.prefab";
    private const int ContentAlphaThreshold = 64;

    private static readonly string[] ArtworkPaths =
    {
        "Assets/Art/Gems/gem_red.png",
        "Assets/Art/Gems/gem_blue.png",
        "Assets/Art/Gems/gem_green.png",
        "Assets/Art/Gems/gem_yellow.png",
        "Assets/Art/Gems/gem_purple.png",
        "Assets/Art/Gems/gem_orange.png",
        "Assets/Art/SpecialGems/rocket_horizontal.png",
        "Assets/Art/SpecialGems/rocket_vertical.png",
        "Assets/Art/SpecialGems/arcane_bomb.png",
        "Assets/Art/SpecialGems/royal_orb.png"
    };

    [MenuItem("Gemora/Phase 5.1/Setup Gem Visuals")]
    public static void SetupGemVisuals()
    {
        string[] originalGuids = CaptureGuids();
        ConfigureAndReimportArtwork();
        VerifyGuidsPreserved(originalGuids);

        GemVisualLibrary library = LoadOrCreateLibrary();
        AssignArtwork(library);
        AssignLibraryToGemPrefab(library);

        EditorUtility.SetDirty(library);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        if (!library.HasCompleteMapping)
        {
            Debug.LogError("Gemora Phase 5.1 setup finished with missing gem sprite mappings.");
            return;
        }

        Debug.Log("Gemora Phase 5.1 gem visual setup completed.");
    }

    [MenuItem("Gemora/Phase 5.1/Reimport Gem Artwork")]
    public static void ReimportGemArtwork()
    {
        string[] originalGuids = CaptureGuids();
        ConfigureAndReimportArtwork();
        VerifyGuidsPreserved(originalGuids);
        Debug.Log("Gemora Phase 5.1 gem artwork reimport completed.");
    }

    private static void ConfigureAndReimportArtwork()
    {
        for (int i = 0; i < ArtworkPaths.Length; i++)
        {
            string path = ArtworkPaths[i];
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

    private static GemVisualLibrary LoadOrCreateLibrary()
    {
        EnsureFolder("Assets/ScriptableObjects");
        EnsureFolder(LibraryFolder);

        GemVisualLibrary library = AssetDatabase.LoadAssetAtPath<GemVisualLibrary>(LibraryPath);
        if (library != null)
        {
            return library;
        }

        library = ScriptableObject.CreateInstance<GemVisualLibrary>();
        AssetDatabase.CreateAsset(library, LibraryPath);
        return library;
    }

    private static void AssignArtwork(GemVisualLibrary library)
    {
        library.SetTargetSizes(
            GemVisualLibrary.DefaultNormalTargetSize,
            GemVisualLibrary.DefaultSpecialTargetSize);

        library.SetNormalVisual(Gem.GemType.Red, CreateVisual("Assets/Art/Gems/gem_red.png"));
        library.SetNormalVisual(Gem.GemType.Blue, CreateVisual("Assets/Art/Gems/gem_blue.png"));
        library.SetNormalVisual(Gem.GemType.Green, CreateVisual("Assets/Art/Gems/gem_green.png"));
        library.SetNormalVisual(Gem.GemType.Yellow, CreateVisual("Assets/Art/Gems/gem_yellow.png"));
        library.SetNormalVisual(Gem.GemType.Purple, CreateVisual("Assets/Art/Gems/gem_purple.png"));
        library.SetNormalVisual(Gem.GemType.Orange, CreateVisual("Assets/Art/Gems/gem_orange.png"));
        library.SetSpecialVisual(SpecialGemType.RocketHorizontal, CreateVisual("Assets/Art/SpecialGems/rocket_horizontal.png"));
        library.SetSpecialVisual(SpecialGemType.RocketVertical, CreateVisual("Assets/Art/SpecialGems/rocket_vertical.png"));
        library.SetSpecialVisual(SpecialGemType.Bomb, CreateVisual("Assets/Art/SpecialGems/arcane_bomb.png"));
        library.SetSpecialVisual(SpecialGemType.RoyalOrb, CreateVisual("Assets/Art/SpecialGems/royal_orb.png"));
    }

    private static GemVisualLibrary.GemVisual CreateVisual(string assetPath)
    {
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
        if (sprite == null)
        {
            Debug.LogError($"Sprite could not be loaded from {assetPath}. Confirm Sprite Mode is Single.");
        }

        MeasureContentFractions(assetPath, out float widthFraction, out float heightFraction);
        return new GemVisualLibrary.GemVisual
        {
            sprite = sprite,
            contentWidthFraction = widthFraction,
            contentHeightFraction = heightFraction,
            scaleMultiplier = 1f
        };
    }

    private static void MeasureContentFractions(string assetPath, out float widthFraction, out float heightFraction)
    {
        widthFraction = 1f;
        heightFraction = 1f;

        string fullPath = Path.GetFullPath(assetPath);
        if (!File.Exists(fullPath))
        {
            Debug.LogError($"Artwork file not found: {assetPath}");
            return;
        }

        byte[] bytes = File.ReadAllBytes(fullPath);
        Texture2D texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        if (!texture.LoadImage(bytes, false))
        {
            Object.DestroyImmediate(texture);
            Debug.LogError($"Artwork could not be decoded: {assetPath}");
            return;
        }

        int width = texture.width;
        int height = texture.height;
        Color32[] pixels = texture.GetPixels32();
        Object.DestroyImmediate(texture);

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
            Debug.LogWarning($"No visible pixels found in {assetPath} at alpha >= {ContentAlphaThreshold}.");
            return;
        }

        widthFraction = (maxX - minX + 1) / (float)width;
        heightFraction = (maxY - minY + 1) / (float)height;
    }

    private static void AssignLibraryToGemPrefab(GemVisualLibrary library)
    {
        GameObject root = PrefabUtility.LoadPrefabContents(GemPrefabPath);
        try
        {
            Gem gem = root.GetComponent<Gem>();
            if (gem == null)
            {
                Debug.LogError("Gem prefab is missing the Gem component.");
                return;
            }

            SerializedObject serializedGem = new SerializedObject(gem);
            SerializedProperty libraryProperty = serializedGem.FindProperty("visualLibrary");
            if (libraryProperty == null)
            {
                Debug.LogError("Gem.visualLibrary serialized field was not found.");
                return;
            }

            libraryProperty.objectReferenceValue = library;
            serializedGem.ApplyModifiedPropertiesWithoutUndo();
            EnsureVisualChild(root);
            PrefabUtility.SaveAsPrefabAsset(root, GemPrefabPath);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    private static void EnsureVisualChild(GameObject root)
    {
        Transform visual = root.transform.Find(Gem.VisualChildName);
        if (visual == null)
        {
            GameObject visualObject = new GameObject(Gem.VisualChildName);
            visual = visualObject.transform;
            visual.SetParent(root.transform, false);
            visual.localPosition = Vector3.zero;
            visual.localRotation = Quaternion.identity;
            visual.localScale = Vector3.one;
        }

        SpriteRenderer childRenderer = visual.GetComponent<SpriteRenderer>();
        if (childRenderer == null)
        {
            childRenderer = visual.gameObject.AddComponent<SpriteRenderer>();
        }

        SpriteRenderer rootRenderer = root.GetComponent<SpriteRenderer>();
        if (rootRenderer == null)
        {
            return;
        }

        childRenderer.sprite = rootRenderer.sprite;
        childRenderer.color = rootRenderer.color;
        childRenderer.sortingLayerID = rootRenderer.sortingLayerID;
        childRenderer.sortingOrder = rootRenderer.sortingOrder;
        childRenderer.sharedMaterial = rootRenderer.sharedMaterial;
        childRenderer.maskInteraction = rootRenderer.maskInteraction;
        rootRenderer.enabled = false;
    }

    private static string[] CaptureGuids()
    {
        string[] guids = new string[ArtworkPaths.Length];
        for (int i = 0; i < ArtworkPaths.Length; i++)
        {
            guids[i] = AssetDatabase.AssetPathToGUID(ArtworkPaths[i]);
        }

        return guids;
    }

    private static void VerifyGuidsPreserved(string[] originalGuids)
    {
        for (int i = 0; i < ArtworkPaths.Length; i++)
        {
            string current = AssetDatabase.AssetPathToGUID(ArtworkPaths[i]);
            if (current != originalGuids[i])
            {
                Debug.LogError($"GUID changed for {ArtworkPaths[i]}: {originalGuids[i]} -> {current}");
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
