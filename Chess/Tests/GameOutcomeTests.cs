using Chess.Data;
using Xunit;

namespace Chess.Tests;

public class GameOutcomeTests
{
    private static GameSummary Summary(string? result, string? humanColor) =>
        new(1, new DateTime(2026, 1, 1), result, "Ongoing", 10, humanColor);

    [Theory]
    [InlineData("1-0", "White", GameOutcome.Win)]
    [InlineData("0-1", "White", GameOutcome.Loss)]
    [InlineData("0-1", "Black", GameOutcome.Win)]
    [InlineData("1-0", "Black", GameOutcome.Loss)]
    [InlineData("1/2-1/2", "White", GameOutcome.Draw)]
    [InlineData("1/2-1/2", "Black", GameOutcome.Draw)]
    public void FinishedGameAgainstComputer_IsRatedFromTheHumanSide(string result, string humanColor, GameOutcome expected)
    {
        Assert.Equal(expected, GameOutcomes.GetOutcome(Summary(result, humanColor)));
    }

    [Fact]
    public void GameWithoutResult_IsUnfinished_EvenAgainstComputer()
    {
        Assert.Equal(GameOutcome.Unfinished, GameOutcomes.GetOutcome(Summary(null, "White")));
    }

    [Fact]
    public void TwoPlayerGame_HasNoHumanSide()
    {
        Assert.Equal(GameOutcome.TwoPlayer, GameOutcomes.GetOutcome(Summary("1-0", null)));
    }

    [Fact]
    public void UnknownColor_IsTreatedLikeTwoPlayerGame()
    {
        Assert.Equal(GameOutcome.TwoPlayer, GameOutcomes.GetOutcome(Summary("1-0", "Green")));
    }
}
