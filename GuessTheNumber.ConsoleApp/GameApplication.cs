
using GuessTheNumber.ConsoleApp.UserInterface;
using GuessTheNumber.Library.Interfaces;
using GuessTheNumber.Library.Models;

namespace GuessTheNumber.ConsoleApp;

public sealed class GameApplication
{
    private readonly IGameEngine _gameEngine;
    private readonly IGameRulesProvider _gameRulesProvider;
    private readonly IPlayerInput _playerInput;
    private readonly IGameOutput _gameOutput;

    public GameApplication(
        IGameEngine gameEngine,
        IGameRulesProvider gameRulesProvider,
        IPlayerInput playerInput,
        IGameOutput gameOutput)
    {
        _gameEngine = gameEngine;
        _gameRulesProvider = gameRulesProvider;
        _playerInput = playerInput;
        _gameOutput = gameOutput;
    }

    public void Run()
    {
        var availableRules = _gameRulesProvider.GetAll();
        var difficulty = AskDifficultyUntilValid(availableRules);

        var session = _gameEngine.StartNewGame(difficulty);

        while (!session.IsFinished)
        {
            var remainingAttempts = session.Rules.MaxAttempts - session.AttemptsUsed;
            var guess = _playerInput.AskGuess(
                session.Rules.MinNumber,
                session.Rules.MaxNumber,
                remainingAttempts);

            var result = _gameEngine.MakeGuess(session, guess);
            _gameOutput.ShowHint(result.Outcome, result.RemainingAttempts);
        }

        if (session.IsWon)
        {
            _gameOutput.ShowWin(session.AttemptsUsed);
            return;
        }

        _gameOutput.ShowLose(session.SecretNumber);
    }

    private string AskDifficultyUntilValid(IReadOnlyCollection<GameRules> availableRules)
    {
        while (true)
        {
            var difficulty = _playerInput.AskDifficulty(availableRules);

            try
            {
                _gameRulesProvider.GetByName(difficulty);
                return difficulty;
            }
            catch (ArgumentException)
            {
                Console.WriteLine("Unknown difficulty. Try again.");
            }
        }
    }
}
