using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MinesweeperDesktop.DTO_s;
using MinesweeperDesktop.Interfaces;

namespace MinesweeperDesktop.ViewModels;

public partial class LoginViewModel : ViewModelBase
{
    private readonly APIService _apiService;
    private readonly INavigation _navigation;

    [ObservableProperty] private string _login;
    [ObservableProperty] private string _password = string.Empty;
    [ObservableProperty] private string _errorMessage = string.Empty;

    public LoginViewModel(APIService apiService, INavigation navigation, string login = "")
    {
        _apiService = apiService;
        _navigation = navigation;
        _login = login;
    }

    [RelayCommand]
    private async Task Authenticate()
    {
        var response = await _apiService.Auth(new AuthReq { Login = Login, Password = Password });
        if (!response.Status)
        {
            ErrorMessage = response.Message;
            return;
        }

        Password = string.Empty;
        ErrorMessage = string.Empty;
        if (response.UserId <= 0)
        {
            ErrorMessage = "API не вернул идентификатор пользователя.";
            return;
        }

        _navigation.NavigateTo(new GameMenuViewModel(_navigation, _apiService, response.UserId));
    }

    [RelayCommand]
    private void ShowRegistration()
    {
        _navigation.NavigateTo(new RegistrationViewModel(_apiService, _navigation));
    }
}
