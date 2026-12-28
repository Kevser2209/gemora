using System;
using NUnit.Framework;

public class BoardGeneratorTests
{
    [Test]
    public void Generate_CreatesEightByEightBoard()
    {
        Gem.GemType[,] board = BoardGenerator.Generate(8, 8, new Random(12345));

        Assert.AreEqual(8, board.GetLength(0));
        Assert.AreEqual(8, board.GetLength(1));
    }

    [Test]
    public void Generate_UsesOnlySixGemTypes()
    {
        Gem.GemType[,] board = BoardGenerator.Generate(8, 8, new Random(99));
        bool[] seen = new bool[GemPalette.TypeCount];

        for (int x = 0; x < 8; x++)
        {
            for (int y = 0; y < 8; y++)
            {
                int index = (int)board[x, y];
                Assert.GreaterOrEqual(index, 0);
                Assert.Less(index, GemPalette.TypeCount);
                seen[index] = true;
            }
        }
    }

    [Test]
    public void Generate_ProducesNoInitialMatches_ForMultipleSeeds()
    {
        bool[,] mask = new bool[8, 8];

        for (int seed = 0; seed < 40; seed++)
        {
            Gem.GemType[,] generated = BoardGenerator.Generate(8, 8, new Random(seed));
            Gem.GemType?[,] board = ToNullable(generated);

            Assert.IsFalse(
                MatchDetector.HasAnyMatch(board, mask),
                $"Initial board contained a match for seed {seed}.");
        }
    }

    [Test]
    public void ChooseSafeType_AvoidsLeftAndBelowMatches()
    {
        Gem.GemType?[,] board = new Gem.GemType?[8, 8];
        board[0, 0] = Gem.GemType.Red;
        board[1, 0] = Gem.GemType.Red;

        Gem.GemType chosen = BoardGenerator.ChooseSafeType(board, 2, 0, new Random(7));
        Assert.AreNotEqual(Gem.GemType.Red, chosen);
    }

    private static Gem.GemType?[,] ToNullable(Gem.GemType[,] source)
    {
        int width = source.GetLength(0);
        int height = source.GetLength(1);
        Gem.GemType?[,] board = new Gem.GemType?[width, height];

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                board[x, y] = source[x, y];
            }
        }

        return board;
    }
}
