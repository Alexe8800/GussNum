
using GuessTheNumber.Library.Interfaces;
using GuessTheNumber.Library.Models;

namespace GuessTheNumber.Library.Services;

public sealed class GuessTheNumberEngine : IGameEngine
{
    private readonly IRandomNumberGenerator _randomNumberGenerator;
    private readonly IGameRulesProvider _rulesProvider;

    public GuessTheNumberEngine(
        IRandomNumberGenerator randomNumberGenerator,
        IGameRulesProvider rulesProvider)
    {
        _randomNumberGenerator = randomNumberGenerator;
        _rulesProvider = rulesProvider;
    }

    public GameSession StartNewGame(string difficultyName)
    {
        var rules = _rulesProvider.GetByName(difficultyName);
        var secretNumber = _randomNumberGenerator.Next(rules.MinNumber, rules.MaxNumber + 1);

        return new GameSession(rules, secretNumber);
    }

    public GuessResult MakeGuess(GameSession session, int guess)
    {
        if (session.IsFinished)
        {
            throw new InvalidOperationException("The game is already finished.");
        }

        if (guess < session.Rules.MinNumber || guess > session.Rules.MaxNumber)
        {
            throw new ArgumentOutOfRangeException(
                nameof(guess),
                $"Guess must be in range [{session.Rules.MinNumber}, {session.Rules.MaxNumber}].");
        }

        session.RegisterAttempt();

        if (guess == session.SecretNumber)
        {
            session.Finish(isWon: true);
            return new GuessResult(
                GuessOutcome.Correct,
                session.Rules.MaxAttempts - session.AttemptsUsed,
                IsGameOver: true,
                IsWin: true);
        }

        var isNoAttemptsLeft = session.AttemptsUsed >= session.Rules.MaxAttempts;
        if (isNoAttemptsLeft)
        {
            session.Finish(isWon: false);
        }

        return new GuessResult(
            guess < session.SecretNumber ? GuessOutcome.TooLow : GuessOutcome.TooHigh,
            session.Rules.MaxAttempts - session.AttemptsUsed,
            IsGameOver: session.IsFinished,
            IsWin: false);
    }
}
