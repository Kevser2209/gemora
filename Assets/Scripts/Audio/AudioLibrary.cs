using UnityEngine;

[CreateAssetMenu(fileName = "AudioLibrary", menuName = "Gemora/Audio Library")]
public sealed class AudioLibrary : ScriptableObject
{
    [SerializeField] private AudioClip music;
    [SerializeField] private AudioClip gemSelect;
    [SerializeField] private AudioClip gemSwap;
    [SerializeField] private AudioClip invalidSwap;
    [SerializeField] private AudioClip gemMatch;
    [SerializeField] private AudioClip magicRocket;
    [SerializeField] private AudioClip arcaneBomb;
    [SerializeField] private AudioClip royalOrb;
    [SerializeField] private AudioClip specialCombo;
    [SerializeField] private AudioClip cascade;
    [SerializeField] private AudioClip frozenTile;
    [SerializeField] private AudioClip victory;
    [SerializeField] private AudioClip defeat;
    [SerializeField] private AudioClip uiClick;

    public AudioClip Music => music;

    public AudioClip GetSfx(AudioSfxId id)
    {
        switch (id)
        {
            case AudioSfxId.GemSelect: return gemSelect;
            case AudioSfxId.GemSwap: return gemSwap;
            case AudioSfxId.InvalidSwap: return invalidSwap;
            case AudioSfxId.GemMatch: return gemMatch;
            case AudioSfxId.MagicRocket: return magicRocket;
            case AudioSfxId.ArcaneBomb: return arcaneBomb;
            case AudioSfxId.RoyalOrb: return royalOrb;
            case AudioSfxId.SpecialCombo: return specialCombo;
            case AudioSfxId.Cascade: return cascade;
            case AudioSfxId.FrozenTile: return frozenTile;
            case AudioSfxId.Victory: return victory;
            case AudioSfxId.Defeat: return defeat;
            case AudioSfxId.UiClick: return uiClick;
            default: return null;
        }
    }

    public void Assign(
        AudioClip musicClip,
        AudioClip gemSelectClip,
        AudioClip gemSwapClip,
        AudioClip invalidSwapClip,
        AudioClip gemMatchClip,
        AudioClip magicRocketClip,
        AudioClip arcaneBombClip,
        AudioClip royalOrbClip,
        AudioClip specialComboClip,
        AudioClip cascadeClip,
        AudioClip frozenTileClip,
        AudioClip victoryClip,
        AudioClip defeatClip,
        AudioClip uiClickClip)
    {
        music = musicClip;
        gemSelect = gemSelectClip;
        gemSwap = gemSwapClip;
        invalidSwap = invalidSwapClip;
        gemMatch = gemMatchClip;
        magicRocket = magicRocketClip;
        arcaneBomb = arcaneBombClip;
        royalOrb = royalOrbClip;
        specialCombo = specialComboClip;
        cascade = cascadeClip;
        frozenTile = frozenTileClip;
        victory = victoryClip;
        defeat = defeatClip;
        uiClick = uiClickClip;
    }

    public int AssignedSfxCount
    {
        get
        {
            int count = 0;
            for (int i = 0; i <= (int)AudioSfxId.UiClick; i++)
            {
                if (GetSfx((AudioSfxId)i) != null)
                {
                    count++;
                }
            }

            return count;
        }
    }
}
