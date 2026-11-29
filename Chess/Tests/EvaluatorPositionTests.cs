using Chess.Models;
using Xunit;
using static Chess.Tests.TestHelper;

namespace Chess.Tests;

public class EvaluatorPositionTests
{
    private static int ScoreWith(string square, PieceType type)
    {
        var game = new Game();
        SetUp(game,
            ("e1", PieceType.King, PieceColor.White),
            (square, type, PieceColor.White),
            ("e8", PieceType.King, PieceColor.Black));
        return Evaluator.Evaluate(game);
    }

    [Fact]
    public void KnightInTheCenter_IsWorthMoreThanKnightInTheCorner()
    {
        Assert.True(ScoreWith("d4", PieceType.Knight) > ScoreWith("a2", PieceType.Knight));
    }

    [Fact]
    public void AdvancedPawn_IsWorthMoreThanPawnAtHome()
    {
        Assert.True(ScoreWith("a6", PieceType.Pawn) > ScoreWith("a2", PieceType.Pawn));
    }
}
