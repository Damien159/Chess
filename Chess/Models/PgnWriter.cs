using System.Globalization;
using System.Text;

namespace Chess.Models;

// Die Pflicht-Kopfzeilen, die nicht aus der Partie selbst kommen
public record PgnHeaders(string Event, string Site, DateTime Date, string White, string Black);

// Schreibt Partien im PGN-Format (Portable Game Notation), dem Standard zum Austausch von Schachpartien.
public static class PgnWriter
{
    // Komplette Partie: sieben Kopfzeilen, eine Leerzeile, dann der Zugtext.
    // Anführungszeichen und Backslashes in den Werten werden mit einem Backslash maskiert.
    public static string Write(PgnHeaders headers, IReadOnlyList<MoveRecord> moves, string? result, int lineWidth = 80)
    {
        var sb = new StringBuilder();

        AppendTag(sb, "Event", headers.Event);
        AppendTag(sb, "Site", headers.Site);
        AppendTag(sb, "Date", headers.Date.ToString("yyyy.MM.dd", CultureInfo.InvariantCulture));
        AppendTag(sb, "Round", "-");
        AppendTag(sb, "White", headers.White);
        AppendTag(sb, "Black", headers.Black);
        AppendTag(sb, "Result", result ?? "*");

        sb.Append('\n');
        sb.Append(MoveText(moves, result, lineWidth));
        sb.Append('\n');

        return sb.ToString();
    }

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

    private static void AppendTag(StringBuilder sb, string name, string value)
    {
        var escaped = value.Replace("\\", "\\\\").Replace("\"", "\\\"");
        sb.Append('[').Append(name).Append(" \"").Append(escaped).Append("\"]\n");
    }
}
