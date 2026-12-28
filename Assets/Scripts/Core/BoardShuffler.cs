using System;
using System.Collections.Generic;

public static class BoardShuffler
{
    public const int DefaultMaxAttempts = 40;

    public static bool TryShuffle(BoardModel board, System.Random random, bool[,] scratchMask, int maxAttempts = DefaultMaxAttempts)
    {
        if (board == null)
        {
            throw new ArgumentNullException(nameof(board));
        }

        if (random == null)
        {
            throw new ArgumentNullException(nameof(random));
        }

        if (scratchMask == null)
        {
            throw new ArgumentNullException(nameof(scratchMask));
        }

        if (maxAttempts <= 0)
        {
            return false;
        }

        BoardModel original = board.Clone();
        List<CellState> inventory = CollectCells(original);
        List<CellState> remaining = new List<CellState>(inventory.Count);
        List<int> candidateIndices = new List<int>(inventory.Count);
        BoardModel working = new BoardModel(board.Width, board.Height);

        for (int attempt = 0; attempt < maxAttempts; attempt++)
        {
            remaining.Clear();
            remaining.AddRange(inventory);

            if (!TryPlaceMatchFreeBoard(working, remaining, candidateIndices, random, scratchMask))
            {
                continue;
            }

            if (!IsPlayable(working, scratchMask))
            {
                continue;
            }

            CopyBoard(working, board);
            return true;
        }

        CopyBoard(original, board);
        return false;
    }

    public static bool IsPlayable(BoardModel board, bool[,] scratchMask)
    {
        if (board == null || scratchMask == null)
        {
            return false;
        }

        return !MatchDetector.HasAnyMatch(board.CopyColors(), board.CopySpecials(), scratchMask) &&
               ValidMoveFinder.HasAnyValidMove(board, scratchMask);
    }

    private static bool TryPlaceMatchFreeBoard(
        BoardModel working,
        List<CellState> remaining,
        List<int> candidateIndices,
        System.Random random,
        bool[,] scratchMask)
    {
        ClearBoard(working);

        for (int x = 0; x < working.Width; x++)
        {
            for (int y = 0; y < working.Height; y++)
            {
                candidateIndices.Clear();
                for (int i = 0; i < remaining.Count; i++)
                {
                    if (!WouldCreateMatch(working, x, y, remaining[i]))
                    {
                        candidateIndices.Add(i);
                    }
                }

                if (candidateIndices.Count == 0)
                {
                    return false;
                }

                int pick = candidateIndices[random.Next(candidateIndices.Count)];
                CellState chosen = remaining[pick];
                remaining.RemoveAt(pick);
                PlaceCell(working, x, y, chosen);
            }
        }

        return remaining.Count == 0 &&
               !MatchDetector.HasAnyMatch(working.CopyColors(), working.CopySpecials(), scratchMask);
    }

    private static bool WouldCreateMatch(BoardModel working, int x, int y, CellState cell)
    {
        if (cell.Special == SpecialGemType.RoyalOrb || !cell.Color.HasValue)
        {
            return false;
        }

        PlaceCell(working, x, y, cell);
        bool createsMatch = MatchDetector.WouldCreateMatch(working.CopyColors(), x, y, cell.Color.Value);
        working.ClearCell(x, y);
        return createsMatch;
    }

    private static List<CellState> CollectCells(BoardModel board)
    {
        List<CellState> cells = new List<CellState>(board.Width * board.Height);
        for (int x = 0; x < board.Width; x++)
        {
            for (int y = 0; y < board.Height; y++)
            {
                cells.Add(new CellState(board.GetColor(x, y), board.GetSpecial(x, y)));
            }
        }

        return cells;
    }

    private static void PlaceCell(BoardModel board, int x, int y, CellState cell)
    {
        if (!cell.Color.HasValue && cell.Special != SpecialGemType.RoyalOrb)
        {
            board.ClearCell(x, y);
        }
        else
        {
            board.SetCell(x, y, cell.Color, cell.Special);
        }
    }

    private static void CopyBoard(BoardModel source, BoardModel destination)
    {
        for (int x = 0; x < source.Width; x++)
        {
            for (int y = 0; y < source.Height; y++)
            {
                PlaceCell(destination, x, y, new CellState(source.GetColor(x, y), source.GetSpecial(x, y)));
            }
        }
    }

    private static void ClearBoard(BoardModel board)
    {
        for (int x = 0; x < board.Width; x++)
        {
            for (int y = 0; y < board.Height; y++)
            {
                board.ClearCell(x, y);
            }
        }
    }

    private readonly struct CellState
    {
        public readonly Gem.GemType? Color;
        public readonly SpecialGemType Special;

        public CellState(Gem.GemType? color, SpecialGemType special)
        {
            Color = color;
            Special = special;
        }
    }
}
