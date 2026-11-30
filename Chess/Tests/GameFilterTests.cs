using Chess.Data;
using Xunit;

namespace Chess.Tests;

public class GameFilterTests
{
    private static GameSummary Make(int id, string? result) =>
        new(id, new DateTime(2026, 1, 1).AddDays(id), result, "Ongoing", 10, "White");

    // Zwei beendete und zwei unfertige Partien
    private static readonly GameSummary[] Games =
        [Make(1, "1-0"), Make(2, null), Make(3, "1/2-1/2"), Make(4, null)];

    [Theory]
    [InlineData(null, GameFilterKind.All)]
    [InlineData("", GameFilterKind.All)]
    [InlineData("open", GameFilterKind.Open)]
    [InlineData("OPEN", GameFilterKind.Open)]
    [InlineData("finished", GameFilterKind.Finished)]
    [InlineData("foo", GameFilterKind.All)]
    public void Parse_ReadsTheValueFromTheAddress(string? value, GameFilterKind expected)
    {
        Assert.Equal(expected, GameFilter.Parse(value));
    }

    [Fact]
    public void Open_KeepsOnlyGamesWithoutResult()
    {
        var result = GameFilter.Apply(Games, GameFilterKind.Open);

        Assert.Equal(new[] { 2, 4 }, result.Select(g => g.Id));
    }

    [Fact]
    public void Finished_KeepsOnlyGamesWithResult()
    {
        var result = GameFilter.Apply(Games, GameFilterKind.Finished);

        Assert.Equal(new[] { 1, 3 }, result.Select(g => g.Id));
    }

    [Fact]
    public void All_KeepsEverythingInTheSameOrder()
    {
        var result = GameFilter.Apply(Games, GameFilterKind.All);

        Assert.Equal(new[] { 1, 2, 3, 4 }, result.Select(g => g.Id));
    }
}
