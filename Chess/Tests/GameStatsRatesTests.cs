using Chess.Data;
using Xunit;

namespace Chess.Tests;

public class GameStatsRatesTests
{
    private static GameSummary Make(int day, string? result, string? humanColor) =>
        new(day, new DateTime(2026, 1, 1).AddDays(day), result, "Ongoing", 10, humanColor);

    private static GameSummary Win(int day) => Make(day, "1-0", "White");
    private static GameSummary Loss(int day) => Make(day, "0-1", "White");
    private static GameSummary Draw(int day) => Make(day, "1/2-1/2", "White");
    private static GameSummary TwoPlayer(int day) => Make(day, "1-0", null);
    private static GameSummary Open(int day) => Make(day, null, "White");

    [Fact]
    public void WinRate_IsNull_WithoutFinishedGamesAgainstTheComputer()
    {
        var stats = GameStatsCalculator.Calculate([TwoPlayer(1), Open(2)]);

        Assert.Null(stats.WinRatePercent);
    }

    [Theory]
    [InlineData(1, 2, 0, 33)]
    [InlineData(2, 1, 0, 67)]
    [InlineData(1, 1, 0, 50)]
    [InlineData(3, 0, 0, 100)]
    [InlineData(0, 2, 0, 0)]
    [InlineData(1, 0, 1, 50)]
    public void WinRate_IsRoundedPercentOfFinishedGames(int wins, int losses, int draws, int expected)
    {
        var games = new List<GameSummary>();
        var day = 0;
        for (var i = 0; i < wins; i++) games.Add(Win(day++));
        for (var i = 0; i < losses; i++) games.Add(Loss(day++));
        for (var i = 0; i < draws; i++) games.Add(Draw(day++));

        var stats = GameStatsCalculator.Calculate(games);

        Assert.Equal(expected, stats.WinRatePercent);
    }

    [Fact]
    public void BestWinStreak_FollowsTheDateOrder_NotTheListOrder()
    {
        // Nach Datum: Sieg, Sieg, Niederlage, Sieg, Sieg, Sieg, Remis, Sieg. Die längste Serie hat 3 Siege.
        var stats = GameStatsCalculator.Calculate(
            [Win(8), Win(2), Loss(3), Win(5), Draw(7), Win(1), Win(6), Win(4)]);

        Assert.Equal(3, stats.BestWinStreak);
    }

    [Fact]
    public void BestWinStreak_IgnoresTwoPlayerAndUnfinishedGames()
    {
        var stats = GameStatsCalculator.Calculate([Win(1), TwoPlayer(2), Open(3), Win(4)]);

        Assert.Equal(2, stats.BestWinStreak);
    }

    [Fact]
    public void BestWinStreak_IsBrokenByADraw()
    {
        var stats = GameStatsCalculator.Calculate([Win(1), Draw(2), Win(3)]);

        Assert.Equal(1, stats.BestWinStreak);
    }
}
