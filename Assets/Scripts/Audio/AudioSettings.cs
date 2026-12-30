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
        MusicVolume = PlayerPrefs.HasKey(MusicVolumeKey)
            ? ClampVolume(PlayerPrefs.GetFloat(MusicVolumeKey, AudioLayout.DefaultMusicVolume))
            : AudioLayout.DefaultMusicVolume;
        SfxVolume = PlayerPrefs.HasKey(SfxVolumeKey)
            ? ClampVolume(PlayerPrefs.GetFloat(SfxVolumeKey, AudioLayout.DefaultSfxVolume))
            : AudioLayout.DefaultSfxVolume;
        MusicMuted = PlayerPrefs.GetInt(MusicMutedKey, 0) == 1;
        SfxMuted = PlayerPrefs.GetInt(SfxMutedKey, 0) == 1;
    }

    public void Save()
    {
        PlayerPrefs.SetFloat(MusicVolumeKey, MusicVolume);
        PlayerPrefs.SetFloat(SfxVolumeKey, SfxVolume);
        PlayerPrefs.SetInt(MusicMutedKey, MusicMuted ? 1 : 0);
        PlayerPrefs.SetInt(SfxMutedKey, SfxMuted ? 1 : 0);
        PlayerPrefs.Save();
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
