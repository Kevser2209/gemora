using System;

[Serializable]
public sealed class ScoreConfig
{
    public int baseScorePerGem = 10;
    public int rocketBonus = 40;
    public int bombBonus = 70;
    public int orbBonus = 120;
    public int startingMoves = 30;
}

public sealed class ScoreModel
{
    private readonly ScoreConfig config;

    public int Score { get; private set; }
    public int Combo { get; private set; }
    public int RemainingMoves { get; private set; }

    public event Action<int> ScoreChanged;
    public event Action<int> ComboChanged;
    public event Action<int> MovesChanged;

    public ScoreModel(ScoreConfig config)
    {
        this.config = config ?? new ScoreConfig();
        RemainingMoves = this.config.startingMoves;
    }

    public void Reset(int startingMoves)
    {
        Score = 0;
        Combo = 0;
        RemainingMoves = Math.Max(0, startingMoves);
        ScoreChanged?.Invoke(Score);
        ComboChanged?.Invoke(Combo);
        MovesChanged?.Invoke(RemainingMoves);
    }

    public bool TryConsumeMove()
    {
        if (RemainingMoves <= 0)
        {
            return false;
        }

        RemainingMoves--;
        MovesChanged?.Invoke(RemainingMoves);
        return true;
    }

    public int RegisterClear(int gemCount, int cascadeIndex, int specialBonus)
    {
        int combo = Math.Max(1, cascadeIndex);
        if (Combo != combo)
        {
            Combo = combo;
            ComboChanged?.Invoke(Combo);
        }

        int gained = Math.Max(0, gemCount) * config.baseScorePerGem * combo + Math.Max(0, specialBonus) * combo;
        if (gained > 0)
        {
            Score += gained;
            ScoreChanged?.Invoke(Score);
        }

        return gained;
    }

    public int GetSpecialBonus(SpecialGemType special)
    {
        switch (special)
        {
            case SpecialGemType.RocketHorizontal:
            case SpecialGemType.RocketVertical:
                return config.rocketBonus;
            case SpecialGemType.Bomb:
                return config.bombBonus;
            case SpecialGemType.RoyalOrb:
                return config.orbBonus;
            default:
                return 0;
        }
    }

    public void ResetCombo()
    {
        if (Combo == 0)
        {
            return;
        }

        Combo = 0;
        ComboChanged?.Invoke(Combo);
    }
}
