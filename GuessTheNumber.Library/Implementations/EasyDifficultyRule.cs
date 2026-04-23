
using GuessTheNumber.Library.Interfaces;
using GuessTheNumber.Library.Models;

namespace GuessTheNumber.Library.Implementations;

public sealed class EasyDifficultyRule : IDifficultyRule
{
    public string Name => "Easy";

    public GameRules Rules => new(Name, 1, 50, 10);
}
