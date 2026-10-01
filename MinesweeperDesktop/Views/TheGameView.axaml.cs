using Avalonia.Controls;
using Avalonia.Input;
using MinesweeperDesktop.ViewModels;

namespace MinesweeperDesktop.Views;

public partial class TheGameView : UserControl
{
    public TheGameView()
    {
        InitializeComponent();
    }

    private void CellPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (sender is not Button { DataContext: GameCellViewModel cell } button ||
            !e.GetCurrentPoint(button).Properties.IsRightButtonPressed)
            return;

        cell.ToggleFlagCommand.Execute(null);
        e.Handled = true;
    }
}
