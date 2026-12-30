using UnityEngine;

public static class VfxLayout
{
    public const string SpriteBurstRootName = "SpriteBurstEffects";
    public const string CascadeBannerRootName = "CascadeBannerEffects";
    public const string SelectionGlowChildName = "SelectionGlow";
    public const string OverlayRootName = "GemoraVfxOverlay";

    public const int GemSortingOrder = 1;
    public const int SelectionGlowSortingOrder = 0;
    public const int SpriteBurstSortingOrder = 18;
    public const int CascadeBannerSortingOrder = 30;
    public const int ConfettiSortingOrder = 40;

    public const int GemPopBurstCount = 12;
    public const int GemPopMaxParticles = 16;
    public const int RocketTrailBurstCount = 10;
    public const int BombBurstCount = 18;
    public const int OrbBurstCount = 14;
    public const int CombinationBurstCount = 16;
    public const int ConfettiBurstCount = 24;
    public const int StarSparkleBurstCount = 8;
    public const int MaxActiveGemPops = 32;
    public const int MaxOrbBeams = 8;
    public const int SpriteBurstPrewarm = 16;
    public const int CascadeBannerPrewarm = 3;
    public const int ConfettiPrewarm = 2;

    public const float SelectionGlowScale = 1.38f;
    public const float SelectionGlowAlpha = 0.42f;
    public const float LandingBounceDuration = 0.09f;
    public const float LandingBounceHeight = 0.045f;
    public const float InvalidShakeDuration = 0.16f;
    public const float InvalidShakeAmplitude = 0.045f;
    public const float CascadeBannerDuration = 0.72f;
    public const float ShockwaveDuration = 0.28f;
    public const float BeamDuration = 0.22f;
    public const float RocketTrailDuration = 0.24f;
    public const float DefeatPulseDuration = 0.34f;

    public static readonly Color BombPurple = new Color(0.62f, 0.28f, 0.92f, 1f);
    public static readonly Color RocketCyan = new Color(0.45f, 0.92f, 1f, 1f);
    public static readonly Color OrbGold = new Color(1f, 0.92f, 0.45f, 1f);
    public static readonly Color VictoryGold = new Color(0.96f, 0.82f, 0.34f, 1f);
    public static readonly Color SelectionGlowTint = new Color(1f, 0.94f, 0.62f, SelectionGlowAlpha);
}
