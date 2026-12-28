using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class GemoraPhase2PlayModeSetup
{
    static GemoraPhase2PlayModeSetup()
    {
        EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
    }

    private static void OnPlayModeStateChanged(PlayModeStateChange state)
    {
        if (state != PlayModeStateChange.ExitingEditMode)
        {
            return;
        }

        BoardManager boardManager = Object.FindAnyObjectByType<BoardManager>();
        if (boardManager == null)
        {
            return;
        }

        SerializedObject serializedBoard = new SerializedObject(boardManager);
        SerializedProperty effectPrefabProperty = serializedBoard.FindProperty("gemPopEffectPrefab");
        if (effectPrefabProperty == null || effectPrefabProperty.objectReferenceValue != null)
        {
            return;
        }

        GemoraPhase2Setup.SetupSceneAndPrefabs();
    }
}
