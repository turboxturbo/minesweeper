using System;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core;
using Avalonia.Data.Core.Plugins;
using System.Linq;
using System.Net.Http;
using Avalonia.Markup.Xaml;
using MinesweeperDesktop.ViewModels;
using MinesweeperDesktop.Views;

namespace MinesweeperDesktop;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var httpClient = new HttpClient
            {
                BaseAddress = new Uri("https://localhost:7253/")
            };

            var apiService = new APIService(httpClient);

            desktop.MainWindow = new MainWindow
            {
                DataContext = new MainWindowViewModel(apiService),
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}