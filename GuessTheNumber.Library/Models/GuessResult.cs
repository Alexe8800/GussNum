
namespace GuessTheNumber.Library.Models;

public sealed record GuessResult(
    GuessOutcome Outcome,
    int RemainingAttempts,
    bool IsGameOver,
    bool IsWin);
