using Chess.Models;
using Xunit;
using static Chess.Tests.TestHelper;

namespace Chess.Tests;

public class GameCloneTests
{
    // Springer und Läufer von Weiß sind weg, damit der weiße König rochieren kann
    private static readonly string[] CastlingSetup =
        ["e2-e4", "e7-e5", "g1-f3", "b8-c6", "f1-c4", "f8-c5"];

    [Fact]
    public void Clone_HasSamePositionTurnAndMoves()
    {
        var game = new Game();
        Play(game, "e2-e4", "e7-e5", "g1-f3");

        var copy = game.Clone();

        Assert.Equal(game.CurrentTurn, copy.CurrentTurn);
        Assert.Equal(game.Status, copy.Status);
        Assert.Equal(game.Moves.Select(m => m.Notation), copy.Moves.Select(m => m.Notation));

        for (var rank = 0; rank < 8; rank++)
        {
            for (var file = 0; file < 8; file++)
            {
                Assert.Equal(game.Board[rank, file], copy.Board[rank, file]);
            }
        }
    }

    [Fact]
    public void MovingOnTheClone_DoesNotChangeTheOriginal()
    {
        var game = new Game();
        Play(game, "e2-e4");
        var copy = game.Clone();

        Play(copy, "e7-e5", "g1-f3");

        Assert.Single(game.Moves);
        Assert.Equal(PieceColor.Black, game.CurrentTurn);
        Assert.NotNull(game.Board[Sq("e7")]);
        Assert.Null(game.Board[Sq("e5")]);
        Assert.Equal(3, copy.Moves.Count);
    }

    [Fact]
    public void Clone_KeepsCastlingRights()
    {
        var game = new Game();
        Play(game, CastlingSetup);

        var copy = game.Clone();

        Assert.Contains(Sq("g1"), copy.GetMoves(Sq("e1")));
    }

    [Fact]
    public void Clone_KeepsLostCastlingRights()
    {
        var game = new Game();
        Play(game, CastlingSetup);
        Play(game, "e1-e2", "a7-a6", "e2-e1", "a6-a5"); // König ist zurück, das Recht ist trotzdem weg

        var copy = game.Clone();

        Assert.DoesNotContain(Sq("g1"), copy.GetMoves(Sq("e1")));
    }

    [Fact]
    public void Clone_KeepsEnPassantChance()
    {
        var game = new Game();
        Play(game, "e2-e4", "a7-a6", "e4-e5", "d7-d5");

        var copy = game.Clone();

        Assert.Contains(Sq("d6"), copy.GetMoves(Sq("e5")));
    }

    [Fact]
    public void Clone_KeepsRepetitionCounts()
    {
        var game = new Game();
        Play(game, "g1-f3", "g8-f6", "f3-g1", "f6-g8"); // Grundstellung zum zweiten Mal

        var copy = game.Clone();
        Play(copy, "g1-f3", "g8-f6", "f3-g1", "f6-g8"); // zum dritten Mal

        Assert.Equal(GameStatus.DrawByRepetition, copy.Status);
        Assert.Equal(GameStatus.Ongoing, game.Status);
    }
}
