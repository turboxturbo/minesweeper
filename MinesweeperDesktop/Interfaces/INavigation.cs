using MinesweeperDesktop.ViewModels;

namespace MinesweeperDesktop.Interfaces;

public interface INavigation
{
    void NavigateTo(ViewModelBase viewModel);
}