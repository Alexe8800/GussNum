
using GuessTheNumber.Library.Models;

namespace GuessTheNumber.Library.Interfaces;

public interface IGameEngine
{
    GameSession StartNewGame(string difficultyName);

    GuessResult MakeGuess(GameSession session, int guess);
}
