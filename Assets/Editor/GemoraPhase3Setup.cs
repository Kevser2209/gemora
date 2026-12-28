using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class GemoraPhase3Setup
{
    private const string GameplayScenePath = "Assets/Scenes/Gameplay.unity";

    [MenuItem("Gemora/Phase 3/Setup Scene")]
    public static void SetupScene()
    {
        Scene scene = EditorSceneManager.OpenScene(GameplayScenePath, OpenSceneMode.Single);
        BoardManager boardManager = Object.FindAnyObjectByType<BoardManager>();
        if (boardManager == null)
        {
            Debug.LogError("Gameplay scene is missing BoardManager.");
            return;
        }

        if (boardManager.GetComponent<DebugHud>() == null)
        {
            boardManager.gameObject.AddComponent<DebugHud>();
        }

        if (boardManager.GetComponent<VisualEffectsController>() == null)
        {
            boardManager.gameObject.AddComponent<VisualEffectsController>();
        }

        if (boardManager.GetComponent<BoardInput>() == null)
        {
            boardManager.gameObject.AddComponent<BoardInput>();
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("Gemora Phase 3 setup completed.");
    }
}
