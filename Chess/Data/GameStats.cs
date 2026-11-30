namespace Chess.Data;

// Zusammenfassung aller Partien eines Benutzers.
// Siege, Niederlagen und Remis zählen nur gegen den Computer (siehe GameOutcomes).
public record GameStats(int Total, int Wins, int Losses, int Draws, int Unfinished, int TwoPlayer)
{
    public static GameStats Empty { get; } = new(0, 0, 0, 0, 0, 0);
}

public static class GameStatsCalculator
{
    public static GameStats Calculate(IEnumerable<GameSummary> games)
    {
        int total = 0, wins = 0, losses = 0, draws = 0, unfinished = 0, twoPlayer = 0;

        foreach (var game in games)
        {
            total++;

            switch (GameOutcomes.GetOutcome(game))
            {
                case GameOutcome.Win: wins++; break;
                case GameOutcome.Loss: losses++; break;
                case GameOutcome.Draw: draws++; break;
                case GameOutcome.Unfinished: unfinished++; break;
                case GameOutcome.TwoPlayer: twoPlayer++; break;
            }
        }

        return new GameStats(total, wins, losses, draws, unfinished, twoPlayer);
    }
}
