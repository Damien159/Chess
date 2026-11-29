namespace Chess.Models;

// Alles, was die Oberfläche von einem Computerspieler braucht: Aus einer Partie einen Zug wählen.
// So lassen sich verschiedene Stärken austauschen, ohne die Seite umzubauen.
public interface IChessEngine
{
    // Gibt null zurück, wenn die Partie vorbei ist oder kein Zug möglich ist.
    ComputerMove? ChooseMove(Game game);
}
