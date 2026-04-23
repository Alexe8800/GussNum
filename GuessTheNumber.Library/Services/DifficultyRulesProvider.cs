
using GuessTheNumber.Library.Interfaces;
using GuessTheNumber.Library.Models;

namespace GuessTheNumber.Library.Services;

public sealed class DifficultyRulesProvider : IGameRulesProvider
{
    private readonly Dictionary<string, GameRules> _rulesByName;

    public DifficultyRulesProvider(IEnumerable<IDifficultyRule> difficultyRules)
    {
        _rulesByName = difficultyRules
            .ToDictionary(
                rule => rule.Name,
                rule => rule.Rules,
                StringComparer.OrdinalIgnoreCase);
    }

    public IReadOnlyCollection<GameRules> GetAll()
    {
        return _rulesByName.Values.ToArray();
    }

    public GameRules GetByName(string difficultyName)
    {
        if (_rulesByName.TryGetValue(difficultyName, out var rules))
        {
            return rules;
        }

        throw new ArgumentException($"Unknown difficulty: {difficultyName}", nameof(difficultyName));
    }
}
