# Контекст проекта «Сапёр»

## Структура

- `Core` — библиотека с правилами игры. Не зависит от Avalonia, API, EF Core и PostgreSQL.
- `MinesweeperDesktop` — клиент Avalonia.
- `API` — ASP.NET Core API с EF Core и PostgreSQL.
- `MinesweeperConsole` — заготовка консольного клиента.

## Core

Главный класс: `ClassLibrary1.Core`.

- Игра создаётся так: `new Core(Difficulties, FieldSize, Timers)`.
- `NewGame()` создаёт пустое поле.
- Мины создаются на первом вызове `OpenCell(row, col)`; выбранная клетка исключена из размещения мин.
- Core хранит настоящее поле в `private Cell[,] _field`.
- Текущее состояние: `GameState.Playing`, `GameState.Win`, `GameState.Lose`.
- Время: `GameTime`, `ElapsedTime`, `TimeRemaining`; секундомер хранится в `private readonly Stopwatch _stopwatch`.
- После завершения игры карту мин можно получить через `ExportMineMap()` в виде строки `0` и `1`.
- `ExportMineMap()` запрещён до первого хода и до завершения игры.

### Что ещё нужно Core

Добавить публичный безопасный метод чтения клетки, например `GetCell(row, col)`, который возвращает `CellView`. Avalonia не должна получать прямой доступ к `_field` или к `Cell`.

Также лучше запускать секундомер на первом ходе, а не в `NewGame()`: иначе игрок может проиграть по времени до создания карты мин.

## Avalonia

### Навигация

`MainWindowViewModel` отвечает только за навигацию и хранит `CurrentPage`. Он реализует `INavigation`.

```csharp
public interface INavigation
{
    void NavigateTo(ViewModelBase viewModel);
}
```

Переходы выполняются через:

```csharp
_navigation.NavigateTo(new SomeViewModel(...));
```

Отдельные VM:

- `LoginViewModel` — вход;
- `RegistrationViewModel` — регистрация;
- `GameMenuViewModel` — выбор параметров новой игры;
- `TheGameViewModel` — текущая игровая партия.

Отдельные Views:

- `LoginView`;
- `RegistrationView`;
- `GameMenuView`;
- `TheGameView`.

`ViewLocator` сопоставляет `*ViewModel` с `*View`.

### Экран игры

`GameMenuViewModel.CreateNewGame()` создаёт игру:

```csharp
var game = new Core(SelectedDifficulty, SelectedFieldSize, SelectedTimer);
_navigation.NavigateTo(new TheGameViewModel(_navigation, _apiService, game));
```

`TheGameView` использует `ItemsControl` с `UniformGrid`. Число строк и столбцов берётся из Core.

`TheGameViewModel` создаёт коллекцию `Cells` из `GameCellViewModel`. Каждая клетка хранит координаты и команду `OpenCommand`. После открытия клетки ViewModel запрашивает актуальный `CellView` через `Core.GetCell()` и обновляет все клетки.

Сейчас работает открытие клеток левой кнопкой. Нужно добавить:

- флаг по правому клику;
- обновление таймера раз в секунду;
- отправку завершённой игры в API.

### API

`App.axaml.cs` создаёт один `HttpClient` с адресом API:

```csharp
BaseAddress = new Uri("https://localhost:7253/")
```

`APIService` использует пути:

```text
POST API/auth/login
POST API/auth/register
```

### Выбор режимов

`GameMenuViewModel` хранит выбранные значения как enum:

```csharp
SelectedDifficulty
SelectedFieldSize
SelectedTimer
```

Для `ComboBox` используются массивы enum:

```csharp
DifficultyOptions
FieldSizeOptions
TimerOptions
```

Человеческие названия задаются через `[Description(...)]` у enum и отображаются через `EnumDescriptionConverter`.

## API и БД

- Контроллер должен называться `APIController` (не `APIControllers`), иначе ASP.NET Core не зарегистрирует маршруты.
- В `Program.cs` зарегистрирован хешер паролей:

```csharp
builder.Services.AddScoped<IPasswordHasher<Users>, PasswordHasher<Users>>();
```

- API запущен на:

```text
https://localhost:7253
http://localhost:5225
```

### Поток сохранения игры

1. Avalonia создаёт экземпляр `Core` после выбора режима.
2. Игрок делает ходы локально через Core.
3. После `Win` или `Lose` ViewModel получает `game.ExportMineMap()`.
4. Avalonia отправляет результат, время, размер, сложность и карту мин в API.
5. API проверяет и сохраняет запись через EF Core в PostgreSQL.

Core не должен содержать `DbContext`, SQL, `HttpClient` или API DTO.

## Сборка

Проверка Avalonia в этой среде:

```bash
dotnet build MinesweeperDesktop/MinesweeperDesktop.csproj --no-restore -p:DesignTimeBuild=true
```

Проверка Core:

```bash
dotnet build Core/Core.csproj --no-restore
```

У API есть предупреждение NuGet о версии `Microsoft.OpenApi`; это не блокирует сборку.
