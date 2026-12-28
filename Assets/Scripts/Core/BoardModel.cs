using System;

public sealed class BoardModel
{
    public int Width { get; }
    public int Height { get; }

    private readonly Gem.GemType?[,] colors;
    private readonly SpecialGemType[,] specials;

    public BoardModel(int width, int height)
    {
        if (width <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(width));
        }

        if (height <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(height));
        }

        Width = width;
        Height = height;
        colors = new Gem.GemType?[width, height];
        specials = new SpecialGemType[width, height];
    }

    public Gem.GemType? GetColor(int x, int y)
    {
        return colors[x, y];
    }

    public SpecialGemType GetSpecial(int x, int y)
    {
        return specials[x, y];
    }

    public bool IsEmpty(int x, int y)
    {
        return !colors[x, y].HasValue && specials[x, y] != SpecialGemType.RoyalOrb;
    }

    public bool IsInside(int x, int y)
    {
        return x >= 0 && y >= 0 && x < Width && y < Height;
    }

    public void SetCell(int x, int y, Gem.GemType? color, SpecialGemType special)
    {
        colors[x, y] = color;
        specials[x, y] = special;
        if (special == SpecialGemType.RoyalOrb && !color.HasValue)
        {
            colors[x, y] = Gem.GemType.Red;
        }
    }

    public void ClearCell(int x, int y)
    {
        colors[x, y] = null;
        specials[x, y] = SpecialGemType.None;
    }

    public void Swap(int firstX, int firstY, int secondX, int secondY)
    {
        Gem.GemType? color = colors[firstX, firstY];
        SpecialGemType special = specials[firstX, firstY];
        colors[firstX, firstY] = colors[secondX, secondY];
        specials[firstX, firstY] = specials[secondX, secondY];
        colors[secondX, secondY] = color;
        specials[secondX, secondY] = special;
    }

    public Gem.GemType?[,] CopyColors()
    {
        Gem.GemType?[,] copy = new Gem.GemType?[Width, Height];
        for (int x = 0; x < Width; x++)
        {
            for (int y = 0; y < Height; y++)
            {
                copy[x, y] = GetMatchColor(x, y);
            }
        }

        return copy;
    }

    public SpecialGemType[,] CopySpecials()
    {
        SpecialGemType[,] copy = new SpecialGemType[Width, Height];
        for (int x = 0; x < Width; x++)
        {
            for (int y = 0; y < Height; y++)
            {
                copy[x, y] = specials[x, y];
            }
        }

        return copy;
    }

    public Gem.GemType? GetMatchColor(int x, int y)
    {
        if (specials[x, y] == SpecialGemType.RoyalOrb)
        {
            return null;
        }

        return colors[x, y];
    }

    public BoardModel Clone()
    {
        BoardModel clone = new BoardModel(Width, Height);
        for (int x = 0; x < Width; x++)
        {
            for (int y = 0; y < Height; y++)
            {
                clone.colors[x, y] = colors[x, y];
                clone.specials[x, y] = specials[x, y];
            }
        }

        return clone;
    }

    public int CountColor(Gem.GemType color)
    {
        int count = 0;
        for (int x = 0; x < Width; x++)
        {
            for (int y = 0; y < Height; y++)
            {
                if (specials[x, y] != SpecialGemType.RoyalOrb && colors[x, y] == color)
                {
                    count++;
                }
            }
        }

        return count;
    }

    public Gem.GemType GetMostCommonColor()
    {
        int bestCount = -1;
        Gem.GemType best = Gem.GemType.Red;
        for (int i = 0; i < GemPalette.TypeCount; i++)
        {
            Gem.GemType color = GemPalette.FromIndex(i);
            int count = CountColor(color);
            if (count > bestCount)
            {
                bestCount = count;
                best = color;
            }
        }

        return best;
    }

    public static BoardModel FromColors(Gem.GemType[,] generated)
    {
        int width = generated.GetLength(0);
        int height = generated.GetLength(1);
        BoardModel model = new BoardModel(width, height);
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                model.SetCell(x, y, generated[x, y], SpecialGemType.None);
            }
        }

        return model;
    }
}
