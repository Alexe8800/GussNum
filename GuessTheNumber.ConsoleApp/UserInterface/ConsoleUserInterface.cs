
using GuessTheNumber.Library.Models;

namespace GuessTheNumber.ConsoleApp.UserInterface;

public sealed class ConsoleUserInterface : IPlayerInput, IGameOutput
{
    public string AskDifficulty(IReadOnlyCollection<GameRules> availableRules)
    {
        while (true)
        {
            Console.WriteLine("Choose difficulty:");

            foreach (var rule in availableRules.OrderBy(r => r.DifficultyName))
            {
                Console.WriteLine($"- {rule.DifficultyName} (range {rule.MinNumber}-{rule.MaxNumber}, attempts: {rule.MaxAttempts})");
            }

            Console.Write("Your choice: ");
            var input = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(input))
            {
                return input.Trim();
            }

            Console.WriteLine("Please enter a difficulty name.");
        }
    }

    public int AskGuess(int minNumber, int maxNumber, int remainingAttempts)
    {
        while (true)
        {
            Console.Write($"Enter your guess ({minNumber}-{maxNumber}), attempts left {remainingAttempts}: ");
            var input = Console.ReadLine();

            if (int.TryParse(input, out var guess) && guess >= minNumber && guess <= maxNumber)
            {
                return guess;
            }

            Console.WriteLine("Invalid input. Try again.");
        }
    }

    public void ShowHint(GuessOutcome outcome, int remainingAttempts)
    {
        switch (outcome)
        {
            case GuessOutcome.TooLow:
                Console.WriteLine("The secret number is greater.");
                break;
            case GuessOutcome.TooHigh:
                Console.WriteLine("The secret number is lower.");
                break;
            case GuessOutcome.Correct:
                Console.WriteLine("Correct!");
                break;
        }

        Console.WriteLine($"Remaining attempts: {remainingAttempts}");
    }

    public void ShowWin(int attemptsUsed)
    {
        Console.WriteLine($"You won in {attemptsUsed} attempts.");
    }

    public void ShowLose(int secretNumber)
    {
        Console.WriteLine($"You lost. Secret number was {secretNumber}.");
    }
}
