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
                    var value = Value(piece.Type) + PositionBonus(piece, rank, file);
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

    // Kleine Zuschläge, damit der Computer nicht blind zieht: Springer und Läufer gehören ins Zentrum,
    // Bauern sollen vorrücken, und Bauern in der Mitte sind wertvoller. In der Grundstellung heben
    // sich die Zuschläge beider Seiten auf.
    private static int PositionBonus(Piece piece, int rank, int file)
    {
        if (piece.Type is PieceType.Knight or PieceType.Bishop)
        {
            // 1 = Zentrum, 7 = Rand
            var distance = Math.Max(Math.Abs(2 * rank - 7), Math.Abs(2 * file - 7));
            return (7 - distance) * 5;
        }

        if (piece.Type == PieceType.Pawn)
        {
            // Aus Sicht der eigenen Seite gerechnet: Die Grundreihe der Bauern ist Reihe 6
            var ownRank = piece.Color == PieceColor.White ? rank : 7 - rank;
            var advance = 6 - ownRank;
            var center = file is 3 or 4 ? 10 : 0;
            return advance * 8 + center;
        }

        return 0;
    }
}
