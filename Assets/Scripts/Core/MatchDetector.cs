using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Pure match queries over a type grid. Empty cells are represented by null.
/// Match groups are recorded so later phases can spawn special gems without
/// rewriting detection.
/// </summary>
public static class MatchDetector
{
    public const int MinimumMatchLength = 3;

    public readonly struct MatchGroup
    {
        public readonly bool IsHorizontal;
        public readonly int Length;
        public readonly Vector2Int Start;
        public readonly Gem.GemType Type;

        public MatchGroup(bool isHorizontal, int length, Vector2Int start, Gem.GemType type)
        {
            IsHorizontal = isHorizontal;
            Length = length;
            Start = start;
            Type = type;
        }
    }

    public static bool AreAdjacent(int firstX, int firstY, int secondX, int secondY)
    {
        int xDifference = Mathf.Abs(firstX - secondX);
        int yDifference = Mathf.Abs(firstY - secondY);
        return xDifference + yDifference == 1;
    }

    public static bool WouldCreateMatch(
        Gem.GemType?[,] board,
        int x,
        int y,
        Gem.GemType type)
    {
        int width = board.GetLength(0);
        int height = board.GetLength(1);

        if (!IsInside(x, y, width, height))
        {
            return false;
        }

        int horizontal = 1 + CountDirection(board, x, y, -1, 0, type) + CountDirection(board, x, y, 1, 0, type);
        if (horizontal >= MinimumMatchLength)
        {
            return true;
        }

        int vertical = 1 + CountDirection(board, x, y, 0, -1, type) + CountDirection(board, x, y, 0, 1, type);
        return vertical >= MinimumMatchLength;
    }

    public static bool WouldCreateMatchWithLeftAndBelow(
        Gem.GemType?[,] board,
        int x,
        int y,
        Gem.GemType type)
    {
        if (x >= 2 &&
            board[x - 1, y] == type &&
            board[x - 2, y] == type)
        {
            return true;
        }

        if (y >= 2 &&
            board[x, y - 1] == type &&
            board[x, y - 2] == type)
        {
            return true;
        }

        return false;
    }

    public static void FindMatches(
        Gem.GemType?[,] board,
        bool[,] matchedCells,
        List<MatchGroup> groups)
    {
        FindMatches(board, null, matchedCells, groups);
    }

    public static void FindMatches(
        Gem.GemType?[,] board,
        SpecialGemType[,] specials,
        bool[,] matchedCells,
        List<MatchGroup> groups)
    {
        int width = board.GetLength(0);
        int height = board.GetLength(1);

        ClearMask(matchedCells, width, height);
        groups?.Clear();

        for (int y = 0; y < height; y++)
        {
            int x = 0;
            while (x < width)
            {
                Gem.GemType? type = GetMatchType(board, specials, x, y);
                if (!type.HasValue)
                {
                    x++;
                    continue;
                }

                int runLength = 1;
                while (x + runLength < width && GetMatchType(board, specials, x + runLength, y) == type)
                {
                    runLength++;
                }

                if (runLength >= MinimumMatchLength)
                {
                    for (int i = 0; i < runLength; i++)
                    {
                        matchedCells[x + i, y] = true;
                    }

                    groups?.Add(new MatchGroup(true, runLength, new Vector2Int(x, y), type.Value));
                }

                x += runLength;
            }
        }

        for (int x = 0; x < width; x++)
        {
            int y = 0;
            while (y < height)
            {
                Gem.GemType? type = GetMatchType(board, specials, x, y);
                if (!type.HasValue)
                {
                    y++;
                    continue;
                }

                int runLength = 1;
                while (y + runLength < height && GetMatchType(board, specials, x, y + runLength) == type)
                {
                    runLength++;
                }

                if (runLength >= MinimumMatchLength)
                {
                    for (int i = 0; i < runLength; i++)
                    {
                        matchedCells[x, y + i] = true;
                    }

                    groups?.Add(new MatchGroup(false, runLength, new Vector2Int(x, y), type.Value));
                }

                y += runLength;
            }
        }
    }

    public static bool HasAnyMatch(Gem.GemType?[,] board, bool[,] scratchMask)
    {
        return HasAnyMatch(board, null, scratchMask);
    }

    public static bool HasAnyMatch(Gem.GemType?[,] board, SpecialGemType[,] specials, bool[,] scratchMask)
    {
        FindMatches(board, specials, scratchMask, null);

        int width = board.GetLength(0);
        int height = board.GetLength(1);
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (scratchMask[x, y])
                {
                    return true;
                }
            }
        }

        return false;
    }

    public static int CountMatchedCells(bool[,] matchedCells)
    {
        int width = matchedCells.GetLength(0);
        int height = matchedCells.GetLength(1);
        int count = 0;

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (matchedCells[x, y])
                {
                    count++;
                }
            }
        }

        return count;
    }

    private static int CountDirection(
        Gem.GemType?[,] board,
        int startX,
        int startY,
        int stepX,
        int stepY,
        Gem.GemType type)
    {
        int width = board.GetLength(0);
        int height = board.GetLength(1);
        int count = 0;
        int x = startX + stepX;
        int y = startY + stepY;

        while (IsInside(x, y, width, height) && board[x, y] == type)
        {
            count++;
            x += stepX;
            y += stepY;
        }

        return count;
    }

    private static void ClearMask(bool[,] matchedCells, int width, int height)
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                matchedCells[x, y] = false;
            }
        }
    }

    private static bool IsInside(int x, int y, int width, int height)
    {
        return x >= 0 && y >= 0 && x < width && y < height;
    }

    private static Gem.GemType? GetMatchType(
        Gem.GemType?[,] board,
        SpecialGemType[,] specials,
        int x,
        int y)
    {
        if (specials != null && specials[x, y] == SpecialGemType.RoyalOrb)
        {
            return null;
        }

        return board[x, y];
    }
}
