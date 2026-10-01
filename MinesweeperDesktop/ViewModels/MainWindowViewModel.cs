using CommunityToolkit.Mvvm.ComponentModel;
using MinesweeperDesktop.Interfaces;

namespace MinesweeperDesktop.ViewModels;

public partial class MainWindowViewModel : ViewModelBase, INavigation
{
    private readonly APIService _apiService;

    [ObservableProperty]
    private ViewModelBase _currentPage = null!;

    public MainWindowViewModel(APIService apiService)
    {
        _apiService = apiService;
        NavigateTo(new LoginViewModel(_apiService, this));
    }

    public void NavigateTo(ViewModelBase viewModel)
    {
        CurrentPage = viewModel;
    }
}
