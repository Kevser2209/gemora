using UnityEngine;

[CreateAssetMenu(menuName = "Gemora/Level Data", fileName = "LevelData")]
public sealed class LevelData : ScriptableObject
{
    public int levelId = 1;
    public string levelName = "Level";
    public int boardWidth = 8;
    public int boardHeight = 8;
    public Gem.GemType[] availableColors = LevelDefinition.DefaultColors();
    public int startingMoves = 30;
    public ObjectiveDefinition[] objectives;
    public ObstaclePlacement[] obstacles;
    public int starScore1 = 500;
    public int starScore2 = 1000;
    public int starScore3 = 1500;
    public bool useDeterministicSeed;
    public int seed;

    public LevelDefinition ToDefinition()
    {
        return new LevelDefinition
        {
            levelId = levelId,
            levelName = levelName,
            boardWidth = boardWidth,
            boardHeight = boardHeight,
            availableColors = availableColors != null && availableColors.Length > 0
                ? availableColors
                : LevelDefinition.DefaultColors(),
            startingMoves = startingMoves,
            objectives = objectives ?? new ObjectiveDefinition[0],
            obstacles = ObstacleBoard.ClonePlacements(obstacles),
            starScore1 = starScore1,
            starScore2 = starScore2,
            starScore3 = starScore3,
            useDeterministicSeed = useDeterministicSeed,
            seed = seed
        };
    }

    public void Apply(LevelDefinition definition)
    {
        if (definition == null)
        {
            return;
        }

        levelId = definition.levelId;
        levelName = definition.levelName;
        boardWidth = definition.boardWidth;
        boardHeight = definition.boardHeight;
        availableColors = definition.availableColors;
        startingMoves = definition.startingMoves;
        objectives = definition.objectives;
        obstacles = ObstacleBoard.ClonePlacements(definition.obstacles);
        starScore1 = definition.starScore1;
        starScore2 = definition.starScore2;
        starScore3 = definition.starScore3;
        useDeterministicSeed = definition.useDeterministicSeed;
        seed = definition.seed;
    }
}
