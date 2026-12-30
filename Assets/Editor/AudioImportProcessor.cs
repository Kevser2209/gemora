using UnityEditor;
using UnityEngine;

public sealed class AudioImportProcessor : AssetPostprocessor
{
    private void OnPreprocessAudio()
    {
        if (!IsGemoraAudio(assetPath))
        {
            return;
        }

        ApplySettings((AudioImporter)assetImporter, IsMusic(assetPath));
    }

    public static bool IsGemoraAudio(string path)
    {
        if (string.IsNullOrEmpty(path))
        {
            return false;
        }

        string normalized = path.Replace("\\", "/");
        return normalized.StartsWith("Assets/Audio/");
    }

    public static bool IsMusic(string path)
    {
        return !string.IsNullOrEmpty(path) && path.Replace("\\", "/").StartsWith("Assets/Audio/Music/");
    }

    public static void ApplySettings(AudioImporter importer, bool music)
    {
        if (importer == null)
        {
            return;
        }

        importer.forceToMono = !music;
        importer.loadInBackground = music;
        importer.ambisonic = false;

        AudioImporterSampleSettings settings = importer.defaultSampleSettings;
        settings.preloadAudioData = !music;
        if (music)
        {
            settings.loadType = AudioClipLoadType.CompressedInMemory;
            settings.compressionFormat = AudioCompressionFormat.Vorbis;
            settings.quality = 0.62f;
            settings.sampleRateSetting = AudioSampleRateSetting.OverrideSampleRate;
            settings.sampleRateOverride = 44100;
        }
        else
        {
            settings.loadType = AudioClipLoadType.DecompressOnLoad;
            settings.compressionFormat = AudioCompressionFormat.ADPCM;
            settings.quality = 0.7f;
            settings.sampleRateSetting = AudioSampleRateSetting.OverrideSampleRate;
            settings.sampleRateOverride = 22050;
        }

        importer.defaultSampleSettings = settings;
        importer.SetOverrideSampleSettings("Android", settings);
        importer.SetOverrideSampleSettings("iPhone", settings);
    }
}
