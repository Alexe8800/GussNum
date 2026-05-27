
// Подключает корневое пространство имён приложения (типы внутри проекта ConsoleApp)
using GuessTheNumber.ConsoleApp;
// Подключает пространство имён с реализацией пользовательского интерфейса
using GuessTheNumber.ConsoleApp.UserInterface;
using GuessTheNumber.Library.Implementations;

// Импорт интерфейсов библиотечного проекта (контракты сервисов)
using GuessTheNumber.Library.Interfaces;
// Импорт реализаций служб из библиотечного проекта
using GuessTheNumber.Library.Services;
// Подключение библиотеки для внедрения зависимостей (DI)
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;

// Создаём коллекцию регистраций сервисов — конфигурация DI-контейнера
//
// Подробная теория и практические рекомендации:
//
// Что такое DI-контейнер (ServiceProvider):
// - Это фабрика/менеджер зависимостей: вы регистрируете «какой сервис за что
//   отвечает» (интерфейс -> реализация), а контейнер создаёт экземпляры и
//   внедряет зависимости автоматически.
// - Регистрации делаются в `ServiceCollection`, затем на их основе строится
//   `ServiceProvider` — реальный контейнер, который выдаёт объекты.
//
// Жизненные циклы (lifetimes) — ключевой момент при проектировании:
// - Singleton
//   Плюсы: одна инстанция на весь контейнер, экономия ресурсов, удобен для
//   кэшей, конфигураций, провайдеров правил. Экземпляр создаётся один раз
//   (при первом запросе или при построении) и живёт до Dispose контейнера.
//   Минусы: общий mutable state — риск гонок в многопоточных сценариях;
//   сложнее тестировать в некоторых случаях; может держать дорогостоящие
//   ресурсы дольше, чем нужно.
// - Transient
//   Плюсы: новый экземпляр при каждом запросе — хорош для безсостояниевых
//   лёгких сервисов или когда нужна изоляция между вызовами. Упрощает
//   предсказуемость поведения (нет разделяемого состояния).
//   Минусы: более частое создание объектов — потенциалная нагрузка на GC
//   и расходы на инициализацию, если объекты тяжёлые.
// - Scoped
//   Используется в рамках scope (например, веб-запрос). В консольных
//   приложениях редко применяют, но полезен в серверных сценариях.
//
// Практические советы:
// - Делайте `Singleton` для: кэшей, конфигураций, статических провайдеров
//   правил, клиентов с внутренним пулом соединений (если потокобезопасны).
// - Делайте `Transient` для: лёгких сервисов без состояния, обработчиков
//   команд, объектов, которые должны быть изолированы между использованиями.
// - Избегайте регистрации `Singleton`, если реализация зависит от `Scoped`
//   сервиса — это приводит к "captured dependency" и потенциальным проблемам.
// - Если реализация реализует `IDisposable`, и вы регистрировали её как
//   `Singleton` или `Scoped`, контейнер вызовет `Dispose` при завершении
//   `ServiceProvider` (при использовании `using var serviceProvider`).
//
// Примеры (псевдокод внутри комментариев):
// - Регистрация Singleton:
//     serviceCollection.AddSingleton<IMyCache, MemoryCache>();
//   Когда использовать: кэш конфигурации или данных на весь жизненный цикл.
// - Регистрация Transient:
//     serviceCollection.AddTransient<IHandler, CommandHandler>();
//   Когда использовать: обработчики команд, краткоживущие объекты.
//
// Пример риска (captured dependency):
// - Плохо: Singleton зависит от Scoped
//     serviceCollection.AddSingleton<ISingletonService, SingletonService>();
//     // а SingletonService зависит от IScopedService — это создаст проблемы
//   Правильно: сделать либо оба Scoped, либо Singleton не должен требовать Scoped.
//
// Пример выбора для этого проекта (почему мы так зарегистрировали):
// - `RandomNumberGenerator` как Singleton — генератор случайных чисел можно
//   разделять и держать один экземпляр (экономия), если он потокобезопасен.
// - `DifficultyRulesProvider` как Singleton — провайдер правил общ для всех
//   экземпляров игры и изменяется редко.
// - `GuessTheNumberEngine` как Transient — игровая логика может содержать
//   состояние игры, и каждый раз при старте новой сессии удобнее иметь
//   новый чистый экземпляр.
// - `GameApplication` как Transient — при запуске мы запрашиваем один
//   экземпляр приложения; можно было сделать и Singleton, но Transient
//   даёт более явное управление временем жизни через контейнер.
//
// Замечание по потокобезопасности: если Singleton хранит изменяемое состояние,
// нужно обеспечить синхронизацию или перейти на immutable-подход.
//
var serviceCollection = new ServiceCollection();

// Получаем объект Type для интерфейса IDifficultyRule (будем искать реализации через рефлексию)
var difficultyRuleType = typeof(IDifficultyRule);
// Извлекаем все типы из той же сборки и фильтруем только конкретные реализации IDifficultyRule
var difficultyImplementations = difficultyRuleType.Assembly
	.GetTypes()
	.Where(type =>
		// Исключаем абстрактные классы — их нельзя инстанцировать
		!type.IsAbstract &&
		// Исключаем сами интерфейсы
		!type.IsInterface &&
		// Оставляем только типы, которые реализуют IDifficultyRule
		difficultyRuleType.IsAssignableFrom(type));

// Регистрируем найденные реализации правил сложности в контейнере
// Регистрируем по типу сервиса (IDifficultyRule) с конкретной реализацией
foreach (var implementationType in difficultyImplementations)
{
	// AddSingleton: одна инстанция на весь жизненный цикл контейнера
	serviceCollection.AddSingleton(difficultyRuleType, implementationType);
}
// Регистрируем конкретные сервисы с указанием интерфейса и реализации
// RandomNumberGenerator будет предоставляться как IRandomNumberGenerator (Singleton)
serviceCollection.AddSingleton<IRandomNumberGenerator, RandomNumberGenerator>();
// DifficultyRulesProvider будет поставляться как IGameRulesProvider (Singleton)
serviceCollection.AddSingleton<IGameRulesProvider, DifficultyRulesProvider>();
// GuessTheNumberEngine регистрируем как реализацию IGameEngine с временем жизни Transient
// (новый экземпляр при каждом запросе)
serviceCollection.AddTransient<IGameEngine, GuessTheNumberEngine>();

// Загружаем конфигурацию из appsettings.json (при наличии) и переменных окружения
var configuration = new ConfigurationBuilder()
	.SetBasePath(AppContext.BaseDirectory)
	.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
	.Build();

// Берём токен из конфигурации (appsettings.json) или, при отсутствии, из переменных окружения
var telegramToken = configuration["Telegram:BotToken"]; 
if (string.IsNullOrWhiteSpace(telegramToken))
	telegramToken = Environment.GetEnvironmentVariable("TELEGRAM_BOT_TOKEN");
if (!string.IsNullOrWhiteSpace(telegramToken))
{
	var telegramUi = new GuessTheNumber.ConsoleApp.UserInterface.Telegram(telegramToken);
	serviceCollection.AddSingleton<IPlayerInput>(telegramUi);
	serviceCollection.AddSingleton<IGameOutput>(telegramUi);
}
else
{
	// Консольный пользовательский интерфейс как Singleton
	serviceCollection.AddSingleton<IPlayerInput, ConsoleUserInterface>();
	serviceCollection.AddSingleton<IGameOutput, ConsoleUserInterface>();
}
// Регистрируем сам GameApplication (без интерфейса) как Transient 
serviceCollection.AddTransient<GameApplication>();

// Создаём контейнер (ServiceProvider) на основе регистраций
// using var гарантирует Dispose при выходе из области видимости
using var serviceProvider = serviceCollection.BuildServiceProvider();

// Запрашиваем GameApplication у контейнера. GetRequiredService бросит, если не найдено.
var app = serviceProvider.GetRequiredService<GameApplication>();
// Запускаем приложение — метод Run содержит основную логику старта/цикла игры
app.Run();
