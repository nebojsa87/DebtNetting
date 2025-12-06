using System;
using System.Windows;
using DebtNetting.Infrastructure;
using DebtNetting.Wpf.Presentation.Services;
using DebtNetting.Wpf.Presentation.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;


namespace DebtNetting.Wpf;

public partial class App : System.Windows.Application
{
    private IHost? _host;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        _host = Host.CreateDefaultBuilder()
                .ConfigureServices(ConfigureServices)
                .Build();

        _host.Start();

        var mainWindow = _host.Services.GetRequiredService<MainWindow>();
        var viewModel = _host.Services.GetRequiredService<MainWindowViewModel>();
        mainWindow.SetViewModel(viewModel);

        MainWindow = mainWindow;
        mainWindow.Show();
    }

    private void ConfigureServices(HostBuilderContext context, IServiceCollection services)
    {
        services.AddDebtNettingInfrastructure();

        // WPF / Presentation services
        services.AddSingleton<IFileDialogService, FileDialogService>();
        services.AddSingleton(typeof(IUndoRedoService<>), typeof(UndoRedoService<>));
        services.AddSingleton<IClaimsWorkspaceService, ClaimsWorkspaceService>();
        services.AddSingleton<ISettlementsWorkspaceService, SettlementsWorkspaceService>();

        // ViewModels
        services.AddTransient<MainWindowViewModel>();

        // Views
        services.AddTransient<MainWindow>();
    }

    protected override async void OnExit(ExitEventArgs e)
    {
        if (_host != null)
        {
            await _host.StopAsync(TimeSpan.FromSeconds(5));
            _host.Dispose();
        }

        base.OnExit(e);
    }
}
