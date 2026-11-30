using Chess.Data;
using Xunit;

namespace Chess.Tests;

public class GameStatsTests
{
    private static GameSummary Make(int day, string? result, string? humanColor) =>
        new(day, new DateTime(2026, 1, 1).AddDays(day), result, "Ongoing", 10, humanColor);

    private static GameSummary Win(int day) => Make(day, "1-0", "White");
    private static GameSummary Loss(int day) => Make(day, "0-1", "White");
    private static GameSummary Draw(int day) => Make(day, "1/2-1/2", "White");
    private static GameSummary TwoPlayer(int day) => Make(day, "1-0", null);
    private static GameSummary Open(int day) => Make(day, null, "White");

    [Fact]
    public void NoGames_GivesEmptyStats()
    {
        var stats = GameStatsCalculator.Calculate([]);

        Assert.Equal(GameStats.Empty, stats);
    }

    [Fact]
    public void Calculate_CountsWinsLossesAndDraws()
    {
        var stats = GameStatsCalculator.Calculate([Win(1), Win(2), Loss(3), Draw(4)]);

        Assert.Equal(4, stats.Total);
        Assert.Equal(2, stats.Wins);
        Assert.Equal(1, stats.Losses);
        Assert.Equal(1, stats.Draws);
    }

    [Fact]
    public void TwoPlayerAndUnfinishedGames_AreNotCountedAsResults()
    {
        var stats = GameStatsCalculator.Calculate([Win(1), TwoPlayer(2), Open(3)]);

        Assert.Equal(3, stats.Total);
        Assert.Equal(1, stats.Wins);
        Assert.Equal(0, stats.Losses);
        Assert.Equal(1, stats.TwoPlayer);
        Assert.Equal(1, stats.Unfinished);
    }
}
