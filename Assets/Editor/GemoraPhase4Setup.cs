using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class GemoraPhase4Setup
{
    private const string GameplayScenePath = "Assets/Scenes/Gameplay.unity";
    private const string LevelsFolder = "Assets/ScriptableObjects/Levels";
    private const string CatalogPath = "Assets/ScriptableObjects/Levels/LevelCatalog.asset";

    [MenuItem("Gemora/Phase 4/Setup Scene")]
    public static void SetupScene()
    {
        EnsureFolder("Assets/ScriptableObjects");
        EnsureFolder(LevelsFolder);

        LevelCatalog catalog = LoadOrCreateCatalog();
        CreateOrUpdateLevels(catalog);

        Scene scene = EditorSceneManager.OpenScene(GameplayScenePath, OpenSceneMode.Single);
        BoardManager boardManager = Object.FindAnyObjectByType<BoardManager>();
        GameManager gameManager = Object.FindAnyObjectByType<GameManager>();
        if (boardManager == null || gameManager == null)
        {
            Debug.LogError("Gameplay scene is missing BoardManager or GameManager.");
            return;
        }

        if (boardManager.GetComponent<DebugHud>() == null)
        {
            boardManager.gameObject.AddComponent<DebugHud>();
        }

        SerializedObject serializedGameManager = new SerializedObject(gameManager);
        serializedGameManager.FindProperty("levelCatalog").objectReferenceValue = catalog;
        serializedGameManager.FindProperty("boardManager").objectReferenceValue = boardManager;
        serializedGameManager.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Debug.Log("Gemora Phase 4 setup completed.");
    }

    private static LevelCatalog LoadOrCreateCatalog()
    {
        LevelCatalog catalog = AssetDatabase.LoadAssetAtPath<LevelCatalog>(CatalogPath);
        if (catalog != null)
        {
            return catalog;
        }

        catalog = ScriptableObject.CreateInstance<LevelCatalog>();
        AssetDatabase.CreateAsset(catalog, CatalogPath);
        return catalog;
    }

    private static void CreateOrUpdateLevels(LevelCatalog catalog)
    {
        LevelDefinition[] defaults = DefaultLevelLibrary.CreateAll();
        LevelData[] assets = new LevelData[defaults.Length];

        for (int i = 0; i < defaults.Length; i++)
        {
            string path = $"{LevelsFolder}/Level_{defaults[i].levelId:00}.asset";
            LevelData asset = AssetDatabase.LoadAssetAtPath<LevelData>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<LevelData>();
                AssetDatabase.CreateAsset(asset, path);
            }

            asset.Apply(defaults[i]);
            EditorUtility.SetDirty(asset);
            assets[i] = asset;
        }

        catalog.levels = assets;
        EditorUtility.SetDirty(catalog);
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
