using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class GemoraPhase52A1Setup
{
    private const string GameplayScenePath = "Assets/Scenes/Gameplay.unity";
    private const string DevelopmentFolder = "Assets/ScriptableObjects/Development";
    private const string TestLevelPath = "Assets/ScriptableObjects/Development/FrozenTileTestLevel.asset";
    private const string VisualLibraryFolder = "Assets/ScriptableObjects/Visuals";
    private const string VisualLibraryPath = "Assets/ScriptableObjects/Visuals/ObstacleVisualLibrary.asset";

    [MenuItem("Gemora/Phase 5.2A.1/Setup Frozen Tile Test")]
    public static void SetupFrozenTileTest()
    {
        if (Application.isPlaying)
        {
            Debug.LogWarning("Exit Play Mode before running Phase 5.2A.1 setup.");
            return;
        }

        EnsureFolder("Assets/ScriptableObjects");
        EnsureFolder(DevelopmentFolder);
        EnsureFolder(VisualLibraryFolder);

        LevelData testLevel = LoadOrCreateTestLevel();
        ObstacleVisualLibrary visualLibrary = LoadOrCreateVisualLibrary();
        AssignSceneReferences(visualLibrary);

        EditorUtility.SetDirty(testLevel);
        EditorUtility.SetDirty(visualLibrary);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        if (!testLevel.ToDefinition().IsValid())
        {
            Debug.LogError("Frozen tile test level is invalid.");
            return;
        }

        Debug.Log("Gemora Phase 5.2A.1 frozen tile test setup completed. Enter Play Mode, then use Start Frozen Tile Test.");
    }

    [MenuItem("Gemora/Phase 5.2A.1/Start Frozen Tile Test")]
    public static void StartFrozenTileTest()
    {
        if (!Application.isPlaying)
        {
            Debug.LogWarning("Enter Play Mode before starting the frozen tile test.");
            return;
        }

        GameManager gameManager = Object.FindAnyObjectByType<GameManager>();
        if (gameManager == null)
        {
            Debug.LogError("Gameplay scene is missing GameManager.");
            return;
        }

        gameManager.StartFrozenTileTest();
        Debug.Log("Frozen tile development test started. Production save data was not modified.");
    }

    [MenuItem("Gemora/Phase 5.2A.1/Restore Normal Gameplay")]
    public static void RestoreNormalGameplay()
    {
        if (!Application.isPlaying)
        {
            Debug.LogWarning("Enter Play Mode before restoring normal gameplay.");
            return;
        }

        GameManager gameManager = Object.FindAnyObjectByType<GameManager>();
        if (gameManager == null)
        {
            Debug.LogError("Gameplay scene is missing GameManager.");
            return;
        }

        gameManager.RestoreNormalGameplay();
        Debug.Log("Normal gameplay restored.");
    }

    private static LevelData LoadOrCreateTestLevel()
    {
        LevelData asset = AssetDatabase.LoadAssetAtPath<LevelData>(TestLevelPath);
        if (asset == null)
        {
            asset = ScriptableObject.CreateInstance<LevelData>();
            AssetDatabase.CreateAsset(asset, TestLevelPath);
        }

        asset.Apply(FrozenTileTestLibrary.Create());
        return asset;
    }

    private static ObstacleVisualLibrary LoadOrCreateVisualLibrary()
    {
        ObstacleVisualLibrary library = AssetDatabase.LoadAssetAtPath<ObstacleVisualLibrary>(VisualLibraryPath);
        if (library == null)
        {
            library = ScriptableObject.CreateInstance<ObstacleVisualLibrary>();
            AssetDatabase.CreateAsset(library, VisualLibraryPath);
        }

        if (!library.HasIceSprites || !library.HasIceShard)
        {
            Sprite ice1 = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Obstacles/ice_layer_1.png");
            Sprite ice2 = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Obstacles/ice_layer_2.png");
            Sprite ice3 = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Obstacles/ice_layer_3.png");
            Sprite shard = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Obstacles/ice_shard.png");
            if (ice1 != null && ice2 != null && ice3 != null)
            {
                library.SetIceVisuals(
                    new ObstacleVisualLibrary.IceVisual { sprite = ice1, contentWidthFraction = 1f, contentHeightFraction = 1f },
                    new ObstacleVisualLibrary.IceVisual { sprite = ice2, contentWidthFraction = 1f, contentHeightFraction = 1f },
                    new ObstacleVisualLibrary.IceVisual { sprite = ice3, contentWidthFraction = 1f, contentHeightFraction = 1f },
                    shard);
            }
        }

        return library;
    }

    private static void AssignSceneReferences(ObstacleVisualLibrary visualLibrary)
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

        renderer.BindLibrary(visualLibrary);
        SerializedObject serializedRenderer = new SerializedObject(renderer);
        SerializedProperty libraryProperty = serializedRenderer.FindProperty("library");
        if (libraryProperty != null)
        {
            libraryProperty.objectReferenceValue = visualLibrary;
            serializedRenderer.ApplyModifiedPropertiesWithoutUndo();
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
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
