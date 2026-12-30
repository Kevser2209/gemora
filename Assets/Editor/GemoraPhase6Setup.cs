using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public static class GemoraPhase6Setup
{
    [MenuItem("Gemora/Phase 6/Setup Main Menu and Level Map")]
    public static void SetupMainMenuAndLevelMap()
    {
        if (Application.isPlaying)
        {
            Debug.LogWarning("Exit Play Mode before running Phase 6 setup.");
            return;
        }

        ImportMenuArtwork();
        EnsureScenes();
        SetupMainMenuScene();
        SetupLevelMapScene();
        EnsureGameplayHomeIntegration();
        RegisterBuildScenes();
        AssetDatabase.SaveAssets();

        int menuScenes = CountSceneAssets(MenuLayout.MainMenuScenePath);
        int mapScenes = CountSceneAssets(MenuLayout.LevelMapScenePath);
        if (menuScenes != 1 || mapScenes != 1)
        {
            Debug.LogError($"Gemora Phase 6 setup found duplicate scenes. MainMenu={menuScenes}, LevelMap={mapScenes}.");
            return;
        }

        Debug.Log("Gemora Phase 6 main menu and level map setup completed. Build scenes: MainMenu, LevelMap, Gameplay.");
    }

    public static bool RegisterBuildScenes()
    {
        EditorBuildSettingsScene[] current = EditorBuildSettings.scenes;
        bool alreadyOrdered =
            current != null &&
            current.Length == 3 &&
            current[0].path == MenuLayout.MainMenuScenePath &&
            current[1].path == MenuLayout.LevelMapScenePath &&
            current[2].path == MenuLayout.GameplayScenePath &&
            current[0].enabled && current[1].enabled && current[2].enabled;

        if (alreadyOrdered)
        {
            return false;
        }

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(MenuLayout.MainMenuScenePath, true),
            new EditorBuildSettingsScene(MenuLayout.LevelMapScenePath, true),
            new EditorBuildSettingsScene(MenuLayout.GameplayScenePath, true)
        };
        return true;
    }

    public static int CountBuildSceneEntries(string scenePath)
    {
        EditorBuildSettingsScene[] scenes = EditorBuildSettings.scenes;
        int count = 0;
        if (scenes == null)
        {
            return 0;
        }

        for (int i = 0; i < scenes.Length; i++)
        {
            if (scenes[i] != null && scenes[i].path == scenePath)
            {
                count++;
            }
        }

        return count;
    }

    private static void ImportMenuArtwork()
    {
        string[] paths = new string[MenuArt.OriginalArtworkPaths.Length + MenuArt.UiArtworkPaths.Length];
        MenuArt.OriginalArtworkPaths.CopyTo(paths, 0);
        MenuArt.UiArtworkPaths.CopyTo(paths, MenuArt.OriginalArtworkPaths.Length);
        for (int i = 0; i < paths.Length; i++)
        {
            if (!File.Exists(paths[i]))
            {
                Debug.LogError("Missing menu artwork: " + paths[i]);
                continue;
            }

            AssetDatabase.ImportAsset(paths[i], ImportAssetOptions.ForceUpdate);
            TextureImporter importer = AssetImporter.GetAtPath(paths[i]) as TextureImporter;
            if (importer != null)
            {
                MenuSpriteImportProcessor.ApplyMenuSpriteSettings(importer);
                importer.SaveAndReimport();
            }
        }
    }

    private static void EnsureScenes()
    {
        EnsureScene(MenuLayout.MainMenuScenePath);
        EnsureScene(MenuLayout.LevelMapScenePath);
    }

    private static void EnsureScene(string scenePath)
    {
        if (File.Exists(scenePath))
        {
            return;
        }

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Additive);
        EditorSceneManager.SaveScene(scene, scenePath);
        EditorSceneManager.CloseScene(scene, true);
    }

    private static void SetupMainMenuScene()
    {
        Scene scene = EditorSceneManager.OpenScene(MenuLayout.MainMenuScenePath, OpenSceneMode.Single);
        MenuUiFactory.EnsureCamera();
        MenuUiFactory.EnsureEventSystem();
        MenuUiFactory.EnsureAudio();
        BindProductionAudioLibrary();
        CullDuplicateAudio();

        MainMenuController controller = Object.FindAnyObjectByType<MainMenuController>();
        if (controller == null)
        {
            GameObject host = new GameObject("MainMenuController");
            controller = host.AddComponent<MainMenuController>();
        }

        RemoveDuplicateControllers<MainMenuController>(controller);
        RepairMissingScripts();
        controller.AssignArtwork(
            LoadSprite(MenuArt.MainMenuBackgroundPath),
            LoadSprite(MenuArt.LogoUiPath),
            LoadSprite(MenuArt.MenuButtonUiPath),
            LoadSprite(MenuArt.SettingsUiPath));
        controller.Rebuild();
        SettleMainMenuLogo();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        int controllers = MainMenuController.CountControllers();
        int canvases = MenuUiFactory.CountNamed(MenuLayout.MainMenuCanvasName);
        int events = Object.FindObjectsByType<EventSystem>(FindObjectsInactive.Include).Length;
        int audio = AudioManager.CountManagers();
        if (controllers != 1 || canvases != 1 || events != 1 || audio != 1)
        {
            Debug.LogError($"Gemora Phase 6 main menu duplicates. Controller={controllers}, Canvas={canvases}, EventSystem={events}, Audio={audio}.");
        }
    }

    private static void SetupLevelMapScene()
    {
        Scene scene = EditorSceneManager.OpenScene(MenuLayout.LevelMapScenePath, OpenSceneMode.Single);
        MenuUiFactory.EnsureCamera();
        MenuUiFactory.EnsureEventSystem();
        MenuUiFactory.EnsureAudio();
        BindProductionAudioLibrary();
        CullDuplicateAudio();

        LevelMapController controller = Object.FindAnyObjectByType<LevelMapController>();
        if (controller == null)
        {
            GameObject host = new GameObject("LevelMapController");
            controller = host.AddComponent<LevelMapController>();
        }

        RemoveDuplicateControllers<LevelMapController>(controller);
        RepairLevelNodeScripts();
        controller.AssignArtwork(
            LoadSprite(MenuArt.LevelMapBackgroundPath),
            LoadSprite(MenuArt.LevelNodeUiPath),
            LoadSprite(MenuArt.LevelNodeLockedUiPath),
            LoadSprite(MenuArt.HomeUiPath));
        controller.Rebuild();
        RepairLevelNodeScripts();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        int controllers = LevelMapController.CountControllers();
        int canvases = MenuUiFactory.CountNamed(MenuLayout.LevelMapCanvasName);
        int events = Object.FindObjectsByType<EventSystem>(FindObjectsInactive.Include).Length;
        if (controllers != 1 || canvases != 1 || events != 1)
        {
            Debug.LogError($"Gemora Phase 6 level map duplicates. Controller={controllers}, Canvas={canvases}, EventSystem={events}.");
        }
    }

    private static void EnsureGameplayHomeIntegration()
    {
        Scene scene = EditorSceneManager.OpenScene(MenuLayout.GameplayScenePath, OpenSceneMode.Single);
        GameplayHud hud = Object.FindAnyObjectByType<GameplayHud>();
        if (hud != null)
        {
            Sprite homeSprite = LoadSprite(MenuArt.HomeUiPath);
            hud.AssignHomeButtonSprite(homeSprite);
            SerializedObject serializedHud = new SerializedObject(hud);
            SerializedProperty homeProperty = serializedHud.FindProperty("homeButtonSprite");
            if (homeProperty != null)
            {
                homeProperty.objectReferenceValue = homeSprite;
                serializedHud.ApplyModifiedPropertiesWithoutUndo();
            }

            hud.Rebuild();
            EditorUtility.SetDirty(hud);
        }

        BindProductionAudioLibrary();
        CullDuplicateAudio();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    private static void BindProductionAudioLibrary()
    {
        AudioLibrary library = AssetDatabase.LoadAssetAtPath<AudioLibrary>(AudioLayout.LibraryAssetPath);
        AudioManager manager = AudioManager.Ensure();
        if (library == null || manager == null)
        {
            return;
        }

        manager.BindLibrary(library);
        SerializedObject serializedManager = new SerializedObject(manager);
        SerializedProperty libraryProperty = serializedManager.FindProperty("library");
        if (libraryProperty != null)
        {
            libraryProperty.objectReferenceValue = library;
            serializedManager.ApplyModifiedPropertiesWithoutUndo();
        }

        EditorUtility.SetDirty(manager);
    }

    private static void CullDuplicateAudio()
    {
        AudioManager.Ensure();
        AudioManager[] managers = Object.FindObjectsByType<AudioManager>(FindObjectsInactive.Include);
        AudioManager keeper = AudioManager.Instance;
        for (int i = 0; i < managers.Length; i++)
        {
            if (managers[i] != null && keeper != null && managers[i] != keeper)
            {
                Object.DestroyImmediate(managers[i].gameObject);
            }
        }
    }

    private static void RemoveDuplicateControllers<T>(T keeper) where T : Component
    {
        T[] controllers = Object.FindObjectsByType<T>(FindObjectsInactive.Include);
        for (int i = 0; i < controllers.Length; i++)
        {
            if (controllers[i] != null && controllers[i] != keeper)
            {
                Object.DestroyImmediate(controllers[i].gameObject);
            }
        }
    }

    private static int CountSceneAssets(string scenePath)
    {
        return File.Exists(scenePath) ? 1 : 0;
    }

    private static void RepairLevelNodeScripts()
    {
        RepairMissingScripts();
        for (int levelId = 1; levelId <= ProductionProgress.LastLevelId; levelId++)
        {
            GameObject node = GameObject.Find("LevelNode" + levelId);
            if (node == null)
            {
                continue;
            }

            if (node.GetComponent<LevelNodeView>() == null)
            {
                node.AddComponent<LevelNodeView>();
            }
        }
    }

    private static void RepairMissingScripts()
    {
        GameObject[] objects = Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include);
        for (int i = 0; i < objects.Length; i++)
        {
            if (objects[i] != null)
            {
                GameObjectUtility.RemoveMonoBehavioursWithMissingScript(objects[i]);
            }
        }
    }

    private static void SettleMainMenuLogo()
    {
        MenuLogoAnimator[] animators = Object.FindObjectsByType<MenuLogoAnimator>(FindObjectsInactive.Include);
        for (int i = 0; i < animators.Length; i++)
        {
            animators[i]?.ShowSettled();
        }
    }

    private static Sprite LoadSprite(string path)
    {
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (sprite == null)
        {
            Debug.LogError("Missing menu sprite: " + path);
        }

        return sprite;
    }
}
