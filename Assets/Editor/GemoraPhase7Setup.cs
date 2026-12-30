using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class GemoraPhase7Setup
{
    [MenuItem("Gemora/Phase 7/Setup Settings Panel")]
    public static void SetupSettingsPanel()
    {
        if (Application.isPlaying)
        {
            Debug.LogWarning("Exit Play Mode before running Phase 7 setup.");
            return;
        }

        ImportSettingsArtwork();

        Scene scene = EditorSceneManager.OpenScene(MenuLayout.MainMenuScenePath, OpenSceneMode.Single);
        MenuUiFactory.EnsureCamera();
        MenuUiFactory.EnsureEventSystem();
        MenuUiFactory.EnsureAudio();
        RepairMissingScripts();

        MainMenuController menu = Object.FindAnyObjectByType<MainMenuController>();
        if (menu == null)
        {
            GameObject host = new GameObject("MainMenuController");
            menu = host.AddComponent<MainMenuController>();
        }

        menu.BuildIfNeeded();

        SettingsPanelController panel = SettingsPanelController.Ensure();
        panel.AssignArtwork(LoadSprite(MenuArt.MenuButtonUiPath));
        panel.AssignPanelArtwork(LoadSprite(SettingsPanelArt.UiPath));
        panel.Rebuild();
        RepairMissingScripts();
        CullDuplicatePanels(panel);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();

        int panels = SettingsPanelController.CountControllers();
        int named = MenuUiFactory.CountNamed(SettingsLayout.PanelName);
        int menus = MainMenuController.CountControllers();
        if (panels != 1 || named != 1 || menus != 1)
        {
            Debug.LogError($"Gemora Phase 7 setup found duplicates. Settings={panels}, Named={named}, MainMenu={menus}.");
            return;
        }

        Debug.Log("Gemora Phase 7 settings panel setup completed.");
    }

    private static void ImportSettingsArtwork()
    {
        string[] paths =
        {
            SettingsPanelArt.SourcePath,
            SettingsPanelArt.UiPath
        };

        for (int i = 0; i < paths.Length; i++)
        {
            if (!File.Exists(paths[i]))
            {
                Debug.LogError("Missing settings artwork: " + paths[i]);
                continue;
            }

            AssetDatabase.ImportAsset(paths[i], ImportAssetOptions.ForceUpdate);
            TextureImporter importer = AssetImporter.GetAtPath(paths[i]) as TextureImporter;
            if (importer != null)
            {
                SettingsSpriteImportProcessor.ApplySettingsSpriteSettings(importer);
                importer.SaveAndReimport();
            }
        }
    }

    private static void CullDuplicatePanels(SettingsPanelController keeper)
    {
        SettingsPanelController[] panels = Object.FindObjectsByType<SettingsPanelController>(FindObjectsInactive.Include);
        for (int i = 0; i < panels.Length; i++)
        {
            if (panels[i] != null && keeper != null && panels[i] != keeper)
            {
                Object.DestroyImmediate(panels[i].gameObject);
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

    private static Sprite LoadSprite(string path)
    {
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (sprite == null)
        {
            Debug.LogError("Missing settings sprite: " + path);
        }

        return sprite;
    }
}
