using System.Text;

namespace Chess.Models;

// Schreibt Partien im PGN-Format (Portable Game Notation), dem Standard zum Austausch von Schachpartien.
public static class PgnWriter
{
    // Zugtext wie "1. e4 e5 2. Nf3 Nc6 *". Die Zeilen werden bei lineWidth Zeichen umgebrochen,
    // so wie es das PGN-Format empfiehlt. Ohne Ergebnis steht am Ende ein Stern: Die Partie läuft noch.
    public static string MoveText(IReadOnlyList<MoveRecord> moves, string? result, int lineWidth = 80)
    {
        var tokens = new List<string>();

        for (var i = 0; i < moves.Count; i++)
        {
            if (i % 2 == 0)
            {
                tokens.Add($"{i / 2 + 1}.");
            }

            tokens.Add(moves[i].Notation);
        }

        tokens.Add(result ?? "*");

        var sb = new StringBuilder();
        var lineLength = 0;

        foreach (var token in tokens)
        {
            if (lineLength > 0 && lineLength + 1 + token.Length > lineWidth)
            {
                sb.Append('\n');
                lineLength = 0;
            }
            else if (lineLength > 0)
            {
                sb.Append(' ');
                lineLength++;
            }

            sb.Append(token);
            lineLength += token.Length;
        }

        return sb.ToString();
    }
}
