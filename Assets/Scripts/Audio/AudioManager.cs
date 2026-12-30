using Unity.Scripting.LifecycleManagement;
using UnityEngine;

[DisallowMultipleComponent]
public sealed partial class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioLibrary library;

    [AutoStaticsCleanup]
    private static AudioManager instance;

    private readonly AudioSettings settings = new AudioSettings();
    private readonly AudioSource[] sfxSources = new AudioSource[AudioLayout.MaxSfxVoices];
    private readonly float[] sfxBusyUntil = new float[AudioLayout.MaxSfxVoices];
    private readonly float[] lastPlayedAt = new float[16];
    private AudioSource musicSource;
    private AudioClip musicClip;
    private bool initialized;
    private bool musicStarted;
    private int nextVoice;
    private int sfxPlayCount;
    private int musicStartCount;
    private AudioSfxId lastSfxId;
    private float lastSfxPitch = 1f;

    public static AudioManager Instance => instance;
    public AudioSettings Settings => settings;
    public AudioLibrary Library => library;
    public bool HasAssignedLibrary => library != null && library.Music != null && library.AssignedSfxCount == 13;
    public int SfxPlayCount => sfxPlayCount;
    public int MusicStartCount => musicStartCount;
    public AudioSfxId LastSfxId => lastSfxId;
    public float LastSfxPitch => lastSfxPitch;
    public bool IsMusicPlaying => musicSource != null && musicSource.isPlaying;
    public int MaxSimultaneousSfx => AudioLayout.MaxSfxVoices;
    public float MusicVolume => settings.MusicVolume;
    public float SfxVolume => settings.SfxVolume;
    public bool MusicMuted => settings.MusicMuted;
    public bool SfxMuted => settings.SfxMuted;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void BootstrapAfterSceneLoad()
    {
        AudioManager manager = Ensure();
        manager.PlayMusic();
        AudioDirector director = manager.GetComponent<AudioDirector>();
        if (director == null)
        {
            director = manager.gameObject.AddComponent<AudioDirector>();
        }

        GameManager gameManager = FindAnyObjectByType<GameManager>();
        if (gameManager != null)
        {
            director.Bind(gameManager);
        }
    }

    public static AudioManager Ensure()
    {
        AudioManager keeper = ResolveKeeper();
        AdoptLibraryFromSceneManagers(keeper);
        CullDuplicates(keeper);
        keeper.Initialize();
        instance = keeper;
        return keeper;
    }

    public static int CountManagers()
    {
        return FindObjectsByType<AudioManager>(FindObjectsInactive.Include).Length;
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            instance.AdoptLibrary(library);
            DestroyDuplicate(this);
            return;
        }

        instance = this;
        AdoptLibraryFromSceneManagers(this);
        CullDuplicates(this);
        Initialize();
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
        }
    }

    public void BindLibrary(AudioLibrary audioLibrary)
    {
        if (audioLibrary == null)
        {
            return;
        }

        library = audioLibrary;
        ResolveClips();
        ApplyMusicVolume();
        ApplySfxVolumes();
    }

    public void AdoptLibrary(AudioLibrary audioLibrary)
    {
        if (library != null || audioLibrary == null)
        {
            return;
        }

        BindLibrary(audioLibrary);
    }

    public void SetMusicVolume(float volume)
    {
        settings.SetMusicVolume(volume);
        ApplyMusicVolume();
    }

    public void SetSfxVolume(float volume)
    {
        settings.SetSfxVolume(volume);
        ApplySfxVolumes();
    }

    public void SetMusicMuted(bool muted)
    {
        settings.SetMusicMuted(muted);
        ApplyMusicVolume();
    }

    public void SetSfxMuted(bool muted)
    {
        settings.SetSfxMuted(muted);
        if (muted)
        {
            StopAllSfx();
        }
        else
        {
            ApplySfxVolumes();
        }
    }

    public void ReloadSettings()
    {
        settings.Load();
        ApplyMusicVolume();
        ApplySfxVolumes();
    }

    public bool PlaySfx(AudioSfxId id, float pitch = 1f)
    {
        Initialize();
        if (settings.SfxMuted)
        {
            return false;
        }

        if (!PassesCooldown(id))
        {
            return false;
        }

        AudioClip clip = ResolveSfx(id);
        if (clip == null)
        {
            lastSfxId = id;
            lastSfxPitch = pitch;
            return false;
        }

        int voice = FindVoice(IsHighPriority(id));
        if (voice < 0)
        {
            return false;
        }

        AudioSource source = sfxSources[voice];
        source.clip = clip;
        source.pitch = Mathf.Clamp(pitch, 0.75f, 1.35f);
        source.volume = settings.EffectiveSfxVolume;
        source.loop = false;
        source.Play();
        sfxBusyUntil[voice] = Now() + clip.length / Mathf.Max(0.01f, source.pitch);
        lastPlayedAt[(int)id] = Now();
        lastSfxId = id;
        lastSfxPitch = source.pitch;
        sfxPlayCount++;
        nextVoice = (voice + 1) % AudioLayout.MaxSfxVoices;
        return true;
    }

    public void PlayMusic()
    {
        Initialize();
        if (musicClip == null)
        {
            ResolveClips();
        }

        if (musicSource == null || musicClip == null)
        {
            return;
        }

        if (musicStarted && musicSource.clip == musicClip)
        {
            ApplyMusicVolume();
            if (!musicSource.isPlaying && Application.isPlaying && !settings.MusicMuted)
            {
                musicSource.Play();
            }

            return;
        }

        musicSource.clip = musicClip;
        musicSource.loop = true;
        musicSource.pitch = 1f;
        ApplyMusicVolume();
        musicSource.Play();
        musicStarted = true;
        musicStartCount++;
    }

    public void StopAllSfx()
    {
        for (int i = 0; i < sfxSources.Length; i++)
        {
            if (sfxSources[i] != null)
            {
                sfxSources[i].Stop();
                sfxSources[i].clip = null;
            }

            sfxBusyUntil[i] = 0f;
        }
    }

    public int CountActiveSfx()
    {
        int count = 0;
        float now = Now();
        for (int i = 0; i < sfxSources.Length; i++)
        {
            if (sfxSources[i] != null && (sfxSources[i].isPlaying || sfxBusyUntil[i] > now))
            {
                count++;
            }
        }

        return count;
    }

    public int CountAudioSources()
    {
        return GetComponents<AudioSource>().Length;
    }

    private void Initialize()
    {
        if (initialized)
        {
            return;
        }

        initialized = true;
        settings.Load();
        EnsureSources();
        ResolveClips();
        ApplyMusicVolume();
        ApplySfxVolumes();

        if (Application.isPlaying)
        {
            DontDestroyOnLoad(gameObject);
        }
    }

    private void EnsureSources()
    {
        AudioSource[] existing = GetComponents<AudioSource>();
        int needed = AudioLayout.MaxSfxVoices + 1;
        for (int i = existing.Length; i < needed; i++)
        {
            gameObject.AddComponent<AudioSource>();
        }

        existing = GetComponents<AudioSource>();
        musicSource = existing[0];
        ConfigureSource(musicSource, true);
        for (int i = 0; i < AudioLayout.MaxSfxVoices; i++)
        {
            sfxSources[i] = existing[i + 1];
            ConfigureSource(sfxSources[i], false);
        }
    }

    private static void ConfigureSource(AudioSource source, bool music)
    {
        source.playOnAwake = false;
        source.loop = music;
        source.spatialBlend = 0f;
        source.dopplerLevel = 0f;
        source.priority = music ? 64 : 128;
        source.bypassEffects = true;
        source.bypassListenerEffects = true;
        source.bypassReverbZones = true;
    }

    private void ResolveClips()
    {
        musicClip = library != null ? library.Music : null;
    }

    private AudioClip ResolveSfx(AudioSfxId id)
    {
        return library != null ? library.GetSfx(id) : null;
    }

    private static void AdoptLibraryFromSceneManagers(AudioManager keeper)
    {
        if (keeper == null || keeper.library != null)
        {
            return;
        }

        AudioManager[] existing = FindObjectsByType<AudioManager>(FindObjectsInactive.Include);
        for (int i = 0; i < existing.Length; i++)
        {
            AudioManager candidate = existing[i];
            if (candidate != null && candidate != keeper && candidate.library != null)
            {
                keeper.BindLibrary(candidate.library);
                return;
            }
        }
    }

    private void ApplyMusicVolume()
    {
        if (musicSource != null)
        {
            musicSource.volume = settings.EffectiveMusicVolume;
            musicSource.mute = settings.MusicMuted;
        }
    }

    private void ApplySfxVolumes()
    {
        float volume = settings.EffectiveSfxVolume;
        for (int i = 0; i < sfxSources.Length; i++)
        {
            if (sfxSources[i] != null)
            {
                sfxSources[i].volume = volume;
                sfxSources[i].mute = settings.SfxMuted;
            }
        }
    }

    private bool PassesCooldown(AudioSfxId id)
    {
        float cooldown = 0f;
        switch (id)
        {
            case AudioSfxId.Cascade:
                cooldown = AudioLayout.CascadeCooldown;
                break;
            case AudioSfxId.GemMatch:
                cooldown = AudioLayout.MatchCooldown;
                break;
            case AudioSfxId.FrozenTile:
                cooldown = AudioLayout.IceCooldown;
                break;
            case AudioSfxId.GemSelect:
                cooldown = AudioLayout.SelectCooldown;
                break;
        }

        if (cooldown <= 0f)
        {
            return true;
        }

        float last = lastPlayedAt[(int)id];
        return last <= 0f || Now() - last >= cooldown;
    }

    private int FindVoice(bool highPriority)
    {
        float now = Now();
        for (int i = 0; i < AudioLayout.MaxSfxVoices; i++)
        {
            int index = (nextVoice + i) % AudioLayout.MaxSfxVoices;
            AudioSource source = sfxSources[index];
            if (source != null && !source.isPlaying && sfxBusyUntil[index] <= now)
            {
                return index;
            }
        }

        if (!highPriority)
        {
            return -1;
        }

        int stolen = nextVoice;
        if (sfxSources[stolen] != null)
        {
            sfxSources[stolen].Stop();
        }

        return stolen;
    }

    private static bool IsHighPriority(AudioSfxId id)
    {
        return id == AudioSfxId.UiClick ||
               id == AudioSfxId.Victory ||
               id == AudioSfxId.Defeat ||
               id == AudioSfxId.InvalidSwap;
    }

    private static float Now()
    {
        return Application.isPlaying ? Time.unscaledTime : Time.realtimeSinceStartup;
    }

    private static AudioManager ResolveKeeper()
    {
        if (instance != null)
        {
            return instance;
        }

        AudioManager[] existing = FindObjectsByType<AudioManager>(FindObjectsInactive.Include);
        for (int i = 0; i < existing.Length; i++)
        {
            if (existing[i] != null)
            {
                instance = existing[i];
                return instance;
            }
        }

        GameObject host = new GameObject(AudioLayout.ManagerObjectName);
        instance = host.AddComponent<AudioManager>();
        return instance;
    }

    private static void CullDuplicates(AudioManager keeper)
    {
        if (keeper == null)
        {
            return;
        }

        AudioManager[] existing = FindObjectsByType<AudioManager>(FindObjectsInactive.Include);
        for (int i = 0; i < existing.Length; i++)
        {
            AudioManager candidate = existing[i];
            if (candidate != null && candidate != keeper)
            {
                keeper.AdoptLibrary(candidate.library);
                DestroyDuplicate(candidate);
            }
        }
    }

    private static void DestroyDuplicate(AudioManager duplicate)
    {
        if (duplicate == null)
        {
            return;
        }

        duplicate.enabled = false;
        GameObject host = duplicate.gameObject;
        if (host != null)
        {
            host.SetActive(false);
        }

        if (Application.isPlaying)
        {
            Destroy(host);
        }
        else
        {
            DestroyImmediate(host);
        }
    }
}
