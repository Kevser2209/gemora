using UnityEngine;

public static class SettingsLayout
{
    public const string PanelName = "GemoraSettingsPanel";
    public const string DimName = "SettingsDim";
    public const string CardName = "SettingsCard";
    public const string ControllerName = "SettingsPanelController";

    public static readonly Vector2 CardSize = new Vector2(860f, 1290f);
    public static readonly Vector2 DoneButtonSize = new Vector2(460f, 108f);
    public static readonly Vector2 CloseButtonSize = new Vector2(92f, 92f);
    public static readonly Vector2 MuteButtonSize = new Vector2(72f, 72f);
    public static readonly Vector2 LanguageButtonSize = new Vector2(250f, 72f);
    public static readonly Vector2 SliderSize = new Vector2(430f, 28f);
    public static readonly Vector2 IconSize = new Vector2(44f, 44f);
    public static readonly Vector2 HandleSize = new Vector2(36f, 36f);

    public static readonly Vector2 TitleAnchor = new Vector2(0.50f, 0.848f);
    public static readonly Vector2 CloseAnchor = new Vector2(0.885f, 0.865f);
    public static readonly Vector2 DoneAnchor = new Vector2(0.50f, 0.204f);
    public const float MusicRowAnchorY = 0.720f;
    public const float SfxRowAnchorY = 0.569f;
    public const float LanguageLabelAnchorY = 0.468f;
    public const float LanguageButtonsAnchorY = 0.418f;
    public const float VersionAnchorY = 0.109f;

    public static readonly Color Dim = new Color(0.08f, 0.04f, 0.14f, 0.62f);
    public static readonly Color CardFill = new Color(0.14f, 0.08f, 0.24f, 0.98f);
    public static readonly Color CardInner = new Color(0.18f, 0.10f, 0.30f, 1f);
    public static readonly Color Gold = new Color(0.86f, 0.70f, 0.32f, 1f);
    public static readonly Color GoldSoft = new Color(0.93f, 0.82f, 0.48f, 1f);
    public static readonly Color Cream = new Color(0.97f, 0.95f, 0.90f, 1f);
    public static readonly Color Track = new Color(0.28f, 0.18f, 0.40f, 1f);
    public static readonly Color Selected = new Color(0.86f, 0.70f, 0.32f, 1f);
    public static readonly Color Idle = new Color(0.22f, 0.13f, 0.34f, 0.92f);
    public static readonly Color SelectedText = new Color(0.22f, 0.12f, 0.05f, 1f);
    public static readonly Color Muted = new Color(0.55f, 0.48f, 0.62f, 1f);

    public const float OpenDuration = 0.22f;
    public const float CloseDuration = 0.16f;
}
