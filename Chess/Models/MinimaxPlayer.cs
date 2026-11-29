using System.Diagnostics;

namespace Chess.Models;

// Computergegner ab der mittleren Stufe: Er rechnet Zug und Gegenzug durch und wählt den Zug,
// nach dem er am besten dasteht, wenn der Gegner ebenfalls bestmöglich antwortet.
// Das ist Minimax in der Negamax-Schreibweise: Der Wert für den Gegner ist immer das Negative
// des eigenen Werts, deshalb reicht eine einzige Funktion für beide Seiten.
// Alpha-Beta-Pruning schneidet Varianten ab, die der Gegner nie zulassen würde.
// Die Suchtiefe wächst Schritt für Schritt (1, 2, 3 ...). Läuft die Zeit ab, gilt das Ergebnis
// der letzten fertigen Tiefe. So hängt die Oberfläche nie lange, egal wie rechenintensiv die Stellung ist.
public class MinimaxPlayer(int maxDepth = 3, TimeSpan? timeLimit = null, Random? random = null) : IChessEngine
{
    // Größer als jeder mögliche Stellungswert (Matt ist 100000 plus Restzüge)
    private const int Infinity = 1_000_000;

    private readonly Random _random = random ?? Random.Shared;
    private readonly TimeSpan _timeLimit = timeLimit ?? TimeSpan.FromSeconds(3);

    public ComputerMove? ChooseMove(Game game)
    {
        var moves = game.GetAllMoves();

        if (moves.Count == 0)
        {
            return null;
        }

        // Gleich gute Züge sollen nicht immer in derselben Reihenfolge gewählt werden.
        // Die Sortierung danach ist stabil und lässt die gemischte Reihenfolge bei Gleichstand bestehen.
        Shuffle(moves);
        moves = Order(game, moves);

        var search = new Search(_timeLimit);
        var best = moves[0]; // Notlösung, falls schon die erste Tiefe nicht mehr fertig wird

        for (var depth = 1; depth <= maxDepth; depth++)
        {
            var (move, score) = SearchRoot(game, moves, depth, search);

            if (search.TimedOut)
            {
                break; // die unfertige Tiefe wird verworfen
            }

            best = move;

            if (Math.Abs(score) >= Evaluator.MateScore)
            {
                break; // Matt gefunden oder nicht mehr zu verhindern, tiefer rechnen bringt nichts
            }

            // Der beste Zug kommt in der nächsten Tiefe zuerst, das macht das Abschneiden wirksamer
            moves = [best, .. moves.Where(m => m != best)];
        }

        return best;
    }

    private static (ComputerMove Move, int Score) SearchRoot(
        Game game, List<ComputerMove> moves, int depth, Search search)
    {
        var best = moves[0];
        var alpha = -Infinity;

        foreach (var move in moves)
        {
            var child = game.Clone();
            child.TryMove(move.From, move.To, move.Promotion);

            var score = -Negamax(child, depth - 1, -Infinity, -alpha, search);

            if (search.TimedOut)
            {
                break;
            }

            if (score > alpha)
            {
                alpha = score;
                best = move;
            }
        }

        return (best, alpha);
    }

    // Wert der Stellung aus Sicht der Seite, die in game am Zug ist.
    // alpha ist das Beste, was die Seite am Zug schon sicher hat, beta das Beste, das der Gegner zulässt.
    private static int Negamax(Game game, int depth, int alpha, int beta, Search search)
    {
        if (search.CheckTime())
        {
            return 0; // Ergebnis ist wertlos, der Aufrufer verwirft die ganze Tiefe
        }

        if (game.Status == GameStatus.Checkmate)
        {
            // Die Seite am Zug ist matt. Mehr Restzüge heißen: Das Matt kam früher, das ist besser.
            return -(Evaluator.MateScore + depth);
        }

        if (depth == 0 || game.IsOver)
        {
            return Evaluator.Evaluate(game);
        }

        foreach (var move in Order(game, game.GetAllMoves()))
        {
            var child = game.Clone();
            child.TryMove(move.From, move.To, move.Promotion);

            var score = -Negamax(child, depth - 1, -beta, -alpha, search);

            if (score >= beta)
            {
                return beta; // Der Gegner würde schon den Zug davor nie zulassen, der Rest ist egal
            }

            if (score > alpha)
            {
                alpha = score;
            }
        }

        return alpha;
    }

    // Schlagzüge zuerst, wertvolle Beute zuerst. Gute Züge früh zu finden macht das Abschneiden wirksamer.
    private static List<ComputerMove> Order(Game game, List<ComputerMove> moves) =>
        moves
            .OrderByDescending(m => game.Board[m.To] is { } target ? Evaluator.Value(target.Type) : 0)
            .ToList();

    private void Shuffle(List<ComputerMove> moves)
    {
        for (var i = moves.Count - 1; i > 0; i--)
        {
            var j = _random.Next(i + 1);
            (moves[i], moves[j]) = (moves[j], moves[i]);
        }
    }

    // Merkt sich Startzeit und Zeitlimit einer einzelnen Suche
    private sealed class Search(TimeSpan limit)
    {
        private readonly long _start = Stopwatch.GetTimestamp();

        public bool TimedOut { get; private set; }

        public bool CheckTime()
        {
            if (!TimedOut && Stopwatch.GetElapsedTime(_start) > limit)
            {
                TimedOut = true;
            }

            return TimedOut;
        }
    }
}
