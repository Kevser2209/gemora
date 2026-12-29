using TMPro;
using Unity.Scripting.LifecycleManagement;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static partial class GemoraPhase54Setup
{
    private const string GameplayScenePath = "Assets/Scenes/Gameplay.unity";
    private const string GemLibraryPath = "Assets/ScriptableObjects/Visuals/GemVisualLibrary.asset";
    private const string ObstacleLibraryPath = "Assets/ScriptableObjects/Visuals/ObstacleVisualLibrary.asset";

    [AutoStaticsCleanup]
    private static bool waitingForTmpImport;

    [AutoStaticsCleanup]
    private static bool setupRunning;

    static GemoraPhase54Setup()
    {
        CleanupTmpImportLifecycle();
        EditorApplication.playModeStateChanged += HandlePlayModeStateChanged;
    }

    [MenuItem("Gemora/Phase 5.4/Setup Gameplay HUD")]
    public static void SetupGameplayHud()
    {
        if (Application.isPlaying)
        {
            Debug.LogWarning("Exit Play Mode before running Phase 5.4 setup.");
            return;
        }

        if (setupRunning)
        {
            Debug.Log("Gemora Phase 5.4 gameplay HUD setup is already running.");
            return;
        }

        if (waitingForTmpImport)
        {
            Debug.Log("TextMesh Pro Essential Resources import is already running.");
            return;
        }

        if (!HasTmpResources())
        {
            BeginTmpImport();
            return;
        }

        setupRunning = true;
        try
        {
            RunHudSetup();
        }
        finally
        {
            setupRunning = false;
        }
    }

    private static void RunHudSetup()
    {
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

        SerializedObject serializedHud = new SerializedObject(hud);
        serializedHud.FindProperty("gameManager").objectReferenceValue = gameManager;
        serializedHud.FindProperty("gemLibrary").objectReferenceValue =
            AssetDatabase.LoadAssetAtPath<GemVisualLibrary>(GemLibraryPath);
        serializedHud.FindProperty("obstacleLibrary").objectReferenceValue =
            AssetDatabase.LoadAssetAtPath<ObstacleVisualLibrary>(ObstacleLibraryPath);
        serializedHud.ApplyModifiedPropertiesWithoutUndo();

        DebugHud debugHud = boardManager.GetComponent<DebugHud>();
        if (debugHud != null)
        {
            debugHud.enabled = false;
        }

        EditorUtility.SetDirty(hud);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();

        int canvasCount = HudFactory.CountNamed(HudLayout.CanvasName);
        int hudCount = HudFactory.CountNamed(HudLayout.HudRootName);
        int eventCount = Object.FindObjectsByType<EventSystem>(FindObjectsInactive.Include).Length;
        if (canvasCount != 1 || hudCount != 1 || eventCount != 1)
        {
            Debug.LogError($"Gemora Phase 5.4 setup found duplicates. Canvas={canvasCount}, HUD={hudCount}, EventSystem={eventCount}.");
            return;
        }

        Debug.Log("Gemora Phase 5.4 gameplay HUD setup completed.");
    }

    private static void BeginTmpImport()
    {
        waitingForTmpImport = true;
        UnsubscribeTmpImportCallbacks();
        AssetDatabase.importPackageCompleted += HandleTmpImportCompleted;
        AssetDatabase.importPackageFailed += HandleTmpImportFailed;
        AssetDatabase.importPackageCancelled += HandleTmpImportCancelled;
        TMP_PackageResourceImporter.ImportResources(true, false, false);
        Debug.Log("Importing TextMesh Pro Essential Resources, then Phase 5.4 HUD setup will continue.");
    }

    private static void HandleTmpImportCompleted(string packageName)
    {
        if (!waitingForTmpImport || !IsTmpEssentialsPackage(packageName))
        {
            return;
        }

        CleanupTmpImportLifecycle();
        AssetDatabase.Refresh();
        if (!HasTmpResources())
        {
            Debug.LogError("TextMesh Pro Essential Resources imported, but TMP Settings or shaders are still missing.");
            return;
        }

        SetupGameplayHud();
    }

    private static void HandleTmpImportFailed(string packageName, string errorMessage)
    {
        if (!waitingForTmpImport || !IsTmpEssentialsPackage(packageName))
        {
            return;
        }

        CleanupTmpImportLifecycle();
        Debug.LogError("TextMesh Pro Essential Resources import failed: " + errorMessage);
    }

    private static void HandleTmpImportCancelled(string packageName)
    {
        if (!waitingForTmpImport || !IsTmpEssentialsPackage(packageName))
        {
            return;
        }

        CleanupTmpImportLifecycle();
        Debug.LogError("TextMesh Pro Essential Resources import was cancelled.");
    }

    private static void HandlePlayModeStateChanged(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.ExitingEditMode || state == PlayModeStateChange.EnteredEditMode)
        {
            CleanupTmpImportLifecycle();
        }
    }

    private static void CleanupTmpImportLifecycle()
    {
        waitingForTmpImport = false;
        setupRunning = false;
        UnsubscribeTmpImportCallbacks();
    }

    private static void UnsubscribeTmpImportCallbacks()
    {
        AssetDatabase.importPackageCompleted -= HandleTmpImportCompleted;
        AssetDatabase.importPackageFailed -= HandleTmpImportFailed;
        AssetDatabase.importPackageCancelled -= HandleTmpImportCancelled;
    }

    private static bool IsTmpEssentialsPackage(string packageName)
    {
        return !string.IsNullOrEmpty(packageName) &&
               packageName.IndexOf("TMP Essential Resources", System.StringComparison.OrdinalIgnoreCase) >= 0;
    }

    private static bool HasTmpResources()
    {
        Shader tmpShader = Shader.Find("TextMeshPro/Distance Field");
        if (tmpShader == null)
        {
            tmpShader = Shader.Find("TextMeshPro/Mobile/Distance Field");
        }

        return Resources.Load<TMP_Settings>("TMP Settings") != null && tmpShader != null;
    }
}
