using System;

[Serializable]
public sealed class ObjectiveDefinition
{
    public ObjectiveType type = ObjectiveType.ReachScore;
    public int target = 1;
    public Gem.GemType color = Gem.GemType.Red;
    public SpecialObjectiveKind specialKind = SpecialObjectiveKind.Rocket;

    public ObjectiveDefinition()
    {
    }

    public ObjectiveDefinition(ObjectiveType type, int target)
    {
        this.type = type;
        this.target = target;
    }

    public static ObjectiveDefinition ReachScore(int target)
    {
        return new ObjectiveDefinition(ObjectiveType.ReachScore, target);
    }

    public static ObjectiveDefinition CollectColor(Gem.GemType color, int target)
    {
        return new ObjectiveDefinition(ObjectiveType.CollectColor, target)
        {
            color = color
        };
    }

    public static ObjectiveDefinition ActivateSpecial(SpecialObjectiveKind specialKind, int target)
    {
        return new ObjectiveDefinition(ObjectiveType.ActivateSpecialGem, target)
        {
            specialKind = specialKind
        };
    }

    public static ObjectiveDefinition ClearIce(int target)
    {
        return new ObjectiveDefinition(ObjectiveType.ClearIce, target);
    }

    public bool MatchesSpecial(SpecialGemType special)
    {
        switch (specialKind)
        {
            case SpecialObjectiveKind.Rocket:
                return SpecialGemRules.IsRocket(special);
            case SpecialObjectiveKind.Bomb:
                return special == SpecialGemType.Bomb;
            case SpecialObjectiveKind.RoyalOrb:
                return special == SpecialGemType.RoyalOrb;
            default:
                return false;
        }
    }

    public string Describe()
    {
        switch (type)
        {
            case ObjectiveType.ReachScore:
                return $"Score {target}";
            case ObjectiveType.CollectColor:
                return $"Collect {color} {target}";
            case ObjectiveType.ActivateSpecialGem:
                return $"Activate {specialKind} {target}";
            case ObjectiveType.ClearIce:
                return $"Clear Ice {target}";
            default:
                return type.ToString();
        }
    }
}
