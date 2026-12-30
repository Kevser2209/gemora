using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

public class SettingsPanelTests
{
    private readonly List<Object> ownedObjects = new List<Object>();
    private bool hadMusicVolume;
    private bool hadSfxVolume;
    private bool hadMusicMuted;
    private bool hadSfxMuted;
    private bool hadLanguage;
    private float originalMusicVolume;
    private float originalSfxVolume;
    private int originalMusicMuted;
    private int originalSfxMuted;
    private int originalLanguage;
    private string originalProgress;

    [SetUp]
    public void SetUp()
    {
        hadMusicVolume = GamePrefs.Current.HasKey(AudioSettings.MusicVolumeKey);
        hadSfxVolume = GamePrefs.Current.HasKey(AudioSettings.SfxVolumeKey);
        hadMusicMuted = GamePrefs.Current.HasKey(AudioSettings.MusicMutedKey);
        hadSfxMuted = GamePrefs.Current.HasKey(AudioSettings.SfxMutedKey);
        hadLanguage = GamePrefs.Current.HasKey(GameLocalization.LanguageKey);
        originalMusicVolume = GamePrefs.Current.GetFloat(AudioSettings.MusicVolumeKey, AudioLayout.DefaultMusicVolume);
        originalSfxVolume = GamePrefs.Current.GetFloat(AudioSettings.SfxVolumeKey, AudioLayout.DefaultSfxVolume);
        originalMusicMuted = GamePrefs.Current.GetInt(AudioSettings.MusicMutedKey, 0);
        originalSfxMuted = GamePrefs.Current.GetInt(AudioSettings.SfxMutedKey, 0);
        originalLanguage = GamePrefs.Current.GetInt(GameLocalization.LanguageKey, (int)GameLanguage.Turkish);
        originalProgress = GamePrefs.Current.GetString(PlayerPrefsProgressStore.DefaultKey, string.Empty);
        ClearAudioPrefs();
        GamePrefs.Current.DeleteKey(GameLocalization.LanguageKey);
        GamePrefs.Current.Save();
        GameLocalization.ResetForTests();
        GameLocalization.SetLanguage(GameLanguage.Turkish);
        GameSession.ResetForTests();
        MenuSettingsHook.ResetForTests();
        DestroyAudioManagers();
    }

    [TearDown]
    public void TearDown()
    {
        DestroyAudioManagers();
        for (int i = ownedObjects.Count - 1; i >= 0; i--)
        {
            if (ownedObjects[i] != null)
            {
                Object.DestroyImmediate(ownedObjects[i]);
            }
        }

        ownedObjects.Clear();
        DestroyNamed(MenuLayout.MainMenuCanvasName);
        DestroyNamed(MenuLayout.LevelMapCanvasName);
        DestroyNamed(MenuLayout.EventSystemName);
        DestroyNamed(HudLayout.CanvasName);
        DestroyNamed(HudLayout.HudRootName);
        DestroyNamed(SettingsLayout.PanelName);
        DestroyNamed("MainMenuController");
        DestroyNamed("LevelMapController");
        DestroyNamed("MenuCamera");
        DestroyNamed(AudioLayout.ManagerObjectName);
        RestoreFloatPref(AudioSettings.MusicVolumeKey, hadMusicVolume, originalMusicVolume);
        RestoreFloatPref(AudioSettings.SfxVolumeKey, hadSfxVolume, originalSfxVolume);
        RestoreIntPref(AudioSettings.MusicMutedKey, hadMusicMuted, originalMusicMuted);
        RestoreIntPref(AudioSettings.SfxMutedKey, hadSfxMuted, originalSfxMuted);
        RestoreIntPref(GameLocalization.LanguageKey, hadLanguage, originalLanguage);
        RestoreProgress(originalProgress);
        GameLocalization.LoadSavedLanguage();
        GameSession.ResetForTests();
        MenuSettingsHook.ResetForTests();
        GamePrefs.Current.Save();
    }

    [Test]
    public void MusicVolume_PersistsIndependently()
    {
        SettingsPanelController panel = CreatePanel();
        panel.SetMusicSlider(0.27f);
        Assert.AreEqual(0.27f, AudioManager.Ensure().MusicVolume, 0.0001f);
        Assert.AreEqual(0.27f, GamePrefs.Current.GetFloat(AudioSettings.MusicVolumeKey), 0.0001f);

        AudioSettings loaded = new AudioSettings();
        loaded.Load();
        Assert.AreEqual(0.27f, loaded.MusicVolume, 0.0001f);
        Assert.AreEqual(AudioLayout.DefaultSfxVolume, loaded.SfxVolume, 0.0001f);
    }

    [Test]
    public void SfxVolume_PersistsIndependently()
    {
        SettingsPanelController panel = CreatePanel();
        panel.SetSfxSlider(0.63f);
        Assert.AreEqual(0.63f, AudioManager.Ensure().SfxVolume, 0.0001f);
        Assert.AreEqual(0.63f, GamePrefs.Current.GetFloat(AudioSettings.SfxVolumeKey), 0.0001f);

        AudioSettings loaded = new AudioSettings();
        loaded.Load();
        Assert.AreEqual(0.63f, loaded.SfxVolume, 0.0001f);
        Assert.AreEqual(AudioLayout.DefaultMusicVolume, loaded.MusicVolume, 0.0001f);
    }

    [Test]
    public void MuteStates_AreIndependent()
    {
        AudioManager manager = AudioManager.Ensure();
        SettingsPanelController panel = CreatePanel();
        panel.InvokeMusicMute();
        Assert.IsTrue(manager.MusicMuted);
        Assert.IsFalse(manager.SfxMuted);
        Assert.AreEqual(1, GamePrefs.Current.GetInt(AudioSettings.MusicMutedKey));
        Assert.AreEqual(0, GamePrefs.Current.GetInt(AudioSettings.SfxMutedKey));

        panel.InvokeSfxMute();
        Assert.IsTrue(manager.MusicMuted);
        Assert.IsTrue(manager.SfxMuted);
        Assert.AreEqual(1, GamePrefs.Current.GetInt(AudioSettings.SfxMutedKey));
    }

    [Test]
    public void Unmute_RestoresPreviousVolumeWithoutRestartingMusic()
    {
        AudioManager manager = AudioManager.Ensure();
        BindTestLibrary(manager);
        manager.SetMusicVolume(0.55f);
        manager.SetSfxVolume(0.31f);
        manager.PlayMusic();
        int starts = manager.MusicStartCount;

        SettingsPanelController panel = CreatePanel();
        panel.InvokeMusicMute();
        panel.InvokeSfxMute();
        Assert.AreEqual(0f, manager.Settings.EffectiveMusicVolume);
        Assert.AreEqual(0f, manager.Settings.EffectiveSfxVolume);
        Assert.AreEqual(0.55f, manager.MusicVolume, 0.0001f);
        Assert.AreEqual(0.31f, manager.SfxVolume, 0.0001f);

        panel.InvokeMusicMute();
        panel.InvokeSfxMute();
        Assert.IsFalse(manager.MusicMuted);
        Assert.IsFalse(manager.SfxMuted);
        Assert.AreEqual(0.55f, manager.Settings.EffectiveMusicVolume, 0.0001f);
        Assert.AreEqual(0.31f, manager.Settings.EffectiveSfxVolume, 0.0001f);
        Assert.AreEqual(starts, manager.MusicStartCount);
    }

    [Test]
    public void Language_PersistsSelection()
    {
        SettingsPanelController panel = CreatePanel();
        panel.InvokeEnglish();
        Assert.AreEqual(GameLanguage.English, GameLocalization.CurrentLanguage);
        Assert.AreEqual((int)GameLanguage.English, GamePrefs.Current.GetInt(GameLocalization.LanguageKey));

        GameLocalization.ResetForTests();
        GameLocalization.LoadSavedLanguage();
        Assert.AreEqual(GameLanguage.English, GameLocalization.CurrentLanguage);

        panel.InvokeTurkish();
        Assert.AreEqual(GameLanguage.Turkish, GameLocalization.CurrentLanguage);
        Assert.AreEqual((int)GameLanguage.Turkish, GamePrefs.Current.GetInt(GameLocalization.LanguageKey));
    }

    [Test]
    public void LanguageChange_RefreshesMenuMapHudAndResultsImmediately()
    {
        MainMenuController menu = CreateMenu();
        LevelMapController map = CreateMap();
        SettingsPanelController panel = CreatePanel();
        panel.Open();
        ResultScreenView result = CreateResultScreen();
        result.ShowVictory(2, 900, 900, true, false);
        GameplayHud hud = HudFactory.Ensure();
        hud.Refresh();

        Assert.AreEqual("OYNA", menu.DisplayedPlayLabel);
        Assert.AreEqual("KRALLIK YOLCULUĞU", map.DisplayedTitle);
        Assert.AreEqual("AYARLAR", panel.DisplayedTitle);
        Assert.AreEqual("TAMAM", panel.DisplayedDoneLabel);
        Assert.AreEqual("Bölüm Tamamlandı!", result.DisplayedTitle);
        Assert.AreEqual("Kalan Hamle", FindHudLabel("MovesLabel"));

        panel.InvokeEnglish();
        Assert.AreEqual("PLAY", menu.DisplayedPlayLabel);
        Assert.AreEqual("LEVELS", menu.DisplayedLevelsLabel);
        Assert.AreEqual("KINGDOM JOURNEY", map.DisplayedTitle);
        Assert.AreEqual("SETTINGS", panel.DisplayedTitle);
        Assert.AreEqual("Music", panel.DisplayedMusicLabel);
        Assert.AreEqual("Sound Effects", panel.DisplayedSfxLabel);
        Assert.AreEqual("Language", panel.DisplayedLanguageLabel);
        Assert.AreEqual("DONE", panel.DisplayedDoneLabel);
        Assert.AreEqual("Level Complete!", result.DisplayedTitle);
        Assert.AreEqual("Restart", result.DisplayedRestartLabel);
        Assert.AreEqual("Moves", FindHudLabel("MovesLabel"));

        panel.InvokeTurkish();
        Assert.AreEqual("OYNA", menu.DisplayedPlayLabel);
        Assert.AreEqual("KRALLIK YOLCULUĞU", map.DisplayedTitle);
        Assert.AreEqual("AYARLAR", panel.DisplayedTitle);
        Assert.AreEqual("Bölüm Tamamlandı!", result.DisplayedTitle);
        Assert.AreEqual("Kalan Hamle", FindHudLabel("MovesLabel"));
    }

    [Test]
    public void SettingsPanel_OpensAndClosesRepeatedly()
    {
        MainMenuController menu = CreateMenu();
        SettingsPanelController panel = CreatePanel();
        Assert.IsFalse(panel.IsOpen);

        menu.InvokeSettings();
        Assert.IsTrue(panel.IsOpen);
        Assert.AreEqual("AYARLAR", panel.DisplayedTitle);
        Assert.AreEqual(GameLocalization.Format(LocKeys.Version, Application.version), panel.DisplayedVersion);

        panel.InvokeClose();
        Assert.IsFalse(panel.IsOpen);

        menu.InvokeSettings();
        Assert.IsTrue(panel.IsOpen);
        panel.InvokeDone();
        Assert.IsFalse(panel.IsOpen);

        panel.Open();
        panel.Close();
        Assert.IsFalse(panel.IsOpen);
        Assert.AreEqual(1, SettingsPanelController.CountControllers());
    }

    [Test]
    public void SettingsPanel_BlocksUnderlyingInputWhileOpen()
    {
        MainMenuController menu = CreateMenu();
        SettingsPanelController panel = CreatePanel();
        panel.Open();

        Assert.IsTrue(panel.IsOpen);
        Assert.IsTrue(panel.BlocksInput);
        Transform dim = panel.transform.Find(SettingsLayout.DimName);
        Assert.IsNotNull(dim);
        Image dimImage = dim.GetComponent<Image>();
        Assert.IsNotNull(dimImage);
        Assert.IsTrue(dimImage.raycastTarget);
        CanvasGroup group = panel.GetComponent<CanvasGroup>();
        Assert.IsNotNull(group);
        Assert.IsTrue(group.blocksRaycasts);
        Assert.Greater(panel.transform.GetSiblingIndex(), 0);

        panel.Close();
        Assert.IsFalse(panel.BlocksInput);
        Assert.IsFalse(panel.gameObject.activeSelf);
        Assert.IsTrue(menu.HasSettingsHook);
    }

    [Test]
    public void SettingsPanel_PreventsDuplicatePanelsAndSubscriptions()
    {
        MainMenuController menu = CreateMenu();
        SettingsPanelController first = SettingsPanelController.Ensure();
        SettingsPanelController second = SettingsPanelController.Ensure();
        menu.Rebuild();
        menu.Rebuild();

        Assert.AreSame(first, second);
        Assert.AreEqual(1, SettingsPanelController.CountControllers());
        Assert.AreEqual(1, MenuUiFactory.CountNamed(SettingsLayout.PanelName));
        Assert.AreEqual(1, first.BoundHookCount);

        int before = MenuSettingsHook.RequestCount;
        menu.InvokeSettings();
        Assert.AreEqual(before + 1, MenuSettingsHook.RequestCount);
        Assert.AreEqual(1, MenuUiFactory.CountNamed(SettingsLayout.PanelName));
        Assert.IsTrue(first.IsOpen);
    }

    [Test]
    public void SettingsChanges_DoNotAlterPlayerProgress()
    {
        GamePrefs.Current.SetString(PlayerPrefsProgressStore.DefaultKey, "{\"highestUnlockedLevelId\":4}");
        GamePrefs.Current.Save();
        string before = GamePrefs.Current.GetString(PlayerPrefsProgressStore.DefaultKey, string.Empty);

        SettingsPanelController panel = CreatePanel();
        panel.SetMusicSlider(0.18f);
        panel.SetSfxSlider(0.91f);
        panel.InvokeMusicMute();
        panel.InvokeSfxMute();
        panel.InvokeEnglish();
        panel.Open();
        panel.InvokeDone();

        Assert.AreEqual(before, GamePrefs.Current.GetString(PlayerPrefsProgressStore.DefaultKey, string.Empty));
        Assert.AreEqual(0.18f, GamePrefs.Current.GetFloat(AudioSettings.MusicVolumeKey), 0.0001f);
        Assert.AreEqual(GameLanguage.English, GameLocalization.CurrentLanguage);
    }

    [Test]
    public void SettingsPanel_InactiveSavedPanelOpensFromSettingsButton()
    {
        MainMenuController menu = CreateMenu();
        SettingsPanelController panel = CreatePanel();
        panel.gameObject.SetActive(false);

        Assert.IsFalse(panel.gameObject.activeSelf);
        Assert.IsFalse(panel.IsOpen);

        menu.InvokeSettings();

        Assert.IsTrue(panel.gameObject.activeSelf);
        Assert.IsTrue(panel.IsOpen);
        Assert.AreEqual("AYARLAR", panel.DisplayedTitle);
        Assert.AreEqual(1, SettingsPanelController.CountControllers());
        Assert.AreEqual(1, MenuUiFactory.CountNamed(SettingsLayout.PanelName));
    }

    [Test]
    public void SettingsPanel_CloseKeepsSettingsButtonAbleToReopen()
    {
        MainMenuController menu = CreateMenu();
        SettingsPanelController panel = CreatePanel();

        menu.InvokeSettings();
        Assert.IsTrue(panel.IsOpen);

        panel.InvokeClose();
        Assert.IsFalse(panel.IsOpen);
        Assert.IsFalse(panel.gameObject.activeSelf);
        Assert.AreEqual(1, panel.BoundHookCount);

        menu.InvokeSettings();
        Assert.IsTrue(panel.IsOpen);
        Assert.AreEqual(1, SettingsPanelController.CountControllers());
    }

    [Test]
    public void SettingsPanel_DestroyedControllerDoesNotBlockLivePanel()
    {
        MainMenuController menu = CreateMenu();
        SettingsPanelController stale = CreatePanel();
        stale.gameObject.SetActive(false);
        Object.DestroyImmediate(stale.gameObject);

        SettingsPanelController live = SettingsPanelController.Ensure();
        ownedObjects.Add(live.gameObject);

        Assert.AreEqual(1, SettingsPanelController.CountControllers());
        Assert.AreEqual(1, live.BoundHookCount);

        menu.InvokeSettings();

        Assert.IsTrue(live.IsOpen);
        Assert.AreEqual("AYARLAR", live.DisplayedTitle);
        Assert.AreEqual(1, MenuUiFactory.CountNamed(SettingsLayout.PanelName));
    }

    [Test]
    public void SettingsArtwork_OriginalPreservedAndUiCopyHasTransparentCorners()
    {
        Assert.IsTrue(File.Exists(SettingsPanelArt.SourcePath), SettingsPanelArt.SourcePath);
        Assert.IsTrue(File.Exists(SettingsPanelArt.UiPath), SettingsPanelArt.UiPath);
        Assert.AreEqual("686fc820607bdbb77cb8daf863bcd29a19dd3531ed777dd45ddf31b780eaa572", Sha256(SettingsPanelArt.SourcePath));
        AssertPng(SettingsPanelArt.SourcePath, 1024, 1536, false);
        AssertPng(SettingsPanelArt.UiPath, 1024, 1536, true);

        Vector2 fitted = SettingsPanelArt.FitPanelSize(new Vector2(1080f, 1920f));
        Assert.AreEqual(SettingsPanelArt.ArtworkAspect, fitted.x / fitted.y, 0.0001f);
        Vector2 tall = SettingsPanelArt.FitPanelSize(new Vector2(1080f, 2340f));
        Assert.AreEqual(SettingsPanelArt.ArtworkAspect, tall.x / tall.y, 0.0001f);
    }

    [Test]
    public void SettingsPanel_UsesOrnateArtworkAndPreservesAspect()
    {
        SettingsPanelController panel = CreatePanel();
        panel.Open();

        Assert.IsTrue(panel.HasArtwork);
        Assert.IsTrue(panel.PreservesArtworkAspect);
        Image card = panel.transform.Find("SafeArea/" + SettingsLayout.CardName)?.GetComponent<Image>();
        if (card == null)
        {
            Transform safeArea = panel.transform.Find(MenuLayout.SafeAreaName);
            Assert.IsNotNull(safeArea);
            card = safeArea.Find(SettingsLayout.CardName)?.GetComponent<Image>();
        }

        Assert.IsNotNull(card);
        Assert.IsNotNull(card.sprite);
        Assert.IsTrue(card.preserveAspect);
        Assert.AreEqual(SettingsPanelArt.ArtworkAspect, card.rectTransform.sizeDelta.x / card.rectTransform.sizeDelta.y, 0.001f);
        Assert.AreEqual(1, MenuUiFactory.CountNamed("MusicPercent"));
        Assert.AreEqual(1, MenuUiFactory.CountNamed("SfxPercent"));
        Assert.AreEqual(1, MenuUiFactory.CountNamed("MusicMuteButton"));
        Assert.AreEqual(1, MenuUiFactory.CountNamed("SfxMuteButton"));
    }

    [Test]
    public void SettingsPanel_LayoutAlignsTitleCloseDoneAndVersion()
    {
        SettingsPanelController panel = CreatePanel();
        panel.Open();

        RectTransform card = FindCard(panel);
        RectTransform title = card.Find("SettingsTitle") as RectTransform;
        RectTransform close = card.Find("SettingsCloseButton") as RectTransform;
        RectTransform done = card.Find("SettingsDoneButton") as RectTransform;
        RectTransform version = card.Find("SettingsVersion") as RectTransform;
        RectTransform music = card.Find("MusicRow") as RectTransform;
        RectTransform sfx = card.Find("SfxRow") as RectTransform;
        RectTransform language = card.Find("LanguageLabel") as RectTransform;

        Assert.IsNotNull(title);
        Assert.IsNotNull(close);
        Assert.IsNotNull(done);
        Assert.IsNotNull(version);
        Assert.AreEqual(SettingsLayout.TitleAnchor.x, title.anchorMin.x, 0.001f);
        Assert.AreEqual(SettingsLayout.TitleAnchor.y, title.anchorMin.y, 0.001f);
        Assert.AreEqual(SettingsLayout.CloseAnchor.x, close.anchorMin.x, 0.001f);
        Assert.AreEqual(SettingsLayout.CloseAnchor.y, close.anchorMin.y, 0.001f);
        Assert.AreEqual(SettingsLayout.DoneAnchor.y, done.anchorMin.y, 0.001f);
        Assert.AreEqual(SettingsLayout.VersionAnchorY, version.anchorMin.y, 0.001f);
        Assert.Greater(title.anchorMin.y, music.anchorMin.y);
        Assert.Greater(music.anchorMin.y, sfx.anchorMin.y);
        Assert.Greater(sfx.anchorMin.y, language.anchorMin.y);
        Assert.Greater(language.anchorMin.y, done.anchorMin.y);
        Assert.Greater(done.anchorMin.y, version.anchorMin.y);
        Assert.Greater(close.anchorMin.x, 0.80f);
    }

    [Test]
    public void SettingsPanel_ShowsIndependentVolumePercentages()
    {
        SettingsPanelController panel = CreatePanel();
        panel.Open();
        panel.SetMusicSlider(0.42f);
        panel.SetSfxSlider(0.72f);
        Assert.AreEqual("42%", panel.DisplayedMusicPercent);
        Assert.AreEqual("72%", panel.DisplayedSfxPercent);

        panel.SetMusicSlider(0.27f);
        Assert.AreEqual("27%", panel.DisplayedMusicPercent);
        Assert.AreEqual("72%", panel.DisplayedSfxPercent);

        panel.SetSfxSlider(0.63f);
        Assert.AreEqual("27%", panel.DisplayedMusicPercent);
        Assert.AreEqual("63%", panel.DisplayedSfxPercent);
        Assert.AreEqual(0.27f, AudioManager.Ensure().MusicVolume, 0.0001f);
        Assert.AreEqual(0.63f, AudioManager.Ensure().SfxVolume, 0.0001f);
    }

    [Test]
    public void SettingsSetup_IsIdempotent()
    {
        MainMenuController menu = CreateMenu();
        SettingsPanelController panel = CreatePanel();
        panel.Rebuild();
        panel.Rebuild();
        menu.Rebuild();
        SettingsPanelController.Ensure();
        SettingsPanelController.Ensure();

        Assert.AreEqual(1, SettingsPanelController.CountControllers());
        Assert.AreEqual(1, MenuUiFactory.CountNamed(SettingsLayout.PanelName));
        Assert.AreEqual(1, MenuUiFactory.CountNamed("SettingsDoneButton"));
        Assert.AreEqual(1, MenuUiFactory.CountNamed("MusicSlider"));
        Assert.AreEqual(1, MenuUiFactory.CountNamed("SfxSlider"));
        Assert.AreEqual(1, MainMenuController.CountControllers());
        Assert.IsFalse(panel.IsOpen);
        Assert.AreEqual(AudioLayout.DefaultMusicVolume, new AudioSettings().MusicVolume);
        Assert.AreEqual(AudioLayout.DefaultSfxVolume, new AudioSettings().SfxVolume);
    }

    private static RectTransform FindCard(SettingsPanelController panel)
    {
        Transform safeArea = panel.transform.Find(MenuLayout.SafeAreaName);
        Assert.IsNotNull(safeArea);
        RectTransform card = safeArea.Find(SettingsLayout.CardName) as RectTransform;
        Assert.IsNotNull(card);
        return card;
    }

    private void AssertPng(string path, int width, int height, bool expectTransparentCorners)
    {
        Assert.IsTrue(File.Exists(path), path);
        byte[] bytes = File.ReadAllBytes(path);
        Texture2D texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        ownedObjects.Add(texture);
        Assert.IsTrue(texture.LoadImage(bytes), path);
        Assert.AreEqual(width, texture.width, path);
        Assert.AreEqual(height, texture.height, path);

        Color32[] pixels = texture.GetPixels32();
        int transparent = 0;
        for (int i = 0; i < pixels.Length; i++)
        {
            if (pixels[i].a == 0)
            {
                transparent++;
            }
        }

        if (expectTransparentCorners)
        {
            Assert.AreEqual(0, texture.GetPixel(0, 0).a, path);
            Assert.AreEqual(0, texture.GetPixel(texture.width - 1, 0).a, path);
            Assert.AreEqual(0, texture.GetPixel(0, texture.height - 1).a, path);
            Assert.AreEqual(0, texture.GetPixel(texture.width - 1, texture.height - 1).a, path);
            Assert.Greater(transparent, pixels.Length / 10, path);
        }
        else
        {
            Assert.Greater(transparent, 0, path);
        }
    }

    private static string Sha256(string path)
    {
        using (SHA256 sha = SHA256.Create())
        using (FileStream stream = File.OpenRead(path))
        {
            byte[] hash = sha.ComputeHash(stream);
            return System.BitConverter.ToString(hash).Replace("-", string.Empty).ToLowerInvariant();
        }
    }

    private void BindTestLibrary(AudioManager manager)
    {
        AudioLibrary library = ScriptableObject.CreateInstance<AudioLibrary>();
        ownedObjects.Add(library);
        AudioClip music = AudioClip.Create("SettingsTestMusic", 44100, 1, 44100, false);
        ownedObjects.Add(music);
        AudioClip[] clips = new AudioClip[13];
        for (int i = 0; i < clips.Length; i++)
        {
            clips[i] = AudioClip.Create("SettingsTestSfx" + i, 22050, 1, 22050, false);
            ownedObjects.Add(clips[i]);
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
        manager.BindLibrary(library);
    }

    private SettingsPanelController CreatePanel()
    {
        MainMenuController menu = Object.FindAnyObjectByType<MainMenuController>();
        if (menu == null)
        {
            CreateMenu();
        }

        SettingsPanelController panel = SettingsPanelController.Ensure();
        ownedObjects.Add(panel.gameObject);
        return panel;
    }

    private MainMenuController CreateMenu()
    {
        GameObject host = new GameObject("MainMenuController");
        ownedObjects.Add(host);
        MainMenuController menu = host.AddComponent<MainMenuController>();
        menu.Rebuild();
        return menu;
    }

    private LevelMapController CreateMap()
    {
        GameObject host = new GameObject("LevelMapController");
        ownedObjects.Add(host);
        LevelMapController map = host.AddComponent<LevelMapController>();
        map.Rebuild();
        return map;
    }

    private static string FindHudLabel(string objectName)
    {
        GameObject[] objects = Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include);
        for (int i = 0; i < objects.Length; i++)
        {
            if (objects[i] != null && objects[i].name == objectName)
            {
                TMPro.TextMeshProUGUI text = objects[i].GetComponent<TMPro.TextMeshProUGUI>();
                if (text != null)
                {
                    return text.text;
                }
            }
        }

        return string.Empty;
    }

    private ResultScreenView CreateResultScreen()
    {
        GameObject host = new GameObject("ResultScreenView", typeof(RectTransform));
        ownedObjects.Add(host);
        ResultScreenView view = host.AddComponent<ResultScreenView>();
        view.EnsureBuilt(null, null, null, null, null);
        return view;
    }

    private static void ClearAudioPrefs()
    {
        GamePrefs.Current.DeleteKey(AudioSettings.MusicVolumeKey);
        GamePrefs.Current.DeleteKey(AudioSettings.SfxVolumeKey);
        GamePrefs.Current.DeleteKey(AudioSettings.MusicMutedKey);
        GamePrefs.Current.DeleteKey(AudioSettings.SfxMutedKey);
        GamePrefs.Current.Save();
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

    private static void RestoreFloatPref(string key, bool hadKey, float value)
    {
        if (hadKey)
        {
            GamePrefs.Current.SetFloat(key, value);
        }
        else
        {
            GamePrefs.Current.DeleteKey(key);
        }
    }

    private static void RestoreIntPref(string key, bool hadKey, int value)
    {
        if (hadKey)
        {
            GamePrefs.Current.SetInt(key, value);
        }
        else
        {
            GamePrefs.Current.DeleteKey(key);
        }
    }

    private static void RestoreProgress(string original)
    {
        if (string.IsNullOrEmpty(original))
        {
            GamePrefs.Current.DeleteKey(PlayerPrefsProgressStore.DefaultKey);
        }
        else
        {
            GamePrefs.Current.SetString(PlayerPrefsProgressStore.DefaultKey, original);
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
