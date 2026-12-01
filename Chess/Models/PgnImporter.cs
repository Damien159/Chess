namespace Chess.Models;

// Ergebnis eines Imports: entweder die aufgebaute Partie oder eine Fehlermeldung
public record PgnImportResult(Game? Game, string? Error, IReadOnlyDictionary<string, string> Headers);

public static class PgnImporter
{
    // Baut aus PGN-Text eine Partie auf, indem alle Züge mit der echten Schachlogik gespielt werden.
    // Ein unmöglicher Zug ergibt eine Fehlermeldung, die den Zug und seine Nummer nennt.
    public static PgnImportResult Import(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return Fail("Es wurde kein Text eingefügt.");
        }

        var data = PgnTokenizer.Parse(text);

        if (data.Headers.ContainsKey("FEN"))
        {
            return Fail("Partien mit eigener Ausgangsstellung (FEN) werden nicht unterstützt.", data.Headers);
        }

        if (data.Moves.Count == 0)
        {
            return Fail("Es wurden keine Züge gefunden.", data.Headers);
        }

        var game = new Game();

        for (var i = 0; i < data.Moves.Count; i++)
        {
            var move = SanMatcher.Find(game, data.Moves[i]);

            if (move is null || !game.TryMove(move.From, move.To, move.Promotion))
            {
                return Fail($"Der Zug '{data.Moves[i]}' (Halbzug {i + 1}) ist in dieser Stellung nicht möglich.", data.Headers);
            }
        }

        ApplyResult(game, data.Result);
        return new PgnImportResult(game, null, data.Headers);
    }

    // Endet die Partie nicht schon durch die Regeln (Matt, Patt, Remisregeln), steckt hinter dem Ergebnis
    // eine Aufgabe oder ein vereinbartes Remis. So wird die Partie so gespeichert, wie sie ausging.
    private static void ApplyResult(Game game, string? result)
    {
        if (game.IsOver || result is null)
        {
            return;
        }

        switch (result)
        {
            case "1-0":
                game.Resign(PieceColor.Black);
                break;
            case "0-1":
                game.Resign(PieceColor.White);
                break;
            case "1/2-1/2":
                game.OfferDraw(PieceColor.White);
                game.AcceptDraw();
                break;
        }
    }

    private static PgnImportResult Fail(string error, IReadOnlyDictionary<string, string>? headers = null) =>
        new(null, error, headers ?? new Dictionary<string, string>());
}
