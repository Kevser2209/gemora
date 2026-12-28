using NUnit.Framework;
using UnityEngine;

public class LevelSystemTests
{
    [Test]
    public void LevelDefinition_RejectsMissingObjectivesAndInvalidMoves()
    {
        LevelDefinition level = DefaultLevelLibrary.Create(1);
        Assert.IsTrue(level.IsValid());

        level.startingMoves = 0;
        Assert.IsFalse(level.IsValid());

        level = DefaultLevelLibrary.Create(1);
        level.objectives = new ObjectiveDefinition[0];
        Assert.IsFalse(level.IsValid());
    }

    [Test]
    public void LevelData_RoundTripsDefinitionAndValidates()
    {
        LevelData asset = ScriptableObject.CreateInstance<LevelData>();
        LevelDefinition source = DefaultLevelLibrary.Create(3);
        asset.Apply(source);

        LevelDefinition restored = asset.ToDefinition();
        Assert.AreEqual(source.levelId, restored.levelId);
        Assert.AreEqual(source.startingMoves, restored.startingMoves);
        Assert.AreEqual(2, restored.objectives.Length);
        Assert.IsTrue(restored.IsValid());
        Assert.IsTrue(restored.UsesColor(Gem.GemType.Blue));
        Assert.IsTrue(restored.UsesColor(Gem.GemType.Green));

        Object.DestroyImmediate(asset);
    }

    [Test]
    public void DefaultLibrary_ContainsTenPlayableLevelsWithExistingColors()
    {
        LevelDefinition[] levels = DefaultLevelLibrary.CreateAll();
        Assert.AreEqual(10, levels.Length);

        for (int i = 0; i < levels.Length; i++)
        {
            Assert.IsTrue(levels[i].IsValid(), $"Level {levels[i].levelId} is invalid.");
            Assert.AreEqual(8, levels[i].boardWidth);
            Assert.AreEqual(8, levels[i].boardHeight);
            Assert.AreEqual(6, levels[i].availableColors.Length);
        }

        Assert.AreEqual(30, levels[0].startingMoves);
        Assert.AreEqual(ObjectiveType.ReachScore, levels[0].objectives[0].type);
        Assert.AreEqual(500, levels[0].objectives[0].target);
        Assert.AreEqual(20, levels[1].objectives[0].target);
        Assert.AreEqual(Gem.GemType.Red, levels[1].objectives[0].color);
        Assert.AreEqual(2, levels[9].objectives.Length);
    }
}
