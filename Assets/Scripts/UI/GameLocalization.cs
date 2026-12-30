using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public enum GameLanguage
{
    Turkish = 0,
    English = 1
}

public static partial class GameLocalization
{
    public const string LanguageKey = "Gemora.Language";

    [AutoStaticsCleanup]
    public static GameLanguage CurrentLanguage { get; private set; } = GameLanguage.Turkish;

    [AutoStaticsCleanup]
    public static event Action LanguageChanged;

    [NoAutoStaticsCleanup]
    private static readonly Dictionary<string, string> Turkish = new Dictionary<string, string>
    {
        { LocKeys.Title, "Gemora" },
        { LocKeys.Level, "Bölüm" },
        { LocKeys.Moves, "Kalan Hamle" },
        { LocKeys.Score, "Skor" },
        { LocKeys.BestScore, "En Yüksek Skor" },
        { LocKeys.Objectives, "Hedefler" },
        { LocKeys.ClearIce, "Buzları Kır" },
        { LocKeys.Combo, "Kombo" },
        { LocKeys.LevelComplete, "Bölüm Tamamlandı" },
        { LocKeys.LevelCompleteBanner, "Bölüm Tamamlandı!" },
        { LocKeys.LevelFailed, "Bölüm Başarısız" },
        { LocKeys.NoMovesLeft, "Hamlen Kalmadı" },
        { LocKeys.Restart, "Tekrar Oyna" },
        { LocKeys.NextLevel, "Sonraki Bölüm" },
        { LocKeys.Settings, "Ayarlar" },
        { LocKeys.Continue, "Devam Et" },
        { LocKeys.MainMenu, "Ana Menü" },
        { LocKeys.Stars, "Yıldız" },
        { LocKeys.Play, "OYNA" },
        { LocKeys.Levels, "SEVİYELER" },
        { LocKeys.KingdomJourney, "KRALLIK YOLCULUĞU" },
        { LocKeys.StarsOutOf, "{0} / {1}" },
        { LocKeys.SettingsTitle, "AYARLAR" },
        { LocKeys.Music, "Müzik" },
        { LocKeys.SoundEffects, "Ses Efektleri" },
        { LocKeys.Language, "Oyun Dili" },
        { LocKeys.LanguageTurkish, "Türkçe" },
        { LocKeys.LanguageEnglish, "English" },
        { LocKeys.Done, "TAMAM" },
        { LocKeys.Close, "Kapat" },
        { LocKeys.Version, "Sürüm {0}" },
        { LocKeys.RestoreGameplay, "Normal Oyuna Dön" },
        { LocKeys.DevelopmentTest, "Geliştirme: Buz Testi" },
        { LocKeys.CollectColor, "{0} Topla" },
        { LocKeys.ReachScore, "Skor {0}" },
        { LocKeys.ActivateSpecial, "{0} Kullan" },
        { LocKeys.ColorRed, "Kırmızı" },
        { LocKeys.ColorBlue, "Mavi" },
        { LocKeys.ColorGreen, "Yeşil" },
        { LocKeys.ColorYellow, "Sarı" },
        { LocKeys.ColorPurple, "Mor" },
        { LocKeys.ColorOrange, "Turuncu" },
        { LocKeys.SpecialRocket, "Roket" },
        { LocKeys.SpecialBomb, "Bomba" },
        { LocKeys.SpecialOrb, "Küre" },
        { LocKeys.FeedbackGreat, "Harika!" },
        { LocKeys.FeedbackAmazing, "Muhteşem!" },
        { LocKeys.FeedbackIncredible, "İnanılmaz!" }
    };

    [NoAutoStaticsCleanup]
    private static readonly Dictionary<string, string> English = new Dictionary<string, string>
    {
        { LocKeys.Title, "Gemora" },
        { LocKeys.Level, "Level" },
        { LocKeys.Moves, "Moves" },
        { LocKeys.Score, "Score" },
        { LocKeys.BestScore, "Best Score" },
        { LocKeys.Objectives, "Objectives" },
        { LocKeys.ClearIce, "Clear Ice" },
        { LocKeys.Combo, "Combo" },
        { LocKeys.LevelComplete, "Level Complete" },
        { LocKeys.LevelCompleteBanner, "Level Complete!" },
        { LocKeys.LevelFailed, "Level Failed" },
        { LocKeys.NoMovesLeft, "No Moves Left" },
        { LocKeys.Restart, "Restart" },
        { LocKeys.NextLevel, "Next Level" },
        { LocKeys.Settings, "Settings" },
        { LocKeys.Continue, "Continue" },
        { LocKeys.MainMenu, "Main Menu" },
        { LocKeys.Stars, "Stars" },
        { LocKeys.Play, "PLAY" },
        { LocKeys.Levels, "LEVELS" },
        { LocKeys.KingdomJourney, "KINGDOM JOURNEY" },
        { LocKeys.StarsOutOf, "{0} / {1}" },
        { LocKeys.SettingsTitle, "SETTINGS" },
        { LocKeys.Music, "Music" },
        { LocKeys.SoundEffects, "Sound Effects" },
        { LocKeys.Language, "Language" },
        { LocKeys.LanguageTurkish, "Türkçe" },
        { LocKeys.LanguageEnglish, "English" },
        { LocKeys.Done, "DONE" },
        { LocKeys.Close, "Close" },
        { LocKeys.Version, "Version {0}" },
        { LocKeys.RestoreGameplay, "Restore Normal Gameplay" },
        { LocKeys.DevelopmentTest, "DEV: Frozen Tile Test" },
        { LocKeys.CollectColor, "Collect {0}" },
        { LocKeys.ReachScore, "Score {0}" },
        { LocKeys.ActivateSpecial, "Activate {0}" },
        { LocKeys.ColorRed, "Red" },
        { LocKeys.ColorBlue, "Blue" },
        { LocKeys.ColorGreen, "Green" },
        { LocKeys.ColorYellow, "Yellow" },
        { LocKeys.ColorPurple, "Purple" },
        { LocKeys.ColorOrange, "Orange" },
        { LocKeys.SpecialRocket, "Rocket" },
        { LocKeys.SpecialBomb, "Bomb" },
        { LocKeys.SpecialOrb, "Orb" },
        { LocKeys.FeedbackGreat, "Great!" },
        { LocKeys.FeedbackAmazing, "Amazing!" },
        { LocKeys.FeedbackIncredible, "Incredible!" }
    };

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        LanguageChanged = null;
        CurrentLanguage = GameLanguage.Turkish;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
    private static void LoadOnStartup()
    {
        LoadSavedLanguage();
    }

    public static void LoadSavedLanguage()
    {
        GameLanguage language = GameLanguage.Turkish;
        if (GamePrefs.Current.HasKey(LanguageKey))
        {
            int stored = GamePrefs.Current.GetInt(LanguageKey, (int)GameLanguage.Turkish);
            language = stored == (int)GameLanguage.English ? GameLanguage.English : GameLanguage.Turkish;
        }

        ApplyLanguage(language, false);
    }

    public static void SetLanguage(GameLanguage language)
    {
        ApplyLanguage(language, true);
    }

    public static void ResetForTests()
    {
        LanguageChanged = null;
        CurrentLanguage = GameLanguage.Turkish;
    }

    private static void ApplyLanguage(GameLanguage language, bool persist)
    {
        GameLanguage resolved = language == GameLanguage.English ? GameLanguage.English : GameLanguage.Turkish;
        bool changed = CurrentLanguage != resolved;
        CurrentLanguage = resolved;
        if (persist)
        {
            GamePrefs.Current.SetInt(LanguageKey, (int)resolved);
            GamePrefs.Current.Save();
        }

        if (changed)
        {
            LanguageChanged?.Invoke();
        }
    }

    public static string Get(string key)
    {
        Dictionary<string, string> table = CurrentLanguage == GameLanguage.English ? English : Turkish;
        if (table.TryGetValue(key, out string value))
        {
            return value;
        }

        return Turkish.TryGetValue(key, out string fallback) ? fallback : key;
    }

    public static string Format(string key, params object[] args)
    {
        return string.Format(Get(key), args);
    }

    public static string GetLevelDisplayName(int levelId, string fallbackName)
    {
        if (CurrentLanguage == GameLanguage.English)
        {
            return string.IsNullOrWhiteSpace(fallbackName) ? Get(LocKeys.Level) : fallbackName;
        }

        switch (levelId)
        {
            case 1: return "İlk Kıvılcım";
            case 2: return "Yakut Hasadı";
            case 3: return "İkiz Gelgit";
            case 4: return "Kale Parıltısı";
            case 5: return "Kraliyet Bahçesi";
            case 6: return "Taç Skoru";
            case 7: return "Roket Talimi";
            case 8: return "Bomba Çalışması";
            case 9: return "Küre Ayini";
            case 10: return "Taht Sınavı";
            case 9001: return "Buz Karosu Testi";
            default:
                return string.IsNullOrWhiteSpace(fallbackName) ? Get(LocKeys.Level) : fallbackName;
        }
    }

    public static string GetColorName(Gem.GemType color)
    {
        switch (color)
        {
            case Gem.GemType.Red: return Get(LocKeys.ColorRed);
            case Gem.GemType.Blue: return Get(LocKeys.ColorBlue);
            case Gem.GemType.Green: return Get(LocKeys.ColorGreen);
            case Gem.GemType.Yellow: return Get(LocKeys.ColorYellow);
            case Gem.GemType.Purple: return Get(LocKeys.ColorPurple);
            case Gem.GemType.Orange: return Get(LocKeys.ColorOrange);
            default: return color.ToString();
        }
    }

    public static string DescribeObjective(ObjectiveDefinition definition)
    {
        if (definition == null)
        {
            return string.Empty;
        }

        switch (definition.type)
        {
            case ObjectiveType.ReachScore:
                return Format(LocKeys.ReachScore, definition.target);
            case ObjectiveType.CollectColor:
                return Format(LocKeys.CollectColor, GetColorName(definition.color));
            case ObjectiveType.ActivateSpecialGem:
                return Format(LocKeys.ActivateSpecial, GetSpecialName(definition.specialKind));
            case ObjectiveType.ClearIce:
                return Get(LocKeys.ClearIce);
            default:
                return definition.type.ToString();
        }
    }

    public static bool ContainsTurkishCharacters(string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return false;
        }

        const string glyphs = "çÇğĞıİöÖşŞüÜ";
        for (int i = 0; i < value.Length; i++)
        {
            if (glyphs.IndexOf(value[i]) >= 0)
            {
                return true;
            }
        }

        return false;
    }

    private static string GetSpecialName(SpecialObjectiveKind kind)
    {
        switch (kind)
        {
            case SpecialObjectiveKind.Bomb: return Get(LocKeys.SpecialBomb);
            case SpecialObjectiveKind.RoyalOrb: return Get(LocKeys.SpecialOrb);
            default: return Get(LocKeys.SpecialRocket);
        }
    }
}
