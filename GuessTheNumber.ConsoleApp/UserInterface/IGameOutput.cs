using GuessTheNumber.Library.Models;

namespace GuessTheNumber.ConsoleApp.UserInterface;

public interface IGameOutput
{
    void ShowHint(GuessOutcome outcome, int remainingAttempts);

    void ShowWin(int attemptsUsed);

    void ShowLose(int secretNumber);
}
