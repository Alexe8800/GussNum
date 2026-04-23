
using GuessTheNumber.Library.Models;

namespace GuessTheNumber.Library.Interfaces;

public interface IGameRulesProvider
{
    IReadOnlyCollection<GameRules> GetAll();

    GameRules GetByName(string difficultyName);
}
