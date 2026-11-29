namespace Chess.Models;

public enum ComputerLevel
{
    Easy,
    Medium,
    Hard
}

public static class EngineFactory
{
    // Leicht: zufällige Züge. Mittel und Schwer: Minimax, die Zeitgrenze deckelt die Rechenzeit.
    // Wenn der Computer auf einem langsamen Rechner zu lange braucht, hier die Zeiten senken.
    public static IChessEngine Create(ComputerLevel level) => level switch
    {
        ComputerLevel.Easy => new ComputerPlayer(),
        ComputerLevel.Medium => new MinimaxPlayer(maxDepth: 2, timeLimit: TimeSpan.FromSeconds(2)),
        _ => new MinimaxPlayer(maxDepth: 4, timeLimit: TimeSpan.FromSeconds(4))
    };
}
