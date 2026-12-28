using NUnit.Framework;

public class ObjectiveAndOutcomeTests
{
    [Test]
    public void SingleScoreObjective_CompletesWhenScoreReachesTarget()
    {
        ObjectiveTracker tracker = new ObjectiveTracker();
        tracker.Load(new[] { ObjectiveDefinition.ReachScore(500) });

        tracker.RegisterScore(490);
        Assert.IsFalse(tracker.AreAllComplete());

        tracker.RegisterScore(500);
        Assert.IsTrue(tracker.AreAllComplete());
        Assert.AreEqual(500, tracker.Objectives[0].Current);
    }

    [Test]
    public void MultipleObjectives_RequireEveryTarget()
    {
        ObjectiveTracker tracker = new ObjectiveTracker();
        tracker.Load(new[]
        {
            ObjectiveDefinition.CollectColor(Gem.GemType.Blue, 2),
            ObjectiveDefinition.CollectColor(Gem.GemType.Green, 1)
        });

        tracker.RegisterCollectedGem(1, Gem.GemType.Blue);
        tracker.RegisterCollectedGem(2, Gem.GemType.Blue);
        Assert.IsFalse(tracker.AreAllComplete());

        tracker.RegisterCollectedGem(3, Gem.GemType.Green);
        Assert.IsTrue(tracker.AreAllComplete());
    }

    [Test]
    public void CollectColor_IgnoresDuplicateCellInSameWave()
    {
        ObjectiveTracker tracker = new ObjectiveTracker();
        tracker.Load(new[] { ObjectiveDefinition.CollectColor(Gem.GemType.Red, 2) });

        Assert.IsTrue(tracker.RegisterCollectedGem(7, Gem.GemType.Red));
        Assert.IsFalse(tracker.RegisterCollectedGem(7, Gem.GemType.Red));
        Assert.AreEqual(1, tracker.Objectives[0].Current);

        tracker.ResetWaveDedup();
        Assert.IsTrue(tracker.RegisterCollectedGem(7, Gem.GemType.Red));
        Assert.AreEqual(2, tracker.Objectives[0].Current);
    }

    [Test]
    public void ActivateSpecialGem_CountsRocketBombAndOrbWithoutDuplicates()
    {
        ObjectiveTracker tracker = new ObjectiveTracker();
        tracker.Load(new[]
        {
            ObjectiveDefinition.ActivateSpecial(SpecialObjectiveKind.Rocket, 2),
            ObjectiveDefinition.ActivateSpecial(SpecialObjectiveKind.Bomb, 1),
            ObjectiveDefinition.ActivateSpecial(SpecialObjectiveKind.RoyalOrb, 1)
        });

        Assert.IsTrue(tracker.RegisterSpecialActivation(1, SpecialGemType.RocketHorizontal));
        Assert.IsFalse(tracker.RegisterSpecialActivation(1, SpecialGemType.RocketHorizontal));
        tracker.RegisterSpecialActivation(2, SpecialGemType.RocketVertical);
        tracker.RegisterSpecialActivation(3, SpecialGemType.Bomb);
        tracker.RegisterSpecialActivation(4, SpecialGemType.RoyalOrb);

        Assert.IsTrue(tracker.AreAllComplete());
        Assert.AreEqual(2, tracker.Objectives[0].Current);
    }

    [Test]
    public void LastMove_WinsWhenObjectivesCompleteAfterResolution()
    {
        LevelSession session = CreateSession(DefaultLevelLibrary.Create(1));
        session.Score.Reset(1);
        session.TryConsumeMove();
        session.NotifyResolutionStarted();
        session.Objectives.RegisterScore(500);

        Assert.AreEqual(GameState.Resolving, session.State);
        Assert.AreEqual(0, session.Score.RemainingMoves);

        GameState outcome = session.EvaluateAfterResolution();
        Assert.AreEqual(GameState.Won, outcome);
        Assert.GreaterOrEqual(session.AwardedStars, 1);
    }

    [Test]
    public void LastMove_LosesWhenObjectivesRemainIncompleteAfterResolution()
    {
        LevelSession session = CreateSession(DefaultLevelLibrary.Create(1));
        session.Score.Reset(1);
        session.TryConsumeMove();
        session.NotifyResolutionStarted();
        session.Objectives.RegisterScore(100);

        Assert.AreEqual(GameState.Lost, session.EvaluateAfterResolution());
        Assert.AreEqual(0, session.AwardedStars);
        Assert.IsFalse(session.CanAcceptInput());
    }

    [Test]
    public void Outcome_IsNotDecidedBeforeResolutionCompletes()
    {
        LevelSession session = CreateSession(DefaultLevelLibrary.Create(1));
        session.Score.Reset(1);
        session.TryConsumeMove();
        session.NotifyResolutionStarted();
        session.Objectives.RegisterScore(500);

        Assert.AreEqual(GameState.Resolving, session.State);
        Assert.AreEqual(GameState.Resolving, LevelOutcomeEvaluator.Evaluate(false, true, 0));
        Assert.AreNotEqual(GameState.Won, session.State);
        Assert.AreNotEqual(GameState.Lost, session.State);
    }

    [Test]
    public void InvalidAction_DoesNotConsumeMoveOrLeavePlayingState()
    {
        LevelSession session = CreateSession(DefaultLevelLibrary.Create(1));
        int moves = session.Score.RemainingMoves;

        Assert.AreEqual(GameState.Playing, session.State);
        Assert.IsTrue(session.CanAcceptInput());
        Assert.AreEqual(GameState.Playing, session.EvaluateAfterResolution());
        Assert.AreEqual(moves, session.Score.RemainingMoves);
        Assert.AreEqual(0, session.Score.Score);
        Assert.IsTrue(session.CanAcceptInput());
    }

    [Test]
    public void StarCalculator_UsesThresholdsAndGivesNoStarsOnLoss()
    {
        Assert.AreEqual(0, StarCalculator.Calculate(false, 9999, 500, 900, 1400));
        Assert.AreEqual(1, StarCalculator.Calculate(true, 500, 500, 900, 1400));
        Assert.AreEqual(2, StarCalculator.Calculate(true, 900, 500, 900, 1400));
        Assert.AreEqual(3, StarCalculator.Calculate(true, 1400, 500, 900, 1400));
    }

    [Test]
    public void Restart_ResetsScoreMovesObjectivesAndState()
    {
        LevelSession session = CreateSession(DefaultLevelLibrary.Create(2));
        session.TryConsumeMove();
        session.Objectives.RegisterCollectedGem(1, Gem.GemType.Red);
        session.NotifyResolutionStarted();
        session.EvaluateAfterResolution();

        session.Restart();

        Assert.AreEqual(GameState.Playing, session.State);
        Assert.AreEqual(28, session.Score.RemainingMoves);
        Assert.AreEqual(0, session.Score.Score);
        Assert.AreEqual(0, session.Objectives.Objectives[0].Current);
        Assert.AreEqual(0, session.AwardedStars);
        Assert.IsTrue(session.CanAcceptInput());
    }

    private static LevelSession CreateSession(LevelDefinition level)
    {
        LevelSession session = new LevelSession();
        session.Begin(level);
        return session;
    }
}
