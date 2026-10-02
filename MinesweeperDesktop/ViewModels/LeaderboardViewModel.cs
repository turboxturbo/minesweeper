using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MinesweeperDesktop.DTO_s;
using MinesweeperDesktop.Interfaces;

namespace MinesweeperDesktop.ViewModels;

public partial class LeaderboardViewModel : ViewModelBase
{
    private readonly INavigation _navigation;
    private readonly APIService _apiService;
    private readonly int _userId;
    private int _requestVersion;

    public ObservableCollection<LeaderboardItemViewModel> Entries { get; } = [];
    public ObservableCollection<MineMapCellViewModel> MineCells { get; } = [];

    [ObservableProperty]
    private string _selectedSize = "9 × 9";

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    [ObservableProperty]
    private string _selectedGameTitle = "Выберите результат";

    [ObservableProperty]
    private int _mapRows;

    [ObservableProperty]
    private int _mapCols;

    [ObservableProperty]
    private bool _isMapVisible;

    public LeaderboardViewModel(INavigation navigation, APIService apiService, int userId)
    {
        _navigation = navigation;
        _apiService = apiService;
        _userId = userId;
        _ = LoadLeaderboardAsync(9, 9);
    }

    [RelayCommand]
    private void Back()
    {
        _navigation.NavigateTo(new GameMenuViewModel(_navigation, _apiService, _userId));
    }

    [RelayCommand]
    private Task ShowSmall()
    {
        return LoadLeaderboardAsync(9, 9);
    }

    [RelayCommand]
    private Task ShowMedium()
    {
        return LoadLeaderboardAsync(12, 12);
    }

    [RelayCommand]
    private Task ShowBig()
    {
        return LoadLeaderboardAsync(20, 20);
    }

    private async Task LoadLeaderboardAsync(int rows, int cols)
    {
        var requestVersion = ++_requestVersion;
        SelectedSize = $"{rows} × {cols}";
        ErrorMessage = string.Empty;
        IsMapVisible = false;
        Entries.Clear();

        var entries = await _apiService.GetLeaderboard(rows, cols);
        if (requestVersion != _requestVersion)
            return;

        if (entries is null)
        {
            ErrorMessage = "Не удалось загрузить таблицу лидеров.";
            return;
        }

        var position = 1;
        foreach (var entry in entries)
            Entries.Add(new LeaderboardItemViewModel(entry, position++, ShowMapAsync));

        if (Entries.Count == 0)
            ErrorMessage = "Для этого размера пока нет побед.";
    }

    private async Task ShowMapAsync(LeaderboardItemViewModel entry)
    {
        var game = await _apiService.GetGame(entry.Id);
        if (game is null || game.MineMap.Length != game.Rows * game.Cols)
        {
            ErrorMessage = "Не удалось загрузить карту игры.";
            return;
        }

        MineCells.Clear();
        MapRows = game.Rows;
        MapCols = game.Cols;
        SelectedGameTitle = $"Карта: {entry.Login}";
        ErrorMessage = string.Empty;

        foreach (var cell in game.MineMap)
            MineCells.Add(new MineMapCellViewModel(cell == '1'));

        IsMapVisible = true;
    }
}

public partial class LeaderboardItemViewModel : ViewModelBase
{
    private readonly Func<LeaderboardItemViewModel, Task> _showMap;

    public int Id { get; }
    public string PositionText { get; }
    public string Login { get; }
    public string TimeText { get; }

    public LeaderboardItemViewModel(LeaderboardEntry entry, int position, Func<LeaderboardItemViewModel, Task> showMap)
    {
        Id = entry.Id;
        _showMap = showMap;
        PositionText = $"{position}.";
        Login = entry.Login;
        TimeText = $"{entry.CompletionTimeSeconds / 60:D2}:{entry.CompletionTimeSeconds % 60:D2}";
    }

    [RelayCommand]
    private Task ShowMap()
    {
        return _showMap(this);
    }
}
