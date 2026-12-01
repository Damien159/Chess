using System.Text.RegularExpressions;

namespace Chess.Models;

// Ordnet einen Notationstext (zum Beispiel "Nf3", "exd6" oder "O-O") dem passenden legalen Zug zu.
// Statt Notationsregeln noch einmal nachzubauen, werden die legalen Züge ausprobiert: Der Zug,
// dessen Notation (so wie Game sie schreibt) zum Text passt, ist der gesuchte. Damit gelten für Import
// und Anzeige dieselben Regeln.
public static class SanMatcher
{
    private static readonly PieceType[] Promotions =
        [PieceType.Queen, PieceType.Rook, PieceType.Bishop, PieceType.Knight];

    // Gibt null zurück, wenn kein legaler Zug zum Text passt (auch bei zu ungenauer Schreibweise,
    // zum Beispiel "Nd2", wenn zwei Springer dorthin ziehen können).
    public static ComputerMove? Find(Game game, string san)
    {
        var wanted = Clean(san);

        if (wanted.Length < 2)
        {
            return null;
        }

        var castle = wanted is "O-O" or "O-O-O";
        Square? destination = null;

        if (!castle)
        {
            var core = Regex.Replace(wanted, "=[QRBN]$", "");

            if (core.Length < 2)
            {
                return null;
            }

            destination = ParseSquare(core[^2..]);

            if (destination is null)
            {
                return null;
            }
        }

        foreach (var candidate in Candidates(game))
        {
            // Zuerst die billige Vorauswahl über das Zielfeld, erst dann wird eine Kopie gespielt
            if (castle ? !IsCastlingMove(game, candidate, wanted) : candidate.To != destination)
            {
                continue;
            }

            var copy = game.Clone();

            if (copy.TryMove(candidate.From, candidate.To, candidate.Promotion)
                && Clean(copy.Moves[^1].Notation) == wanted)
            {
                return candidate;
            }
        }

        return null;
    }

    // Schach (+), Matt (#) und Bewertungen (!, ?) werden ignoriert, sie ergeben sich aus der Stellung
    private static string Clean(string san) => san.Trim().TrimEnd('+', '#', '!', '?');

    // Alle legalen Züge, bei einer Umwandlung mit jeder der vier Figuren
    private static IEnumerable<ComputerMove> Candidates(Game game)
    {
        foreach (var move in game.GetAllMoves())
        {
            if (move.Promotion is null)
            {
                yield return move;
                continue;
            }

            foreach (var promotion in Promotions)
            {
                yield return move with { Promotion = promotion };
            }
        }
    }

    private static bool IsCastlingMove(Game game, ComputerMove move, string wanted) =>
        game.Board[move.From] is { Type: PieceType.King }
        && Math.Abs(move.To.File - move.From.File) == 2
        && move.To.File == (wanted == "O-O" ? 6 : 2);

    private static Square? ParseSquare(string name)
    {
        if (name.Length != 2 || name[0] is < 'a' or > 'h' || name[1] is < '1' or > '8')
        {
            return null;
        }

        return new Square(8 - (name[1] - '0'), name[0] - 'a');
    }
}
