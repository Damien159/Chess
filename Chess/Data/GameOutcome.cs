namespace Chess.Data;

// Ausgang einer Partie aus Sicht des Menschen
public enum GameOutcome
{
    Unfinished,
    TwoPlayer,
    Win,
    Loss,
    Draw
}

public static class GameOutcomes
{
    // Ohne Ergebnis ist die Partie unfertig. Ohne gespeicherte Farbe (oder bei einer Partie zu zweit)
    // gibt es keine Sicht eines Spielers, denn derselbe Mensch hat beide Seiten gespielt.
    // Ältere Partien aus der Zeit vor der Spalte HumanColor landen deshalb ebenfalls bei TwoPlayer.
    public static GameOutcome GetOutcome(GameSummary game)
    {
        if (game.Result is null)
        {
            return GameOutcome.Unfinished;
        }

        if (game.HumanColor is not ("White" or "Black"))
        {
            return GameOutcome.TwoPlayer;
        }

        if (game.Result == "1/2-1/2")
        {
            return GameOutcome.Draw;
        }

        var humanWon = (game.HumanColor == "White" && game.Result == "1-0")
                       || (game.HumanColor == "Black" && game.Result == "0-1");

        return humanWon ? GameOutcome.Win : GameOutcome.Loss;
    }
}
