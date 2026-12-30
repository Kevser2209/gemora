using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class GemoraPhase56Setup
{
    private const string GameplayScenePath = "Assets/Scenes/Gameplay.unity";
    private const string GemPopEffectPrefabPath = "Assets/Prefabs/GemPopEffect.prefab";
    private const string ObstacleLibraryPath = "Assets/ScriptableObjects/Visuals/ObstacleVisualLibrary.asset";

    [MenuItem("Gemora/Phase 5.6/Setup Visual Effects")]
    public static void SetupVisualEffects()
    {
        if (Application.isPlaying)
        {
            Debug.LogWarning("Exit Play Mode before running Phase 5.6 setup.");
            return;
        }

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

        if (boardManager.GetComponent<VisualEffectsController>() == null)
        {
            boardManager.gameObject.AddComponent<VisualEffectsController>();
        }

        VisualEffectsController visualEffects = boardManager.GetComponent<VisualEffectsController>();
        GameObject gemPopEffectPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(GemPopEffectPrefabPath);
        ObstacleVisualLibrary obstacleLibrary = AssetDatabase.LoadAssetAtPath<ObstacleVisualLibrary>(ObstacleLibraryPath);

        SerializedObject serializedEffects = new SerializedObject(visualEffects);
        SerializedProperty prefabProperty = serializedEffects.FindProperty("gemPopEffectPrefab");
        if (prefabProperty != null)
        {
            prefabProperty.objectReferenceValue = gemPopEffectPrefab;
        }

        SerializedProperty shardProperty = serializedEffects.FindProperty("iceShardSprite");
        if (shardProperty != null && obstacleLibrary != null)
        {
            shardProperty.objectReferenceValue = obstacleLibrary.IceShard;
        }

        SerializedProperty burstProperty = serializedEffects.FindProperty("burstCount");
        if (burstProperty != null)
        {
            burstProperty.intValue = VfxLayout.GemPopBurstCount;
        }

        serializedEffects.ApplyModifiedPropertiesWithoutUndo();

        SerializedObject serializedBoard = new SerializedObject(boardManager);
        SerializedProperty boardPrefabProperty = serializedBoard.FindProperty("gemPopEffectPrefab");
        if (boardPrefabProperty != null)
        {
            boardPrefabProperty.objectReferenceValue = gemPopEffectPrefab;
            serializedBoard.ApplyModifiedPropertiesWithoutUndo();
        }

        EnsureOverlay();
        RemoveDuplicateControllers(boardManager);

        EditorUtility.SetDirty(visualEffects);
        EditorUtility.SetDirty(boardManager);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();

        int controllerCount = CountSceneComponents<VisualEffectsController>();
        int overlayCount = CountNamed(VfxLayout.OverlayRootName);
        if (controllerCount != 1 || overlayCount > 1)
        {
            Debug.LogError($"Gemora Phase 5.6 setup found duplicates. VisualEffectsController={controllerCount}, Overlay={overlayCount}.");
            return;
        }

        Debug.Log("Gemora Phase 5.6 visual effects setup completed.");
    }

    private static void EnsureOverlay()
    {
        Canvas canvas = FindHudCanvas();
        if (canvas == null)
        {
            return;
        }

        Transform existing = canvas.transform.Find(VfxLayout.OverlayRootName);
        GameObject overlay = existing != null ? existing.gameObject : new GameObject(VfxLayout.OverlayRootName, typeof(RectTransform));
        RectTransform rect = overlay.GetComponent<RectTransform>();
        rect.SetParent(canvas.transform, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        rect.SetAsLastSibling();

        Image image = overlay.GetComponent<Image>();
        if (image != null)
        {
            image.raycastTarget = false;
            image.enabled = false;
        }

        CanvasGroup group = overlay.GetComponent<CanvasGroup>();
        if (group == null)
        {
            group = overlay.AddComponent<CanvasGroup>();
        }

        group.blocksRaycasts = false;
        group.interactable = false;
        group.alpha = 1f;
    }

    private static Canvas FindHudCanvas()
    {
        Canvas[] canvases = Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include);
        Canvas fallback = null;
        for (int i = 0; i < canvases.Length; i++)
        {
            Canvas canvas = canvases[i];
            if (canvas == null)
            {
                continue;
            }

            if (canvas.gameObject.name == HudLayout.CanvasName)
            {
                return canvas;
            }

            if (fallback == null)
            {
                fallback = canvas;
            }
        }

        return fallback;
    }

    private static void RemoveDuplicateControllers(BoardManager boardManager)
    {
        VisualEffectsController[] controllers = Object.FindObjectsByType<VisualEffectsController>(FindObjectsInactive.Include);
        VisualEffectsController keep = boardManager.GetComponent<VisualEffectsController>();
        for (int i = 0; i < controllers.Length; i++)
        {
            VisualEffectsController controller = controllers[i];
            if (controller == null || controller == keep)
            {
                continue;
            }

            Object.DestroyImmediate(controller);
        }
    }

    private static int CountSceneComponents<T>() where T : Component
    {
        return Object.FindObjectsByType<T>(FindObjectsInactive.Include).Length;
    }

    private static int CountNamed(string objectName)
    {
        GameObject[] objects = Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include);
        int count = 0;
        for (int i = 0; i < objects.Length; i++)
        {
            if (objects[i] != null && objects[i].name == objectName)
            {
                count++;
            }
        }

        return count;
    }
}
