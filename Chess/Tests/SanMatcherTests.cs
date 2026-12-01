using Chess.Models;
using Xunit;
using static Chess.Tests.TestHelper;

namespace Chess.Tests;

public class SanMatcherTests
{
    private static readonly string[] CastlingSetup =
        ["e2-e4", "e7-e5", "g1-f3", "b8-c6", "f1-c4", "f8-c5"];

    [Fact]
    public void Find_PawnMove_InTheStartPosition()
    {
        var move = SanMatcher.Find(new Game(), "e4");

        Assert.Equal(new ComputerMove(Sq("e2"), Sq("e4"), null), move);
    }

    [Fact]
    public void Find_KnightMove()
    {
        var move = SanMatcher.Find(new Game(), "Nf3");

        Assert.Equal(new ComputerMove(Sq("g1"), Sq("f3"), null), move);
    }

    [Fact]
    public void Find_UsesTheSideToMove()
    {
        var game = new Game();
        Play(game, "e2-e4");

        var move = SanMatcher.Find(game, "e5");

        Assert.Equal(new ComputerMove(Sq("e7"), Sq("e5"), null), move);
    }

    [Fact]
    public void Find_IgnoresCheckMateAndAnnotationMarks()
    {
        var expected = new ComputerMove(Sq("e2"), Sq("e4"), null);

        Assert.Equal(expected, SanMatcher.Find(new Game(), "e4+"));
        Assert.Equal(expected, SanMatcher.Find(new Game(), "e4#"));
        Assert.Equal(expected, SanMatcher.Find(new Game(), "e4!?"));
    }

    [Fact]
    public void Find_KingsideCastling()
    {
        var game = new Game();
        Play(game, CastlingSetup);

        var move = SanMatcher.Find(game, "O-O");

        Assert.Equal(new ComputerMove(Sq("e1"), Sq("g1"), null), move);
    }

    [Fact]
    public void Find_QueensideCastling_IsNullWhenPiecesAreInTheWay()
    {
        var game = new Game();
        Play(game, CastlingSetup);

        Assert.Null(SanMatcher.Find(game, "O-O-O"));
    }

    [Fact]
    public void Find_NeedsTheDisambiguationWhenTwoKnightsCanGoThere()
    {
        var game = new Game();
        Play(game, "d2-d3", "d7-d6", "g1-f3", "g8-f6"); // Sb1 und Sf3 können beide nach d2

        Assert.Equal(new ComputerMove(Sq("b1"), Sq("d2"), null), SanMatcher.Find(game, "Nbd2"));
        Assert.Equal(new ComputerMove(Sq("f3"), Sq("d2"), null), SanMatcher.Find(game, "Nfd2"));
        Assert.Null(SanMatcher.Find(game, "Nd2"));
    }

    [Fact]
    public void Find_EnPassant()
    {
        var game = new Game();
        Play(game, "e2-e4", "a7-a6", "e4-e5", "d7-d5");

        var move = SanMatcher.Find(game, "exd6");

        Assert.Equal(new ComputerMove(Sq("e5"), Sq("d6"), null), move);
    }

    [Fact]
    public void Find_PromotionWithTheChosenPiece()
    {
        var game = new Game();
        SetUp(game,
            ("e1", PieceType.King, PieceColor.White),
            ("a7", PieceType.Pawn, PieceColor.White),
            ("h5", PieceType.King, PieceColor.Black));

        Assert.Equal(new ComputerMove(Sq("a7"), Sq("a8"), PieceType.Rook), SanMatcher.Find(game, "a8=R"));
        Assert.Equal(new ComputerMove(Sq("a7"), Sq("a8"), PieceType.Knight), SanMatcher.Find(game, "a8=N"));
        Assert.Null(SanMatcher.Find(game, "a8")); // ohne Angabe der Figur ist es kein gültiger Zug
    }

    [Theory]
    [InlineData("e5")]   // Weiß hat keinen Bauern, der e5 erreicht
    [InlineData("Ke2")]  // der König ist von eigenen Figuren eingeschlossen
    [InlineData("Nf6")]  // das wäre ein schwarzer Springerzug
    [InlineData("O-O")]  // Rochade ist in der Grundstellung nicht möglich
    [InlineData("zz")]
    [InlineData("")]
    public void Find_ReturnsNull_ForMovesThatAreNotLegal(string san)
    {
        Assert.Null(SanMatcher.Find(new Game(), san));
    }
}
