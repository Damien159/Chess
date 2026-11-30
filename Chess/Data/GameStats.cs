namespace Chess.Data;

// Zusammenfassung aller Partien eines Benutzers.
// Siege, Niederlagen und Remis zählen nur gegen den Computer (siehe GameOutcomes).
public record GameStats(int Total, int Wins, int Losses, int Draws, int Unfinished, int TwoPlayer, int BestWinStreak = 0)
{
    public static GameStats Empty { get; } = new(0, 0, 0, 0, 0, 0);

    // Beendete Partien gegen den Computer
    public int Decided => Wins + Losses + Draws;

    // Anteil der Siege an allen beendeten Partien gegen den Computer, null ohne solche Partien
    public int? WinRatePercent => Decided == 0
        ? null
        : (int)Math.Round(100.0 * Wins / Decided, MidpointRounding.AwayFromZero);
}

public static class GameStatsCalculator
{
    public static GameStats Calculate(IEnumerable<GameSummary> games)
    {
        int total = 0, wins = 0, losses = 0, draws = 0, unfinished = 0, twoPlayer = 0;
        int streak = 0, bestStreak = 0;

        // Die Reihenfolge zählt nur für die Siegesserie: Ein Sieg verlängert sie, eine Niederlage oder
        // ein Remis beendet sie. Partien zu zweit und unfertige Partien lassen sie unberührt.
        foreach (var game in games.OrderBy(g => g.CreatedAt))
        {
            total++;

            switch (GameOutcomes.GetOutcome(game))
            {
                case GameOutcome.Win:
                    wins++;
                    streak++;
                    bestStreak = Math.Max(bestStreak, streak);
                    break;
                case GameOutcome.Loss:
                    losses++;
                    streak = 0;
                    break;
                case GameOutcome.Draw:
                    draws++;
                    streak = 0;
                    break;
                case GameOutcome.Unfinished:
                    unfinished++;
                    break;
                case GameOutcome.TwoPlayer:
                    twoPlayer++;
                    break;
            }
        }

        return new GameStats(total, wins, losses, draws, unfinished, twoPlayer, bestStreak);
    }
}
