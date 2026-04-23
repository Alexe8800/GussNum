
using GuessTheNumber.ConsoleApp;
using GuessTheNumber.ConsoleApp.UserInterface;
using GuessTheNumber.Library.Interfaces;
using GuessTheNumber.Library.Services;
using Microsoft.Extensions.DependencyInjection;

var serviceCollection = new ServiceCollection();

var difficultyRuleType = typeof(IDifficultyRule);
var difficultyImplementations = difficultyRuleType.Assembly
	.GetTypes()
	.Where(type =>
		!type.IsAbstract &&
		!type.IsInterface &&
		difficultyRuleType.IsAssignableFrom(type));

foreach (var implementationType in difficultyImplementations)
{
	serviceCollection.AddSingleton(difficultyRuleType, implementationType);
}

serviceCollection.AddSingleton<IRandomNumberGenerator, RandomNumberGenerator>();
serviceCollection.AddSingleton<IGameRulesProvider, DifficultyRulesProvider>();
serviceCollection.AddTransient<IGameEngine, GuessTheNumberEngine>();

serviceCollection.AddSingleton<IUserInterface, ConsoleUserInterface>();
serviceCollection.AddTransient<GameApplication>();

using var serviceProvider = serviceCollection.BuildServiceProvider();

var app = serviceProvider.GetRequiredService<GameApplication>();
app.Run();
