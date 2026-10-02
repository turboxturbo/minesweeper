using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MinesweeperDesktop.DTO_s;
using MinesweeperDesktop.Interfaces;

namespace MinesweeperDesktop.ViewModels;

public partial class MyGamesViewModel : ViewModelBase
{
    private readonly INavigation _navigation;
    private readonly APIService _apiService;
    private readonly int _userId;

    public ObservableCollection<GameHistoryItemViewModel> Games { get; } = [];
    public ObservableCollection<MineMapCellViewModel> MineCells { get; } = [];

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    [ObservableProperty]
    private string _selectedGameTitle = "Выберите игру";

    [ObservableProperty]
    private int _mapRows;

    [ObservableProperty]
    private int _mapCols;

    [ObservableProperty]
    private bool _isMapVisible;

    public MyGamesViewModel(INavigation navigation, APIService apiService, int userId)
    {
        _navigation = navigation;
        _apiService = apiService;
        _userId = userId;
        _ = LoadGamesAsync();
    }

    [RelayCommand]
    private void Back()
    {
        _navigation.NavigateTo(new GameMenuViewModel(_navigation, _apiService, _userId));
    }

    private async Task LoadGamesAsync()
    {
        var games = await _apiService.GetUserGames(_userId);
        if (games is null)
        {
            ErrorMessage = "Не удалось загрузить список игр.";
            return;
        }

        foreach (var game in games)
            Games.Add(new GameHistoryItemViewModel(game, ShowMapAsync));

        if (Games.Count == 0)
            ErrorMessage = "Сохранённых игр пока нет.";
    }

    private async Task ShowMapAsync(GameHistoryItemViewModel game)
    {
        var details = await _apiService.GetGame(game.Id);
        if (details is null || details.MineMap.Length != details.Rows * details.Cols)
        {
            ErrorMessage = "Не удалось загрузить карту игры.";
            return;
        }

        ErrorMessage = string.Empty;
        MineCells.Clear();
        MapRows = details.Rows;
        MapCols = details.Cols;
        SelectedGameTitle = $"Игра от {details.PlayedAt.ToLocalTime():dd.MM.yyyy HH:mm}";

        foreach (var cell in details.MineMap)
            MineCells.Add(new MineMapCellViewModel(cell == '1'));

        IsMapVisible = true;
    }
}

public partial class GameHistoryItemViewModel : ViewModelBase
{
    private readonly Func<GameHistoryItemViewModel, Task> _showMap;

    public int Id { get; }
    public string ResultText { get; }
    public string DetailsText { get; }
    public string PlayedAtText { get; }

    public GameHistoryItemViewModel(GameListItem game, Func<GameHistoryItemViewModel, Task> showMap)
    {
        Id = game.Id;
        _showMap = showMap;
        ResultText = game.Status ? "Победа" : "Поражение";
        DetailsText = $"{game.Rows} × {game.Cols} · {game.CompletionTimeSeconds / 60:D2}:{game.CompletionTimeSeconds % 60:D2}";
        PlayedAtText = game.PlayedAt.ToLocalTime().ToString("dd.MM.yyyy HH:mm");
    }

    [RelayCommand]
    private Task ShowMap()
    {
        return _showMap(this);
    }
}

public class MineMapCellViewModel
{
    public string Text { get; }
    public string Background { get; }
    public string Foreground { get; }

    public MineMapCellViewModel(bool isMine)
    {
        Text = isMine ? "✹" : string.Empty;
        Background = isMine ? "#FFEBEE" : "#F2F2F7";
        Foreground = "#D70015";
    }
}
