using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MinesweeperDesktop.DTO_s;
using MinesweeperDesktop.Interfaces;

namespace MinesweeperDesktop.ViewModels;

public partial class RegistrationViewModel : ViewModelBase
{
    private readonly APIService _apiService;
    private readonly INavigation _navigation;

    [ObservableProperty] private string _login = string.Empty;
    [ObservableProperty] private string _password = string.Empty;
    [ObservableProperty] private string _errorMessage = string.Empty;

    public RegistrationViewModel(APIService apiService, INavigation navigation)
    {
        _apiService = apiService;
        _navigation = navigation;
    }

    [RelayCommand]
    private async Task Register()
    {
        if (string.IsNullOrWhiteSpace(Login) || string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "Заполните логин и пароль.";
            return;
        }

        var response = await _apiService.Register(new AuthReq { Login = Login, Password = Password });
        if (!response.Status)
        {
            ErrorMessage = response.Message;
            return;
        }

        _navigation.NavigateTo(new LoginViewModel(_apiService, _navigation, Login));
    }

    [RelayCommand]
    private void BackToLogin()
    {
        _navigation.NavigateTo(new LoginViewModel(_apiService, _navigation));
    }
}
