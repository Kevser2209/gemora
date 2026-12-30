using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class GemoraPhase55Setup
{
    private const string GameplayScenePath = "Assets/Scenes/Gameplay.unity";
    private const string GemLibraryPath = "Assets/ScriptableObjects/Visuals/GemVisualLibrary.asset";
    private const string ObstacleLibraryPath = "Assets/ScriptableObjects/Visuals/ObstacleVisualLibrary.asset";

    [MenuItem("Gemora/Phase 5.5/Setup Result Screens")]
    public static void SetupResultScreens()
    {
        if (Application.isPlaying)
        {
            Debug.LogWarning("Exit Play Mode before running Phase 5.5 setup.");
            return;
        }

        ImportResultArtwork();

        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != GameplayScenePath)
        {
            scene = EditorSceneManager.OpenScene(GameplayScenePath, OpenSceneMode.Single);
        }

        GameManager gameManager = Object.FindAnyObjectByType<GameManager>();
        BoardManager boardManager = Object.FindAnyObjectByType<BoardManager>();
        if (gameManager == null || boardManager == null)
        {
            Debug.LogError("Gameplay scene is missing GameManager or BoardManager.");
            return;
        }

        GameplayHud hud = HudFactory.Ensure();
        hud.Bind(gameManager);
        hud.Rebuild();

        SerializedObject serializedHud = new SerializedObject(hud);
        serializedHud.FindProperty("gameManager").objectReferenceValue = gameManager;
        serializedHud.FindProperty("gemLibrary").objectReferenceValue =
            AssetDatabase.LoadAssetAtPath<GemVisualLibrary>(GemLibraryPath);
        serializedHud.FindProperty("obstacleLibrary").objectReferenceValue =
            AssetDatabase.LoadAssetAtPath<ObstacleVisualLibrary>(ObstacleLibraryPath);
        serializedHud.FindProperty("victoryPanelSprite").objectReferenceValue =
            AssetDatabase.LoadAssetAtPath<Sprite>(ResultPanelArt.VictoryPath);
        serializedHud.FindProperty("defeatPanelSprite").objectReferenceValue =
            AssetDatabase.LoadAssetAtPath<Sprite>(ResultPanelArt.DefeatUiPath);
        SerializedProperty homeProperty = serializedHud.FindProperty("homeButtonSprite");
        if (homeProperty != null)
        {
            homeProperty.objectReferenceValue = AssetDatabase.LoadAssetAtPath<Sprite>(MenuArt.HomeUiPath);
        }

        serializedHud.ApplyModifiedPropertiesWithoutUndo();

        hud.Rebuild();

        EditorUtility.SetDirty(hud);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();

        int canvasCount = HudFactory.CountNamed(HudLayout.CanvasName);
        int hudCount = HudFactory.CountNamed(HudLayout.HudRootName);
        int overlayCount = HudFactory.CountNamed("ResultOverlay");
        if (canvasCount != 1 || hudCount != 1 || overlayCount != 1)
        {
            Debug.LogError($"Gemora Phase 5.5 setup found duplicates. Canvas={canvasCount}, HUD={hudCount}, ResultOverlay={overlayCount}.");
            return;
        }

        Debug.Log("Gemora Phase 5.5 result screen setup completed.");
    }

    private static void ImportResultArtwork()
    {
        ImportSprite(ResultPanelArt.VictoryPath);
        ImportSprite(ResultPanelArt.DefeatSourcePath);
        ImportSprite(ResultPanelArt.DefeatUiPath);
        AssetDatabase.Refresh();
    }

    private static void ImportSprite(string assetPath)
    {
        TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
        if (importer == null)
        {
            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
            importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
        }

        if (importer == null)
        {
            Debug.LogError("Result artwork is missing: " + assetPath);
            return;
        }

        ResultSpriteImportProcessor.ApplyResultSpriteSettings(importer);
        importer.SaveAndReimport();
    }
}
