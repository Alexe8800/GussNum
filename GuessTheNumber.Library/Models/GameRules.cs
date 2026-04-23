
namespace GuessTheNumber.Library.Models;

public sealed record GameRules(
    string DifficultyName,
    int MinNumber,
    int MaxNumber,
    int MaxAttempts);
