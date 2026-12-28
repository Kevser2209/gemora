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

        return Generate(width, height, random, LevelDefinition.DefaultColors(), maxAttemptsPerCell);
    }

    public static Gem.GemType[,] Generate(
        int width,
        int height,
        Random random,
        Gem.GemType[] availableColors,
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

        Gem.GemType[] colors = NormalizeColors(availableColors);
        Gem.GemType[,] board = new Gem.GemType[width, height];
        Gem.GemType?[,] working = new Gem.GemType?[width, height];

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Gem.GemType type = ChooseSafeType(working, x, y, random, colors, maxAttemptsPerCell);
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
        return ChooseSafeType(board, x, y, random, LevelDefinition.DefaultColors(), maxAttemptsPerCell);
    }

    public static Gem.GemType ChooseSafeType(
        Gem.GemType?[,] board,
        int x,
        int y,
        Random random,
        Gem.GemType[] availableColors,
        int maxAttemptsPerCell = DefaultMaxAttemptsPerCell)
    {
        Gem.GemType[] colors = NormalizeColors(availableColors);
        for (int attempt = 0; attempt < maxAttemptsPerCell; attempt++)
        {
            Gem.GemType candidate = colors[random.Next(colors.Length)];
            if (!MatchDetector.WouldCreateMatchWithLeftAndBelow(board, x, y, candidate))
            {
                return candidate;
            }
        }

        for (int i = 0; i < colors.Length; i++)
        {
            Gem.GemType candidate = colors[i];
            if (!MatchDetector.WouldCreateMatchWithLeftAndBelow(board, x, y, candidate))
            {
                return candidate;
            }
        }

        return colors[random.Next(colors.Length)];
    }

    public static Gem.GemType NextRandomType(Random random)
    {
        return NextRandomType(random, LevelDefinition.DefaultColors());
    }

    public static Gem.GemType NextRandomType(Random random, Gem.GemType[] availableColors)
    {
        if (random == null)
        {
            throw new ArgumentNullException(nameof(random));
        }

        Gem.GemType[] colors = NormalizeColors(availableColors);
        return colors[random.Next(colors.Length)];
    }

    private static Gem.GemType[] NormalizeColors(Gem.GemType[] availableColors)
    {
        if (availableColors == null || availableColors.Length == 0)
        {
            return LevelDefinition.DefaultColors();
        }

        return availableColors;
    }
}
