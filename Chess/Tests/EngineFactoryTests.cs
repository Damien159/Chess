using Chess.Models;
using Xunit;

namespace Chess.Tests;

public class EngineFactoryTests
{
    [Fact]
    public void Easy_IsTheRandomPlayer()
    {
        Assert.IsType<ComputerPlayer>(EngineFactory.Create(ComputerLevel.Easy));
    }

    [Fact]
    public void MediumAndHard_UseMinimax()
    {
        Assert.IsType<MinimaxPlayer>(EngineFactory.Create(ComputerLevel.Medium));
        Assert.IsType<MinimaxPlayer>(EngineFactory.Create(ComputerLevel.Hard));
    }
}
