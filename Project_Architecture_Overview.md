# Архитектурный разбор проекта GuessTheNumber

## 1. Назначение проекта

Проект реализует консольную игру «Угадай число». Основная идея:

1. Пользователь выбирает уровень сложности.
2. Движок генерирует секретное число в диапазоне, заданном правилами уровня.
3. Пользователь делает попытки угадать число.
4. После каждой попытки получает подсказку: число больше или меньше.
5. Игра завершается победой (число угадано) или поражением (закончились попытки).

Цель архитектуры: отделить доменную логику от UI и от композиции приложения, чтобы код было проще расширять, тестировать и сопровождать.

---

## 2. Общая структура решения

Решение состоит из двух проектов:

1. GuessTheNumber.Library
Назначение: доменная область (правила, модели, игровой движок, контракты).

2. GuessTheNumber.ConsoleApp
Назначение: запуск приложения, настройка DI, адаптер консольного интерфейса и сценарий выполнения игры.

### Файлы в корне решения

1. GuessTheNumber.slnx
Файл решения, объединяет проекты.

2. Defense_Theory_SOLID_IoC.md
Теоретические заметки по SOLID и IoC.

3. Project_Architecture_Overview.md
Этот документ.

---

## 3. Состав проекта GuessTheNumber.Library

### 3.1 Папка Interfaces

Содержит абстракции, от которых зависят высокоуровневые компоненты.

1. IDifficultyRule
Контракт одного уровня сложности.

2. IGameEngine
Контракт игровой логики.

3. IGameRulesProvider
Контракт поставщика правил игры.

4. IRandomNumberGenerator
Контракт генератора случайных чисел.

### 3.2 Папка Models

Содержит доменные модели данных.

1. GameRules
Описание правил сложности: диапазон и число попыток.

2. GameSession
Состояние одной игровой сессии.

3. GuessOutcome
Результат одной попытки по направлению: меньше, больше, угадано.

4. GuessResult
Результат обработки конкретной попытки.

### 3.3 Папка Services

Содержит реализации основных доменных сервисов.

1. DifficultyRulesProvider
Агрегация и поиск правил сложностей.

2. GuessTheNumberEngine
Основная игровая логика.

3. RandomNumberGenerator
Адаптер над Random.Shared.

### 3.4 Папка Implementations

Содержит конкретные реализации IDifficultyRule:

1. EasyDifficultyRule
2. MediumDifficultyRule
3. HardDifficultyRule

---

## 4. Состав проекта GuessTheNumber.ConsoleApp

### 4.1 Корневые файлы

1. Program.cs
Точка входа, настройка Dependency Injection контейнера, регистрация сервисов и запуск приложения.

2. GameApplication.cs
Сценарный слой: управляет последовательностью шагов игры, но не реализует доменные вычисления.

### 4.2 Папка UserInterface

1. IPlayerInput
Контракт только для пользовательского ввода.

2. IGameOutput
Контракт только для пользовательского вывода.

3. ConsoleUserInterface
Консольная реализация обоих интерфейсов.

Такое разделение соответствует принципу Interface Segregation: потребители зависят только от нужной им части контракта.

---

## 5. Поток выполнения приложения

Ниже фактический сценарий от старта до завершения игры:

1. Программа запускается через Program.cs.
2. Создается ServiceCollection и регистрируются зависимости.
3. Через рефлексию автоматически находятся все реализации IDifficultyRule и регистрируются в контейнере.
4. Контейнер строится: BuildServiceProvider().
5. Из контейнера запрашивается GameApplication.
6. Вызывается метод Run().
7. GameApplication получает список правил через IGameRulesProvider.GetAll().
8. Через IPlayerInput запрашивает сложность у пользователя.
9. Валидирует сложность через IGameRulesProvider.GetByName().
10. Запускает новую игровую сессию через IGameEngine.StartNewGame().
11. Пока сессия не завершена:
    - запрашивает число через IPlayerInput.AskGuess(),
    - отправляет попытку в IGameEngine.MakeGuess(),
    - показывает подсказку через IGameOutput.ShowHint().
12. После завершения:
    - если победа: IGameOutput.ShowWin(),
    - если поражение: IGameOutput.ShowLose().

---

## 6. Зависимости между компонентами

### 6.1 GameApplication

Зависит от:

1. IGameEngine
2. IGameRulesProvider
3. IPlayerInput
4. IGameOutput

Не зависит от конкретных реализаций. Это улучшает тестируемость и расширяемость.

### 6.2 GuessTheNumberEngine

Зависит от:

1. IRandomNumberGenerator
2. IGameRulesProvider

### 6.3 DifficultyRulesProvider

Зависит от:

1. IEnumerable<IDifficultyRule>

### 6.4 ConsoleUserInterface

Не зависит от внутренних сервисов домена, работает напрямую с Console.

---

## 7. Интерфейсы и их ответственность

### 7.1 IDifficultyRule

Назначение: представить один уровень сложности.

Состав:

1. Name
Имя сложности (например: Easy).

2. Rules
Объект GameRules с диапазоном и количеством попыток.

### 7.2 IGameRulesProvider

Назначение: выдавать правила сложностей.

Методы:

1. GetAll()
Возвращает все доступные правила.

2. GetByName(string difficultyName)
Возвращает правила по имени сложности, либо выбрасывает исключение при неизвестном имени.

### 7.3 IRandomNumberGenerator

Назначение: генерация случайного числа через абстракцию.

Методы:

1. Next(int minInclusive, int maxExclusive)
Возвращает случайное число в диапазоне [minInclusive, maxExclusive).

### 7.4 IGameEngine

Назначение: вся бизнес-логика игры.

Методы:

1. StartNewGame(string difficultyName)
Создает новую игровую сессию для выбранной сложности.

2. MakeGuess(GameSession session, int guess)
Обрабатывает попытку пользователя и возвращает GuessResult.

### 7.5 IPlayerInput

Назначение: только ввод данных от игрока.

Методы:

1. AskDifficulty(IReadOnlyCollection<GameRules> availableRules)
Запрашивает у пользователя название сложности.

2. AskGuess(int minNumber, int maxNumber, int remainingAttempts)
Запрашивает число в допустимом диапазоне.

### 7.6 IGameOutput

Назначение: только вывод сообщений пользователю.

Методы:

1. ShowHint(GuessOutcome outcome, int remainingAttempts)
Вывод подсказки после попытки.

2. ShowWin(int attemptsUsed)
Вывод сообщения о победе.

3. ShowLose(int secretNumber)
Вывод сообщения о поражении.

---

## 8. Классы и их роль

### 8.1 EasyDifficultyRule, MediumDifficultyRule, HardDifficultyRule

Роль: готовые пресеты сложности.

Каждый класс:

1. Возвращает уникальное Name.
2. Возвращает соответствующий GameRules.

Параметры в текущей реализации:

1. Easy: диапазон 1..50, 10 попыток.
2. Medium: диапазон 1..100, 7 попыток.
3. Hard: диапазон 1..200, 5 попыток.

### 8.2 DifficultyRulesProvider

Роль: собрать все уровни сложности в словарь и предоставить быстрый доступ по имени.

Внутреннее состояние:

1. _rulesByName: Dictionary<string, GameRules>
Сравнение ключей без учета регистра (StringComparer.OrdinalIgnoreCase).

Поведение методов:

1. GetAll()
Возвращает snapshot всех правил (через ToArray()).

2. GetByName()
Пытается найти правила по имени, иначе бросает ArgumentException.

### 8.3 RandomNumberGenerator

Роль: изолировать механизм генерации случайного числа.

Поведение:

1. Делегирует вызов Random.Shared.Next().

### 8.4 GuessTheNumberEngine

Роль: реализует доменную логику игры.

Подробно по методам:

1. StartNewGame(difficultyName)
    - Получает правила через IGameRulesProvider.
    - Генерирует secretNumber через IRandomNumberGenerator.
    - Важно: для включения верхней границы используется Next(min, max + 1).
    - Возвращает новую GameSession.

2. MakeGuess(session, guess)
    - Проверяет, что игра еще не завершена.
    - Проверяет, что guess в допустимом диапазоне.
    - Увеличивает счетчик попыток (RegisterAttempt()).
    - Если число угадано:
      - помечает сессию завершенной и выигранной,
      - возвращает GuessResult с Outcome = Correct, IsGameOver = true, IsWin = true.
    - Если не угадано:
      - определяет, закончились ли попытки,
      - при исчерпании попыток помечает сессию завершенной и проигранной,
      - возвращает GuessResult с TooLow или TooHigh.

### 8.5 GameApplication

Роль: orchestrator уровня приложения.

Подробно по методам:

1. Run()
    - Получает доступные сложности.
    - Вызывает внутренний цикл валидации сложности.
    - Стартует сессию.
    - Циклически принимает попытки и показывает подсказки.
    - По завершению выводит финальный статус.

2. AskDifficultyUntilValid()
    - Зацикливает запрос сложности до валидного значения.
    - Ловит ArgumentException от IGameRulesProvider.GetByName().
    - При ошибке выводит сообщение и повторяет ввод.

### 8.6 ConsoleUserInterface

Роль: адаптер консольного ввода-вывода.

Поведение методов:

1. AskDifficulty()
    - Выводит список уровней (с диапазоном и числом попыток).
    - Запрашивает строку, обрезает пробелы.
    - Повторяет ввод при пустом значении.

2. AskGuess()
    - Запрашивает целое число в диапазоне.
    - Повторяет ввод, пока значение некорректно.

3. ShowHint()
    - По GuessOutcome выводит направление подсказки.
    - Дополнительно выводит остаток попыток.

4. ShowWin()
    - Выводит сообщение о победе.

5. ShowLose()
    - Выводит сообщение о поражении и секретное число.

---

## 9. Доменные модели

### 9.1 GameRules (record)

Поля:

1. DifficultyName
2. MinNumber
3. MaxNumber
4. MaxAttempts

Семантика:

1. Неизменяемое описание правил сложности.
2. Передается между слоями как value-object.

### 9.2 GameSession (class)

Состояние активной игры:

1. Rules
2. AttemptsUsed
3. IsFinished
4. IsWon
5. SecretNumber

Особенность инкапсуляции:

1. Изменение AttemptsUsed и статуса завершения возможно только внутри библиотечного слоя через internal-методы RegisterAttempt и Finish.
2. Это защищает модель от неконтролируемых изменений извне.

### 9.3 GuessOutcome (enum)

Возможные значения:

1. TooLow
2. TooHigh
3. Correct

### 9.4 GuessResult (record)

Поля:

1. Outcome
2. RemainingAttempts
3. IsGameOver
4. IsWin

Назначение:

1. Единый объект ответа движка на каждую попытку.
2. Позволяет UI слою не вычислять состояние игры самостоятельно.

---

## 10. Конфигурация DI и время жизни сервисов

Регистрации в Program.cs:

1. IDifficultyRule -> все реализации из сборки (через reflection), Singleton.
2. IRandomNumberGenerator -> RandomNumberGenerator, Singleton.
3. IGameRulesProvider -> DifficultyRulesProvider, Singleton.
4. IGameEngine -> GuessTheNumberEngine, Transient.
5. IPlayerInput -> ConsoleUserInterface, Singleton.
6. IGameOutput -> ConsoleUserInterface, Singleton.
7. GameApplication -> Transient.

Почему так:

1. Правила сложностей и провайдер правил удобны как singleton, они стабильны в рантайме.
2. Движок можно создавать transient, чтобы не хранить лишнее состояние между потенциальными запусками сессий.
3. UI-адаптер консоли не хранит тяжелое состояние, singleton допустим.

Отдельное замечание:

1. Один и тот же ConsoleUserInterface зарегистрирован под двумя интерфейсами. Это правильный паттерн после разделения «ввод/вывод» по ISP.

---

## 11. SOLID в текущей реализации

### 11.1 SRP (Single Responsibility)

1. GuessTheNumberEngine отвечает только за правила игры.
2. DifficultyRulesProvider только за предоставление правил.
3. ConsoleUserInterface только за взаимодействие с консолью.
4. GameApplication только за orchestration сценария.

### 11.2 OCP (Open/Closed)

1. Чтобы добавить новую сложность, достаточно добавить новый класс IDifficultyRule.
2. Существующие сервисы при этом не меняются.

### 11.3 LSP (Liskov Substitution)

1. Любая реализация IDifficultyRule может быть подставлена в DifficultyRulesProvider.
2. Любая реализация IPlayerInput/IGameOutput может заменить консольную без изменения GameApplication.

### 11.4 ISP (Interface Segregation)

1. Интерфейс UI разделен на два специализированных контракта: IPlayerInput и IGameOutput.
2. Зависимости стали точечными и более корректными.

### 11.5 DIP (Dependency Inversion)

1. Высокоуровневые модули зависят от интерфейсов, а не от деталей.
2. Конкретные реализации выбираются в корне композиции (Program.cs).

---

## 12. Что и как можно расширять

### 12.1 Добавление новой сложности

Шаги:

1. Создать новый класс в Library/Implementations.
2. Реализовать IDifficultyRule.
3. Задать Name и Rules.
4. Готово: Program.cs менять не нужно, класс подхватится через reflection.

### 12.2 Добавление нового типа интерфейса (GUI, Web, Telegram)

Шаги:

1. Создать новый адаптер, реализующий IPlayerInput и IGameOutput.
2. Поменять регистрации в Program.cs на новый адаптер.
3. Логику GameApplication и Engine не трогать.

### 12.3 Улучшение правил игры

Варианты:

1. Добавить подсказки «горячо/холодно» в результате GuessResult.
2. Добавить повторный запуск игры без перезапуска приложения.
3. Добавить локализацию сообщений в UI-адаптере.

---

## 13. Потенциальные риски и технические нюансы

1. Reflection-регистрация IDifficultyRule берет все реализации из сборки. Это удобно, но требует аккуратности при добавлении вспомогательных классов, случайно реализующих интерфейс.

2. DifficultyRulesProvider использует словарь с ключом Name. Если добавить две сложности с одинаковым Name (без учета регистра), в ToDictionary возникнет ошибка инициализации.

3. В GameApplication проверка сложности выполняется через исключение ArgumentException. Для больших систем это можно заменить на TryGet-подход, чтобы снизить стоимость исключений в штатном потоке.

4. ConsoleUserInterface совмещает ввод и вывод в одном классе, хотя контракты уже разделены. Это нормально для маленького проекта, но для роста можно вынести отдельные реализации ConsolePlayerInput и ConsoleGameOutput.

---

## 14. Что тестировать в первую очередь

1. GuessTheNumberEngine.MakeGuess
Проверить:
    - победа,
    - подсказка TooLow,
    - подсказка TooHigh,
    - завершение по исчерпанию попыток,
    - исключение при попытке играть после завершения,
    - исключение для guess вне диапазона.

2. DifficultyRulesProvider
Проверить:
    - case-insensitive поиск,
    - корректный возврат GetAll,
    - исключение при неизвестной сложности.

3. GameApplication
Проверить:
    - повторный запрос сложности при неверном значении,
    - корректный порядок вызовов input/output,
    - ветку победы и ветку поражения.

---

## 15. Быстрый индекс по ключевым файлам

1. Точка входа и DI
GuessTheNumber.ConsoleApp/Program.cs

2. Оркестрация сценария игры
GuessTheNumber.ConsoleApp/GameApplication.cs

3. Контракты UI
GuessTheNumber.ConsoleApp/UserInterface/IPlayerInput.cs
GuessTheNumber.ConsoleApp/UserInterface/IGameOutput.cs

4. Консольный UI-адаптер
GuessTheNumber.ConsoleApp/UserInterface/ConsoleUserInterface.cs

5. Контракты доменной области
GuessTheNumber.Library/Interfaces/IDifficultyRule.cs
GuessTheNumber.Library/Interfaces/IGameEngine.cs
GuessTheNumber.Library/Interfaces/IGameRulesProvider.cs
GuessTheNumber.Library/Interfaces/IRandomNumberGenerator.cs

6. Реализация доменной логики
GuessTheNumber.Library/Services/GuessTheNumberEngine.cs
GuessTheNumber.Library/Services/DifficultyRulesProvider.cs
GuessTheNumber.Library/Services/RandomNumberGenerator.cs

7. Реализации уровней сложности
GuessTheNumber.Library/Implementations/EasyDifficultyRule.cs
GuessTheNumber.Library/Implementations/MediumDifficultyRule.cs
GuessTheNumber.Library/Implementations/HardDifficultyRule.cs

8. Модели
GuessTheNumber.Library/Models/GameRules.cs
GuessTheNumber.Library/Models/GameSession.cs
GuessTheNumber.Library/Models/GuessOutcome.cs
GuessTheNumber.Library/Models/GuessResult.cs

---

## 16. Краткий сценарий выполнения (пример)

1. Пользователь запускает приложение.
2. Видит список Easy/Medium/Hard с параметрами.
3. Вводит Medium.
4. Движок создает сессию по правилам Medium: диапазон 1..100, 7 попыток.
5. Пользователь вводит числа.
6. После каждой попытки получает подсказку и число оставшихся попыток.
7. При угадывании выводится сообщение о победе.
8. При исчерпании попыток выводится сообщение о поражении и секретное число.

---

## 17. Итог по архитектуре

Текущая архитектура аккуратно разделяет:

1. Доменную логику (Library).
2. Слой взаимодействия с пользователем (Console UI адаптер).
3. Слой композиции и сценария выполнения (ConsoleApp + DI).

Для учебного и среднего по размеру проекта решение удачное: понятное, расширяемое, соответствующее SOLID и удобное для дальнейших тестов и развития.
