using Chess.Models;
using Xunit;
using static Chess.Tests.TestHelper;

namespace Chess.Tests;

public class MinimaxPlayerTests
{
    private static MinimaxPlayer Player(int depth = 2) => new(maxDepth: depth, random: new Random(1));

    [Fact]
    public void ChooseMove_ReturnsLegalMove_FromStartPosition()
    {
        var game = new Game();

        var move = Player().ChooseMove(game);

        Assert.NotNull(move);
        Assert.Contains(move!.To, game.GetMoves(move.From));
    }

    [Fact]
    public void ChooseMove_ReturnsNull_WhenGameIsOver()
    {
        var game = new Game();
        Play(game, "f2-f3", "e7-e5", "g2-g4", "d8-h4"); // Narrenmatt

        Assert.Null(Player().ChooseMove(game));
    }

    [Fact]
    public void ChooseMove_FindsMateInOne()
    {
        var game = new Game();
        SetUp(game,
            ("g1", PieceType.King, PieceColor.White),
            ("a1", PieceType.Rook, PieceColor.White),
            ("h8", PieceType.King, PieceColor.Black),
            ("g7", PieceType.Pawn, PieceColor.Black),
            ("h7", PieceType.Pawn, PieceColor.Black));

        var move = Player().ChooseMove(game);

        // Ta8 ist Matt auf der Grundreihe: Die eigenen Bauern versperren dem König die Flucht
        Assert.Equal(Sq("a1"), move!.From);
        Assert.Equal(Sq("a8"), move.To);
    }

    [Fact]
    public void ChooseMove_CapturesUndefendedQueen()
    {
        var game = new Game();
        SetUp(game,
            ("e1", PieceType.King, PieceColor.White),
            ("a1", PieceType.Rook, PieceColor.White),
            ("h7", PieceType.King, PieceColor.Black),
            ("a8", PieceType.Queen, PieceColor.Black));

        var move = Player().ChooseMove(game);

        Assert.Equal(Sq("a1"), move!.From);
        Assert.Equal(Sq("a8"), move.To);
    }

    [Fact]
    public void ChooseMove_DoesNotChangeTheGame()
    {
        var game = new Game();
        Play(game, "e2-e4", "e7-e5");
        var boardBefore = Enumerable.Range(0, 64).Select(i => game.Board[i / 8, i % 8]).ToList();

        Player().ChooseMove(game);

        var boardAfter = Enumerable.Range(0, 64).Select(i => game.Board[i / 8, i % 8]).ToList();
        Assert.Equal(boardBefore, boardAfter);
        Assert.Equal(2, game.Moves.Count);
        Assert.Equal(PieceColor.White, game.CurrentTurn);
    }
}
