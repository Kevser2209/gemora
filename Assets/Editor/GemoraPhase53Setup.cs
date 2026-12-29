using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class GemoraPhase53Setup
{
    private const string GameplayScenePath = "Assets/Scenes/Gameplay.unity";
    private const string BackgroundAssetPath = BackgroundLayout.SpriteAssetPath;

    [MenuItem("Gemora/Phase 5.3/Setup Background")]
    public static void SetupBackground()
    {
        if (Application.isPlaying)
        {
            Debug.LogWarning("Exit Play Mode before running Phase 5.3 setup.");
            return;
        }

        string originalGuid = AssetDatabase.AssetPathToGUID(BackgroundAssetPath);
        if (!ConfigureAndReimportArtwork())
        {
            return;
        }

        string currentGuid = AssetDatabase.AssetPathToGUID(BackgroundAssetPath);
        if (!string.IsNullOrEmpty(originalGuid) && currentGuid != originalGuid)
        {
            Debug.LogError($"GUID changed for {BackgroundAssetPath}.");
            return;
        }

        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(BackgroundAssetPath);
        if (sprite == null)
        {
            Debug.LogError($"Background sprite could not be loaded from {BackgroundAssetPath}.");
            return;
        }

        if (!AssignSceneBackground(sprite))
        {
            return;
        }

        AssetDatabase.SaveAssets();
        Debug.Log("Gemora Phase 5.3 background setup completed.");
    }

    private static bool ConfigureAndReimportArtwork()
    {
        TextureImporter importer = AssetImporter.GetAtPath(BackgroundAssetPath) as TextureImporter;
        if (importer == null)
        {
            Debug.LogError($"Missing TextureImporter for {BackgroundAssetPath}.");
            return false;
        }

        BackgroundSpriteImportProcessor.ApplyBackgroundSpriteSettings(importer);
        importer.SaveAndReimport();
        return true;
    }

    private static bool AssignSceneBackground(Sprite sprite)
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != GameplayScenePath)
        {
            scene = EditorSceneManager.OpenScene(GameplayScenePath, OpenSceneMode.Single);
        }

        BackgroundRenderer renderer = EnsureSingleBackground();
        if (renderer == null)
        {
            Debug.LogError("Gameplay scene background object could not be created.");
            return false;
        }

        Camera camera = Camera.main;
        if (camera == null)
        {
            camera = Object.FindAnyObjectByType<Camera>();
        }

        renderer.BindCamera(camera);
        renderer.BindSprite(sprite);

        SerializedObject serializedRenderer = new SerializedObject(renderer);
        SerializedProperty spriteProperty = serializedRenderer.FindProperty("sprite");
        SerializedProperty cameraProperty = serializedRenderer.FindProperty("targetCamera");
        if (spriteProperty == null)
        {
            Debug.LogError("BackgroundRenderer.sprite serialized field was not found.");
            return false;
        }

        spriteProperty.objectReferenceValue = sprite;
        if (cameraProperty != null)
        {
            cameraProperty.objectReferenceValue = camera;
        }

        serializedRenderer.ApplyModifiedPropertiesWithoutUndo();
        renderer.Apply();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        return renderer.Sprite == sprite && renderer.CountColliders() == 0;
    }

    private static BackgroundRenderer EnsureSingleBackground()
    {
        BackgroundRenderer[] renderers = Object.FindObjectsByType<BackgroundRenderer>(FindObjectsInactive.Include);
        BackgroundRenderer keeper = null;
        for (int i = 0; i < renderers.Length; i++)
        {
            BackgroundRenderer candidate = renderers[i];
            if (candidate == null)
            {
                continue;
            }

            if (keeper == null)
            {
                keeper = candidate;
                continue;
            }

            Object.DestroyImmediate(candidate.gameObject);
        }

        GameObject[] roots = SceneManager.GetActiveScene().GetRootGameObjects();
        for (int i = 0; i < roots.Length; i++)
        {
            if (roots[i] == null || roots[i].name != BackgroundLayout.ObjectName)
            {
                continue;
            }

            if (keeper != null && roots[i] == keeper.gameObject)
            {
                continue;
            }

            if (keeper == null)
            {
                keeper = roots[i].GetComponent<BackgroundRenderer>();
                if (keeper == null)
                {
                    keeper = roots[i].AddComponent<BackgroundRenderer>();
                }

                continue;
            }

            Object.DestroyImmediate(roots[i]);
        }

        if (keeper == null)
        {
            GameObject backgroundObject = new GameObject(BackgroundLayout.ObjectName);
            keeper = backgroundObject.AddComponent<BackgroundRenderer>();
        }

        keeper.gameObject.name = BackgroundLayout.ObjectName;
        keeper.gameObject.SetActive(true);
        return keeper;
    }
}
