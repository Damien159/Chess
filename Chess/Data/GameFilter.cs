namespace Chess.Data;

public enum GameFilterKind
{
    All,
    Open,
    Finished
}

public static class GameFilter
{
    // Liest den Wert aus der Adresse (zum Beispiel games?filter=open). Unbekanntes bedeutet: alle.
    public static GameFilterKind Parse(string? value) => value?.ToLowerInvariant() switch
    {
        "open" => GameFilterKind.Open,
        "finished" => GameFilterKind.Finished,
        _ => GameFilterKind.All
    };

    // Unfertig heißt: noch kein Ergebnis. Die Reihenfolge der Liste bleibt erhalten.
    public static List<GameSummary> Apply(IEnumerable<GameSummary> games, GameFilterKind kind) => kind switch
    {
        GameFilterKind.Open => games.Where(g => g.Result is null).ToList(),
        GameFilterKind.Finished => games.Where(g => g.Result is not null).ToList(),
        _ => games.ToList()
    };
}
