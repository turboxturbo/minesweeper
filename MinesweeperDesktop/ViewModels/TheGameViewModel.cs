using System;
using System.Collections.ObjectModel;
using ClassLibrary1;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MinesweeperDesktop.Interfaces;

namespace MinesweeperDesktop.ViewModels;

public partial class TheGameViewModel : ViewModelBase
{
    private readonly INavigation _navigation;
    private readonly APIService _apiService;
    private readonly Core _game;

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

    public TheGameViewModel(INavigation navigation, APIService apiService, Core game)
    {
        _navigation = navigation;
        _apiService = apiService;
        _game = game;
        CreateBoard();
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

    private void RefreshBoard()
    {
        foreach (var cell in Cells)
            cell.Update(_game.GetCell(cell.Row, cell.Col));

        OnPropertyChanged(nameof(TimeText));
        OnPropertyChanged(nameof(StatusText));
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
