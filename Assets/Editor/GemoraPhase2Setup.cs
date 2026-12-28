using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class GemoraPhase2Setup
{
    private const string GameplayScenePath = "Assets/Scenes/Gameplay.unity";
    private const string GemPopEffectPrefabPath = "Assets/Prefabs/GemPopEffect.prefab";

    [MenuItem("Gemora/Phase 2/Setup Scene And Prefabs")]
    public static void SetupSceneAndPrefabs()
    {
        ApplyPortraitPlayerSettings();
        ConfigureGemPopEffectPrefab();
        ConfigureGameplayScene();
        AssetDatabase.SaveAssets();
        Debug.Log("Gemora Phase 2 setup completed. Review the Gameplay scene, then enter Play Mode.");
    }

    private static void ApplyPortraitPlayerSettings()
    {
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
        PlayerSettings.allowedAutorotateToPortrait = true;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
        PlayerSettings.allowedAutorotateToLandscapeLeft = false;
        PlayerSettings.allowedAutorotateToLandscapeRight = false;
    }

    private static void ConfigureGemPopEffectPrefab()
    {
        GameObject prefabRoot = PrefabUtility.LoadPrefabContents(GemPopEffectPrefabPath);
        try
        {
            ParticleSystem particleSystem = prefabRoot.GetComponent<ParticleSystem>();
            if (particleSystem != null)
            {
                ParticleSystem.MainModule main = particleSystem.main;
                main.playOnAwake = false;
                main.loop = false;
                main.stopAction = ParticleSystemStopAction.Callback;
            }

            ParticleSystemRenderer renderer = prefabRoot.GetComponent<ParticleSystemRenderer>();
            if (renderer != null)
            {
                renderer.sortingOrder = 20;
            }

            if (prefabRoot.GetComponent<PooledParticleEffect>() == null)
            {
                prefabRoot.AddComponent<PooledParticleEffect>();
            }

            PrefabUtility.SaveAsPrefabAsset(prefabRoot, GemPopEffectPrefabPath);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(prefabRoot);
        }
    }

    private static void ConfigureGameplayScene()
    {
        Scene scene = EditorSceneManager.OpenScene(GameplayScenePath, OpenSceneMode.Single);
        BoardManager boardManager = Object.FindAnyObjectByType<BoardManager>();
        if (boardManager == null)
        {
            Debug.LogError("Gameplay scene is missing BoardManager.");
            return;
        }

        GameObject gemPopEffectPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(GemPopEffectPrefabPath);
        SerializedObject serializedBoard = new SerializedObject(boardManager);
        SerializedProperty effectPrefabProperty = serializedBoard.FindProperty("gemPopEffectPrefab");
        if (effectPrefabProperty != null)
        {
            effectPrefabProperty.objectReferenceValue = gemPopEffectPrefab;
            serializedBoard.ApplyModifiedPropertiesWithoutUndo();
        }

        if (boardManager.GetComponent<VisualEffectsController>() == null)
        {
            boardManager.gameObject.AddComponent<VisualEffectsController>();
        }

        VisualEffectsController visualEffects = boardManager.GetComponent<VisualEffectsController>();
        SerializedObject serializedEffects = new SerializedObject(visualEffects);
        SerializedProperty visualPrefabProperty = serializedEffects.FindProperty("gemPopEffectPrefab");
        if (visualPrefabProperty != null)
        {
            visualPrefabProperty.objectReferenceValue = gemPopEffectPrefab;
            serializedEffects.ApplyModifiedPropertiesWithoutUndo();
        }

        if (boardManager.GetComponent<BoardInput>() == null)
        {
            boardManager.gameObject.AddComponent<BoardInput>();
        }

        RemoveStraySceneEffects();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    private static void RemoveStraySceneEffects()
    {
        ParticleSystem[] systems = Object.FindObjectsByType<ParticleSystem>(FindObjectsInactive.Include);
        for (int i = 0; i < systems.Length; i++)
        {
            ParticleSystem system = systems[i];
            if (system == null)
            {
                continue;
            }

            GameObject candidate = system.gameObject;
            if (!candidate.name.StartsWith("GemPopEffect"))
            {
                continue;
            }

            Object.DestroyImmediate(candidate);
        }
    }
}
