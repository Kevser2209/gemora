public static class LevelOutcomeEvaluator
{
    public static GameState Evaluate(bool resolutionComplete, bool objectivesComplete, int remainingMoves)
    {
        if (!resolutionComplete)
        {
            return GameState.Resolving;
        }

        if (objectivesComplete)
        {
            return GameState.Won;
        }

        if (remainingMoves <= 0)
        {
            return GameState.Lost;
        }

        return GameState.Playing;
    }
}
