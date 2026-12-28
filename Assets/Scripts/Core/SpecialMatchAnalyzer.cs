using System.Collections.Generic;
using UnityEngine;

public readonly struct SpecialCreation
{
    public readonly int X;
    public readonly int Y;
    public readonly SpecialGemType Special;
    public readonly Gem.GemType Color;

    public SpecialCreation(int x, int y, SpecialGemType special, Gem.GemType color)
    {
        X = x;
        Y = y;
        Special = special;
        Color = color;
    }
}

public static class SpecialMatchAnalyzer
{
    public static void Analyze(
        BoardModel board,
        bool[,] matchedCells,
        List<MatchDetector.MatchGroup> groups,
        Vector2Int? preferredA,
        Vector2Int? preferredB,
        List<SpecialCreation> creations)
    {
        creations.Clear();
        if (board == null || matchedCells == null || groups == null)
        {
            return;
        }

        bool[,] visited = new bool[board.Width, board.Height];
        List<Vector2Int> cluster = new List<Vector2Int>(16);

        for (int x = 0; x < board.Width; x++)
        {
            for (int y = 0; y < board.Height; y++)
            {
                if (!matchedCells[x, y] || visited[x, y])
                {
                    continue;
                }

                CollectCluster(board, matchedCells, visited, x, y, cluster);
                if (TryCreateSpecial(board, groups, cluster, preferredA, preferredB, out SpecialCreation creation))
                {
                    creations.Add(creation);
                }
            }
        }
    }

    public static bool IsLOrTShape(List<MatchDetector.MatchGroup> groups, List<Vector2Int> cluster)
    {
        bool hasHorizontal = false;
        bool hasVertical = false;
        HashSet<Vector2Int> clusterSet = new HashSet<Vector2Int>(cluster);

        for (int i = 0; i < groups.Count; i++)
        {
            MatchDetector.MatchGroup group = groups[i];
            if (!GroupBelongsToCluster(group, clusterSet))
            {
                continue;
            }

            if (group.IsHorizontal)
            {
                hasHorizontal = true;
            }
            else
            {
                hasVertical = true;
            }
        }

        return hasHorizontal && hasVertical;
    }

    private static bool TryCreateSpecial(
        BoardModel board,
        List<MatchDetector.MatchGroup> groups,
        List<Vector2Int> cluster,
        Vector2Int? preferredA,
        Vector2Int? preferredB,
        out SpecialCreation creation)
    {
        creation = default;
        if (cluster.Count < 4)
        {
            return false;
        }

        HashSet<Vector2Int> clusterSet = new HashSet<Vector2Int>(cluster);
        int longest = 0;
        bool longestHorizontal = true;
        Vector2Int longestStart = cluster[0];
        bool hasFour = false;
        bool fourHorizontal = true;
        Vector2Int fourStart = cluster[0];

        for (int i = 0; i < groups.Count; i++)
        {
            MatchDetector.MatchGroup group = groups[i];
            if (!GroupBelongsToCluster(group, clusterSet))
            {
                continue;
            }

            if (group.Length > longest)
            {
                longest = group.Length;
                longestHorizontal = group.IsHorizontal;
                longestStart = group.Start;
            }

            if (group.Length == 4)
            {
                hasFour = true;
                fourHorizontal = group.IsHorizontal;
                fourStart = group.Start;
            }
        }

        Gem.GemType color = board.GetColor(cluster[0].x, cluster[0].y) ?? Gem.GemType.Red;
        SpecialGemType special;
        Vector2Int fallback;

        if (longest >= 5)
        {
            special = SpecialGemType.RoyalOrb;
            fallback = GetRunCenter(longestStart, longest, longestHorizontal);
        }
        else if (IsLOrTShape(groups, cluster))
        {
            special = SpecialGemType.Bomb;
            fallback = FindIntersection(groups, clusterSet);
        }
        else if (hasFour || longest == 4)
        {
            special = fourHorizontal || longestHorizontal
                ? SpecialGemType.RocketHorizontal
                : SpecialGemType.RocketVertical;
            if (longest == 4)
            {
                special = longestHorizontal
                    ? SpecialGemType.RocketHorizontal
                    : SpecialGemType.RocketVertical;
                fallback = GetRunCenter(longestStart, longest, longestHorizontal);
            }
            else
            {
                fallback = GetRunCenter(fourStart, 4, fourHorizontal);
            }
        }
        else
        {
            return false;
        }

        Vector2Int spawn = ChooseSpawnCell(clusterSet, preferredA, preferredB, fallback);
        creation = new SpecialCreation(spawn.x, spawn.y, special, color);
        return true;
    }

    private static Vector2Int ChooseSpawnCell(
        HashSet<Vector2Int> cluster,
        Vector2Int? preferredA,
        Vector2Int? preferredB,
        Vector2Int fallback)
    {
        if (preferredB.HasValue && cluster.Contains(preferredB.Value))
        {
            return preferredB.Value;
        }

        if (preferredA.HasValue && cluster.Contains(preferredA.Value))
        {
            return preferredA.Value;
        }

        if (cluster.Contains(fallback))
        {
            return fallback;
        }

        foreach (Vector2Int cell in cluster)
        {
            return cell;
        }

        return fallback;
    }

    private static Vector2Int FindIntersection(List<MatchDetector.MatchGroup> groups, HashSet<Vector2Int> cluster)
    {
        for (int i = 0; i < groups.Count; i++)
        {
            MatchDetector.MatchGroup horizontal = groups[i];
            if (!horizontal.IsHorizontal || !GroupBelongsToCluster(horizontal, cluster))
            {
                continue;
            }

            for (int h = 0; h < horizontal.Length; h++)
            {
                Vector2Int cell = new Vector2Int(horizontal.Start.x + h, horizontal.Start.y);
                for (int j = 0; j < groups.Count; j++)
                {
                    MatchDetector.MatchGroup vertical = groups[j];
                    if (vertical.IsHorizontal || !GroupBelongsToCluster(vertical, cluster))
                    {
                        continue;
                    }

                    if (cell.x == vertical.Start.x &&
                        cell.y >= vertical.Start.y &&
                        cell.y < vertical.Start.y + vertical.Length)
                    {
                        return cell;
                    }
                }
            }
        }

        foreach (Vector2Int cell in cluster)
        {
            return cell;
        }

        return Vector2Int.zero;
    }

    private static Vector2Int GetRunCenter(Vector2Int start, int length, bool horizontal)
    {
        int offset = length / 2;
        return horizontal
            ? new Vector2Int(start.x + offset, start.y)
            : new Vector2Int(start.x, start.y + offset);
    }

    private static bool GroupBelongsToCluster(MatchDetector.MatchGroup group, HashSet<Vector2Int> cluster)
    {
        Vector2Int first = group.Start;
        return cluster.Contains(first);
    }

    private static void CollectCluster(
        BoardModel board,
        bool[,] matchedCells,
        bool[,] visited,
        int startX,
        int startY,
        List<Vector2Int> cluster)
    {
        cluster.Clear();
        Queue<Vector2Int> queue = new Queue<Vector2Int>();
        queue.Enqueue(new Vector2Int(startX, startY));
        visited[startX, startY] = true;
        Gem.GemType? color = board.GetMatchColor(startX, startY);

        while (queue.Count > 0)
        {
            Vector2Int cell = queue.Dequeue();
            cluster.Add(cell);
            TryEnqueue(board, matchedCells, visited, queue, cell.x + 1, cell.y, color);
            TryEnqueue(board, matchedCells, visited, queue, cell.x - 1, cell.y, color);
            TryEnqueue(board, matchedCells, visited, queue, cell.x, cell.y + 1, color);
            TryEnqueue(board, matchedCells, visited, queue, cell.x, cell.y - 1, color);
        }
    }

    private static void TryEnqueue(
        BoardModel board,
        bool[,] matchedCells,
        bool[,] visited,
        Queue<Vector2Int> queue,
        int x,
        int y,
        Gem.GemType? color)
    {
        if (!board.IsInside(x, y) || visited[x, y] || !matchedCells[x, y])
        {
            return;
        }

        if (board.GetMatchColor(x, y) != color)
        {
            return;
        }

        visited[x, y] = true;
        queue.Enqueue(new Vector2Int(x, y));
    }
}
