using UnityEngine;

public static class GemPalette
{
    public const int TypeCount = 6;

    public static readonly Color32 Red = new Color32(231, 76, 85, 255);
    public static readonly Color32 Blue = new Color32(56, 155, 235, 255);
    public static readonly Color32 Green = new Color32(67, 199, 121, 255);
    public static readonly Color32 Yellow = new Color32(243, 202, 67, 255);
    public static readonly Color32 Purple = new Color32(163, 106, 232, 255);
    public static readonly Color32 Orange = new Color32(243, 148, 66, 255);

    public static Color GetColor(Gem.GemType type)
    {
        switch (type)
        {
            case Gem.GemType.Red:
                return Red;
            case Gem.GemType.Blue:
                return Blue;
            case Gem.GemType.Green:
                return Green;
            case Gem.GemType.Yellow:
                return Yellow;
            case Gem.GemType.Purple:
                return Purple;
            case Gem.GemType.Orange:
                return Orange;
            default:
                return Color.white;
        }
    }

    public static Gem.GemType FromIndex(int index)
    {
        int wrapped = index % TypeCount;
        if (wrapped < 0)
        {
            wrapped += TypeCount;
        }

        return (Gem.GemType)wrapped;
    }
}
