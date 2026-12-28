public static class StarCalculator
{
    public static int Calculate(bool won, int score, int starScore1, int starScore2, int starScore3)
    {
        if (!won)
        {
            return 0;
        }

        if (score >= starScore3)
        {
            return 3;
        }

        if (score >= starScore2)
        {
            return 2;
        }

        return 1;
    }

    public static int Calculate(bool won, int score, LevelDefinition level)
    {
        if (level == null)
        {
            return won ? 1 : 0;
        }

        return Calculate(won, score, level.starScore1, level.starScore2, level.starScore3);
    }
}
