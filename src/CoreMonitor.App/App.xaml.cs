using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Windows;
using CoreMonitor.App.ViewModels;
using CoreMonitor.Core.Interfaces;
using CoreMonitor.Core.Services;
using CoreMonitor.Infrastructure.LibreHardwareMonitor;

namespace CoreMonitor.App;

public partial class App : Application
{
    public static IHost? AppHost { get; private set; }

    public App()
    {
        AppHost = Host.CreateDefaultBuilder()
            .ConfigureServices((context, services) =>
            {
                services.AddSingleton<IAlertService, AlertService>();
                services.AddSingleton<ILoggingService, LoggingService>();
                services.AddSingleton<IHardwareMonitorProvider, LibreHardwareMonitorProvider>();
                services.AddSingleton<IMonitoringService, MonitoringService>();
                services.AddTransient<MainWindowViewModel>();
                services.AddTransient<MainWindow>();
            })
            .Build();
    }

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        await AppHost!.StartAsync();

        var mainWindow = AppHost.Services.GetRequiredService<MainWindow>();
        mainWindow.Show();
    }

    protected override async void OnExit(ExitEventArgs e)
    {
        await AppHost!.StopAsync();
        AppHost.Dispose();

        base.OnExit(e);
    }
}
