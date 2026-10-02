using ClassLibrary1;

namespace Minesweeper;

internal static class Program
{
    private static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        while (true)
        {
            var game = CreateGame();
            if (game is null)
                return;

            if (!Play(game))
                return;
        }
    }

    private static Core? CreateGame()
    {
        Console.Clear();
        Console.WriteLine("САПЁР");
        Console.WriteLine("Введите q в любом вопросе, чтобы выйти.\n");

        var difficulty = ReadOption("Сложность: 1 — лёгкая (10%), 2 — средняя (15%), 3 — сложная (20%)", [Difficulties.Easy, Difficulties.Medium, Difficulties.Hard]);
        if (difficulty is null)
            return null;

        var fieldSize = ReadOption("Размер: 1 — 9×9, 2 — 12×12, 3 — 20×20", [FieldSize.Small, FieldSize.Medium, FieldSize.Big]);
        if (fieldSize is null)
            return null;

        var timer = ReadOption("Лимит: 1 — 10 минут, 2 — 20 минут, 3 — 40 минут", [Timers.TenMinutes, Timers.TwentyMinutes, Timers.FortyMinutes]);
        return timer is null ? null : new Core(difficulty.Value, fieldSize.Value, timer.Value);
    }

    private static T? ReadOption<T>(string prompt, IReadOnlyList<T> options) where T : struct
    {
        while (true)
        {
            Console.WriteLine(prompt);
            Console.Write("> ");
            var input = Console.ReadLine()?.Trim().ToLowerInvariant();

            if (input == "q")
                return null;
            if (int.TryParse(input, out var selected) && selected >= 1 && selected <= options.Count)
                return options[selected - 1];

            Console.WriteLine("Введите номер варианта или q.");
        }
    }

    private static bool Play(Core game)
    {
        var command = string.Empty;
        var message = "Первое открытие всегда безопасно.";
        var lastRender = DateTime.MinValue;
        var redraw = true;

        while (game.State == GameState.Playing)
        {
            game.Update();

            if (Console.KeyAvailable)
            {
                var key = Console.ReadKey(intercept: true);
                redraw = true;

                if (key.Key == ConsoleKey.Enter)
                {
                    ExecuteCommand(game, command, out var shouldExit, out message);
                    command = string.Empty;
                    if (shouldExit)
                        return false;
                }
                else if (key.Key == ConsoleKey.Backspace && command.Length > 0)
                    command = command[..^1];
                else if (key.Key == ConsoleKey.Escape)
                    return true;
                else if (!char.IsControl(key.KeyChar))
                    command += key.KeyChar;
            }

            if (redraw || DateTime.UtcNow - lastRender >= TimeSpan.FromSeconds(1) || game.State != GameState.Playing)
            {
                Render(game, command, message);
                lastRender = DateTime.UtcNow;
                redraw = false;
            }

            Thread.Sleep(50);
        }

        Render(game, string.Empty, game.State == GameState.Win ? "Вы победили!" : "Время вышло или открыта мина.");
        Console.WriteLine("\nEnter — новая игра, Q — выйти.");
        while (true)
        {
            var key = Console.ReadKey(intercept: true);
            if (key.Key == ConsoleKey.Enter)
                return true;
            if (key.Key is ConsoleKey.Q or ConsoleKey.Escape)
                return false;
        }
    }

    private static void ExecuteCommand(Core game, string command, out bool shouldExit, out string message)
    {
        shouldExit = false;
        var parts = command.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        if (parts.Length == 0)
        {
            message = string.Empty;
            return;
        }
        if (parts.Length == 1 && parts[0].Equals("help", StringComparison.OrdinalIgnoreCase))
        {
            message = "Команды: open <строка> <столбец>, flag <строка> <столбец>, quit.";
            return;
        }
        if (parts.Length == 1 && parts[0].Equals("quit", StringComparison.OrdinalIgnoreCase))
        {
            shouldExit = true;
            message = string.Empty;
            return;
        }
        if (parts.Length != 3 ||
            (!parts[0].Equals("open", StringComparison.OrdinalIgnoreCase) && !parts[0].Equals("flag", StringComparison.OrdinalIgnoreCase)) ||
            !int.TryParse(parts[1], out var row) || !int.TryParse(parts[2], out var col))
        {
            message = "Неверная команда. Напишите help для справки.";
            return;
        }

        row--;
        col--;
        if (row < 0 || row >= game.Rows || col < 0 || col >= game.Cols)
        {
            message = "Координаты вне поля.";
            return;
        }

        var changed = parts[0].Equals("open", StringComparison.OrdinalIgnoreCase)
            ? game.OpenCell(row, col)
            : game.ChangeFlag(row, col);
        message = changed ? string.Empty : "Клетка уже открыта или действие недоступно.";
    }

    private static void Render(Core game, string command, string message)
    {
        Console.Clear();
        Console.WriteLine($"САПЁР  |  Осталось: {game.TimeRemaining:mm\\:ss}  |  Статус: {GetStateText(game.State)}");
        Console.WriteLine("open <строка> <столбец> — открыть; flag <строка> <столбец> — флаг; Esc — новая игра; quit — выход.");
        Console.WriteLine();

        Console.Write("    ");
        for (var col = 1; col <= game.Cols; col++)
            Console.Write($"{col,3}");
        Console.WriteLine();

        for (var row = 0; row < game.Rows; row++)
        {
            Console.Write($"{row + 1,3} ");
            for (var col = 0; col < game.Cols; col++)
                Console.Write($"{GetCellSymbol(game.GetCell(row, col)),3}");
            Console.WriteLine();
        }

        Console.WriteLine();
        if (!string.IsNullOrWhiteSpace(message))
            Console.WriteLine(message);
        Console.Write($"> {command}");
    }

    private static char GetCellSymbol(CellView cell)
    {
        if (cell.IsMineVisible)
            return '*';
        if (cell.IsFlagged)
            return 'F';
        if (!cell.IsOpen)
            return '.';
        return (char)('0' + (cell.MinesAround ?? 0));
    }

    private static string GetStateText(GameState state)
    {
        return state switch
        {
            GameState.Playing => "Игра идёт",
            GameState.Win => "Победа",
            GameState.Lose => "Поражение",
            _ => string.Empty
        };
    }
}
