using System.Text;
using System.Text.RegularExpressions;

namespace Chess.Models;

// Das Ergebnis des Einlesens: Kopfzeilen, Züge als Text (zum Beispiel "Nf3") und das Ergebnis.
// Result ist null, wenn kein Ergebnis oder ein Stern (Partie läuft noch) dasteht.
public record PgnData(IReadOnlyDictionary<string, string> Headers, IReadOnlyList<string> Moves, string? Result);

// Zerlegt PGN-Text in Kopfzeilen, Züge und Ergebnis. Kommentare, Varianten, Bewertungszeichen
// und Zugnummern werden entfernt. Gelesen wird nur die erste Partie im Text.
public static class PgnTokenizer
{
    private static readonly Regex HeaderLine = new(@"^\[\s*(\w+)\s+""((?:[^""\\]|\\.)*)""\s*\]\s*$");
    private static readonly Regex Nag = new(@"\$\d+");
    private static readonly Regex MoveNumber = new(@"\d+\.+");

    public static PgnData Parse(string text)
    {
        var lines = text.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
        var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        // Zuerst der Kopfbereich: Zeilen wie [White "Ich"], dazwischen sind Leerzeilen erlaubt
        var bodyStart = 0;
        while (bodyStart < lines.Length)
        {
            var line = lines[bodyStart].Trim();

            if (line.Length == 0)
            {
                bodyStart++;
                continue;
            }

            var match = HeaderLine.Match(line);
            if (!match.Success)
            {
                break;
            }

            headers[match.Groups[1].Value] = Regex.Replace(match.Groups[2].Value, @"\\(.)", "$1");
            bodyStart++;
        }

        var body = StripCommentsAndVariations(string.Join("\n", lines.Skip(bodyStart)));
        body = Nag.Replace(body, " ");         // $1, $2 ... sind Bewertungssymbole
        body = MoveNumber.Replace(body, " ");  // "1." und "1..." (auch direkt vor dem Zug: "1.e4")

        var moves = new List<string>();
        string? result = null;

        foreach (var raw in body.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
        {
            var token = raw.TrimEnd('!', '?'); // e4!? und Nf3?! sind Bewertungen, keine Züge

            if (token.Length == 0)
            {
                continue;
            }

            if (token is "1-0" or "0-1" or "1/2-1/2" or "*" or "\u00BD-\u00BD")
            {
                result = token switch
                {
                    "*" => null,
                    "\u00BD-\u00BD" => "1/2-1/2",
                    _ => token
                };
                break; // alles danach gehört zu einer weiteren Partie
            }

            // Manche Programme schreiben die Rochade mit Nullen
            moves.Add(token switch { "0-0-0" => "O-O-O", "0-0" => "O-O", _ => token });
        }

        return new PgnData(headers, moves, result);
    }

    // Entfernt {Kommentare}, ;Zeilenkommentare und (Varianten, auch verschachtelt)
    private static string StripCommentsAndVariations(string text)
    {
        var sb = new StringBuilder();
        var depth = 0;
        var inBrace = false;
        var inLine = false;

        foreach (var c in text)
        {
            if (inBrace)
            {
                if (c == '}') inBrace = false;
                continue;
            }

            if (inLine)
            {
                if (c == '\n')
                {
                    inLine = false;
                    sb.Append('\n');
                }

                continue;
            }

            if (c == '{') { inBrace = true; continue; }
            if (c == ';') { inLine = true; continue; }
            if (c == '(') { depth++; continue; }
            if (c == ')') { if (depth > 0) depth--; continue; }

            if (depth == 0)
            {
                sb.Append(c);
            }
        }

        return sb.ToString();
    }
}
