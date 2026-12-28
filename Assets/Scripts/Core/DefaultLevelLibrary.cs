public static class DefaultLevelLibrary
{
    public const int LevelCount = 10;

    public static LevelDefinition[] CreateAll()
    {
        LevelDefinition[] levels = new LevelDefinition[LevelCount];
        for (int i = 0; i < LevelCount; i++)
        {
            levels[i] = Create(i + 1);
        }

        return levels;
    }

    public static LevelDefinition Create(int levelId)
    {
        switch (levelId)
        {
            case 1:
                return CreateLevel(1, "First Spark", 30, 500, 900, 1400,
                    ObjectiveDefinition.ReachScore(500));
            case 2:
                return CreateLevel(2, "Ruby Harvest", 28, 400, 800, 1200,
                    ObjectiveDefinition.CollectColor(Gem.GemType.Red, 20));
            case 3:
                return CreateLevel(3, "Twin Tide", 28, 500, 900, 1400,
                    ObjectiveDefinition.CollectColor(Gem.GemType.Blue, 20),
                    ObjectiveDefinition.CollectColor(Gem.GemType.Green, 15));
            case 4:
                return CreateLevel(4, "Castle Glow", 26, 1500, 2200, 3000,
                    ObjectiveDefinition.ReachScore(1500));
            case 5:
                return CreateLevel(5, "Royal Garden", 25, 600, 1100, 1700,
                    ObjectiveDefinition.CollectColor(Gem.GemType.Purple, 30),
                    ObjectiveDefinition.CollectColor(Gem.GemType.Yellow, 20));
            case 6:
                return CreateLevel(6, "Crown Score", 25, 2500, 3400, 4500,
                    ObjectiveDefinition.ReachScore(2500));
            case 7:
                return CreateLevel(7, "Rocket Drill", 24, 700, 1200, 1800,
                    ObjectiveDefinition.ActivateSpecial(SpecialObjectiveKind.Rocket, 3));
            case 8:
                return CreateLevel(8, "Bomb Study", 24, 800, 1400, 2100,
                    ObjectiveDefinition.ActivateSpecial(SpecialObjectiveKind.Bomb, 3));
            case 9:
                return CreateLevel(9, "Orb Ritual", 22, 900, 1500, 2300,
                    ObjectiveDefinition.ActivateSpecial(SpecialObjectiveKind.RoyalOrb, 2));
            case 10:
                return CreateLevel(10, "Throne Trial", 25, 4000, 5200, 6800,
                    ObjectiveDefinition.ReachScore(4000),
                    ObjectiveDefinition.CollectColor(Gem.GemType.Red, 35));
            default:
                return CreateLevel(1, "First Spark", 30, 500, 900, 1400,
                    ObjectiveDefinition.ReachScore(500));
        }
    }

    private static LevelDefinition CreateLevel(
        int id,
        string name,
        int moves,
        int star1,
        int star2,
        int star3,
        params ObjectiveDefinition[] objectives)
    {
        return new LevelDefinition
        {
            levelId = id,
            levelName = name,
            boardWidth = 8,
            boardHeight = 8,
            availableColors = LevelDefinition.DefaultColors(),
            startingMoves = moves,
            objectives = objectives,
            starScore1 = star1,
            starScore2 = star2,
            starScore3 = star3,
            useDeterministicSeed = false,
            seed = 1000 + id
        };
    }
}
