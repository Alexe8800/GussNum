using GuessTheNumber.Library.Models;

namespace GuessTheNumber.ConsoleApp.UserInterface;

public interface IPlayerInput
{
    string AskDifficulty(IReadOnlyCollection<GameRules> availableRules);

    int AskGuess(int minNumber, int maxNumber, int remainingAttempts);
}
