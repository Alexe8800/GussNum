
using GuessTheNumber.Library.Interfaces;
using GuessTheNumber.Library.Models;

namespace GuessTheNumber.Library.Implementations;

public sealed class SuperEasy : IDifficultyRule
{
    public string Name => "Sup";

    public GameRules Rules => new(Name, 1, 3, 7);
}

