using NUnit.Framework;

public class HintDeadlockShuffleTests
{
    [Test]
    public void ValidMoveDetection_FindsColorSwapThatCreatesMatch()
    {
        BoardModel board = CreateCheckerBoard();
        board.SetCell(0, 0, Gem.GemType.Red, SpecialGemType.None);
        board.SetCell(1, 0, Gem.GemType.Blue, SpecialGemType.None);
        board.SetCell(2, 0, Gem.GemType.Red, SpecialGemType.None);
        board.SetCell(1, 1, Gem.GemType.Red, SpecialGemType.None);

        bool[,] mask = new bool[8, 8];
        Assert.IsTrue(ValidMoveFinder.IsValidMove(board, 1, 0, 1, 1, mask));
    }

    [Test]
    public void ValidMoveDetection_TreatsSpecialSwapAsValid()
    {
        BoardModel board = CreateCheckerBoard();
        board.SetCell(0, 0, Gem.GemType.Red, SpecialGemType.RocketHorizontal);
        bool[,] mask = new bool[8, 8];

        Assert.IsTrue(ValidMoveFinder.IsValidMove(board, 0, 0, 1, 0, mask));
    }

    [Test]
    public void DeadlockDetection_ReturnsTrue_WhenNoMovesRemain()
    {
        BoardModel board = CreateDeadlockedBoard();
        bool[,] mask = new bool[8, 8];

        Assert.IsTrue(ValidMoveFinder.IsDeadlocked(board, mask));
        Assert.IsFalse(MatchDetector.HasAnyMatch(board.CopyColors(), board.CopySpecials(), mask));
    }

    [Test]
    public void Shuffle_ProducesBoardWithoutMatchesAndWithAValidMove()
    {
        BoardModel board = CreateDeadlockedBoard();
        bool[,] mask = new bool[8, 8];

        bool shuffled = BoardShuffler.TryShuffle(board, new System.Random(21), mask, 40);

        Assert.IsTrue(shuffled);
        Assert.IsFalse(MatchDetector.HasAnyMatch(board.CopyColors(), board.CopySpecials(), mask));
        Assert.IsTrue(ValidMoveFinder.HasAnyValidMove(board, mask));
        Assert.IsTrue(BoardShuffler.IsPlayable(board, mask));
    }

    [Test]
    public void Shuffle_IsDeterministic_ForTheSameSeed()
    {
        BoardModel first = CreateDeadlockedBoard();
        BoardModel second = CreateDeadlockedBoard();
        bool[,] mask = new bool[8, 8];

        Assert.IsTrue(BoardShuffler.TryShuffle(first, new System.Random(21), mask, 40));
        Assert.IsTrue(BoardShuffler.TryShuffle(second, new System.Random(21), mask, 40));
        AssertBoardsEqual(first, second);
    }

    [Test]
    public void Shuffle_Succeeds_ForMultipleDeterministicSeeds()
    {
        bool[,] mask = new bool[8, 8];

        for (int seed = 0; seed < 20; seed++)
        {
            BoardModel board = CreateDeadlockedBoard();
            Assert.IsTrue(
                BoardShuffler.TryShuffle(board, new System.Random(seed), mask, 40),
                $"Shuffle failed for seed {seed}.");
            Assert.IsTrue(BoardShuffler.IsPlayable(board, mask), $"Board was not playable for seed {seed}.");
        }
    }

    [Test]
    public void Shuffle_PreservesGemCountsAndSpecialStates()
    {
        BoardModel board = CreateDeadlockedBoard();
        board.SetCell(0, 0, Gem.GemType.Red, SpecialGemType.RocketHorizontal);
        board.SetCell(7, 7, Gem.GemType.Yellow, SpecialGemType.Bomb);
        board.SetCell(3, 4, Gem.GemType.Blue, SpecialGemType.RoyalOrb);
        int[] before = CountColors(board);
        bool[,] mask = new bool[8, 8];

        Assert.IsTrue(BoardShuffler.TryShuffle(board, new System.Random(21), mask, 40));

        int[] after = CountColors(board);
        CollectionAssert.AreEqual(before, after);
        Assert.AreEqual(1, CountSpecial(board, SpecialGemType.RocketHorizontal));
        Assert.AreEqual(1, CountSpecial(board, SpecialGemType.Bomb));
        Assert.AreEqual(1, CountSpecial(board, SpecialGemType.RoyalOrb));
        Assert.AreEqual(8, board.Width);
        Assert.AreEqual(8, board.Height);
        Assert.IsTrue(BoardShuffler.IsPlayable(board, mask));
    }

    [Test]
    public void Shuffle_ReturnsFalse_ForImpossibleSingleColorBoard()
    {
        BoardModel board = CreateFilledBoard(Gem.GemType.Red);
        BoardModel original = board.Clone();
        bool[,] mask = new bool[8, 8];

        bool shuffled = BoardShuffler.TryShuffle(board, new System.Random(21), mask, 40);

        Assert.IsFalse(shuffled);
        Assert.IsFalse(BoardShuffler.IsPlayable(board, mask));
        AssertBoardsEqual(original, board);
    }

    [Test]
    public void Shuffle_ReturnsFalse_WhenAttemptBudgetIsZero()
    {
        BoardModel board = CreateDeadlockedBoard();
        BoardModel original = board.Clone();
        bool[,] mask = new bool[8, 8];

        bool shuffled = BoardShuffler.TryShuffle(board, new System.Random(21), mask, 0);

        Assert.IsFalse(shuffled);
        AssertBoardsEqual(original, board);
        Assert.IsTrue(ValidMoveFinder.IsDeadlocked(board, mask));
    }

    [Test]
    public void Shuffle_DoesNotReportSuccess_WhenRetriesAreBoundedAndInsufficient()
    {
        BoardModel board = CreateFilledBoard(Gem.GemType.Blue);
        bool[,] mask = new bool[8, 8];

        bool shuffled = BoardShuffler.TryShuffle(board, new System.Random(7), mask, 3);

        Assert.IsFalse(shuffled);
        Assert.IsFalse(BoardShuffler.IsPlayable(board, mask));
    }

    private static BoardModel CreateCheckerBoard()
    {
        BoardModel board = new BoardModel(8, 8);
        for (int x = 0; x < 8; x++)
        {
            for (int y = 0; y < 8; y++)
            {
                Gem.GemType color = ((x + y) % 2 == 0) ? Gem.GemType.Yellow : Gem.GemType.Green;
                board.SetCell(x, y, color, SpecialGemType.None);
            }
        }

        return board;
    }

    private static BoardModel CreateDeadlockedBoard()
    {
        BoardModel board = new BoardModel(8, 8);
        Gem.GemType[] colors =
        {
            Gem.GemType.Red,
            Gem.GemType.Blue,
            Gem.GemType.Green,
            Gem.GemType.Yellow
        };

        for (int x = 0; x < 8; x++)
        {
            for (int y = 0; y < 8; y++)
            {
                board.SetCell(x, y, colors[(x + y * 2) % colors.Length], SpecialGemType.None);
            }
        }

        return board;
    }

    private static BoardModel CreateFilledBoard(Gem.GemType color)
    {
        BoardModel board = new BoardModel(8, 8);
        for (int x = 0; x < 8; x++)
        {
            for (int y = 0; y < 8; y++)
            {
                board.SetCell(x, y, color, SpecialGemType.None);
            }
        }

        return board;
    }

    private static int[] CountColors(BoardModel board)
    {
        int[] counts = new int[GemPalette.TypeCount];
        for (int x = 0; x < board.Width; x++)
        {
            for (int y = 0; y < board.Height; y++)
            {
                Gem.GemType? color = board.GetColor(x, y);
                if (color.HasValue)
                {
                    counts[(int)color.Value]++;
                }
            }
        }

        return counts;
    }

    private static int CountSpecial(BoardModel board, SpecialGemType special)
    {
        int count = 0;
        for (int x = 0; x < board.Width; x++)
        {
            for (int y = 0; y < board.Height; y++)
            {
                if (board.GetSpecial(x, y) == special)
                {
                    count++;
                }
            }
        }

        return count;
    }

    private static void AssertBoardsEqual(BoardModel expected, BoardModel actual)
    {
        Assert.AreEqual(expected.Width, actual.Width);
        Assert.AreEqual(expected.Height, actual.Height);
        for (int x = 0; x < expected.Width; x++)
        {
            for (int y = 0; y < expected.Height; y++)
            {
                Assert.AreEqual(expected.GetColor(x, y), actual.GetColor(x, y), $"Color mismatch at {x},{y}.");
                Assert.AreEqual(expected.GetSpecial(x, y), actual.GetSpecial(x, y), $"Special mismatch at {x},{y}.");
            }
        }
    }
}
