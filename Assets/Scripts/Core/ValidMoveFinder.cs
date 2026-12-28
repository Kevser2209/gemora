using System.Collections.Generic;
using UnityEngine;

public readonly struct BoardMove
{
    public readonly Vector2Int From;
    public readonly Vector2Int To;

    public BoardMove(Vector2Int from, Vector2Int to)
    {
        From = from;
        To = to;
    }
}

public static class ValidMoveFinder
{
    public static bool HasAnyValidMove(BoardModel board, bool[,] scratchMask)
    {
        return TryFindMove(board, scratchMask, out _);
    }

    public static bool TryFindMove(BoardModel board, bool[,] scratchMask, out BoardMove move)
    {
        move = default;
        if (board == null)
        {
            return false;
        }

        for (int x = 0; x < board.Width; x++)
        {
            for (int y = 0; y < board.Height; y++)
            {
                if (TryMove(board, scratchMask, x, y, x + 1, y, out move) ||
                    TryMove(board, scratchMask, x, y, x, y + 1, out move))
                {
                    return true;
                }
            }
        }

        return false;
    }

    public static bool IsValidMove(BoardModel board, int firstX, int firstY, int secondX, int secondY, bool[,] scratchMask)
    {
        if (board == null ||
            !board.IsInside(firstX, firstY) ||
            !board.IsInside(secondX, secondY) ||
            !MatchDetector.AreAdjacent(firstX, firstY, secondX, secondY) ||
            board.IsEmpty(firstX, firstY) ||
            board.IsEmpty(secondX, secondY))
        {
            return false;
        }

        SpecialGemType first = board.GetSpecial(firstX, firstY);
        SpecialGemType second = board.GetSpecial(secondX, secondY);
        if (SpecialEffectResolver.IsSpecialSwap(first, second))
        {
            return true;
        }

        BoardModel clone = board.Clone();
        clone.Swap(firstX, firstY, secondX, secondY);
        return MatchDetector.HasAnyMatch(clone.CopyColors(), clone.CopySpecials(), scratchMask);
    }

    public static bool IsDeadlocked(BoardModel board, bool[,] scratchMask)
    {
        return !HasAnyValidMove(board, scratchMask);
    }

    private static bool TryMove(
        BoardModel board,
        bool[,] scratchMask,
        int firstX,
        int firstY,
        int secondX,
        int secondY,
        out BoardMove move)
    {
        move = default;
        if (!IsValidMove(board, firstX, firstY, secondX, secondY, scratchMask))
        {
            return false;
        }

        move = new BoardMove(new Vector2Int(firstX, firstY), new Vector2Int(secondX, secondY));
        return true;
    }
}
