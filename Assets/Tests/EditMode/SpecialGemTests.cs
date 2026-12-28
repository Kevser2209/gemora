using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class SpecialGemTests
{
    [Test]
    public void FourHorizontalMatch_CreatesHorizontalRocket()
    {
        BoardModel board = CreateEmptyBoard();
        FillRun(board, 1, 2, 4, true, Gem.GemType.Red);

        List<SpecialCreation> creations = Analyze(board, new Vector2Int(2, 2), new Vector2Int(3, 2));

        Assert.AreEqual(1, creations.Count);
        Assert.AreEqual(SpecialGemType.RocketHorizontal, creations[0].Special);
        Assert.AreEqual(3, creations[0].X);
        Assert.AreEqual(2, creations[0].Y);
    }

    [Test]
    public void FourVerticalMatch_CreatesVerticalRocket()
    {
        BoardModel board = CreateEmptyBoard();
        FillRun(board, 4, 1, 4, false, Gem.GemType.Blue);

        List<SpecialCreation> creations = Analyze(board, null, new Vector2Int(4, 3));

        Assert.AreEqual(1, creations.Count);
        Assert.AreEqual(SpecialGemType.RocketVertical, creations[0].Special);
        Assert.AreEqual(4, creations[0].X);
        Assert.AreEqual(3, creations[0].Y);
    }

    [Test]
    public void FiveMatch_CreatesRoyalOrb()
    {
        BoardModel board = CreateEmptyBoard();
        FillRun(board, 0, 0, 5, true, Gem.GemType.Green);

        List<SpecialCreation> creations = Analyze(board, null, new Vector2Int(2, 0));

        Assert.AreEqual(1, creations.Count);
        Assert.AreEqual(SpecialGemType.RoyalOrb, creations[0].Special);
    }

    [Test]
    public void LShape_CreatesBomb()
    {
        BoardModel board = CreateEmptyBoard();
        board.SetCell(2, 2, Gem.GemType.Purple, SpecialGemType.None);
        board.SetCell(3, 2, Gem.GemType.Purple, SpecialGemType.None);
        board.SetCell(4, 2, Gem.GemType.Purple, SpecialGemType.None);
        board.SetCell(2, 3, Gem.GemType.Purple, SpecialGemType.None);
        board.SetCell(2, 4, Gem.GemType.Purple, SpecialGemType.None);

        List<SpecialCreation> creations = Analyze(board, null, new Vector2Int(2, 2));

        Assert.AreEqual(1, creations.Count);
        Assert.AreEqual(SpecialGemType.Bomb, creations[0].Special);
        Assert.AreEqual(2, creations[0].X);
        Assert.AreEqual(2, creations[0].Y);
    }

    [Test]
    public void TShape_CreatesBomb()
    {
        BoardModel board = CreateEmptyBoard();
        board.SetCell(1, 3, Gem.GemType.Orange, SpecialGemType.None);
        board.SetCell(2, 3, Gem.GemType.Orange, SpecialGemType.None);
        board.SetCell(3, 3, Gem.GemType.Orange, SpecialGemType.None);
        board.SetCell(2, 4, Gem.GemType.Orange, SpecialGemType.None);
        board.SetCell(2, 5, Gem.GemType.Orange, SpecialGemType.None);

        List<SpecialCreation> creations = Analyze(board, null, null);

        Assert.AreEqual(1, creations.Count);
        Assert.AreEqual(SpecialGemType.Bomb, creations[0].Special);
        Assert.AreEqual(2, creations[0].X);
        Assert.AreEqual(3, creations[0].Y);
    }

    [Test]
    public void OverlappingFiveAndL_CreatesSingleHighestPrioritySpecial()
    {
        BoardModel board = CreateEmptyBoard();
        FillRun(board, 0, 2, 5, true, Gem.GemType.Red);
        board.SetCell(2, 3, Gem.GemType.Red, SpecialGemType.None);
        board.SetCell(2, 4, Gem.GemType.Red, SpecialGemType.None);

        List<SpecialCreation> creations = Analyze(board, null, null);

        Assert.AreEqual(1, creations.Count);
        Assert.AreEqual(SpecialGemType.RoyalOrb, creations[0].Special);
    }

    [Test]
    public void RocketHorizontal_ClearsEntireRow()
    {
        BoardModel board = CreateFilledBoard(Gem.GemType.Blue);
        HashSet<Vector2Int> cells = new HashSet<Vector2Int>();
        SpecialEffectResolver.CollectActivationCells(
            board,
            new SpecialActivation(3, 4, SpecialGemType.RocketHorizontal, null),
            1,
            cells);

        Assert.AreEqual(8, cells.Count);
        Assert.IsTrue(cells.Contains(new Vector2Int(0, 4)));
        Assert.IsTrue(cells.Contains(new Vector2Int(7, 4)));
    }

    [Test]
    public void Bomb_ClearsThreeByThreeArea()
    {
        BoardModel board = CreateFilledBoard(Gem.GemType.Yellow);
        HashSet<Vector2Int> cells = new HashSet<Vector2Int>();
        SpecialEffectResolver.CollectArea(board, 3, 3, 1, cells);

        Assert.AreEqual(9, cells.Count);
        Assert.IsTrue(cells.Contains(new Vector2Int(2, 2)));
        Assert.IsTrue(cells.Contains(new Vector2Int(4, 4)));
        Assert.IsFalse(cells.Contains(new Vector2Int(1, 3)));
    }

    [Test]
    public void RoyalOrb_ClearsSelectedColor()
    {
        BoardModel board = CreateFilledBoard(Gem.GemType.Green);
        board.SetCell(0, 0, Gem.GemType.Red, SpecialGemType.None);
        board.SetCell(1, 0, Gem.GemType.Red, SpecialGemType.None);
        HashSet<Vector2Int> cells = new HashSet<Vector2Int>();
        SpecialEffectResolver.CollectColor(board, Gem.GemType.Red, cells);

        Assert.AreEqual(2, cells.Count);
        Assert.IsTrue(cells.Contains(new Vector2Int(0, 0)));
        Assert.IsTrue(cells.Contains(new Vector2Int(1, 0)));
    }

    [Test]
    public void RocketRocketCombination_ClearsRowAndColumn()
    {
        BoardModel board = CreateFilledBoard(Gem.GemType.Red);
        board.SetCell(2, 2, Gem.GemType.Red, SpecialGemType.RocketHorizontal);
        board.SetCell(3, 2, Gem.GemType.Blue, SpecialGemType.RocketVertical);
        HashSet<Vector2Int> cells = new HashSet<Vector2Int>();
        List<SpecialActivation> activations = new List<SpecialActivation>();

        SpecialEffectResolver.ResolveSwap(board, 2, 2, 3, 2, 1, cells, activations);

        Assert.IsTrue(cells.Contains(new Vector2Int(0, 2)));
        Assert.IsTrue(cells.Contains(new Vector2Int(3, 7)));
    }

    [Test]
    public void RocketBombCombination_ClearsThreeRowsAndColumns()
    {
        BoardModel board = CreateFilledBoard(Gem.GemType.Red);
        board.SetCell(3, 3, Gem.GemType.Red, SpecialGemType.RocketHorizontal);
        board.SetCell(4, 3, Gem.GemType.Blue, SpecialGemType.Bomb);
        HashSet<Vector2Int> cells = new HashSet<Vector2Int>();
        List<SpecialActivation> activations = new List<SpecialActivation>();

        SpecialEffectResolver.ResolveSwap(board, 3, 3, 4, 3, 1, cells, activations);

        Assert.IsTrue(cells.Contains(new Vector2Int(0, 2)));
        Assert.IsTrue(cells.Contains(new Vector2Int(0, 3)));
        Assert.IsTrue(cells.Contains(new Vector2Int(0, 4)));
        Assert.IsTrue(cells.Contains(new Vector2Int(4, 0)));
    }

    [Test]
    public void BombBombCombination_ClearsFiveByFive()
    {
        BoardModel board = CreateFilledBoard(Gem.GemType.Purple);
        board.SetCell(3, 3, Gem.GemType.Purple, SpecialGemType.Bomb);
        board.SetCell(4, 3, Gem.GemType.Orange, SpecialGemType.Bomb);
        HashSet<Vector2Int> cells = new HashSet<Vector2Int>();
        List<SpecialActivation> activations = new List<SpecialActivation>();

        SpecialEffectResolver.ResolveSwap(board, 3, 3, 4, 3, 1, cells, activations);

        Assert.IsTrue(cells.Contains(new Vector2Int(2, 1)));
        Assert.IsTrue(cells.Contains(new Vector2Int(6, 5)));
        Assert.IsFalse(cells.Contains(new Vector2Int(1, 3)));
    }

    [Test]
    public void OrbRocketCombination_ConvertsPartnerColorAndClears()
    {
        BoardModel board = CreateFilledBoard(Gem.GemType.Blue);
        board.SetCell(1, 1, Gem.GemType.Blue, SpecialGemType.RoyalOrb);
        board.SetCell(2, 1, Gem.GemType.Red, SpecialGemType.RocketHorizontal);
        board.SetCell(5, 5, Gem.GemType.Red, SpecialGemType.None);
        HashSet<Vector2Int> cells = new HashSet<Vector2Int>();
        List<SpecialActivation> activations = new List<SpecialActivation>();

        SpecialEffectResolver.ResolveSwap(board, 1, 1, 2, 1, 1, cells, activations);

        Assert.IsTrue(cells.Contains(new Vector2Int(1, 1)));
        Assert.IsTrue(cells.Contains(new Vector2Int(2, 1)));
        Assert.IsTrue(cells.Contains(new Vector2Int(5, 5)));
        Assert.Greater(activations.Count, 1);
    }

    [Test]
    public void OrbBombCombination_ConvertsPartnerColorToBombs()
    {
        BoardModel board = CreateFilledBoard(Gem.GemType.Blue);
        board.SetCell(1, 1, Gem.GemType.Blue, SpecialGemType.RoyalOrb);
        board.SetCell(2, 1, Gem.GemType.Green, SpecialGemType.Bomb);
        board.SetCell(6, 6, Gem.GemType.Green, SpecialGemType.None);
        HashSet<Vector2Int> cells = new HashSet<Vector2Int>();
        List<SpecialActivation> activations = new List<SpecialActivation>();

        SpecialEffectResolver.ResolveSwap(board, 1, 1, 2, 1, 1, cells, activations);

        Assert.IsTrue(cells.Contains(new Vector2Int(6, 6)));
        Assert.IsTrue(cells.Contains(new Vector2Int(5, 6)));
        Assert.Greater(activations.Count, 1);
    }

    [Test]
    public void OrbOrbCombination_ClearsBoard()
    {
        BoardModel board = CreateFilledBoard(Gem.GemType.Red);
        board.SetCell(1, 1, Gem.GemType.Red, SpecialGemType.RoyalOrb);
        board.SetCell(2, 1, Gem.GemType.Blue, SpecialGemType.RoyalOrb);
        HashSet<Vector2Int> cells = new HashSet<Vector2Int>();
        List<SpecialActivation> activations = new List<SpecialActivation>();

        SpecialEffectResolver.ResolveSwap(board, 1, 1, 2, 1, 1, cells, activations);

        Assert.AreEqual(64, cells.Count);
    }

    [Test]
    public void ChainReaction_ActivatesSpecialOnlyOnce()
    {
        BoardModel board = CreateFilledBoard(Gem.GemType.Red);
        board.SetCell(0, 0, Gem.GemType.Red, SpecialGemType.RocketHorizontal);
        board.SetCell(1, 0, Gem.GemType.Blue, SpecialGemType.RocketVertical);
        HashSet<Vector2Int> cells = new HashSet<Vector2Int> { new Vector2Int(0, 0), new Vector2Int(1, 0) };
        List<SpecialActivation> activations = new List<SpecialActivation>
        {
            new SpecialActivation(0, 0, SpecialGemType.RocketHorizontal, null)
        };

        SpecialEffectResolver.ResolveChain(board, cells, activations, 1);

        int rocketActivations = 0;
        for (int i = 0; i < activations.Count; i++)
        {
            if (activations[i].X == 0 && activations[i].Y == 0)
            {
                rocketActivations++;
            }
        }

        Assert.AreEqual(1, rocketActivations);
        Assert.IsTrue(cells.Contains(new Vector2Int(1, 7)));
    }

    private static List<SpecialCreation> Analyze(BoardModel board, Vector2Int? preferredA, Vector2Int? preferredB)
    {
        bool[,] mask = new bool[board.Width, board.Height];
        List<MatchDetector.MatchGroup> groups = new List<MatchDetector.MatchGroup>();
        MatchDetector.FindMatches(board.CopyColors(), board.CopySpecials(), mask, groups);
        List<SpecialCreation> creations = new List<SpecialCreation>();
        SpecialMatchAnalyzer.Analyze(board, mask, groups, preferredA, preferredB, creations);
        return creations;
    }

    private static BoardModel CreateEmptyBoard()
    {
        return new BoardModel(8, 8);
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

    private static void FillRun(BoardModel board, int startX, int startY, int length, bool horizontal, Gem.GemType color)
    {
        for (int i = 0; i < length; i++)
        {
            int x = horizontal ? startX + i : startX;
            int y = horizontal ? startY : startY + i;
            board.SetCell(x, y, color, SpecialGemType.None);
        }
    }
}
