namespace Chess.Models;

// Computergegner der mittleren Stufe: Er rechnet Zug und Gegenzug bis zu einer festen Tiefe durch
// und wählt den Zug, nach dem er am besten dasteht, wenn der Gegner ebenfalls bestmöglich antwortet.
// Das ist Minimax in der Negamax-Schreibweise: Der Wert für den Gegner ist immer das Negative
// des eigenen Werts, deshalb reicht eine einzige Funktion für beide Seiten.
public class MinimaxPlayer(int maxDepth = 2, Random? random = null) : IChessEngine
{
    // Größer als jeder mögliche Stellungswert (Matt ist 100000 plus Restzüge)
    private const int Infinity = 1_000_000;

    private readonly Random _random = random ?? Random.Shared;

    public ComputerMove? ChooseMove(Game game)
    {
        var moves = game.GetAllMoves();

        if (moves.Count == 0)
        {
            return null;
        }

        // Gleich gute Züge sollen nicht immer in derselben Reihenfolge gewählt werden
        Shuffle(moves);

        ComputerMove? best = null;
        var bestScore = -Infinity;

        foreach (var move in moves)
        {
            var child = game.Clone();
            child.TryMove(move.From, move.To, move.Promotion);

            var score = -Negamax(child, maxDepth - 1);

            if (score > bestScore)
            {
                bestScore = score;
                best = move;
            }
        }

        return best;
    }

    // Wert der Stellung aus Sicht der Seite, die in game am Zug ist
    private static int Negamax(Game game, int depth)
    {
        if (game.Status == GameStatus.Checkmate)
        {
            // Die Seite am Zug ist matt. Mehr Restzüge heißen: Das Matt kam früher, das ist besser.
            return -(Evaluator.MateScore + depth);
        }

        if (depth == 0 || game.IsOver)
        {
            return Evaluator.Evaluate(game);
        }

        var best = -Infinity;

        foreach (var move in game.GetAllMoves())
        {
            var child = game.Clone();
            child.TryMove(move.From, move.To, move.Promotion);
            best = Math.Max(best, -Negamax(child, depth - 1));
        }

        return best;
    }

    private void Shuffle(List<ComputerMove> moves)
    {
        for (var i = moves.Count - 1; i > 0; i--)
        {
            var j = _random.Next(i + 1);
            (moves[i], moves[j]) = (moves[j], moves[i]);
        }
    }
}
