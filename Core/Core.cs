using System.Diagnostics;

namespace ClassLibrary1;

public class Core
{
    public int Rows { get; private set; }
    public int Cols { get; private set; }
    private readonly Stopwatch _stopwatch = new Stopwatch(); // секундомер 
    public TimeSpan GameTime { get; private set; } // лимит времени (10 минут, например)
    public double Difficulty { get; private set; }
    public GameState State { get; private set; } = GameState.Playing;
    private Cell[,] _field = null!;
    private bool _minesPlaced;
    public TimeSpan ElapsedTime => _stopwatch.Elapsed; //сколько времени прошло с начала игры 
    public TimeSpan TimeRemaining // сколько времени осталось 
    {
        get
        {
            TimeSpan remaining = GameTime - _stopwatch.Elapsed;

            if (remaining <= TimeSpan.Zero)
                return TimeSpan.Zero;

            return remaining;
        }
    }

    //создание новой игры
    public Core(Difficulties difficulty, FieldSize fieldSize, Timers gameTime)
    {
        NewGame(difficulty,  fieldSize, gameTime);
    }

    //заполнение свойств переданными данными
    private (int Rows, int Columns) GetFieldSize(FieldSize fieldSize)
    {
        return fieldSize switch
        {
            FieldSize.Small => (9, 9),
            FieldSize.Medium => (12, 12),
            FieldSize.Big => (16, 16),
            _ => throw new ArgumentOutOfRangeException(nameof(fieldSize))
        };
    }

    private double GetMinePercentage(Difficulties difficulty)
    {
        return difficulty switch
        {
            Difficulties.Easy => 0.10,
            Difficulties.Medium => 0.15,
            Difficulties.Hard => 0.20,
            _ => throw new ArgumentOutOfRangeException(nameof(difficulty))
        };
    }

    private TimeSpan GetTimeLimit(Timers gameTime)
    {
        return gameTime switch
        {
            Timers.TenMinutes => TimeSpan.FromMinutes(10),
            Timers.TwentyMinutes => TimeSpan.FromMinutes(20),
            Timers.FortyMinutes => TimeSpan.FromMinutes(40),
            _ => throw new ArgumentOutOfRangeException(nameof(gameTime))
        };
    }

    //новая игра
    public void NewGame(Difficulties difficulty, FieldSize fieldSize, Timers gameTime)
    {
        Difficulty = GetMinePercentage(difficulty);
        (Rows, Cols) = GetFieldSize(fieldSize);
        GameTime = GetTimeLimit(gameTime);

        CreateEmptyField();
        _minesPlaced = false;

        State = GameState.Playing;
        _stopwatch.Start();
    }

    public void Update()
    {
        if (State != GameState.Playing)
            return;

        if (IsTimerOver())
        {
            State = GameState.Lose;
            _stopwatch.Stop();
        }
    }

    private bool IsTimerOver()
    {
        return _stopwatch.Elapsed >= GameTime;
    }

    //создание пустого поля для игры
    private void CreateEmptyField()
    {
        _field = new Cell[Rows, Cols];
        
        for (int row = 0; row < Rows; row++)
        {
            for (int col = 0; col < Cols; col++)
            {
                _field[row, col] = new Cell();
            }
        }
    }
    
    //функция для создания поля с минами в зависимости от сложности 
    private void FillingTheField(int protectedRow, int protectedCol)
    {
        int mineCount = (int)(Difficulty * Rows * Cols);
        int placedMines = 0;

        while (placedMines < mineCount)
        {
            int row = Random.Shared.Next(Rows);
            int col = Random.Shared.Next(Cols);

            if ((row != protectedRow || col != protectedCol) && !_field[row, col].IsMine)
            {
                _field[row, col].IsMine = true;
                placedMines++;
            }
        }

        for (int i = 0; i < Rows; i++)
        {
            for (int j = 0; j < Cols; j++)
            {
                _field[i, j].MinesAround = CountingMinesAround(i, j);
            }
        }
        
    }

    // Формат: 0 — пустая клетка, 1 — мина; порядок слева направо, сверху вниз.
    public string ExportMineMap()
    {
        if (!_minesPlaced)
            throw new InvalidOperationException("Карта мин ещё не создана.");
        
        if (State == GameState.Playing)
            throw new InvalidOperationException("Игра ещё не завершена.");

        var map = new char[Rows * Cols];
        var index = 0;

        for (var row = 0; row < Rows; row++)
        {
            for (var col = 0; col < Cols; col++)
                map[index++] = _field[row, col].IsMine ? '1' : '0';
        }

        return new string(map);
    }

    //подсчет мин вокруг
    private int CountingMinesAround(int row, int col)
    {
        int mineCountAround = 0;
        for (int i = row-1; i <= row+1; i++)
        {
            for (int j = col-1; j <= col+1; j++)
            {
                if (i >= 0 && i < Rows && j >= 0 && j < Cols && !(i == row && j == col) && _field[i, j].IsMine)
                {
                    mineCountAround++;
                }
            }
        }
        return mineCountAround;
    }

    //открытие ячейки 
    public bool OpenCell(int row, int col)
    {
        Update();
        
        if (State != GameState.Playing)
            return false;
        
        if (row < 0 || row >= Rows || col < 0 || col >= Cols)
            return false;
        
        if (_field[row, col].IsOpen || _field[row, col].IsFlagged)
            return false;

        if (!_minesPlaced)
        {
            FillingTheField(row, col);
            _minesPlaced = true;
            _stopwatch.Restart();
        }
        
        if (_field[row, col].IsMine)
        {
            _field[row, col].IsOpen = true;
            State = GameState.Lose;
            _stopwatch.Stop();
            
            return true;
        }
        
        RevealCell(row, col);

        if (CheckWin())
        {
            State = GameState.Win;
            _stopwatch.Stop();
        }
        
        return true;
    }

    //рекурсивный метод для открытия остальных ячеек
    private void RevealCell(int row, int col)
    {
        if (_field[row, col].IsOpen || _field[row, col].IsFlagged || _field[row, col].IsMine)
            return;
        
        _field[row, col].IsOpen = true;
        
        if (_field[row, col].MinesAround != 0)
            return;

        for (int i = row - 1; i <= row + 1; i++)
        {
            for (int j = col - 1; j <= col + 1; j++)
            {
                if (i >= 0 && i < Rows &&
                    j >= 0 && j < Cols &&
                    !(i == row && j == col))
                {
                    RevealCell(i, j);
                }
            }
        }
    }

    //проверка на победу
    private bool CheckWin()
    {
        for (int row = 0; row < Rows; row++)
        {
            for (int col = 0; col < Cols; col++)
            {
                if (!_field[row, col].IsMine && !_field[row, col].IsOpen)
                {
                    return false;
                }
            }
        }
        return true;
    }
    
    public CellView GetCell(int row, int col)
    {
        if (row < 0 || row >= Rows || col < 0 || col >= Cols)
            throw new ArgumentOutOfRangeException();

        var cell = _field[row, col];

        return new CellView(
            isOpen: cell.IsOpen,
            isFlagged: cell.IsFlagged,
            minesAround: cell.IsOpen ? cell.MinesAround : null,
            isMineVisible: State != GameState.Playing && cell.IsMine);
    }
    
    //изменение флага 
    public bool ChangeFlag(int row, int col)
    {
        Update(); 
        
        if (State != GameState.Playing)
            return false;
        
        if (row < 0 || row >= Rows || col < 0 || col >= Cols)
            return false;
        
        if (!_field[row, col].IsOpen)
        {
            _field[row, col].IsFlagged = !_field[row, col].IsFlagged;
            return true;
        }
        return false;
    }
}
