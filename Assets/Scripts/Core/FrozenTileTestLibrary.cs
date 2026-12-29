public static class FrozenTileTestLibrary
{
    public const int BoardSize = 8;
    public const int StartingMoves = 30;
    public const int IceCellCount = 12;
    public const int ClearIceTarget = 12;
    public const int DevelopmentLevelId = 9001;

    // Documented 8x8 layout:
    // Ice 1: (0,0) (7,0) (0,7) (7,7)
    // Ice 2: (2,2) (5,2) (2,5) (5,5)
    // Ice 3: (3,3) (4,3) (3,4) (4,4)
    public static ObstaclePlacement[] CreateLayout()
    {
        return new[]
        {
            ObstaclePlacement.Ice(0, 0, 1),
            ObstaclePlacement.Ice(7, 0, 1),
            ObstaclePlacement.Ice(0, 7, 1),
            ObstaclePlacement.Ice(7, 7, 1),
            ObstaclePlacement.Ice(2, 2, 2),
            ObstaclePlacement.Ice(5, 2, 2),
            ObstaclePlacement.Ice(2, 5, 2),
            ObstaclePlacement.Ice(5, 5, 2),
            ObstaclePlacement.Ice(3, 3, 3),
            ObstaclePlacement.Ice(4, 3, 3),
            ObstaclePlacement.Ice(3, 4, 3),
            ObstaclePlacement.Ice(4, 4, 3)
        };
    }

    public static LevelDefinition Create()
    {
        return new LevelDefinition
        {
            levelId = DevelopmentLevelId,
            levelName = "Frozen Tile Test",
            boardWidth = BoardSize,
            boardHeight = BoardSize,
            availableColors = LevelDefinition.DefaultColors(),
            startingMoves = StartingMoves,
            objectives = new[] { ObjectiveDefinition.ClearIce(ClearIceTarget) },
            obstacles = CreateLayout(),
            starScore1 = 500,
            starScore2 = 900,
            starScore3 = 1400,
            useDeterministicSeed = true,
            seed = 5211
        };
    }
}
