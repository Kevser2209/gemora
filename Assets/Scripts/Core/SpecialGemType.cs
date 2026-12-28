public enum SpecialGemType
{
    None = 0,
    RocketHorizontal = 1,
    RocketVertical = 2,
    Bomb = 3,
    RoyalOrb = 4
}

public static class SpecialGemRules
{
    public static bool IsSpecial(SpecialGemType special)
    {
        return special != SpecialGemType.None;
    }

    public static bool IsRocket(SpecialGemType special)
    {
        return special == SpecialGemType.RocketHorizontal ||
               special == SpecialGemType.RocketVertical;
    }

    public static int CreationPriority(SpecialGemType special)
    {
        switch (special)
        {
            case SpecialGemType.RoyalOrb:
                return 3;
            case SpecialGemType.Bomb:
                return 2;
            case SpecialGemType.RocketHorizontal:
            case SpecialGemType.RocketVertical:
                return 1;
            default:
                return 0;
        }
    }
}
