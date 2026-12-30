using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class GemoraPhase57Setup
{
    private const string GameplayScenePath = "Assets/Scenes/Gameplay.unity";
    private const string LibraryFolder = "Assets/ScriptableObjects/Audio";

    [MenuItem("Gemora/Phase 5.7/Setup Audio")]
    public static void SetupAudio()
    {
        if (Application.isPlaying)
        {
            Debug.LogWarning("Exit Play Mode before running Phase 5.7 setup.");
            return;
        }

        ImportAudioAssets();
        AudioLibrary library = EnsureLibrary();

        BindLibraryToScene("Assets/Scenes/MainMenu.unity", library, false);
        BindLibraryToScene("Assets/Scenes/LevelMap.unity", library, false);
        if (!BindLibraryToScene(GameplayScenePath, library, true))
        {
            return;
        }

        EditorUtility.SetDirty(library);
        AssetDatabase.SaveAssets();

        int managerCount = AudioManager.CountManagers();
        int directorCount = Object.FindObjectsByType<AudioDirector>(FindObjectsInactive.Include).Length;
        if (managerCount != 1 || directorCount != 1)
        {
            Debug.LogError($"Gemora Phase 5.7 setup found duplicates. AudioManager={managerCount}, AudioDirector={directorCount}.");
            return;
        }

        Debug.Log("Gemora Phase 5.7 audio setup completed.");
    }

    private static void ImportAudioAssets()
    {
        string[] paths = new string[AudioClipCatalog.AllSfxPaths.Length + 1];
        paths[0] = AudioClipCatalog.MusicPath;
        for (int i = 0; i < AudioClipCatalog.AllSfxPaths.Length; i++)
        {
            paths[i + 1] = AudioClipCatalog.AllSfxPaths[i];
        }

        for (int i = 0; i < paths.Length; i++)
        {
            if (!File.Exists(paths[i]))
            {
                Debug.LogError("Missing audio asset: " + paths[i]);
                continue;
            }

            AudioImporter importer = AssetImporter.GetAtPath(paths[i]) as AudioImporter;
            if (importer != null)
            {
                AudioImportProcessor.ApplySettings(importer, AudioImportProcessor.IsMusic(paths[i]));
                importer.SaveAndReimport();
            }
            else
            {
                AssetDatabase.ImportAsset(paths[i], ImportAssetOptions.ForceUpdate);
            }
        }
    }

    private static AudioLibrary EnsureLibrary()
    {
        if (!AssetDatabase.IsValidFolder("Assets/ScriptableObjects"))
        {
            AssetDatabase.CreateFolder("Assets", "ScriptableObjects");
        }

        if (!AssetDatabase.IsValidFolder(LibraryFolder))
        {
            AssetDatabase.CreateFolder("Assets/ScriptableObjects", "Audio");
        }

        AudioLibrary library = AssetDatabase.LoadAssetAtPath<AudioLibrary>(AudioLayout.LibraryAssetPath);
        if (library == null)
        {
            library = ScriptableObject.CreateInstance<AudioLibrary>();
            AssetDatabase.CreateAsset(library, AudioLayout.LibraryAssetPath);
        }

        library.Assign(
            LoadClip(AudioClipCatalog.MusicPath),
            LoadClip(AudioClipCatalog.GemSelectPath),
            LoadClip(AudioClipCatalog.GemSwapPath),
            LoadClip(AudioClipCatalog.InvalidSwapPath),
            LoadClip(AudioClipCatalog.GemMatchPath),
            LoadClip(AudioClipCatalog.MagicRocketPath),
            LoadClip(AudioClipCatalog.ArcaneBombPath),
            LoadClip(AudioClipCatalog.RoyalOrbPath),
            LoadClip(AudioClipCatalog.SpecialComboPath),
            LoadClip(AudioClipCatalog.CascadePath),
            LoadClip(AudioClipCatalog.FrozenTilePath),
            LoadClip(AudioClipCatalog.VictoryPath),
            LoadClip(AudioClipCatalog.DefeatPath),
            LoadClip(AudioClipCatalog.UiClickPath));
        EditorUtility.SetDirty(library);
        return library;
    }

    private static AudioClip LoadClip(string path)
    {
        return AssetDatabase.LoadAssetAtPath<AudioClip>(path);
    }

    private static bool BindLibraryToScene(string scenePath, AudioLibrary library, bool requireGameManager)
    {
        Scene scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
        if (requireGameManager && Object.FindAnyObjectByType<GameManager>() == null)
        {
            Debug.LogError("Gameplay scene is missing GameManager.");
            return false;
        }

        AudioManager manager = EnsureSceneManager();
        manager.BindLibrary(library);
        if (manager.GetComponent<AudioDirector>() == null)
        {
            manager.gameObject.AddComponent<AudioDirector>();
        }

        RemoveDuplicateManagers(manager);

        SerializedObject serializedManager = new SerializedObject(manager);
        serializedManager.FindProperty("library").objectReferenceValue = library;
        serializedManager.ApplyModifiedPropertiesWithoutUndo();

        EditorUtility.SetDirty(manager);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        return true;
    }

    private static AudioManager EnsureSceneManager()
    {
        AudioManager[] existing = Object.FindObjectsByType<AudioManager>(FindObjectsInactive.Include);
        AudioManager manager = existing.Length > 0 ? existing[0] : null;
        if (manager == null)
        {
            GameObject host = new GameObject(AudioLayout.ManagerObjectName);
            manager = host.AddComponent<AudioManager>();
        }

        manager.gameObject.name = AudioLayout.ManagerObjectName;
        return manager;
    }

    private static void RemoveDuplicateManagers(AudioManager keep)
    {
        AudioManager[] managers = Object.FindObjectsByType<AudioManager>(FindObjectsInactive.Include);
        for (int i = 0; i < managers.Length; i++)
        {
            if (managers[i] != null && managers[i] != keep)
            {
                Object.DestroyImmediate(managers[i].gameObject);
            }
        }

        AudioDirector[] directors = Object.FindObjectsByType<AudioDirector>(FindObjectsInactive.Include);
        for (int i = 0; i < directors.Length; i++)
        {
            if (directors[i] != null && directors[i].gameObject != keep.gameObject)
            {
                Object.DestroyImmediate(directors[i]);
            }
        }
    }
}
