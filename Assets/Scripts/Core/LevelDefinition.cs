using System;
using System.Collections.Generic;

[Serializable]
public sealed class LevelDefinition
{
    public int levelId = 1;
    public string levelName = "Level";
    public int boardWidth = 8;
    public int boardHeight = 8;
    public Gem.GemType[] availableColors = DefaultColors();
    public int startingMoves = 30;
    public ObjectiveDefinition[] objectives = Array.Empty<ObjectiveDefinition>();
    public ObstaclePlacement[] obstacles = Array.Empty<ObstaclePlacement>();
    public int starScore1 = 500;
    public int starScore2 = 1000;
    public int starScore3 = 1500;
    public bool useDeterministicSeed;
    public int seed;

    public static Gem.GemType[] DefaultColors()
    {
        return new[]
        {
            Gem.GemType.Red,
            Gem.GemType.Blue,
            Gem.GemType.Green,
            Gem.GemType.Yellow,
            Gem.GemType.Purple,
            Gem.GemType.Orange
        };
    }

    public List<string> Validate()
    {
        List<string> errors = new List<string>();

        if (levelId <= 0)
        {
            errors.Add("Level ID must be greater than zero.");
        }

        if (string.IsNullOrWhiteSpace(levelName))
        {
            errors.Add("Level name is required.");
        }

        if (boardWidth <= 0 || boardHeight <= 0)
        {
            errors.Add("Board size must be positive.");
        }

        if (availableColors == null || availableColors.Length == 0)
        {
            errors.Add("At least one gem color is required.");
        }
        else
        {
            for (int i = 0; i < availableColors.Length; i++)
            {
                int colorIndex = (int)availableColors[i];
                if (colorIndex < 0 || colorIndex >= GemPalette.TypeCount)
                {
                    errors.Add("Available colors must use the existing gem palette.");
                    break;
                }
            }
        }

        if (startingMoves <= 0)
        {
            errors.Add("Starting moves must be greater than zero.");
        }

        if (objectives == null || objectives.Length == 0)
        {
            errors.Add("At least one objective is required.");
        }
        else
        {
            for (int i = 0; i < objectives.Length; i++)
            {
                ObjectiveDefinition objective = objectives[i];
                if (objective == null)
                {
                    errors.Add("Objective entries cannot be null.");
                    continue;
                }

                if (objective.target <= 0)
                {
                    errors.Add("Objective targets must be greater than zero.");
                }
            }
        }

        if (starScore1 <= 0 || starScore2 < starScore1 || starScore3 < starScore2)
        {
            errors.Add("Star score thresholds must be positive and non-decreasing.");
        }

        errors.AddRange(ObstacleBoard.ValidatePlacements(boardWidth, boardHeight, obstacles));
        ValidateObstacleObjectives(errors);
        return errors;
    }

    private void ValidateObstacleObjectives(List<string> errors)
    {
        if (objectives == null)
        {
            return;
        }

        int iceCount = ObstacleBoard.CountPlacements(obstacles, ObstacleType.Ice);
        for (int i = 0; i < objectives.Length; i++)
        {
            ObjectiveDefinition objective = objectives[i];
            if (objective == null || objective.type != ObjectiveType.ClearIce)
            {
                continue;
            }

            if (objective.target > iceCount)
            {
                errors.Add("ClearIce target cannot exceed the configured ice cell count.");
            }
        }
    }

    public bool IsValid()
    {
        return Validate().Count == 0;
    }

    public bool UsesColor(Gem.GemType color)
    {
        if (availableColors == null)
        {
            return false;
        }

        for (int i = 0; i < availableColors.Length; i++)
        {
            if (availableColors[i] == color)
            {
                return true;
            }
        }

        return false;
    }
}
