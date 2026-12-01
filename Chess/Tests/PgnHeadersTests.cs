using Chess.Models;
using Xunit;
using static Chess.Tests.TestHelper;

namespace Chess.Tests;

public class PgnHeadersTests
{
    private static readonly DateTime Date = new(2026, 11, 28);

    [Fact]
    public void Write_ProducesTagsBlankLineAndMoveText()
    {
        var game = new Game();
        Play(game, "e2-e4", "e7-e5");
        var headers = new PgnHeaders("Casual", "ChessPlatform", Date, "Ich", "Computer");

        var pgn = PgnWriter.Write(headers, game.Moves, "1-0");

        var expected = string.Join("\n",
            "[Event \"Casual\"]",
            "[Site \"ChessPlatform\"]",
            "[Date \"2026.11.28\"]",
            "[Round \"-\"]",
            "[White \"Ich\"]",
            "[Black \"Computer\"]",
            "[Result \"1-0\"]",
            "",
            "1. e4 e5 1-0",
            "");
        Assert.Equal(expected, pgn);
    }

    [Fact]
    public void Write_WithoutResult_UsesAStar()
    {
        var headers = new PgnHeaders("Casual", "ChessPlatform", Date, "A", "B");

        var pgn = PgnWriter.Write(headers, new Game().Moves, null);

        Assert.Contains("[Result \"*\"]", pgn);
        Assert.EndsWith("*\n", pgn);
    }

    [Fact]
    public void Write_EscapesQuotesAndBackslashes()
    {
        var headers = new PgnHeaders("Casual", "ChessPlatform", Date, "A \"B\" \\ C", "Computer");

        var pgn = PgnWriter.Write(headers, new Game().Moves, null);

        Assert.Contains("[White \"A \\\"B\\\" \\\\ C\"]", pgn);
    }
}
