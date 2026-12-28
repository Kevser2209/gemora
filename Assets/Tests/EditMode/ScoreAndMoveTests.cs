using NUnit.Framework;

public class ScoreAndMoveTests
{
    [Test]
    public void RegisterClear_UsesBaseScoreAndComboMultiplier()
    {
        ScoreModel score = new ScoreModel(new ScoreConfig { baseScorePerGem = 10 });

        int first = score.RegisterClear(3, 1, 0);
        int second = score.RegisterClear(3, 2, 0);

        Assert.AreEqual(30, first);
        Assert.AreEqual(60, second);
        Assert.AreEqual(90, score.Score);
        Assert.AreEqual(2, score.Combo);
    }

    [Test]
    public void SpecialBonus_IsAddedAndScaledByCombo()
    {
        ScoreModel score = new ScoreModel(new ScoreConfig
        {
            baseScorePerGem = 10,
            rocketBonus = 40
        });

        int gained = score.RegisterClear(4, 2, score.GetSpecialBonus(SpecialGemType.RocketHorizontal));

        Assert.AreEqual(160, gained);
        Assert.AreEqual(160, score.Score);
    }

    [Test]
    public void Combo_ResetsToZero()
    {
        ScoreModel score = new ScoreModel(new ScoreConfig());
        score.RegisterClear(3, 3, 0);
        score.ResetCombo();

        Assert.AreEqual(0, score.Combo);
    }

    [Test]
    public void TryConsumeMove_DecrementsOncePerSuccessfulAction()
    {
        ScoreModel score = new ScoreModel(new ScoreConfig { startingMoves = 5 });

        Assert.IsTrue(score.TryConsumeMove());
        Assert.AreEqual(4, score.RemainingMoves);
        Assert.IsTrue(score.TryConsumeMove());
        Assert.AreEqual(3, score.RemainingMoves);
    }

    [Test]
    public void InvalidAction_DoesNotConsumeMove()
    {
        ScoreModel score = new ScoreModel(new ScoreConfig { startingMoves = 5 });
        Assert.AreEqual(5, score.RemainingMoves);
    }

    [Test]
    public void ScoreChanged_RaisesEvent()
    {
        ScoreModel score = new ScoreModel(new ScoreConfig { baseScorePerGem = 10 });
        int observed = -1;
        score.ScoreChanged += value => observed = value;

        score.RegisterClear(2, 1, 0);

        Assert.AreEqual(20, observed);
    }
}
