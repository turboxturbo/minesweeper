using System;
using ClassLibrary1;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MinesweeperDesktop.Interfaces;

namespace MinesweeperDesktop.ViewModels;

public partial class GameMenuViewModel : ViewModelBase
{
    private readonly INavigation _navigation;
    private readonly APIService _apiService;
    private readonly int _userId;
    public Difficulties[] DifficultyOptions { get; } = Enum.GetValues<Difficulties>();
    public FieldSize[] FieldSizeOptions { get; } = Enum.GetValues<FieldSize>();
    public Timers[] TimerOptions { get; } = Enum.GetValues<Timers>();

    [ObservableProperty]
    private Difficulties _selectedDifficulty = Difficulties.Easy;

    [ObservableProperty]
    private FieldSize _selectedFieldSize = FieldSize.Small;

    [ObservableProperty]
    private Timers _selectedTimer = Timers.TenMinutes;

    public GameMenuViewModel(INavigation navigation, APIService apiService, int userId)
    {
        _navigation = navigation;
        _apiService = apiService;
        _userId = userId;
    }

    [RelayCommand]
    private void Logout()
    {
        _navigation.NavigateTo(new LoginViewModel(_apiService, _navigation));
    }

    [RelayCommand]
    private void CreateNewGame()
    {
        Core game = new Core(SelectedDifficulty, SelectedFieldSize,  SelectedTimer);
        _navigation.NavigateTo(new TheGameViewModel(_navigation, _apiService, game, _userId));
    }

    [RelayCommand]
    private void ShowMyGames()
    {
        _navigation.NavigateTo(new MyGamesViewModel(_navigation, _apiService, _userId));
    }

    [RelayCommand]
    private void ShowLeaderboard()
    {
        _navigation.NavigateTo(new LeaderboardViewModel(_navigation, _apiService, _userId));
    }
}
