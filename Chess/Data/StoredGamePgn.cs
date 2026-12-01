using Chess.Models;

namespace Chess.Data;

public static class StoredGamePgn
{
    // PGN einer gespeicherten Partie. Das Ergebnis kommt aus der Datenbank, weil Aufgabe und Remis
    // durch Einigung nicht in den Zügen stehen. Die Namen sind bewusst allgemein gehalten,
    // damit keine E-Mail-Adressen in einer weitergegebenen Datei landen.
    public static string ToPgn(this StoredGame stored)
    {
        var game = stored.ToGame();

        var (white, black) = stored.HumanColor switch
        {
            "White" => ("Ich", "Computer"),
            "Black" => ("Computer", "Ich"),
            _ => ("Spieler 1", "Spieler 2")
        };

        var headers = new PgnHeaders("ChessPlatform", "ChessPlatform", stored.CreatedAt, white, black);
        return PgnWriter.Write(headers, game.Moves, stored.Result);
    }
}
