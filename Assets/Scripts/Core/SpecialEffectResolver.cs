using System.Collections.Generic;
using UnityEngine;

public readonly struct SpecialActivation
{
    public readonly int X;
    public readonly int Y;
    public readonly SpecialGemType Special;
    public readonly Gem.GemType? OrbTargetColor;

    public SpecialActivation(int x, int y, SpecialGemType special, Gem.GemType? orbTargetColor)
    {
        X = x;
        Y = y;
        Special = special;
        OrbTargetColor = orbTargetColor;
    }
}

public static class SpecialEffectResolver
{
    public const int DefaultBombRadius = 1;
    public const int CombinedBombRadius = 2;

    public static bool IsSpecialSwap(SpecialGemType first, SpecialGemType second)
    {
        return SpecialGemRules.IsSpecial(first) || SpecialGemRules.IsSpecial(second);
    }

    public static void ResolveSwap(
        BoardModel board,
        int firstX,
        int firstY,
        int secondX,
        int secondY,
        int bombRadius,
        HashSet<Vector2Int> clearCells,
        List<SpecialActivation> activations)
    {
        clearCells.Clear();
        activations.Clear();

        SpecialGemType first = board.GetSpecial(firstX, firstY);
        SpecialGemType second = board.GetSpecial(secondX, secondY);

        if (SpecialGemRules.IsSpecial(first) && SpecialGemRules.IsSpecial(second))
        {
            ResolveCombination(board, firstX, firstY, first, secondX, secondY, second, bombRadius, clearCells, activations);
            return;
        }

        if (SpecialGemRules.IsSpecial(first))
        {
            Gem.GemType? target = first == SpecialGemType.RoyalOrb ? board.GetColor(secondX, secondY) : null;
            EnqueueActivation(board, firstX, firstY, first, target, bombRadius, clearCells, activations);
            return;
        }

        if (SpecialGemRules.IsSpecial(second))
        {
            Gem.GemType? target = second == SpecialGemType.RoyalOrb ? board.GetColor(firstX, firstY) : null;
            EnqueueActivation(board, secondX, secondY, second, target, bombRadius, clearCells, activations);
        }
    }

    public static void ResolveChain(
        BoardModel board,
        HashSet<Vector2Int> clearCells,
        List<SpecialActivation> activations,
        int bombRadius)
    {
        HashSet<int> activated = new HashSet<int>();
        Queue<SpecialActivation> queue = new Queue<SpecialActivation>();
        List<SpecialActivation> uniqueActivations = new List<SpecialActivation>();

        for (int i = 0; i < activations.Count; i++)
        {
            queue.Enqueue(activations[i]);
        }

        EnqueueSpecialsFromCells(board, clearCells, null, queue);

        while (queue.Count > 0)
        {
            SpecialActivation activation = queue.Dequeue();
            int key = Pack(activation.X, activation.Y, board.Width);
            if (!activated.Add(key))
            {
                continue;
            }

            uniqueActivations.Add(activation);
            CollectActivationCells(board, activation, bombRadius, clearCells);
            EnqueueSpecialsFromCells(board, clearCells, activation.OrbTargetColor, queue);
        }

        activations.Clear();
        activations.AddRange(uniqueActivations);
    }

    public static void CollectActivationCells(
        BoardModel board,
        SpecialActivation activation,
        int bombRadius,
        HashSet<Vector2Int> clearCells)
    {
        switch (activation.Special)
        {
            case SpecialGemType.RocketHorizontal:
                CollectRow(board, activation.Y, clearCells);
                break;
            case SpecialGemType.RocketVertical:
                CollectColumn(board, activation.X, clearCells);
                break;
            case SpecialGemType.Bomb:
                CollectArea(board, activation.X, activation.Y, bombRadius, clearCells);
                break;
            case SpecialGemType.RoyalOrb:
                CollectColor(board, activation.OrbTargetColor ?? board.GetMostCommonColor(), clearCells);
                clearCells.Add(new Vector2Int(activation.X, activation.Y));
                break;
        }
    }

    public static void CollectRow(BoardModel board, int y, HashSet<Vector2Int> clearCells)
    {
        for (int x = 0; x < board.Width; x++)
        {
            if (!board.IsEmpty(x, y))
            {
                clearCells.Add(new Vector2Int(x, y));
            }
        }
    }

    public static void CollectColumn(BoardModel board, int x, HashSet<Vector2Int> clearCells)
    {
        for (int y = 0; y < board.Height; y++)
        {
            if (!board.IsEmpty(x, y))
            {
                clearCells.Add(new Vector2Int(x, y));
            }
        }
    }

    public static void CollectArea(BoardModel board, int centerX, int centerY, int radius, HashSet<Vector2Int> clearCells)
    {
        for (int x = centerX - radius; x <= centerX + radius; x++)
        {
            for (int y = centerY - radius; y <= centerY + radius; y++)
            {
                if (board.IsInside(x, y) && !board.IsEmpty(x, y))
                {
                    clearCells.Add(new Vector2Int(x, y));
                }
            }
        }
    }

    public static void CollectColor(BoardModel board, Gem.GemType color, HashSet<Vector2Int> clearCells)
    {
        for (int x = 0; x < board.Width; x++)
        {
            for (int y = 0; y < board.Height; y++)
            {
                if (board.GetSpecial(x, y) != SpecialGemType.RoyalOrb && board.GetColor(x, y) == color)
                {
                    clearCells.Add(new Vector2Int(x, y));
                }
            }
        }
    }

    public static void CollectBoard(BoardModel board, HashSet<Vector2Int> clearCells)
    {
        for (int x = 0; x < board.Width; x++)
        {
            for (int y = 0; y < board.Height; y++)
            {
                if (!board.IsEmpty(x, y))
                {
                    clearCells.Add(new Vector2Int(x, y));
                }
            }
        }
    }

    private static void ResolveCombination(
        BoardModel board,
        int firstX,
        int firstY,
        SpecialGemType first,
        int secondX,
        int secondY,
        SpecialGemType second,
        int bombRadius,
        HashSet<Vector2Int> clearCells,
        List<SpecialActivation> activations)
    {
        int originX = secondX;
        int originY = secondY;

        if (first == SpecialGemType.RoyalOrb && second == SpecialGemType.RoyalOrb)
        {
            CollectBoard(board, clearCells);
            activations.Add(new SpecialActivation(firstX, firstY, first, null));
            activations.Add(new SpecialActivation(secondX, secondY, second, null));
            return;
        }

        if (first == SpecialGemType.RoyalOrb || second == SpecialGemType.RoyalOrb)
        {
            bool firstIsOrb = first == SpecialGemType.RoyalOrb;
            int orbX = firstIsOrb ? firstX : secondX;
            int orbY = firstIsOrb ? firstY : secondY;
            int partnerX = firstIsOrb ? secondX : firstX;
            int partnerY = firstIsOrb ? secondY : firstY;
            SpecialGemType partner = firstIsOrb ? second : first;
            Gem.GemType color = board.GetColor(partnerX, partnerY) ?? board.GetMostCommonColor();

            ConvertColorToSpecial(board, color, partner, clearCells, activations);
            clearCells.Add(new Vector2Int(orbX, orbY));
            clearCells.Add(new Vector2Int(partnerX, partnerY));
            activations.Add(new SpecialActivation(orbX, orbY, SpecialGemType.RoyalOrb, color));
            ResolveChain(board, clearCells, activations, bombRadius);
            return;
        }

        bool firstRocket = SpecialGemRules.IsRocket(first);
        bool secondRocket = SpecialGemRules.IsRocket(second);
        bool firstBomb = first == SpecialGemType.Bomb;
        bool secondBomb = second == SpecialGemType.Bomb;

        if (firstRocket && secondRocket)
        {
            CollectRow(board, originY, clearCells);
            CollectColumn(board, originX, clearCells);
        }
        else if ((firstRocket && secondBomb) || (firstBomb && secondRocket))
        {
            for (int offset = -1; offset <= 1; offset++)
            {
                if (originY + offset >= 0 && originY + offset < board.Height)
                {
                    CollectRow(board, originY + offset, clearCells);
                }

                if (originX + offset >= 0 && originX + offset < board.Width)
                {
                    CollectColumn(board, originX + offset, clearCells);
                }
            }
        }
        else if (firstBomb && secondBomb)
        {
            CollectArea(board, originX, originY, CombinedBombRadius, clearCells);
        }

        activations.Add(new SpecialActivation(firstX, firstY, first, null));
        activations.Add(new SpecialActivation(secondX, secondY, second, null));
        ResolveChain(board, clearCells, activations, bombRadius);
    }

    private static void ConvertColorToSpecial(
        BoardModel board,
        Gem.GemType color,
        SpecialGemType partner,
        HashSet<Vector2Int> clearCells,
        List<SpecialActivation> activations)
    {
        for (int x = 0; x < board.Width; x++)
        {
            for (int y = 0; y < board.Height; y++)
            {
                if (board.GetSpecial(x, y) == SpecialGemType.RoyalOrb || board.GetColor(x, y) != color)
                {
                    continue;
                }

                SpecialGemType converted = partner;
                if (SpecialGemRules.IsRocket(partner))
                {
                    converted = ((x + y) % 2 == 0)
                        ? SpecialGemType.RocketHorizontal
                        : SpecialGemType.RocketVertical;
                }

                board.SetCell(x, y, color, converted);
                activations.Add(new SpecialActivation(x, y, converted, color));
                clearCells.Add(new Vector2Int(x, y));
            }
        }
    }

    private static void EnqueueActivation(
        BoardModel board,
        int x,
        int y,
        SpecialGemType special,
        Gem.GemType? orbTarget,
        int bombRadius,
        HashSet<Vector2Int> clearCells,
        List<SpecialActivation> activations)
    {
        activations.Add(new SpecialActivation(x, y, special, orbTarget));
        CollectActivationCells(board, activations[0], bombRadius, clearCells);
        ResolveChain(board, clearCells, activations, bombRadius);
    }

    private static void EnqueueSpecialsFromCells(
        BoardModel board,
        HashSet<Vector2Int> clearCells,
        Gem.GemType? orbTarget,
        Queue<SpecialActivation> queue)
    {
        Vector2Int[] snapshot = new Vector2Int[clearCells.Count];
        clearCells.CopyTo(snapshot);
        for (int i = 0; i < snapshot.Length; i++)
        {
            TryQueueSpecialAt(board, snapshot[i].x, snapshot[i].y, orbTarget, queue);
        }
    }

    private static void TryQueueSpecialAt(
        BoardModel board,
        int x,
        int y,
        Gem.GemType? orbTarget,
        Queue<SpecialActivation> queue)
    {
        if (!board.IsInside(x, y))
        {
            return;
        }

        SpecialGemType special = board.GetSpecial(x, y);
        if (!SpecialGemRules.IsSpecial(special))
        {
            return;
        }

        Gem.GemType? target = special == SpecialGemType.RoyalOrb
            ? orbTarget ?? board.GetMostCommonColor()
            : (Gem.GemType?)null;
        queue.Enqueue(new SpecialActivation(x, y, special, target));
    }

    private static int Pack(int x, int y, int width)
    {
        return y * width + x;
    }
}
