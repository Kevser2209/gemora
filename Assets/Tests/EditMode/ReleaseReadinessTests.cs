using System.IO;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

public class ReleaseReadinessTests
{
    [TearDown]
    public void TearDown()
    {
        DestroyAudioManagers();
        DestroyNamed(HudLayout.CanvasName);
        DestroyNamed(HudLayout.EventSystemName);
        DestroyNamed(HudLayout.HudRootName);
    }

    [Test]
    public void ProductionScenes_BindAudioLibraryWithoutAssetDatabaseFallback()
    {
        AssertSceneLibrary("Assets/Scenes/MainMenu.unity");
        AssertSceneLibrary("Assets/Scenes/LevelMap.unity");
        AssertSceneLibrary("Assets/Scenes/Gameplay.unity");

        string managerSource = File.ReadAllText("Assets/Scripts/Audio/AudioManager.cs");
        string catalogSource = File.ReadAllText("Assets/Scripts/Audio/AudioClipCatalog.cs");
        Assert.IsFalse(managerSource.Contains("AssetDatabase"));
        Assert.IsFalse(managerSource.Contains("LoadClip"));
        Assert.IsFalse(catalogSource.Contains("AssetDatabase"));
        Assert.IsFalse(catalogSource.Contains("LoadClip"));
    }

    [Test]
    public void AudioManager_AdoptsLibraryFromSceneDuplicateAndKeepsIt()
    {
        DestroyAudioManagers();

        GameObject keeperHost = new GameObject("KeeperAudio");
        keeperHost.AddComponent<AudioManager>();
        AudioManager keeper = AudioManager.Ensure();
        Assert.AreEqual("KeeperAudio", keeper.gameObject.name);
        AudioLibrary library = CreateLibrary();

        GameObject sceneHost = new GameObject("SceneAudio");
        sceneHost.SetActive(false);
        AudioManager sceneManager = sceneHost.AddComponent<AudioManager>();
        sceneManager.BindLibrary(library);
        sceneHost.SetActive(true);

        AudioManager ensured = AudioManager.Ensure();
        Assert.AreSame(keeper, ensured);
        Assert.AreSame(library, ensured.Library);
        Assert.IsTrue(ensured.HasAssignedLibrary);
        Assert.AreEqual(1, AudioManager.CountManagers());

        ensured.PlayMusic();
        int starts = ensured.MusicStartCount;
        Assert.GreaterOrEqual(starts, 1);
        ensured.PlayMusic();
        Assert.AreEqual(starts, ensured.MusicStartCount);
        Assert.IsTrue(ensured.PlaySfx(AudioSfxId.UiClick));

        Object.DestroyImmediate(keeperHost);
        Object.DestroyImmediate(library);
        DestroyAudioManagers();
    }

    [Test]
    public void GameplayHud_UsesSerializedHomeButtonSprite()
    {
        string scene = File.ReadAllText("Assets/Scenes/Gameplay.unity");
        Assert.IsTrue(scene.Contains("homeButtonSprite: {fileID: 21300000, guid: 4b8d48e36f6e64bc6ac6f0836ec2adce, type: 3}"));

        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(MenuArt.HomeUiPath);
        Assert.IsNotNull(sprite);

        GameplayHud hud = HudFactory.Ensure();
        hud.AssignHomeButtonSprite(sprite);
        hud.Rebuild();

        Transform home = hud.transform.Find("GameplayHomeButton");
        Assert.IsNotNull(home);
        Image image = home.GetComponent<Image>();
        Assert.IsNotNull(image);
        Assert.AreSame(sprite, image.sprite);
        Assert.IsTrue(image.preserveAspect);
        Assert.AreEqual(new Vector2(96f, 96f), home.GetComponent<RectTransform>().sizeDelta);
        Assert.AreEqual(new Vector2(78f, -78f), home.GetComponent<RectTransform>().anchoredPosition);
        Assert.IsTrue(hud.HomeButtonUsesSprite);

        Object.DestroyImmediate(hud.gameObject);
        DestroyNamed(HudLayout.CanvasName);
        DestroyNamed(HudLayout.EventSystemName);
    }

    [Test]
    public void TestStorage_DoesNotWriteProductionPlayerPrefs()
    {
        Assert.IsTrue(GamePrefs.IsMemoryStore);

        string progressBefore = PlayerPrefs.GetString(PlayerPrefsProgressStore.DefaultKey, string.Empty);
        bool hadProgress = PlayerPrefs.HasKey(PlayerPrefsProgressStore.DefaultKey);
        bool hadLanguage = PlayerPrefs.HasKey(GameLocalization.LanguageKey);
        int languageBefore = PlayerPrefs.GetInt(GameLocalization.LanguageKey, (int)GameLanguage.Turkish);
        bool hadMusic = PlayerPrefs.HasKey(AudioSettings.MusicVolumeKey);
        float musicBefore = PlayerPrefs.GetFloat(AudioSettings.MusicVolumeKey, AudioLayout.DefaultMusicVolume);

        GamePrefs.Current.SetString(
            PlayerPrefsProgressStore.DefaultKey,
            "{\"version\":1,\"highestUnlockedLevelId\":7,\"levels\":[]}");
        GamePrefs.Current.SetInt(GameLocalization.LanguageKey, (int)GameLanguage.English);
        GamePrefs.Current.SetFloat(AudioSettings.MusicVolumeKey, 0.11f);
        GamePrefs.Current.Save();

        Assert.AreEqual(hadProgress, PlayerPrefs.HasKey(PlayerPrefsProgressStore.DefaultKey));
        Assert.AreEqual(progressBefore, PlayerPrefs.GetString(PlayerPrefsProgressStore.DefaultKey, string.Empty));
        Assert.AreEqual(7, new ProgressSaveService(new PlayerPrefsProgressStore()).Data.highestUnlockedLevelId);

        GamePrefs.Current.DeleteKey(PlayerPrefsProgressStore.DefaultKey);
        GamePrefs.Current.Save();

        ProgressSaveService save = new ProgressSaveService(new PlayerPrefsProgressStore());
        save.RecordWin(1, 900, 2, 2);
        GameLocalization.SetLanguage(GameLanguage.English);
        AudioSettings settings = new AudioSettings();
        settings.SetMusicVolume(0.19f);

        Assert.AreEqual(hadProgress, PlayerPrefs.HasKey(PlayerPrefsProgressStore.DefaultKey));
        Assert.AreEqual(progressBefore, PlayerPrefs.GetString(PlayerPrefsProgressStore.DefaultKey, string.Empty));
        Assert.AreEqual(hadLanguage, PlayerPrefs.HasKey(GameLocalization.LanguageKey));
        Assert.AreEqual(languageBefore, PlayerPrefs.GetInt(GameLocalization.LanguageKey, (int)GameLanguage.Turkish));
        Assert.AreEqual(hadMusic, PlayerPrefs.HasKey(AudioSettings.MusicVolumeKey));
        Assert.AreEqual(musicBefore, PlayerPrefs.GetFloat(AudioSettings.MusicVolumeKey, AudioLayout.DefaultMusicVolume), 0.0001f);
        Assert.AreEqual(2, save.Data.highestUnlockedLevelId);
        GemoraTestIsolation.AssertProductionPreferencesUnchanged();
    }

    private static void AssertSceneLibrary(string scenePath)
    {
        string scene = File.ReadAllText(scenePath);
        Assert.IsTrue(scene.Contains("library: {fileID: 11400000, guid: b09ee5fa33905423ba09e229fdce072f, type: 2}"), scenePath);
        Assert.IsFalse(scene.Contains("Gemora.Runtime::AudioManager\n  library: {fileID: 0}"), scenePath);
    }

    private static AudioLibrary CreateLibrary()
    {
        AudioLibrary library = ScriptableObject.CreateInstance<AudioLibrary>();
        AudioClip music = AudioClip.Create("ReleaseMusic", 44100, 1, 44100, false);
        AudioClip[] clips = new AudioClip[13];
        for (int i = 0; i < clips.Length; i++)
        {
            clips[i] = AudioClip.Create("ReleaseSfx" + i, 22050, 1, 22050, false);
        }

        library.Assign(
            music,
            clips[0],
            clips[1],
            clips[2],
            clips[3],
            clips[4],
            clips[5],
            clips[6],
            clips[7],
            clips[8],
            clips[9],
            clips[10],
            clips[11],
            clips[12]);
        return library;
    }

    private static void DestroyAudioManagers()
    {
        AudioManager[] managers = Object.FindObjectsByType<AudioManager>(FindObjectsInactive.Include);
        for (int i = 0; i < managers.Length; i++)
        {
            if (managers[i] != null)
            {
                Object.DestroyImmediate(managers[i].gameObject);
            }
        }
    }

    private static void DestroyNamed(string objectName)
    {
        GameObject[] objects = Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include);
        for (int i = 0; i < objects.Length; i++)
        {
            if (objects[i] != null && objects[i].name == objectName)
            {
                Object.DestroyImmediate(objects[i]);
            }
        }
    }
}
