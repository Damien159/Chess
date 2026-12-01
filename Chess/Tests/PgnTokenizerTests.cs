using Chess.Models;
using Xunit;

namespace Chess.Tests;

public class PgnTokenizerTests
{
    [Fact]
    public void Parse_ReadsMovesAndResult()
    {
        var data = PgnTokenizer.Parse("1. e4 e5 2. Nf3 Nc6 1-0");

        Assert.Equal(new[] { "e4", "e5", "Nf3", "Nc6" }, data.Moves);
        Assert.Equal("1-0", data.Result);
    }

    [Fact]
    public void Parse_HandlesMoveNumbersWithoutSpaceAndEllipsis()
    {
        var data = PgnTokenizer.Parse("1.e4 e5 2.Nf3 Nc6");

        Assert.Equal(new[] { "e4", "e5", "Nf3", "Nc6" }, data.Moves);

        var black = PgnTokenizer.Parse("1. e4 1... e5");
        Assert.Equal(new[] { "e4", "e5" }, black.Moves);
    }

    [Fact]
    public void Parse_RemovesCommentsVariationsAndSymbols()
    {
        var text = "1. e4 {a comment (with parens)} e5 (1... c5 {x} 2. Nf3) 2. Nf3 $1 Nc6 ; rest of the line\n3. Bb5 a6 *";

        var data = PgnTokenizer.Parse(text);

        Assert.Equal(new[] { "e4", "e5", "Nf3", "Nc6", "Bb5", "a6" }, data.Moves);
        Assert.Null(data.Result);
    }

    [Fact]
    public void Parse_TrimsAnnotationMarks()
    {
        var data = PgnTokenizer.Parse("1. e4!? e5?! 2. Nf3!! Nc6??");

        Assert.Equal(new[] { "e4", "e5", "Nf3", "Nc6" }, data.Moves);
    }

    [Fact]
    public void Parse_ConvertsCastlingWithZeros()
    {
        var data = PgnTokenizer.Parse("1. 0-0 0-0-0");

        Assert.Equal(new[] { "O-O", "O-O-O" }, data.Moves);
    }

    [Fact]
    public void Parse_ReadsHeadersIncludingEscapedQuotes()
    {
        var text = "[Event \"Test game\"]\n[White \"A \\\"B\\\" C\"]\n\n[Black \"Ich\"]\n\n1. e4 *";

        var data = PgnTokenizer.Parse(text);

        Assert.Equal(3, data.Headers.Count);
        Assert.Equal("Test game", data.Headers["Event"]);
        Assert.Equal("A \"B\" C", data.Headers["White"]);
        Assert.Equal("Ich", data.Headers["black"]); // Namen der Kopfzeilen sind nicht von der Schreibweise abhängig
        Assert.Equal(new[] { "e4" }, data.Moves);
    }

    [Theory]
    [InlineData("1. e4 e5")]
    [InlineData("1. e4 e5 *")]
    public void Parse_WithoutResultOrWithStar_HasNoResult(string text)
    {
        Assert.Null(PgnTokenizer.Parse(text).Result);
    }

    [Theory]
    [InlineData("1. e4 e5 1/2-1/2", "1/2-1/2")]
    [InlineData("1. e4 e5 \u00BD-\u00BD", "1/2-1/2")]
    [InlineData("1. e4 e5 0-1", "0-1")]
    public void Parse_ReadsDrawAndBlackWin(string text, string expected)
    {
        Assert.Equal(expected, PgnTokenizer.Parse(text).Result);
    }

    [Fact]
    public void Parse_ReadsOnlyTheFirstGame()
    {
        var text = "1. e4 e5 1/2-1/2\n\n[Event \"Second\"]\n\n1. d4 d5 *";

        var data = PgnTokenizer.Parse(text);

        Assert.Equal(new[] { "e4", "e5" }, data.Moves);
        Assert.Equal("1/2-1/2", data.Result);
    }

    [Fact]
    public void Parse_AcceptsWindowsLineBreaks()
    {
        var data = PgnTokenizer.Parse("[White \"A\"]\r\n\r\n1. e4 e5\r\n2. Nf3 Nc6 *");

        Assert.Equal("A", data.Headers["White"]);
        Assert.Equal(4, data.Moves.Count);
    }
}
