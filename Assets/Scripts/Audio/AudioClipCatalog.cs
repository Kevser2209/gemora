using UnityEngine;

public static class AudioClipCatalog
{
    public const string MusicPath = "Assets/Audio/Music/enchanted_kingdom_loop.wav";
    public const string GemSelectPath = "Assets/Audio/SFX/gem_select.wav";
    public const string GemSwapPath = "Assets/Audio/SFX/gem_swap.wav";
    public const string InvalidSwapPath = "Assets/Audio/SFX/invalid_swap.wav";
    public const string GemMatchPath = "Assets/Audio/SFX/gem_match.wav";
    public const string MagicRocketPath = "Assets/Audio/SFX/magic_rocket.wav";
    public const string ArcaneBombPath = "Assets/Audio/SFX/arcane_bomb.wav";
    public const string RoyalOrbPath = "Assets/Audio/SFX/royal_orb.wav";
    public const string SpecialComboPath = "Assets/Audio/SFX/special_combo.wav";
    public const string CascadePath = "Assets/Audio/SFX/cascade.wav";
    public const string FrozenTilePath = "Assets/Audio/SFX/frozen_tile.wav";
    public const string VictoryPath = "Assets/Audio/SFX/victory.wav";
    public const string DefeatPath = "Assets/Audio/SFX/defeat.wav";
    public const string UiClickPath = "Assets/Audio/SFX/ui_click.wav";

    public static readonly string[] AllSfxPaths =
    {
        GemSelectPath,
        GemSwapPath,
        InvalidSwapPath,
        GemMatchPath,
        MagicRocketPath,
        ArcaneBombPath,
        RoyalOrbPath,
        SpecialComboPath,
        CascadePath,
        FrozenTilePath,
        VictoryPath,
        DefeatPath,
        UiClickPath
    };

    public static string PathFor(AudioSfxId id)
    {
        switch (id)
        {
            case AudioSfxId.GemSelect: return GemSelectPath;
            case AudioSfxId.GemSwap: return GemSwapPath;
            case AudioSfxId.InvalidSwap: return InvalidSwapPath;
            case AudioSfxId.GemMatch: return GemMatchPath;
            case AudioSfxId.MagicRocket: return MagicRocketPath;
            case AudioSfxId.ArcaneBomb: return ArcaneBombPath;
            case AudioSfxId.RoyalOrb: return RoyalOrbPath;
            case AudioSfxId.SpecialCombo: return SpecialComboPath;
            case AudioSfxId.Cascade: return CascadePath;
            case AudioSfxId.FrozenTile: return FrozenTilePath;
            case AudioSfxId.Victory: return VictoryPath;
            case AudioSfxId.Defeat: return DefeatPath;
            case AudioSfxId.UiClick: return UiClickPath;
            default: return string.Empty;
        }
    }

    public static AudioClip LoadClip(string assetPath)
    {
        if (string.IsNullOrEmpty(assetPath))
        {
            return null;
        }

#if UNITY_EDITOR
        return UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>(assetPath);
#else
        return null;
#endif
    }
}
