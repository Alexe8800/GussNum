
namespace GuessTheNumber.Library.Models;

public sealed class GameSession
{
    public GameSession(GameRules rules, int secretNumber)
    {
        Rules = rules;
        SecretNumber = secretNumber;
    }

    public GameRules Rules { get; }

    public int AttemptsUsed { get; private set; }

    public bool IsFinished { get; private set; }

    public bool IsWon { get; private set; }

    public int SecretNumber { get; }

    internal void RegisterAttempt()
    {
        AttemptsUsed++;
    }

    internal void Finish(bool isWon)
    {
        IsFinished = true;
        IsWon = isWon;
    }
}
