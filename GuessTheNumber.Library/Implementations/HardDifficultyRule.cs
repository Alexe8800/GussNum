
using GuessTheNumber.Library.Interfaces;
using GuessTheNumber.Library.Models;

namespace GuessTheNumber.Library.Implementations;

public sealed class HardDifficultyRule : IDifficultyRule
{
    public string Name => "Hard";

    public GameRules Rules => new(Name, 1, 200, 5);
}
