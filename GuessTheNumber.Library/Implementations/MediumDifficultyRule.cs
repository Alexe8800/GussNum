
using GuessTheNumber.Library.Interfaces;
using GuessTheNumber.Library.Models;

namespace GuessTheNumber.Library.Implementations;

public sealed class MediumDifficultyRule : IDifficultyRule
{
    public string Name => "Medium";

    public GameRules Rules => new(Name, 1, 100, 7);
}
