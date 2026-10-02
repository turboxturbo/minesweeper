using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Avalonia.Threading;
using ClassLibrary1;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MinesweeperDesktop.DTO_s;
using MinesweeperDesktop.Interfaces;

namespace MinesweeperDesktop.ViewModels;

public partial class TheGameViewModel : ViewModelBase
{
    private readonly INavigation _navigation;
    private readonly APIService _apiService;
    private readonly Core _game;
    private readonly int _userId;
    private readonly DispatcherTimer _timer;
    private bool _resultSaveStarted;

    public int Rows => _game.Rows;
    public int Cols => _game.Cols;
    public ObservableCollection<GameCellViewModel> Cells { get; } = [];
    public string TimeText => _game.TimeRemaining.ToString(@"mm\:ss");
    public string StatusText => _game.State switch
    {
        GameState.Playing => "Игра идёт",
        GameState.Win => "Победа",
        GameState.Lose => "Поражение",
        _ => string.Empty
    };

    public TheGameViewModel(INavigation navigation, APIService apiService, Core game, int userId)
    {
        _navigation = navigation;
        _apiService = apiService;
        _game = game;
        _userId = userId;
        CreateBoard();

        _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _timer.Tick += OnTimerTick;
        _timer.Start();
    }

    private void CreateBoard()
    {
        for (var row = 0; row < Rows; row++)
        {
            for (var col = 0; col < Cols; col++)
            {
                var cell = new GameCellViewModel(row, col, OpenCell, ChangeFlag);
                cell.Update(_game.GetCell(row, col));
                Cells.Add(cell);
            }
        }
    }

    private void OpenCell(int row, int col)
    {
        if (!_game.OpenCell(row, col))
            return;

        RefreshBoard();
    }

    private void ChangeFlag(int row, int col)
    {
        if (!_game.ChangeFlag(row, col))
            return;

        RefreshBoard();
    }

    [RelayCommand]
    private void ExitGame()
    {
        _timer.Stop();
        _navigation.NavigateTo(new GameMenuViewModel(_navigation, _apiService, _userId));
    }

    private void OnTimerTick(object? sender, EventArgs e)
    {
        _game.Update();
        RefreshBoard();
    }

    private void RefreshBoard()
    {
        foreach (var cell in Cells)
            cell.Update(_game.GetCell(cell.Row, cell.Col));

        OnPropertyChanged(nameof(TimeText));
        OnPropertyChanged(nameof(StatusText));

        if (_game.State != GameState.Playing)
        {
            _timer.Stop();
            _ = SaveFinishedGameAsync();
        }
    }

    private async Task SaveFinishedGameAsync()
    {
        if (_resultSaveStarted)
            return;

        _resultSaveStarted = true;

        await _apiService.CreateGame(new CreateGameReq
        {
            UserId = _userId,
            Rows = _game.Rows,
            Cols = _game.Cols,
            Difficulty = _game.Difficulty,
            Status = _game.State == GameState.Win,
            CompletionTimeSeconds = (int)Math.Ceiling(_game.ElapsedTime.TotalSeconds),
            MineMap = _game.ExportMineMap()
        });
    }
}

public partial class GameCellViewModel : ViewModelBase
{
    private readonly Action<int, int> _openCell;
    private readonly Action<int, int> _changeFlag;

    public int Row { get; }
    public int Col { get; }

    [ObservableProperty]
    private string _text = string.Empty;

    [ObservableProperty]
    private string _background = "#FFFFFF";

    [ObservableProperty]
    private string _foreground = "#1D1D1F";

    public GameCellViewModel(
        int row,
        int col,
        Action<int, int> openCell,
        Action<int, int> changeFlag)
    {
        Row = row;
        Col = col;
        _openCell = openCell;
        _changeFlag = changeFlag;
    }

    public void Update(CellView cell)
    {
        if (cell.IsMineVisible)
        {
            Text = "✹";
            Background = "#FFEBEE";
            Foreground = "#D70015";
        }
        else if (cell.IsFlagged)
        {
            Text = "⚑";
            Background = "#FFFFFF";
            Foreground = "#007AFF";
        }
        else if (cell.IsOpen)
        {
            Text = cell.MinesAround is > 0 ? cell.MinesAround.Value.ToString() : string.Empty;
            Background = "#F2F2F7";
            Foreground = "#1D1D1F";
        }
        else
        {
            Text = string.Empty;
            Background = "#FFFFFF";
            Foreground = "#1D1D1F";
        }
    }

    [RelayCommand]
    private void Open()
    {
        _openCell(Row, Col);
    }

    [RelayCommand]
    private void ToggleFlag()
    {
        _changeFlag(Row, Col);
    }
}
