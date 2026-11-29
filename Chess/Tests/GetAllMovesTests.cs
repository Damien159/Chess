using Chess.Models;
using Xunit;
using static Chess.Tests.TestHelper;

namespace Chess.Tests;

public class GetAllMovesTests
{
    [Fact]
    public void StartPosition_HasTwentyMoves()
    {
        var moves = new Game().GetAllMoves();

        Assert.Equal(20, moves.Count); // 16 Bauernzüge und 4 Springerzüge
    }

    [Fact]
    public void AfterE4_BlackHasTwentyMoves()
    {
        var game = new Game();
        Play(game, "e2-e4");

        Assert.Equal(20, game.GetAllMoves().Count);
    }

    [Fact]
    public void OnlyPiecesOfTheSideToMove_AreIncluded()
    {
        var game = new Game();

        var moves = game.GetAllMoves();

        Assert.All(moves, m => Assert.Equal(PieceColor.White, game.Board[m.From]!.Color));
    }

    [Fact]
    public void GameOver_HasNoMoves()
    {
        var game = new Game();
        Play(game, "f2-f3", "e7-e5", "g2-g4", "d8-h4"); // Narrenmatt

        Assert.Empty(game.GetAllMoves());
    }

    [Fact]
    public void Promotion_IsOfferedAsQueenOnly()
    {
        var game = new Game();
        SetUp(game,
            ("e1", PieceType.King, PieceColor.White),
            ("a7", PieceType.Pawn, PieceColor.White),
            ("h5", PieceType.King, PieceColor.Black));

        var moves = game.GetAllMoves();

        Assert.Equal(1, moves.Count(m => m.From == Sq("a7")));
        Assert.Contains(moves, m => m.From == Sq("a7") && m.To == Sq("a8") && m.Promotion == PieceType.Queen);
    }
}
