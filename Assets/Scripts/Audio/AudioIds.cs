public enum AudioSfxId
{
    GemSelect = 0,
    GemSwap = 1,
    InvalidSwap = 2,
    GemMatch = 3,
    MagicRocket = 4,
    ArcaneBomb = 5,
    RoyalOrb = 6,
    SpecialCombo = 7,
    Cascade = 8,
    FrozenTile = 9,
    Victory = 10,
    Defeat = 11,
    UiClick = 12
}

public static class AudioLayout
{
    public const string ManagerObjectName = "GemoraAudioManager";
    public const string LibraryAssetPath = "Assets/ScriptableObjects/Audio/AudioLibrary.asset";
    public const int MaxSfxVoices = 8;
    public const float DefaultMusicVolume = 0.42f;
    public const float DefaultSfxVolume = 0.72f;
    public const float CascadeCooldown = 0.10f;
    public const float MatchCooldown = 0.05f;
    public const float IceCooldown = 0.08f;
    public const float SelectCooldown = 0.14f;
}
