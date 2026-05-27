
using GuessTheNumber.Library.Models;
using Telegram.Bot;
using Telegram.Bot.Exceptions;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace GuessTheNumber.ConsoleApp.UserInterface
{
    internal sealed class Telegram : IGameOutput, IPlayerInput, IDisposable
    {
        private readonly TelegramBotClient _client;
        private long _chatId;
        private TaskCompletionSource<string?>? _difficultyTcs;
        private TaskCompletionSource<int>? _guessTcs;
        private readonly CancellationTokenSource _cts = new();

        public Telegram(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
                throw new ArgumentException("Telegram token must be provided", nameof(token));

            _client = new TelegramBotClient(token);
            _client.StartReceiving(HandleUpdateAsync, HandleErrorAsync, cancellationToken: _cts.Token);
        }

        private async Task HandleUpdateAsync(ITelegramBotClient botClient, Update update, CancellationToken ct)
        {
            if (update.Message is not { } message) return;

            _chatId = message.Chat.Id;

            var text = message.Text?.Trim() ?? string.Empty;

            if (_difficultyTcs is not null && !_difficultyTcs.Task.IsCompleted)
            {
                _difficultyTcs.TrySetResult(text);
                return;
            }

            if (_guessTcs is not null && !_guessTcs.Task.IsCompleted)
            {
                if (int.TryParse(text, out var value))
                {
                    _guessTcs.TrySetResult(value);
                }
                else
                {
                    await botClient.SendTextMessageAsync(_chatId, "Please send an integer number.", cancellationToken: ct);
                }
            }
        }

        private Task HandleErrorAsync(ITelegramBotClient botClient, Exception exception, CancellationToken ct)
        {
            // swallow errors for now - in a real app log them
            if (exception is ApiRequestException) { }
            return Task.CompletedTask;
        }

        private void EnsureChatConnected()
        {
            if (_chatId != 0) return;

            // Wait a bit for the first incoming message to establish chat id.
            var sw = System.Diagnostics.Stopwatch.StartNew();
            var timeout = TimeSpan.FromMinutes(5);
            while (_chatId == 0 && sw.Elapsed < timeout)
            {
                Thread.Sleep(250);
            }

            if (_chatId == 0)
                throw new InvalidOperationException("No Telegram chat connected within timeout. Start the bot and send any message to establish the chat.");
        }

        public string AskDifficulty(IReadOnlyCollection<GameRules> availableRules)
        {
            if (availableRules is null || availableRules.Count == 0)
                throw new ArgumentException("No available rules provided", nameof(availableRules));

            EnsureChatConnected();

            var sb = new System.Text.StringBuilder();
            sb.AppendLine("Choose difficulty by number or name:");
            var idx = 1;
            foreach (var r in availableRules)
            {
                sb.AppendLine($"{idx}. {r.DifficultyName} (range {r.MinNumber}-{r.MaxNumber}, attempts {r.MaxAttempts})");
                idx++;
            }

            _client.SendTextMessageAsync(_chatId, sb.ToString()).GetAwaiter().GetResult();

            _difficultyTcs = new TaskCompletionSource<string?>(TaskCreationOptions.RunContinuationsAsynchronously);
            var completed = _difficultyTcs.Task.Wait(TimeSpan.FromMinutes(5));
            var answer = completed ? _difficultyTcs.Task.Result ?? string.Empty : string.Empty;

            // try parse as index
            if (int.TryParse(answer, out var chosenIndex) && chosenIndex >= 1 && chosenIndex <= availableRules.Count)
                return availableRules.ElementAt(chosenIndex - 1).DifficultyName;

            // try match by name
            var matched = availableRules.FirstOrDefault(r => string.Equals(r.DifficultyName, answer, StringComparison.OrdinalIgnoreCase));
            return matched?.DifficultyName ?? availableRules.First().DifficultyName;
        }

        public int AskGuess(int minNumber, int maxNumber, int remainingAttempts)
        {
            EnsureChatConnected();

            var prompt = $"Guess a number between {minNumber} and {maxNumber}. Attempts left: {remainingAttempts}. Send just the number.";
            _client.SendTextMessageAsync(_chatId, prompt).GetAwaiter().GetResult();

            _guessTcs = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
            var completed = _guessTcs.Task.Wait(TimeSpan.FromMinutes(5));
            if (!completed)
                throw new TimeoutException("No guess received from Telegram within timeout.");

            var guess = _guessTcs.Task.Result;
            if (guess < minNumber) guess = minNumber;
            if (guess > maxNumber) guess = maxNumber;
            return guess;
        }

        public void ShowHint(GuessOutcome outcome, int remainingAttempts)
        {
            if (_chatId == 0) return;
            var text = outcome switch
            {
                GuessOutcome.TooLow => $"Too low. Attempts left: {remainingAttempts}",
                GuessOutcome.TooHigh => $"Too high. Attempts left: {remainingAttempts}",
                GuessOutcome.Correct => $"Correct! Attempts left: {remainingAttempts}",
                _ => $"Result: {outcome}. Attempts left: {remainingAttempts}"
            };
            _client.SendTextMessageAsync(_chatId, text).GetAwaiter().GetResult();
        }

        public void ShowWin(int attemptsUsed)
        {
            if (_chatId == 0) return;
            _client.SendTextMessageAsync(_chatId, $"You win! Attempts used: {attemptsUsed}").GetAwaiter().GetResult();
        }

        public void ShowLose(int secretNumber)
        {
            if (_chatId == 0) return;
            _client.SendTextMessageAsync(_chatId, $"You lose. The secret number was {secretNumber}").GetAwaiter().GetResult();
        }

        public void Dispose()
        {
            try
            {
                _cts.Cancel();
            }
            catch { }
            _cts.Dispose();
        }
    }
}
