using System;
using UnityEngine;

public interface IProgressStore
{
    string Load();
    void Save(string payload);
}

public sealed class MemoryProgressStore : IProgressStore
{
    private string payload = string.Empty;

    public string Load()
    {
        return payload;
    }

    public void Save(string value)
    {
        payload = value ?? string.Empty;
    }
}

public sealed class PlayerPrefsProgressStore : IProgressStore
{
    public const string DefaultKey = "Gemora.Progress";

    private readonly string key;

    public PlayerPrefsProgressStore(string key = DefaultKey)
    {
        this.key = string.IsNullOrWhiteSpace(key) ? DefaultKey : key;
    }

    public string Load()
    {
        return GamePrefs.Current.GetString(key, string.Empty);
    }

    public void Save(string payload)
    {
        GamePrefs.Current.SetString(key, payload ?? string.Empty);
        GamePrefs.Current.Save();
    }
}

public sealed class ProgressSaveService
{
    private readonly IProgressStore store;

    public ProgressData Data { get; private set; }

    public ProgressSaveService(IProgressStore store)
    {
        this.store = store ?? throw new ArgumentNullException(nameof(store));
        Data = LoadOrCreate();
    }

    public ProgressData LoadOrCreate()
    {
        Data = Parse(store.Load());
        return Data;
    }

    public void Save()
    {
        if (Data == null)
        {
            Data = ProgressData.CreateDefault();
        }

        Data.version = ProgressData.CurrentVersion;
        store.Save(JsonUtility.ToJson(Data));
    }

    public void RecordWin(int levelId, int score, int stars, int nextLevelId)
    {
        if (Data == null)
        {
            Data = ProgressData.CreateDefault();
        }

        Data.RecordWin(levelId, score, stars, nextLevelId);
        Save();
    }

    public static ProgressData Parse(string payload)
    {
        if (string.IsNullOrWhiteSpace(payload))
        {
            return ProgressData.CreateDefault();
        }

        try
        {
            ProgressData parsed = JsonUtility.FromJson<ProgressData>(payload);
            if (parsed == null || parsed.version <= 0 || parsed.version > ProgressData.CurrentVersion)
            {
                return ProgressData.CreateDefault();
            }

            if (parsed.highestUnlockedLevelId <= 0)
            {
                parsed.highestUnlockedLevelId = 1;
            }

            if (parsed.levels == null)
            {
                parsed.levels = Array.Empty<LevelProgressRecord>();
            }

            parsed.version = ProgressData.CurrentVersion;
            return parsed;
        }
        catch (Exception)
        {
            return ProgressData.CreateDefault();
        }
    }
}
