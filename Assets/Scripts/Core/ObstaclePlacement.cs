using System;

[Serializable]
public sealed class ObstaclePlacement
{
    public int x;
    public int y;
    public ObstacleType type = ObstacleType.Ice;
    public int durability = 1;

    public ObstaclePlacement()
    {
    }

    public ObstaclePlacement(int x, int y, ObstacleType type, int durability)
    {
        this.x = x;
        this.y = y;
        this.type = type;
        this.durability = durability;
    }

    public ObstaclePlacement Clone()
    {
        return new ObstaclePlacement(x, y, type, durability);
    }

    public static ObstaclePlacement Ice(int x, int y, int durability)
    {
        return new ObstaclePlacement(x, y, ObstacleType.Ice, durability);
    }
}
