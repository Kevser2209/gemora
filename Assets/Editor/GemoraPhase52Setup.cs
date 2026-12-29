using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class GemoraPhase52Setup
{
    private const string GameplayScenePath = "Assets/Scenes/Gameplay.unity";
    private const string LibraryFolder = "Assets/ScriptableObjects/Visuals";
    private const string LibraryPath = "Assets/ScriptableObjects/Visuals/BoardVisualLibrary.asset";
    private const int ContentAlphaThreshold = 32;
    private const int SoftAlphaThreshold = 16;

    private static readonly string[] ArtworkPaths =
    {
        "Assets/Art/Board/board_backplate.png",
        "Assets/Art/Board/board_frame.png",
        "Assets/Art/Board/board_tile.png",
        "Assets/Art/Board/board_tile_alt.png"
    };

    [MenuItem("Gemora/Phase 5.2/Setup Board Visuals")]
    public static void SetupBoardVisuals()
    {
        string[] originalGuids = CaptureGuids();
        ConfigureAndReimportArtwork();
        VerifyGuidsPreserved(originalGuids);

        BoardVisualLibrary library = LoadOrCreateLibrary();
        AssignArtwork(library);
        AssignLibraryToGameplayScene(library);

        EditorUtility.SetDirty(library);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        if (!library.HasCompleteMapping)
        {
            Debug.LogError("Gemora Phase 5.2 setup finished with missing board sprite mappings.");
            return;
        }

        Debug.Log("Gemora Phase 5.2 board visual setup completed.");
    }

    [MenuItem("Gemora/Phase 5.2/Reimport Board Artwork")]
    public static void ReimportBoardArtwork()
    {
        string[] originalGuids = CaptureGuids();
        ConfigureAndReimportArtwork();
        VerifyGuidsPreserved(originalGuids);
        Debug.Log("Gemora Phase 5.2 board artwork reimport completed.");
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

            BoardSpriteImportProcessor.ApplyBoardSpriteSettings(importer);
            importer.SaveAndReimport();
        }
    }

    private static BoardVisualLibrary LoadOrCreateLibrary()
    {
        EnsureFolder("Assets/ScriptableObjects");
        EnsureFolder(LibraryFolder);

        BoardVisualLibrary library = AssetDatabase.LoadAssetAtPath<BoardVisualLibrary>(LibraryPath);
        if (library != null)
        {
            return library;
        }

        library = ScriptableObject.CreateInstance<BoardVisualLibrary>();
        AssetDatabase.CreateAsset(library, LibraryPath);
        return library;
    }

    private static void AssignArtwork(BoardVisualLibrary library)
    {
        Sprite backplate = LoadSprite("Assets/Art/Board/board_backplate.png");
        Sprite frame = LoadSprite("Assets/Art/Board/board_frame.png");
        Sprite tile = LoadSprite("Assets/Art/Board/board_tile.png");
        Sprite tileAlt = LoadSprite("Assets/Art/Board/board_tile_alt.png");
        library.SetSprites(backplate, frame, tile, tileAlt);

        MeasureContentFractions("Assets/Art/Board/board_backplate.png", SoftAlphaThreshold, out float backplateWidth, out float backplateHeight);
        MeasureContentFractions("Assets/Art/Board/board_frame.png", SoftAlphaThreshold, out float frameWidth, out float frameHeight);
        MeasureFrameOpening("Assets/Art/Board/board_frame.png", ContentAlphaThreshold, out float openingWidth, out float openingHeight);
        MeasureContentFractions("Assets/Art/Board/board_tile.png", ContentAlphaThreshold, out float tileWidth, out float tileHeight);
        MeasureContentFractions("Assets/Art/Board/board_tile_alt.png", ContentAlphaThreshold, out float tileAltWidth, out float tileAltHeight);

        library.SetContentFractions(
            backplateWidth,
            backplateHeight,
            frameWidth,
            frameHeight,
            openingWidth,
            openingHeight,
            tileWidth,
            tileHeight,
            tileAltWidth,
            tileAltHeight);
        library.SetLayout(
            BoardVisualLibrary.DefaultTileFill,
            BoardVisualLibrary.DefaultBackplatePadding,
            BoardVisualLibrary.DefaultFrameClearance);
    }

    private static Sprite LoadSprite(string assetPath)
    {
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
        if (sprite == null)
        {
            Debug.LogError($"Sprite could not be loaded from {assetPath}. Confirm Sprite Mode is Single.");
        }

        return sprite;
    }

    private static void AssignLibraryToGameplayScene(BoardVisualLibrary library)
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

        BoardVisualRenderer renderer = boardManager.GetComponent<BoardVisualRenderer>();
        if (renderer == null)
        {
            renderer = boardManager.gameObject.AddComponent<BoardVisualRenderer>();
        }

        renderer.BindLibrary(library);

        SerializedObject serializedRenderer = new SerializedObject(renderer);
        SerializedProperty libraryProperty = serializedRenderer.FindProperty("library");
        if (libraryProperty == null)
        {
            Debug.LogError("BoardVisualRenderer.library serialized field was not found.");
            return;
        }

        libraryProperty.objectReferenceValue = library;
        serializedRenderer.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    private static void MeasureContentFractions(string assetPath, int alphaThreshold, out float widthFraction, out float heightFraction)
    {
        widthFraction = 1f;
        heightFraction = 1f;

        if (!TryLoadPixels(assetPath, out int width, out int height, out Color32[] pixels))
        {
            return;
        }

        if (!TryGetContentBounds(pixels, width, height, alphaThreshold, out int minX, out int minY, out int maxX, out int maxY))
        {
            Debug.LogWarning($"No visible pixels found in {assetPath} at alpha >= {alphaThreshold}.");
            return;
        }

        widthFraction = (maxX - minX + 1) / (float)width;
        heightFraction = (maxY - minY + 1) / (float)height;
    }

    private static void MeasureFrameOpening(string assetPath, int alphaThreshold, out float widthFraction, out float heightFraction)
    {
        widthFraction = 1f;
        heightFraction = 1f;

        if (!TryLoadPixels(assetPath, out int width, out int height, out Color32[] pixels))
        {
            return;
        }

        int centerX = width / 2;
        int centerY = height / 2;
        if (pixels[centerY * width + centerX].a >= alphaThreshold)
        {
            Debug.LogWarning($"Frame opening could not be measured in {assetPath}.");
            return;
        }

        int innerLeft = centerX;
        while (innerLeft > 0 && pixels[centerY * width + innerLeft - 1].a < alphaThreshold)
        {
            innerLeft--;
        }

        int innerRight = centerX;
        while (innerRight < width - 1 && pixels[centerY * width + innerRight + 1].a < alphaThreshold)
        {
            innerRight++;
        }

        int innerTop = centerY;
        while (innerTop > 0 && pixels[(innerTop - 1) * width + centerX].a < alphaThreshold)
        {
            innerTop--;
        }

        int innerBottom = centerY;
        while (innerBottom < height - 1 && pixels[(innerBottom + 1) * width + centerX].a < alphaThreshold)
        {
            innerBottom++;
        }

        widthFraction = (innerRight - innerLeft + 1) / (float)width;
        heightFraction = (innerBottom - innerTop + 1) / (float)height;
    }

    private static bool TryLoadPixels(string assetPath, out int width, out int height, out Color32[] pixels)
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
        return true;
    }

    private static bool TryGetContentBounds(
        Color32[] pixels,
        int width,
        int height,
        int alphaThreshold,
        out int minX,
        out int minY,
        out int maxX,
        out int maxY)
    {
        minX = width;
        minY = height;
        maxX = -1;
        maxY = -1;

        for (int y = 0; y < height; y++)
        {
            int row = y * width;
            for (int x = 0; x < width; x++)
            {
                if (pixels[row + x].a < alphaThreshold)
                {
                    continue;
                }

                if (x < minX) minX = x;
                if (y < minY) minY = y;
                if (x > maxX) maxX = x;
                if (y > maxY) maxY = y;
            }
        }

        return maxX >= minX && maxY >= minY;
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
