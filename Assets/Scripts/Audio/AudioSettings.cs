using UnityEngine;

public sealed class AudioSettings
{
    public const string MusicVolumeKey = "Gemora.Audio.MusicVolume";
    public const string SfxVolumeKey = "Gemora.Audio.SfxVolume";
    public const string MusicMutedKey = "Gemora.Audio.MusicMuted";
    public const string SfxMutedKey = "Gemora.Audio.SfxMuted";

    public float MusicVolume { get; private set; } = AudioLayout.DefaultMusicVolume;
    public float SfxVolume { get; private set; } = AudioLayout.DefaultSfxVolume;
    public bool MusicMuted { get; private set; }
    public bool SfxMuted { get; private set; }

    public float EffectiveMusicVolume => MusicMuted ? 0f : MusicVolume;
    public float EffectiveSfxVolume => SfxMuted ? 0f : SfxVolume;

    public static float ClampVolume(float value)
    {
        if (float.IsNaN(value) || float.IsInfinity(value))
        {
            return 0f;
        }

        return Mathf.Clamp01(value);
    }

    public void Load()
    {
        MusicVolume = GamePrefs.Current.HasKey(MusicVolumeKey)
            ? ClampVolume(GamePrefs.Current.GetFloat(MusicVolumeKey, AudioLayout.DefaultMusicVolume))
            : AudioLayout.DefaultMusicVolume;
        SfxVolume = GamePrefs.Current.HasKey(SfxVolumeKey)
            ? ClampVolume(GamePrefs.Current.GetFloat(SfxVolumeKey, AudioLayout.DefaultSfxVolume))
            : AudioLayout.DefaultSfxVolume;
        MusicMuted = GamePrefs.Current.GetInt(MusicMutedKey, 0) == 1;
        SfxMuted = GamePrefs.Current.GetInt(SfxMutedKey, 0) == 1;
    }

    public void Save()
    {
        GamePrefs.Current.SetFloat(MusicVolumeKey, MusicVolume);
        GamePrefs.Current.SetFloat(SfxVolumeKey, SfxVolume);
        GamePrefs.Current.SetInt(MusicMutedKey, MusicMuted ? 1 : 0);
        GamePrefs.Current.SetInt(SfxMutedKey, SfxMuted ? 1 : 0);
        GamePrefs.Current.Save();
    }

    public void SetMusicVolume(float volume)
    {
        MusicVolume = ClampVolume(volume);
        Save();
    }

    public void SetSfxVolume(float volume)
    {
        SfxVolume = ClampVolume(volume);
        Save();
    }

    public void SetMusicMuted(bool muted)
    {
        MusicMuted = muted;
        Save();
    }

    public void SetSfxMuted(bool muted)
    {
        SfxMuted = muted;
        Save();
    }

    public void ResetToDefaults()
    {
        MusicVolume = AudioLayout.DefaultMusicVolume;
        SfxVolume = AudioLayout.DefaultSfxVolume;
        MusicMuted = false;
        SfxMuted = false;
        Save();
    }
}
