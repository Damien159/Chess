using Chess.Data;
using Chess.Models;
using Xunit;
using static Chess.Tests.TestHelper;

namespace Chess.Tests;

public class StoredGamePgnTests
{
    private static StoredGame Store(Game game, string? humanColor, string? result) => new()
    {
        UserId = "user@example.com",
        CreatedAt = new DateTime(2026, 11, 28, 12, 0, 0, DateTimeKind.Utc),
        HumanColor = humanColor,
        Result = result,
        Moves = game.Moves
            .Select((move, index) => new StoredMove
            {
                Ply = index + 1,
                FromRank = move.From.Rank,
                FromFile = move.From.File,
                ToRank = move.To.Rank,
                ToFile = move.To.File,
                Promotion = move.Promotion is { } promotion ? (int)promotion : null,
                Notation = move.Notation
            })
            .ToList()
    };

    private static Game TwoMoves()
    {
        var game = new Game();
        Play(game, "e2-e4", "e7-e5");
        return game;
    }

    [Fact]
    public void TwoPlayerGame_UsesGenericPlayerNames()
    {
        var pgn = Store(TwoMoves(), null, null).ToPgn();

        Assert.Contains("[White \"Spieler 1\"]", pgn);
        Assert.Contains("[Black \"Spieler 2\"]", pgn);
        Assert.Contains("[Date \"2026.11.28\"]", pgn);
        Assert.EndsWith("1. e4 e5 *\n", pgn);
    }

    [Theory]
    [InlineData("White", "Ich", "Computer")]
    [InlineData("Black", "Computer", "Ich")]
    public void GameAgainstComputer_NamesTheHumanSide(string humanColor, string white, string black)
    {
        var pgn = Store(TwoMoves(), humanColor, null).ToPgn();

        Assert.Contains($"[White \"{white}\"]", pgn);
        Assert.Contains($"[Black \"{black}\"]", pgn);
    }

    [Fact]
    public void Result_ComesFromTheDatabase_EvenWhenTheMovesDoNotEndTheGame()
    {
        // Aufgabe steht nicht in den Zügen, das Ergebnis kommt aus der gespeicherten Partie
        var pgn = Store(TwoMoves(), null, "1-0").ToPgn();

        Assert.Contains("[Result \"1-0\"]", pgn);
        Assert.EndsWith("1. e4 e5 1-0\n", pgn);
    }

    [Fact]
    public void Export_DoesNotContainTheUserId()
    {
        var pgn = Store(TwoMoves(), "White", null).ToPgn();

        Assert.DoesNotContain("user@example.com", pgn);
    }
}
