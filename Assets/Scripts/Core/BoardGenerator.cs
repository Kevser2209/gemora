using System;

/// <summary>
/// Builds an initial match-free type grid. Fill order matches the original
/// prototype: columns from left to right, cells from bottom to top.
/// </summary>
public static class BoardGenerator
{
    public const int DefaultMaxAttemptsPerCell = 32;

    public static Gem.GemType[,] Generate(
        int width,
        int height,
        Random random,
        int maxAttemptsPerCell = DefaultMaxAttemptsPerCell)
    {
        if (width <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(width));
        }

        if (height <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(height));
        }

        if (random == null)
        {
            throw new ArgumentNullException(nameof(random));
        }

        Gem.GemType[,] board = new Gem.GemType[width, height];
        Gem.GemType?[,] working = new Gem.GemType?[width, height];

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Gem.GemType type = ChooseSafeType(working, x, y, random, maxAttemptsPerCell);
                board[x, y] = type;
                working[x, y] = type;
            }
        }

        return board;
    }

    public static Gem.GemType ChooseSafeType(
        Gem.GemType?[,] board,
        int x,
        int y,
        Random random,
        int maxAttemptsPerCell = DefaultMaxAttemptsPerCell)
    {
        for (int attempt = 0; attempt < maxAttemptsPerCell; attempt++)
        {
            Gem.GemType candidate = GemPalette.FromIndex(random.Next(GemPalette.TypeCount));
            if (!MatchDetector.WouldCreateMatchWithLeftAndBelow(board, x, y, candidate))
            {
                return candidate;
            }
        }

        for (int i = 0; i < GemPalette.TypeCount; i++)
        {
            Gem.GemType candidate = GemPalette.FromIndex(i);
            if (!MatchDetector.WouldCreateMatchWithLeftAndBelow(board, x, y, candidate))
            {
                return candidate;
            }
        }

        return GemPalette.FromIndex(random.Next(GemPalette.TypeCount));
    }

    public static Gem.GemType NextRandomType(Random random)
    {
        if (random == null)
        {
            throw new ArgumentNullException(nameof(random));
        }

        return GemPalette.FromIndex(random.Next(GemPalette.TypeCount));
    }
}
