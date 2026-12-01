using Chess.Models;
using Xunit;
using static Chess.Tests.TestHelper;

namespace Chess.Tests;

public class PgnMoveTextTests
{
    [Fact]
    public void NoMoves_WithoutResult_IsJustAStar()
    {
        Assert.Equal("*", PgnWriter.MoveText(new Game().Moves, null));
    }

    [Fact]
    public void Moves_AreNumberedPerFullMove()
    {
        var game = new Game();
        Play(game, "e2-e4", "e7-e5", "g1-f3");

        Assert.Equal("1. e4 e5 2. Nf3 *", PgnWriter.MoveText(game.Moves, null));
    }

    [Fact]
    public void Result_IsAppendedAtTheEnd()
    {
        var game = new Game();
        Play(game, "e2-e4", "e7-e5");

        Assert.Equal("1. e4 e5 1-0", PgnWriter.MoveText(game.Moves, "1-0"));
    }

    [Fact]
    public void CheckAndMateMarks_AreKept()
    {
        var game = new Game();
        Play(game, "f2-f3", "e7-e5", "g2-g4", "d8-h4");

        Assert.Equal("1. f3 e5 2. g4 Qh4# 0-1", PgnWriter.MoveText(game.Moves, game.Result));
    }

    [Fact]
    public void LongText_IsWrappedAtTheLineWidth()
    {
        var game = new Game();
        Play(game, "e2-e4", "e7-e5", "g1-f3");

        var text = PgnWriter.MoveText(game.Moves, null, lineWidth: 12);

        Assert.All(text.Split('\n'), line => Assert.True(line.Length <= 12));
        Assert.Equal("1. e4 e5 2. Nf3 *", text.Replace('\n', ' '));
    }
}
