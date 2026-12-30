using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

public class AudioTests
{
    private readonly List<Object> ownedObjects = new List<Object>();
    private float originalMusicVolume;
    private float originalSfxVolume;
    private int originalMusicMuted;
    private int originalSfxMuted;
    private bool hadMusicVolume;
    private bool hadSfxVolume;
    private bool hadMusicMuted;
    private bool hadSfxMuted;
    private string originalProgress;

    [SetUp]
    public void SetUp()
    {
        hadMusicVolume = GamePrefs.Current.HasKey(AudioSettings.MusicVolumeKey);
        hadSfxVolume = GamePrefs.Current.HasKey(AudioSettings.SfxVolumeKey);
        hadMusicMuted = GamePrefs.Current.HasKey(AudioSettings.MusicMutedKey);
        hadSfxMuted = GamePrefs.Current.HasKey(AudioSettings.SfxMutedKey);
        originalMusicVolume = GamePrefs.Current.GetFloat(AudioSettings.MusicVolumeKey, AudioLayout.DefaultMusicVolume);
        originalSfxVolume = GamePrefs.Current.GetFloat(AudioSettings.SfxVolumeKey, AudioLayout.DefaultSfxVolume);
        originalMusicMuted = GamePrefs.Current.GetInt(AudioSettings.MusicMutedKey, 0);
        originalSfxMuted = GamePrefs.Current.GetInt(AudioSettings.SfxMutedKey, 0);
        originalProgress = GamePrefs.Current.GetString("Gemora.Progress", string.Empty);
        ClearAudioPrefs();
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
        RestoreFloatPref(AudioSettings.MusicVolumeKey, hadMusicVolume, originalMusicVolume);
        RestoreFloatPref(AudioSettings.SfxVolumeKey, hadSfxVolume, originalSfxVolume);
        RestoreIntPref(AudioSettings.MusicMutedKey, hadMusicMuted, originalMusicMuted);
        RestoreIntPref(AudioSettings.SfxMutedKey, hadSfxMuted, originalSfxMuted);
        if (string.IsNullOrEmpty(originalProgress))
        {
            GamePrefs.Current.DeleteKey("Gemora.Progress");
        }
        else
        {
            GamePrefs.Current.SetString("Gemora.Progress", originalProgress);
        }

        GamePrefs.Current.Save();
    }

    [Test]
    public void AudioSettings_ClampsVolumeAndPersistsIndependently()
    {
        Assert.AreEqual(0f, AudioSettings.ClampVolume(-0.4f));
        Assert.AreEqual(1f, AudioSettings.ClampVolume(1.8f));
        Assert.AreEqual(0f, AudioSettings.ClampVolume(float.NaN));
        Assert.AreEqual(AudioLayout.DefaultMusicVolume, new AudioSettings().MusicVolume);
        Assert.AreEqual(AudioLayout.DefaultSfxVolume, new AudioSettings().SfxVolume);

        AudioManager manager = CreateManager();
        manager.SetMusicVolume(1.7f);
        manager.SetSfxVolume(-2f);
        Assert.AreEqual(1f, manager.MusicVolume);
        Assert.AreEqual(0f, manager.SfxVolume);

        manager.SetMusicVolume(0.33f);
        manager.SetSfxVolume(0.81f);

        AudioSettings loaded = new AudioSettings();
        loaded.Load();
        Assert.AreEqual(0.33f, loaded.MusicVolume, 0.0001f);
        Assert.AreEqual(0.81f, loaded.SfxVolume, 0.0001f);
        Assert.AreEqual(0.33f, GamePrefs.Current.GetFloat(AudioSettings.MusicVolumeKey), 0.0001f);
        Assert.AreEqual(0.81f, GamePrefs.Current.GetFloat(AudioSettings.SfxVolumeKey), 0.0001f);
    }

    [Test]
    public void AudioSettings_MutePersistsIndependently()
    {
        AudioManager manager = CreateManager();
        manager.SetMusicMuted(true);
        manager.SetSfxMuted(false);
        Assert.IsTrue(manager.MusicMuted);
        Assert.IsFalse(manager.SfxMuted);
        Assert.AreEqual(0f, manager.Settings.EffectiveMusicVolume);
        Assert.AreEqual(manager.SfxVolume, manager.Settings.EffectiveSfxVolume);

        manager.SetSfxMuted(true);
        manager.SetMusicMuted(false);

        AudioSettings loaded = new AudioSettings();
        loaded.Load();
        Assert.IsFalse(loaded.MusicMuted);
        Assert.IsTrue(loaded.SfxMuted);
        Assert.AreEqual(0, GamePrefs.Current.GetInt(AudioSettings.MusicMutedKey));
        Assert.AreEqual(1, GamePrefs.Current.GetInt(AudioSettings.SfxMutedKey));
        Assert.IsFalse(manager.PlaySfx(AudioSfxId.UiClick));
    }

    [Test]
    public void AudioManager_PreventsDuplicatesAndReusesSources()
    {
        AudioManager first = CreateManager();
        int sourceCount = first.CountAudioSources();
        Assert.AreEqual(AudioLayout.MaxSfxVoices + 1, sourceCount);

        GameObject duplicateHost = new GameObject("DuplicateAudio");
        ownedObjects.Add(duplicateHost);
        duplicateHost.AddComponent<AudioManager>();

        AudioManager ensured = AudioManager.Ensure();
        Assert.AreSame(first, ensured);
        Assert.AreEqual(1, AudioManager.CountManagers());
        Assert.AreEqual(sourceCount, first.CountAudioSources());
        Assert.AreEqual(AudioLayout.MaxSfxVoices, first.MaxSimultaneousSfx);
    }

    [Test]
    public void AudioDirector_CleansUpEventSubscriptions()
    {
        GameManager gameManager = CreateGameManagerWithBoard();
        gameManager.StartDevelopmentLevel(DefaultLevelLibrary.Create(1));
        AudioManager manager = CreateManager();
        AudioDirector director = manager.GetComponent<AudioDirector>();
        Assert.IsNotNull(director);
        director.Bind(gameManager);
        Assert.IsTrue(director.IsBound);
        Assert.AreEqual(10, director.BoundEventCount);

        BoardManager board = gameManager.Board;
        int requestsBefore = director.RequestCount;
        board.SelectGem(board.GetGem(0, 0));
        Assert.Greater(director.RequestCount, requestsBefore);
        Assert.AreEqual(AudioSfxId.GemSelect, director.LastRequestedSfx);

        director.Unbind();
        Assert.IsFalse(director.IsBound);
        Assert.AreEqual(0, director.BoundEventCount);

        int requestsAfterUnbind = director.RequestCount;
        board.SelectGem(board.GetGem(1, 0));
        Assert.AreEqual(requestsAfterUnbind, director.RequestCount);
    }

    [Test]
    public void AudioPlayback_DoesNotChangeScoreMovesOrSave()
    {
        GameManager gameManager = CreateGameManagerWithBoard();
        gameManager.StartDevelopmentLevel(DefaultLevelLibrary.Create(1));
        int score = gameManager.Board.Score;
        int moves = gameManager.Board.RemainingMoves;
        int combo = gameManager.Board.Combo;
        string progressBefore = GamePrefs.Current.GetString("Gemora.Progress", string.Empty);

        AudioManager manager = CreateManager();
        manager.SetMusicVolume(0.2f);
        manager.SetSfxVolume(0.4f);
        manager.PlaySfx(AudioSfxId.GemMatch);
        manager.PlaySfx(AudioSfxId.Cascade, 1.1f);
        manager.PlaySfx(AudioSfxId.Victory);
        manager.PlayMusic();
        manager.StopAllSfx();

        Assert.AreEqual(score, gameManager.Board.Score);
        Assert.AreEqual(moves, gameManager.Board.RemainingMoves);
        Assert.AreEqual(combo, gameManager.Board.Combo);
        Assert.AreEqual(GameState.Playing, gameManager.State);
        Assert.AreEqual(progressBefore, GamePrefs.Current.GetString("Gemora.Progress", string.Empty));
        Assert.IsTrue(gameManager.Board.CanAcceptInput);
    }

    [Test]
    public void AudioManager_LimitsSimultaneousSfxAndCascadeStacking()
    {
        AudioManager manager = CreateManager();
        BindTestLibrary(manager);

        int started = 0;
        AudioSfxId[] ids =
        {
            AudioSfxId.GemSwap,
            AudioSfxId.InvalidSwap,
            AudioSfxId.MagicRocket,
            AudioSfxId.ArcaneBomb,
            AudioSfxId.RoyalOrb,
            AudioSfxId.SpecialCombo,
            AudioSfxId.Victory,
            AudioSfxId.Defeat,
            AudioSfxId.GemMatch
        };

        for (int i = 0; i < ids.Length; i++)
        {
            if (manager.PlaySfx(ids[i]))
            {
                started++;
            }
        }

        Assert.LessOrEqual(started, AudioLayout.MaxSfxVoices);
        Assert.LessOrEqual(manager.CountActiveSfx(), AudioLayout.MaxSfxVoices);
        Assert.AreEqual(AudioLayout.MaxSfxVoices + 1, manager.CountAudioSources());

        manager.StopAllSfx();
        Assert.IsTrue(manager.PlaySfx(AudioSfxId.Cascade));
        Assert.IsFalse(manager.PlaySfx(AudioSfxId.Cascade));
        Assert.LessOrEqual(manager.CountActiveSfx(), AudioLayout.MaxSfxVoices);
    }

    [Test]
    public void AudioManager_DoesNotRestartMusicUnnecessarily()
    {
        AudioManager manager = CreateManager();
        BindTestLibrary(manager);
        manager.PlayMusic();
        int starts = manager.MusicStartCount;
        Assert.GreaterOrEqual(starts, 1);

        manager.PlayMusic();
        manager.PlayMusic();
        Assert.AreEqual(starts, manager.MusicStartCount);

        manager.StopAllSfx();
        manager.PlayMusic();
        Assert.AreEqual(starts, manager.MusicStartCount);
    }

    [Test]
    public void LevelRestart_StopsSfxAndKeepsGameplayIndependent()
    {
        GameManager gameManager = CreateGameManagerWithBoard();
        gameManager.StartDevelopmentLevel(DefaultLevelLibrary.Create(1));
        AudioManager manager = CreateManager();
        BindTestLibrary(manager);
        AudioDirector director = manager.gameObject.GetComponent<AudioDirector>();
        if (director == null)
        {
            director = manager.gameObject.AddComponent<AudioDirector>();
        }

        director.Bind(gameManager);
        manager.PlayMusic();
        manager.PlaySfx(AudioSfxId.GemMatch);
        manager.PlaySfx(AudioSfxId.MagicRocket);
        Assert.Greater(manager.CountActiveSfx(), 0);

        int musicStarts = manager.MusicStartCount;
        gameManager.StartDevelopmentLevel(DefaultLevelLibrary.Create(1));
        Assert.AreEqual(0, manager.CountActiveSfx());
        Assert.AreEqual(musicStarts, manager.MusicStartCount);
        Assert.AreEqual(DefaultLevelLibrary.Create(1).startingMoves, gameManager.Board.RemainingMoves);
        Assert.AreEqual(0, gameManager.Board.Score);
        Assert.IsTrue(gameManager.Board.CanAcceptInput);
    }

    [Test]
    public void GeneratedAudioAssets_ExistAsOriginalWavFiles()
    {
        AssertWav(AudioClipCatalog.MusicPath, 2, 44100, 31.5f, 32.5f);
        AssertWav(AudioClipCatalog.GemSelectPath, 1, 22050, 0.15f, 0.30f);
        AssertWav(AudioClipCatalog.GemSwapPath, 1, 22050, 0.18f, 0.35f);
        AssertWav(AudioClipCatalog.InvalidSwapPath, 1, 22050, 0.12f, 0.28f);
        AssertWav(AudioClipCatalog.GemMatchPath, 1, 22050, 0.15f, 0.32f);
        AssertWav(AudioClipCatalog.MagicRocketPath, 1, 22050, 0.25f, 0.50f);
        AssertWav(AudioClipCatalog.ArcaneBombPath, 1, 22050, 0.30f, 0.60f);
        AssertWav(AudioClipCatalog.RoyalOrbPath, 1, 22050, 0.35f, 0.65f);
        AssertWav(AudioClipCatalog.SpecialComboPath, 1, 22050, 0.45f, 0.80f);
        AssertWav(AudioClipCatalog.CascadePath, 1, 22050, 0.22f, 0.45f);
        AssertWav(AudioClipCatalog.FrozenTilePath, 1, 22050, 0.18f, 0.40f);
        AssertWav(AudioClipCatalog.VictoryPath, 1, 22050, 1.00f, 1.60f);
        AssertWav(AudioClipCatalog.DefeatPath, 1, 22050, 0.90f, 1.50f);
        AssertWav(AudioClipCatalog.UiClickPath, 1, 22050, 0.05f, 0.15f);
        Assert.IsTrue(File.Exists("Tools/generate_audio.py"));
    }

    private AudioManager CreateManager()
    {
        AudioManager manager = AudioManager.Ensure();
        ownedObjects.Add(manager.gameObject);
        if (manager.Library == null)
        {
            BindTestLibrary(manager);
        }

        return manager;
    }

    private void BindTestLibrary(AudioManager manager)
    {
        AudioLibrary library = ScriptableObject.CreateInstance<AudioLibrary>();
        ownedObjects.Add(library);
        AudioClip music = AudioClip.Create("TestMusic", 44100, 1, 44100, false);
        ownedObjects.Add(music);
        AudioClip[] clips = new AudioClip[13];
        for (int i = 0; i < clips.Length; i++)
        {
            clips[i] = AudioClip.Create("TestSfx" + i, 22050, 1, 22050, false);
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

    private GameManager CreateGameManagerWithBoard()
    {
        BoardManager board = CreateBoardManager();
        GameObject host = new GameObject("AudioTestGameManager");
        ownedObjects.Add(host);
        GameManager gameManager = host.AddComponent<GameManager>();
        SetPrivate(gameManager, "boardManager", board);
        SetPrivate(gameManager, "lockPortraitOrientation", false);
        InvokePrivate(gameManager, "Awake");
        InvokePrivate(gameManager, "OnEnable");
        return gameManager;
    }

    private BoardManager CreateBoardManager()
    {
        GameObject tile = new GameObject("AudioTestTile");
        tile.AddComponent<SpriteRenderer>();
        ownedObjects.Add(tile);

        GameObject gem = new GameObject("AudioTestGem");
        gem.AddComponent<SpriteRenderer>();
        gem.AddComponent<CircleCollider2D>();
        gem.AddComponent<Gem>();
        ownedObjects.Add(gem);

        GameObject host = new GameObject("AudioTestBoard");
        ownedObjects.Add(host);
        BoardManager board = host.AddComponent<BoardManager>();
        SetPrivate(board, "tilePrefab", tile);
        SetPrivate(board, "gemPrefab", gem);
        return board;
    }

    private static void AssertWav(string path, int channels, int sampleRate, float minSeconds, float maxSeconds)
    {
        Assert.IsTrue(File.Exists(path), path);
        byte[] bytes = File.ReadAllBytes(path);
        Assert.Greater(bytes.Length, 44, path);
        Assert.AreEqual((byte)'R', bytes[0], path);
        Assert.AreEqual((byte)'I', bytes[1], path);
        Assert.AreEqual((byte)'F', bytes[2], path);
        Assert.AreEqual((byte)'F', bytes[3], path);
        int actualChannels = bytes[22] | (bytes[23] << 8);
        int actualRate = bytes[24] | (bytes[25] << 8) | (bytes[26] << 16) | (bytes[27] << 24);
        int dataBytes = bytes.Length - 44;
        float seconds = dataBytes / (float)(actualChannels * actualRate * 2);
        Assert.AreEqual(channels, actualChannels, path);
        Assert.AreEqual(sampleRate, actualRate, path);
        Assert.GreaterOrEqual(seconds, minSeconds, path);
        Assert.LessOrEqual(seconds, maxSeconds, path);
    }

    private static void ClearAudioPrefs()
    {
        GamePrefs.Current.DeleteKey(AudioSettings.MusicVolumeKey);
        GamePrefs.Current.DeleteKey(AudioSettings.SfxVolumeKey);
        GamePrefs.Current.DeleteKey(AudioSettings.MusicMutedKey);
        GamePrefs.Current.DeleteKey(AudioSettings.SfxMutedKey);
        GamePrefs.Current.Save();
    }

    private static void RestoreFloatPref(string key, bool hadKey, float value)
    {
        if (!hadKey)
        {
            GamePrefs.Current.DeleteKey(key);
            return;
        }

        GamePrefs.Current.SetFloat(key, value);
    }

    private static void RestoreIntPref(string key, bool hadKey, int value)
    {
        if (!hadKey)
        {
            GamePrefs.Current.DeleteKey(key);
            return;
        }

        GamePrefs.Current.SetInt(key, value);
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

    private static void SetPrivate(object target, string fieldName, object value)
    {
        System.Reflection.FieldInfo field = target.GetType().GetField(fieldName, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        Assert.IsNotNull(field, fieldName);
        field.SetValue(target, value);
    }

    private static void InvokePrivate(object target, string methodName)
    {
        System.Reflection.MethodInfo method = target.GetType().GetMethod(methodName, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        Assert.IsNotNull(method, methodName);
        method.Invoke(target, null);
    }
}
