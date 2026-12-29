using System.Collections.Generic;
using UnityEngine;

public static class ObstacleResolution
{
    public static List<ObstacleDamageResult> ApplyWaveDamage(
        ObstacleBoard obstacles,
        IEnumerable<Vector2Int> affectedCells,
        HashSet<int> waveDamagedCells)
    {
        List<ObstacleDamageResult> results = new List<ObstacleDamageResult>();
        if (obstacles == null || affectedCells == null || waveDamagedCells == null)
        {
            return results;
        }

        foreach (Vector2Int cell in affectedCells)
        {
            int key = ObstacleBoard.Pack(cell.x, cell.y);
            if (!waveDamagedCells.Add(key))
            {
                continue;
            }

            ObstacleDamageResult result = obstacles.Damage(cell.x, cell.y);
            if (result.Applied)
            {
                results.Add(result);
            }
        }

        return results;
    }
}
