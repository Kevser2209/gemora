using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public interface IGamePrefs
{
    bool HasKey(string key);
    int GetInt(string key, int defaultValue = 0);
    float GetFloat(string key, float defaultValue = 0f);
    string GetString(string key, string defaultValue = "");
    void SetInt(string key, int value);
    void SetFloat(string key, float value);
    void SetString(string key, string value);
    void DeleteKey(string key);
    void Save();
}

public sealed class PlayerPrefsGamePrefs : IGamePrefs
{
    public bool HasKey(string key)
    {
        return PlayerPrefs.HasKey(key);
    }

    public int GetInt(string key, int defaultValue = 0)
    {
        return PlayerPrefs.GetInt(key, defaultValue);
    }

    public float GetFloat(string key, float defaultValue = 0f)
    {
        return PlayerPrefs.GetFloat(key, defaultValue);
    }

    public string GetString(string key, string defaultValue = "")
    {
        return PlayerPrefs.GetString(key, defaultValue);
    }

    public void SetInt(string key, int value)
    {
        PlayerPrefs.SetInt(key, value);
    }

    public void SetFloat(string key, float value)
    {
        PlayerPrefs.SetFloat(key, value);
    }

    public void SetString(string key, string value)
    {
        PlayerPrefs.SetString(key, value ?? string.Empty);
    }

    public void DeleteKey(string key)
    {
        PlayerPrefs.DeleteKey(key);
    }

    public void Save()
    {
        PlayerPrefs.Save();
    }
}

public sealed class MemoryGamePrefs : IGamePrefs
{
    private readonly Dictionary<string, int> ints = new Dictionary<string, int>();
    private readonly Dictionary<string, float> floats = new Dictionary<string, float>();
    private readonly Dictionary<string, string> strings = new Dictionary<string, string>();

    public bool HasKey(string key)
    {
        return ints.ContainsKey(key) || floats.ContainsKey(key) || strings.ContainsKey(key);
    }

    public int GetInt(string key, int defaultValue = 0)
    {
        return ints.TryGetValue(key, out int value) ? value : defaultValue;
    }

    public float GetFloat(string key, float defaultValue = 0f)
    {
        return floats.TryGetValue(key, out float value) ? value : defaultValue;
    }

    public string GetString(string key, string defaultValue = "")
    {
        return strings.TryGetValue(key, out string value) ? value : defaultValue;
    }

    public void SetInt(string key, int value)
    {
        ints[key] = value;
        floats.Remove(key);
        strings.Remove(key);
    }

    public void SetFloat(string key, float value)
    {
        floats[key] = value;
        ints.Remove(key);
        strings.Remove(key);
    }

    public void SetString(string key, string value)
    {
        strings[key] = value ?? string.Empty;
        ints.Remove(key);
        floats.Remove(key);
    }

    public void DeleteKey(string key)
    {
        ints.Remove(key);
        floats.Remove(key);
        strings.Remove(key);
    }

    public void Save()
    {
    }
}

public static partial class GamePrefs
{
    [AutoStaticsCleanup]
    private static IGamePrefs current;

    public static IGamePrefs Current
    {
        get
        {
            if (current == null)
            {
                current = new PlayerPrefsGamePrefs();
            }

            return current;
        }
    }

    public static bool IsMemoryStore => current is MemoryGamePrefs;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetToPlayerPrefsOnLoad()
    {
        UsePlayerPrefs();
    }

    public static void Use(IGamePrefs prefs)
    {
        current = prefs ?? new PlayerPrefsGamePrefs();
    }

    public static void UsePlayerPrefs()
    {
        current = new PlayerPrefsGamePrefs();
    }

    public static void UseMemoryStore()
    {
        current = new MemoryGamePrefs();
    }
}
