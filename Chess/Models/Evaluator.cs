namespace Chess.Models;

// Bewertet eine Stellung. Die Zahlen sind Hundertstel-Bauern: Ein Bauer ist 100 wert, eine Dame 900.
public static class Evaluator
{
    // Wert eines Matts. Er ist viel größer als jeder Materialvorsprung.
    public const int MateScore = 100_000;

    // Wert aus Sicht der Seite, die am Zug ist. Positiv heißt: Die Seite am Zug steht besser.
    public static int Evaluate(Game game)
    {
        if (game.Status == GameStatus.Checkmate)
        {
            return -MateScore; // die Seite am Zug ist matt
        }

        if (game.IsOver)
        {
            return 0; // Patt und alle Remisarten
        }

        var score = 0;

        for (var rank = 0; rank < 8; rank++)
        {
            for (var file = 0; file < 8; file++)
            {
                if (game.Board[rank, file] is { } piece)
                {
                    var value = Value(piece.Type);
                    score += piece.Color == game.CurrentTurn ? value : -value;
                }
            }
        }

        return score;
    }

    // Der König hat keinen Wert, er ist immer da.
    public static int Value(PieceType type) => type switch
    {
        PieceType.Pawn => 100,
        PieceType.Knight => 320,
        PieceType.Bishop => 330,
        PieceType.Rook => 500,
        PieceType.Queen => 900,
        _ => 0
    };
}
