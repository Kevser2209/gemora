using System;
using System.Collections.Generic;

public readonly struct ObstacleDamageResult
{
    public readonly bool Applied;
    public readonly bool Destroyed;
    public readonly int RemainingDurability;
    public readonly int X;
    public readonly int Y;

    public ObstacleDamageResult(bool applied, bool destroyed, int remainingDurability, int x, int y)
    {
        Applied = applied;
        Destroyed = destroyed;
        RemainingDurability = remainingDurability;
        X = x;
        Y = y;
    }
}

public sealed class ObstacleBoard
{
    public const int MinIceDurability = 1;
    public const int MaxIceDurability = 3;

    private ObstacleType[,] types;
    private int[,] durability;
    private int width;
    private int height;

    public int Width => width;
    public int Height => height;

    public void Load(int boardWidth, int boardHeight, ObstaclePlacement[] placements)
    {
        width = Math.Max(1, boardWidth);
        height = Math.Max(1, boardHeight);
        types = new ObstacleType[width, height];
        durability = new int[width, height];

        if (placements == null)
        {
            return;
        }

        for (int i = 0; i < placements.Length; i++)
        {
            ObstaclePlacement placement = placements[i];
            if (placement == null || placement.type == ObstacleType.None)
            {
                continue;
            }

            if (!IsInside(placement.x, placement.y))
            {
                continue;
            }

            types[placement.x, placement.y] = placement.type;
            durability[placement.x, placement.y] = ClampDurability(placement.type, placement.durability);
        }
    }

    public void Clear()
    {
        if (types == null || durability == null)
        {
            return;
        }

        Array.Clear(types, 0, types.Length);
        Array.Clear(durability, 0, durability.Length);
    }

    public bool HasObstacle(int x, int y)
    {
        return IsInside(x, y) && types[x, y] != ObstacleType.None && durability[x, y] > 0;
    }

    public ObstacleType GetObstacleType(int x, int y)
    {
        return IsInside(x, y) ? types[x, y] : ObstacleType.None;
    }

    public int GetDurability(int x, int y)
    {
        return IsInside(x, y) ? durability[x, y] : 0;
    }

    public int CountObstacles(ObstacleType type)
    {
        if (types == null)
        {
            return 0;
        }

        int count = 0;
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (types[x, y] == type && durability[x, y] > 0)
                {
                    count++;
                }
            }
        }

        return count;
    }

    public ObstacleDamageResult Damage(int x, int y)
    {
        if (!HasObstacle(x, y))
        {
            return new ObstacleDamageResult(false, false, 0, x, y);
        }

        durability[x, y] = Math.Max(0, durability[x, y] - 1);
        bool destroyed = durability[x, y] == 0;
        if (destroyed)
        {
            types[x, y] = ObstacleType.None;
        }

        return new ObstacleDamageResult(true, destroyed, durability[x, y], x, y);
    }

    public bool IsInside(int x, int y)
    {
        return types != null && x >= 0 && y >= 0 && x < width && y < height;
    }

    public static int Pack(int x, int y)
    {
        return (x * 1000) + y;
    }

    public static int ClampDurability(ObstacleType type, int value)
    {
        if (type != ObstacleType.Ice)
        {
            return Math.Max(0, value);
        }

        return Math.Max(MinIceDurability, Math.Min(MaxIceDurability, value));
    }

    public static List<string> ValidatePlacements(int boardWidth, int boardHeight, ObstaclePlacement[] placements)
    {
        List<string> errors = new List<string>();
        if (placements == null || placements.Length == 0)
        {
            return errors;
        }

        HashSet<int> occupied = new HashSet<int>();
        for (int i = 0; i < placements.Length; i++)
        {
            ObstaclePlacement placement = placements[i];
            if (placement == null)
            {
                errors.Add("Obstacle placements cannot be null.");
                continue;
            }

            if (placement.x < 0 || placement.y < 0 || placement.x >= boardWidth || placement.y >= boardHeight)
            {
                errors.Add($"Obstacle coordinate ({placement.x},{placement.y}) is outside the board.");
            }

            if (!occupied.Add(Pack(placement.x, placement.y)))
            {
                errors.Add($"Duplicate obstacle placement at ({placement.x},{placement.y}).");
            }

            if (placement.type == ObstacleType.Ice &&
                (placement.durability < MinIceDurability || placement.durability > MaxIceDurability))
            {
                errors.Add("Ice durability must be between 1 and 3.");
            }

            if (placement.type == ObstacleType.None)
            {
                errors.Add("Obstacle type must be specified.");
            }
        }

        return errors;
    }

    public static int CountPlacements(ObstaclePlacement[] placements, ObstacleType type)
    {
        if (placements == null)
        {
            return 0;
        }

        int count = 0;
        for (int i = 0; i < placements.Length; i++)
        {
            if (placements[i] != null && placements[i].type == type)
            {
                count++;
            }
        }

        return count;
    }

    public static ObstaclePlacement[] ClonePlacements(ObstaclePlacement[] placements)
    {
        if (placements == null || placements.Length == 0)
        {
            return Array.Empty<ObstaclePlacement>();
        }

        ObstaclePlacement[] clone = new ObstaclePlacement[placements.Length];
        for (int i = 0; i < placements.Length; i++)
        {
            clone[i] = placements[i] != null ? placements[i].Clone() : null;
        }

        return clone;
    }
}
