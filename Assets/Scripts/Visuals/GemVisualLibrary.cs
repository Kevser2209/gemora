using System;
using UnityEngine;

[CreateAssetMenu(fileName = "GemVisualLibrary", menuName = "Gemora/Gem Visual Library")]
public class GemVisualLibrary : ScriptableObject
{
    public const float DefaultNormalTargetSize = 0.5f;
    public const float DefaultSpecialTargetSize = 0.52f;

    [Serializable]
    public struct GemVisual
    {
        public Sprite sprite;
        [Range(0.01f, 1f)] public float contentWidthFraction;
        [Range(0.01f, 1f)] public float contentHeightFraction;
        public float scaleMultiplier;

        public float ResolvedWidthFraction => contentWidthFraction > 0f ? contentWidthFraction : 1f;
        public float ResolvedHeightFraction => contentHeightFraction > 0f ? contentHeightFraction : 1f;
        public float ResolvedScaleMultiplier => scaleMultiplier > 0f ? scaleMultiplier : 1f;
    }

    [Header("Normal Gems")]
    [SerializeField] private GemVisual red;
    [SerializeField] private GemVisual blue;
    [SerializeField] private GemVisual green;
    [SerializeField] private GemVisual yellow;
    [SerializeField] private GemVisual purple;
    [SerializeField] private GemVisual orange;

    [Header("Special Gems")]
    [SerializeField] private GemVisual rocketHorizontal;
    [SerializeField] private GemVisual rocketVertical;
    [SerializeField] private GemVisual bomb;
    [SerializeField] private GemVisual royalOrb;

    [Header("Board Fit")]
    [SerializeField] private float normalTargetSize = DefaultNormalTargetSize;
    [SerializeField] private float specialTargetSize = DefaultSpecialTargetSize;

    public float NormalTargetSize => normalTargetSize > 0f ? normalTargetSize : DefaultNormalTargetSize;
    public float SpecialTargetSize => specialTargetSize > 0f ? specialTargetSize : DefaultSpecialTargetSize;

    public bool HasCompleteMapping =>
        red.sprite != null &&
        blue.sprite != null &&
        green.sprite != null &&
        yellow.sprite != null &&
        purple.sprite != null &&
        orange.sprite != null &&
        rocketHorizontal.sprite != null &&
        rocketVertical.sprite != null &&
        bomb.sprite != null &&
        royalOrb.sprite != null;

    public Sprite GetSprite(Gem.GemType type, SpecialGemType special)
    {
        return GetVisual(type, special).sprite;
    }

    public GemVisual GetVisual(Gem.GemType type, SpecialGemType special)
    {
        switch (special)
        {
            case SpecialGemType.RocketHorizontal:
                return rocketHorizontal;
            case SpecialGemType.RocketVertical:
                return rocketVertical;
            case SpecialGemType.Bomb:
                return bomb;
            case SpecialGemType.RoyalOrb:
                return royalOrb;
            default:
                return GetNormalVisual(type);
        }
    }

    public GemVisual GetNormalVisual(Gem.GemType type)
    {
        switch (type)
        {
            case Gem.GemType.Red:
                return red;
            case Gem.GemType.Blue:
                return blue;
            case Gem.GemType.Green:
                return green;
            case Gem.GemType.Yellow:
                return yellow;
            case Gem.GemType.Purple:
                return purple;
            case Gem.GemType.Orange:
                return orange;
            default:
                return default;
        }
    }

    public float GetUniformScale(Gem.GemType type, SpecialGemType special, Sprite sprite)
    {
        if (sprite == null)
        {
            return Gem.RestScale;
        }

        GemVisual visual = GetVisual(type, special);
        float targetSize = SpecialGemRules.IsSpecial(special) ? SpecialTargetSize : NormalTargetSize;
        targetSize *= visual.ResolvedScaleMultiplier;

        Vector2 bounds = sprite.bounds.size;
        float contentWidth = bounds.x * visual.ResolvedWidthFraction;
        float contentHeight = bounds.y * visual.ResolvedHeightFraction;
        float contentMax = Mathf.Max(contentWidth, contentHeight);
        if (contentMax <= 0.0001f)
        {
            return Gem.RestScale;
        }

        return targetSize / contentMax;
    }

    public void SetNormalVisual(Gem.GemType type, GemVisual visual)
    {
        switch (type)
        {
            case Gem.GemType.Red:
                red = visual;
                break;
            case Gem.GemType.Blue:
                blue = visual;
                break;
            case Gem.GemType.Green:
                green = visual;
                break;
            case Gem.GemType.Yellow:
                yellow = visual;
                break;
            case Gem.GemType.Purple:
                purple = visual;
                break;
            case Gem.GemType.Orange:
                orange = visual;
                break;
        }
    }

    public void SetSpecialVisual(SpecialGemType special, GemVisual visual)
    {
        switch (special)
        {
            case SpecialGemType.RocketHorizontal:
                rocketHorizontal = visual;
                break;
            case SpecialGemType.RocketVertical:
                rocketVertical = visual;
                break;
            case SpecialGemType.Bomb:
                bomb = visual;
                break;
            case SpecialGemType.RoyalOrb:
                royalOrb = visual;
                break;
        }
    }

    public void SetTargetSizes(float normalSize, float specialSize)
    {
        normalTargetSize = normalSize;
        specialTargetSize = specialSize;
    }
}
