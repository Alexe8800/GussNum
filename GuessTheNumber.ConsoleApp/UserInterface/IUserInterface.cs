
using GuessTheNumber.Library.Models;

namespace GuessTheNumber.ConsoleApp.UserInterface;

public interface IUserInterface
{
    string AskDifficulty(IReadOnlyCollection<GameRules> availableRules);

    int AskGuess(int minNumber, int maxNumber, int remainingAttempts);

    void ShowHint(GuessOutcome outcome, int remainingAttempts);

    void ShowWin(int attemptsUsed);

    void ShowLose(int secretNumber);
}
