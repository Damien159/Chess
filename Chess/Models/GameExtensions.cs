namespace Chess.Models;

public static class GameExtensions
{
    // Alle legalen Züge der Seite am Zug. Bei einer Bauernumwandlung wird nur die Dame angeboten.
    // Ist die Partie vorbei, ist die Liste leer.
    public static List<ComputerMove> GetAllMoves(this Game game)
    {
        var moves = new List<ComputerMove>();

        for (var rank = 0; rank < 8; rank++)
        {
            for (var file = 0; file < 8; file++)
            {
                var from = new Square(rank, file);

                // GetMoves liefert nur legale Züge und nur für den Spieler am Zug
                foreach (var to in game.GetMoves(from))
                {
                    var promotion = game.IsPromotion(from, to) ? PieceType.Queen : (PieceType?)null;
                    moves.Add(new ComputerMove(from, to, promotion));
                }
            }
        }

        return moves;
    }
}
