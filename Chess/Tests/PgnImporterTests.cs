using Chess.Models;
using Xunit;
using static Chess.Tests.TestHelper;

namespace Chess.Tests;

public class PgnImporterTests
{
    private const string Italian = "[Event \"Test\"]\n[White \"A\"]\n[Black \"B\"]\n\n" +
                                   "1. e4 e5 2. Nf3 Nc6 3. Bc4 Bc5 4. c3 Nf6 5. d3 d6 6. O-O O-O *";

    [Fact]
    public void Import_BuildsTheGame_AndKeepsTheHeaders()
    {
        var result = PgnImporter.Import(Italian);

        Assert.Null(result.Error);
        Assert.NotNull(result.Game);
        Assert.Equal(12, result.Game!.Moves.Count);
        Assert.Equal("O-O", result.Game.Moves[^1].Notation);
        Assert.Equal(PieceColor.White, result.Game.CurrentTurn);
        Assert.False(result.Game.IsOver);
        Assert.Equal("A", result.Headers["White"]);
    }

    [Fact]
    public void Import_FoolsMate_IsCheckmate()
    {
        var result = PgnImporter.Import("1. f3 e5 2. g4 Qh4# 0-1");

        Assert.Equal(GameStatus.Checkmate, result.Game!.Status);
        Assert.Equal("0-1", result.Game.Result);
    }

    [Fact]
    public void Import_WhiteWinsWithoutMate_IsStoredAsResignation()
    {
        var result = PgnImporter.Import("1. e4 e5 1-0");

        Assert.Equal(GameStatus.Resigned, result.Game!.Status);
        Assert.Equal("1-0", result.Game.Result);
    }

    [Fact]
    public void Import_BlackWinsWithoutMate_IsStoredAsResignation()
    {
        var result = PgnImporter.Import("1. e4 e5 0-1");

        Assert.Equal(GameStatus.Resigned, result.Game!.Status);
        Assert.Equal("0-1", result.Game.Result);
    }

    [Fact]
    public void Import_DrawResult_IsStoredAsAgreedDraw()
    {
        var result = PgnImporter.Import("1. e4 e5 1/2-1/2");

        Assert.Equal(GameStatus.DrawByAgreement, result.Game!.Status);
        Assert.Equal("1/2-1/2", result.Game.Result);
    }

    [Fact]
    public void Import_WithStar_LeavesTheGameOpen()
    {
        var result = PgnImporter.Import("1. e4 e5 *");

        Assert.False(result.Game!.IsOver);
        Assert.Null(result.Game.Result);
    }

    [Fact]
    public void Import_IllegalMove_GivesAnErrorWithTheMove()
    {
        var result = PgnImporter.Import("1. e4 e4");

        Assert.Null(result.Game);
        Assert.Contains("'e4'", result.Error);
        Assert.Contains("Halbzug 2", result.Error);
    }

    [Fact]
    public void Import_MovesAfterTheEnd_AreRejected()
    {
        var result = PgnImporter.Import("1. f3 e5 2. g4 Qh4# 3. a3");

        Assert.Null(result.Game);
        Assert.Contains("Halbzug 5", result.Error);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   \n  ")]
    public void Import_EmptyText_GivesAnError(string? text)
    {
        var result = PgnImporter.Import(text);

        Assert.Null(result.Game);
        Assert.NotNull(result.Error);
    }

    [Fact]
    public void Import_HeadersWithoutMoves_GivesAnError()
    {
        var result = PgnImporter.Import("[Event \"X\"]\n\n*");

        Assert.Null(result.Game);
        Assert.Contains("keine Züge", result.Error);
    }

    [Fact]
    public void Import_CustomStartPosition_IsNotSupported()
    {
        var result = PgnImporter.Import("[FEN \"8/8/8/8/8/8/8/K6k w - - 0 1\"]\n\n1. Ka2 *");

        Assert.Null(result.Game);
        Assert.Contains("FEN", result.Error);
    }

    [Fact]
    public void ExportThenImport_GivesTheSameGame()
    {
        var game = new Game();
        Play(game, "e2-e4", "e7-e5", "g1-f3", "b8-c6", "f1-c4", "f8-c5", "e1-g1", "g8-f6");
        var headers = new PgnHeaders("Test", "Test", new DateTime(2026, 1, 1), "A", "B");

        var pgn = PgnWriter.Write(headers, game.Moves, null);
        var result = PgnImporter.Import(pgn);

        Assert.Null(result.Error);
        Assert.Equal(game.Moves.Select(m => m.Notation), result.Game!.Moves.Select(m => m.Notation));
        Assert.Equal(game.CurrentTurn, result.Game.CurrentTurn);
        Assert.Contains("O-O", result.Game.Moves.Select(m => m.Notation));
    }

    [Fact]
    public void ExportThenImport_KeepsThePromotionPiece()
    {
        var game = new Game();
        Play(game, "a2-a4", "b7-b5", "a4-b5", "a7-a6", "b5-a6", "g8-f6", "a6-a7", "h7-h6");
        game.TryMove(Sq("a7"), Sq("b8"), PieceType.Knight);
        var headers = new PgnHeaders("Test", "Test", new DateTime(2026, 1, 1), "A", "B");

        var result = PgnImporter.Import(PgnWriter.Write(headers, game.Moves, null));

        Assert.Equal(PieceType.Knight, result.Game!.Board[Sq("b8")]!.Type);
        Assert.Equal("axb8=N", result.Game.Moves[^1].Notation);
    }
}
