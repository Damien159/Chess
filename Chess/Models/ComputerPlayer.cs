namespace Chess.Models;

// Ein Zug, den der Computer spielen will. Promotion ist nur bei Bauernumwandlung gesetzt.
public record ComputerMove(Square From, Square To, PieceType? Promotion);

// Stufe 1: wählt zufällig einen der legalen Züge.
// Das Random-Objekt lässt sich von außen übergeben, damit Tests mit festem Startwert
// immer dieselben Züge bekommen.
public class ComputerPlayer(Random? random = null) : IChessEngine
{
    private readonly Random _random = random ?? Random.Shared;

    // Gibt null zurück, wenn die Partie vorbei ist oder kein Zug möglich ist.
    public ComputerMove? ChooseMove(Game game)
    {
        var moves = game.GetAllMoves();
        return moves.Count == 0 ? null : moves[_random.Next(moves.Count)];
    }
}
