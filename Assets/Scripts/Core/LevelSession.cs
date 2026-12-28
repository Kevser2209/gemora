using System;

public sealed class LevelSession
{
    public LevelDefinition Level { get; private set; }
    public GameState State { get; private set; } = GameState.Initializing;
    public ScoreModel Score { get; private set; }
    public ObjectiveTracker Objectives { get; } = new ObjectiveTracker();
    public int AwardedStars { get; private set; }

    public event Action<GameState> StateChanged;

    public void Begin(LevelDefinition level, ScoreConfig scoreConfig = null)
    {
        Level = level ?? throw new ArgumentNullException(nameof(level));
        if (!level.IsValid())
        {
            throw new InvalidOperationException("Cannot begin an invalid level.");
        }

        ScoreConfig config = scoreConfig ?? new ScoreConfig();
        config.startingMoves = level.startingMoves;
        Score = new ScoreModel(config);
        Objectives.Load(level.objectives);
        AwardedStars = 0;
        SetState(GameState.Playing);
    }

    public bool TryConsumeMove()
    {
        if (State != GameState.Playing || Score == null)
        {
            return false;
        }

        return Score.TryConsumeMove();
    }

    public void NotifyResolutionStarted()
    {
        if (State == GameState.Playing)
        {
            SetState(GameState.Resolving);
        }
    }

    public GameState EvaluateAfterResolution()
    {
        if (State != GameState.Resolving || Score == null)
        {
            return State;
        }

        GameState outcome = LevelOutcomeEvaluator.Evaluate(true, Objectives.AreAllComplete(), Score.RemainingMoves);
        if (outcome == GameState.Won)
        {
            AwardedStars = StarCalculator.Calculate(true, Score.Score, Level);
        }
        else
        {
            AwardedStars = 0;
        }

        SetState(outcome);
        return State;
    }

    public void Restart()
    {
        if (Level == null)
        {
            return;
        }

        Begin(Level);
    }

    public bool CanAcceptInput()
    {
        return State == GameState.Playing;
    }

    private void SetState(GameState state)
    {
        if (State == state)
        {
            return;
        }

        State = state;
        StateChanged?.Invoke(State);
    }
}
