using Chess.Models;
using Xunit;
using static Chess.Tests.TestHelper;

namespace Chess.Tests;

public class EvaluatorTests
{
    private static Game QueenAgainstRook()
    {
        var game = new Game();
        SetUp(game,
            ("e1", PieceType.King, PieceColor.White),
            ("d1", PieceType.Queen, PieceColor.White),
            ("e8", PieceType.King, PieceColor.Black),
            ("a8", PieceType.Rook, PieceColor.Black));
        return game;
    }

    [Fact]
    public void StartPosition_IsEqual()
    {
        Assert.Equal(0, Evaluator.Evaluate(new Game()));
    }

    [Fact]
    public void ExtraMaterial_IsGoodForTheSideToMove()
    {
        var game = QueenAgainstRook();

        Assert.Equal(400, Evaluator.Evaluate(game)); // Dame 900 minus Turm 500, Weiß ist am Zug
    }

    [Fact]
    public void SameMaterial_FlipsSign_ForTheOtherSide()
    {
        var game = QueenAgainstRook();
        game.TryMove(Sq("e1"), Sq("e2")); // jetzt ist Schwarz am Zug

        Assert.Equal(-400, Evaluator.Evaluate(game));
    }

    [Fact]
    public void Checkmate_IsVeryBad_ForTheSideThatIsMated()
    {
        var game = new Game();
        Play(game, "f2-f3", "e7-e5", "g2-g4", "d8-h4"); // Weiß ist matt und am Zug

        Assert.True(Evaluator.Evaluate(game) <= -Evaluator.MateScore);
    }

    [Fact]
    public void Draw_IsZero_EvenWithMaterialDifference()
    {
        var game = QueenAgainstRook();
        game.OfferDraw(PieceColor.White);
        game.AcceptDraw();

        Assert.Equal(0, Evaluator.Evaluate(game));
    }
}
