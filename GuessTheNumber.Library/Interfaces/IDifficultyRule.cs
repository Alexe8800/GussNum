
using GuessTheNumber.Library.Models;

namespace GuessTheNumber.Library.Interfaces;

public interface IDifficultyRule
{
    string Name { get; }

    GameRules Rules { get; }
}
