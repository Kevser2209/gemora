using NUnit.Framework;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

[SetUpFixture]
[NoAutoStaticsCleanup]
public class GemoraTestIsolation
{
    [NoAutoStaticsCleanup]
    private static string productionProgress;
    [NoAutoStaticsCleanup]
    private static bool hadProgress;
    [NoAutoStaticsCleanup]
    private static bool hadLanguage;
    [NoAutoStaticsCleanup]
    private static int productionLanguage;
    [NoAutoStaticsCleanup]
    private static bool hadMusicVolume;
    [NoAutoStaticsCleanup]
    private static float productionMusicVolume;
    [NoAutoStaticsCleanup]
    private static bool hadSfxVolume;
    [NoAutoStaticsCleanup]
    private static float productionSfxVolume;
    [NoAutoStaticsCleanup]
    private static bool hadMusicMuted;
    [NoAutoStaticsCleanup]
    private static int productionMusicMuted;
    [NoAutoStaticsCleanup]
    private static bool hadSfxMuted;
    [NoAutoStaticsCleanup]
    private static int productionSfxMuted;

    [OneTimeSetUp]
    public void IsolateProductionPreferences()
    {
        hadProgress = PlayerPrefs.HasKey(PlayerPrefsProgressStore.DefaultKey);
        productionProgress = PlayerPrefs.GetString(PlayerPrefsProgressStore.DefaultKey, string.Empty);
        hadLanguage = PlayerPrefs.HasKey(GameLocalization.LanguageKey);
        productionLanguage = PlayerPrefs.GetInt(GameLocalization.LanguageKey, (int)GameLanguage.Turkish);
        hadMusicVolume = PlayerPrefs.HasKey(AudioSettings.MusicVolumeKey);
        productionMusicVolume = PlayerPrefs.GetFloat(AudioSettings.MusicVolumeKey, AudioLayout.DefaultMusicVolume);
        hadSfxVolume = PlayerPrefs.HasKey(AudioSettings.SfxVolumeKey);
        productionSfxVolume = PlayerPrefs.GetFloat(AudioSettings.SfxVolumeKey, AudioLayout.DefaultSfxVolume);
        hadMusicMuted = PlayerPrefs.HasKey(AudioSettings.MusicMutedKey);
        productionMusicMuted = PlayerPrefs.GetInt(AudioSettings.MusicMutedKey, 0);
        hadSfxMuted = PlayerPrefs.HasKey(AudioSettings.SfxMutedKey);
        productionSfxMuted = PlayerPrefs.GetInt(AudioSettings.SfxMutedKey, 0);

        GamePrefs.UseMemoryStore();
        GameLocalization.ResetForTests();
        GameLocalization.LoadSavedLanguage();
        GameSession.ResetForTests();
        MenuSettingsHook.ResetForTests();
    }

    [OneTimeTearDown]
    public void RestoreProductionPreferences()
    {
        AssertProductionPreferencesUnchanged();
        GamePrefs.UsePlayerPrefs();
        GameLocalization.LoadSavedLanguage();
        GameSession.ResetForTests();
        MenuSettingsHook.ResetForTests();
    }

    public static void AssertProductionPreferencesUnchanged()
    {
        Assert.AreEqual(hadProgress, PlayerPrefs.HasKey(PlayerPrefsProgressStore.DefaultKey));
        Assert.AreEqual(productionProgress, PlayerPrefs.GetString(PlayerPrefsProgressStore.DefaultKey, string.Empty));
        Assert.AreEqual(hadLanguage, PlayerPrefs.HasKey(GameLocalization.LanguageKey));
        if (hadLanguage)
        {
            Assert.AreEqual(productionLanguage, PlayerPrefs.GetInt(GameLocalization.LanguageKey));
        }

        Assert.AreEqual(hadMusicVolume, PlayerPrefs.HasKey(AudioSettings.MusicVolumeKey));
        if (hadMusicVolume)
        {
            Assert.AreEqual(productionMusicVolume, PlayerPrefs.GetFloat(AudioSettings.MusicVolumeKey), 0.0001f);
        }

        Assert.AreEqual(hadSfxVolume, PlayerPrefs.HasKey(AudioSettings.SfxVolumeKey));
        if (hadSfxVolume)
        {
            Assert.AreEqual(productionSfxVolume, PlayerPrefs.GetFloat(AudioSettings.SfxVolumeKey), 0.0001f);
        }

        Assert.AreEqual(hadMusicMuted, PlayerPrefs.HasKey(AudioSettings.MusicMutedKey));
        if (hadMusicMuted)
        {
            Assert.AreEqual(productionMusicMuted, PlayerPrefs.GetInt(AudioSettings.MusicMutedKey));
        }

        Assert.AreEqual(hadSfxMuted, PlayerPrefs.HasKey(AudioSettings.SfxMutedKey));
        if (hadSfxMuted)
        {
            Assert.AreEqual(productionSfxMuted, PlayerPrefs.GetInt(AudioSettings.SfxMutedKey));
        }
    }
}
