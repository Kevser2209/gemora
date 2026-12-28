using NUnit.Framework;
using UnityEngine;

public class MatchDetectorTests
{
    [Test]
    public void AreAdjacent_ReturnsTrue_ForOrthogonalNeighbors()
    {
        Assert.IsTrue(MatchDetector.AreAdjacent(3, 3, 4, 3));
        Assert.IsTrue(MatchDetector.AreAdjacent(3, 3, 3, 2));
    }

    [Test]
    public void AreAdjacent_ReturnsFalse_ForDiagonalOrSameCell()
    {
        Assert.IsFalse(MatchDetector.AreAdjacent(3, 3, 4, 4));
        Assert.IsFalse(MatchDetector.AreAdjacent(3, 3, 3, 3));
        Assert.IsFalse(MatchDetector.AreAdjacent(0, 0, 2, 0));
    }

    [Test]
    public void FindMatches_DetectsHorizontalRunOfThree()
    {
        Gem.GemType?[,] board = CreateEmptyBoard(8, 8);
        board[1, 2] = Gem.GemType.Red;
        board[2, 2] = Gem.GemType.Red;
        board[3, 2] = Gem.GemType.Red;

        bool[,] mask = new bool[8, 8];
        MatchDetector.FindMatches(board, mask, null);

        Assert.AreEqual(3, MatchDetector.CountMatchedCells(mask));
        Assert.IsTrue(mask[1, 2]);
        Assert.IsTrue(mask[2, 2]);
        Assert.IsTrue(mask[3, 2]);
    }

    [Test]
    public void FindMatches_DetectsVerticalRunOfThree()
    {
        Gem.GemType?[,] board = CreateEmptyBoard(8, 8);
        board[4, 0] = Gem.GemType.Blue;
        board[4, 1] = Gem.GemType.Blue;
        board[4, 2] = Gem.GemType.Blue;

        bool[,] mask = new bool[8, 8];
        MatchDetector.FindMatches(board, mask, null);

        Assert.AreEqual(3, MatchDetector.CountMatchedCells(mask));
        Assert.IsTrue(mask[4, 0]);
        Assert.IsTrue(mask[4, 1]);
        Assert.IsTrue(mask[4, 2]);
    }

    [Test]
    public void FindMatches_IncludesEntireHorizontalRunOfFour()
    {
        Gem.GemType?[,] board = CreateEmptyBoard(8, 8);
        board[0, 5] = Gem.GemType.Green;
        board[1, 5] = Gem.GemType.Green;
        board[2, 5] = Gem.GemType.Green;
        board[3, 5] = Gem.GemType.Green;

        bool[,] mask = new bool[8, 8];
        var groups = new System.Collections.Generic.List<MatchDetector.MatchGroup>();
        MatchDetector.FindMatches(board, mask, groups);

        Assert.AreEqual(4, MatchDetector.CountMatchedCells(mask));
        Assert.AreEqual(1, groups.Count);
        Assert.AreEqual(4, groups[0].Length);
        Assert.IsTrue(groups[0].IsHorizontal);
    }

    [Test]
    public void FindMatches_DetectsLShapeAsUnionOfRuns()
    {
        Gem.GemType?[,] board = CreateEmptyBoard(8, 8);
        board[2, 2] = Gem.GemType.Purple;
        board[3, 2] = Gem.GemType.Purple;
        board[4, 2] = Gem.GemType.Purple;
        board[2, 3] = Gem.GemType.Purple;
        board[2, 4] = Gem.GemType.Purple;

        bool[,] mask = new bool[8, 8];
        MatchDetector.FindMatches(board, mask, null);

        Assert.AreEqual(5, MatchDetector.CountMatchedCells(mask));
    }

    [Test]
    public void FindMatches_IgnoresSeparatedPairs()
    {
        Gem.GemType?[,] board = CreateEmptyBoard(8, 8);
        board[0, 0] = Gem.GemType.Orange;
        board[1, 0] = Gem.GemType.Orange;
        board[3, 0] = Gem.GemType.Orange;
        board[3, 1] = Gem.GemType.Orange;

        bool[,] mask = new bool[8, 8];
        MatchDetector.FindMatches(board, mask, null);

        Assert.AreEqual(0, MatchDetector.CountMatchedCells(mask));
    }

    [Test]
    public void WouldCreateMatch_DetectsPotentialHorizontalMatch()
    {
        Gem.GemType?[,] board = CreateEmptyBoard(8, 8);
        board[0, 0] = Gem.GemType.Red;
        board[1, 0] = Gem.GemType.Red;

        Assert.IsTrue(MatchDetector.WouldCreateMatch(board, 2, 0, Gem.GemType.Red));
        Assert.IsFalse(MatchDetector.WouldCreateMatch(board, 2, 0, Gem.GemType.Blue));
    }

    [Test]
    public void Swap_CreatesMatch_WhenAdjacentColorsAlign()
    {
        Gem.GemType?[,] board = CreateCheckerBoard();
        board[0, 0] = Gem.GemType.Red;
        board[1, 0] = Gem.GemType.Blue;
        board[2, 0] = Gem.GemType.Red;
        board[1, 1] = Gem.GemType.Red;

        Swap(board, 1, 0, 1, 1);

        bool[,] mask = new bool[8, 8];
        Assert.IsTrue(MatchDetector.HasAnyMatch(board, mask));
        Assert.IsTrue(mask[0, 0]);
        Assert.IsTrue(mask[1, 0]);
        Assert.IsTrue(mask[2, 0]);
    }

    [Test]
    public void Swap_Reversal_RestoresBoardWithoutMatches()
    {
        Gem.GemType?[,] board = CreateCheckerBoard();
        Gem.GemType? first = board[0, 0];
        Gem.GemType? second = board[1, 0];

        Swap(board, 0, 0, 1, 0);
        Swap(board, 0, 0, 1, 0);

        bool[,] mask = new bool[8, 8];
        Assert.AreEqual(first, board[0, 0]);
        Assert.AreEqual(second, board[1, 0]);
        Assert.IsFalse(MatchDetector.HasAnyMatch(board, mask));
    }

    [Test]
    public void Swap_DoesNotCreateMatch_WhenMoveIsInvalid()
    {
        Gem.GemType?[,] board = CreateCheckerBoard();
        Swap(board, 0, 0, 1, 0);

        bool[,] mask = new bool[8, 8];
        Assert.IsFalse(MatchDetector.HasAnyMatch(board, mask));
    }

    private static Gem.GemType?[,] CreateEmptyBoard(int width, int height)
    {
        return new Gem.GemType?[width, height];
    }

    private static Gem.GemType?[,] CreateCheckerBoard()
    {
        Gem.GemType?[,] board = new Gem.GemType?[8, 8];
        for (int x = 0; x < 8; x++)
        {
            for (int y = 0; y < 8; y++)
            {
                board[x, y] = ((x + y) % 2 == 0) ? Gem.GemType.Yellow : Gem.GemType.Green;
            }
        }

        return board;
    }

    private static void Swap(Gem.GemType?[,] board, int firstX, int firstY, int secondX, int secondY)
    {
        Gem.GemType? temp = board[firstX, firstY];
        board[firstX, firstY] = board[secondX, secondY];
        board[secondX, secondY] = temp;
    }
}
