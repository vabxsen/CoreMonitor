using System.Windows;
using CoreMonitor.App.ViewModels;

namespace CoreMonitor.App;

public partial class MainWindow : Window
{
    private readonly MainWindowViewModel _viewModel;

    public MainWindow(MainWindowViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        DataContext = _viewModel;
        
        _viewModel.AlertTriggeredEvent += ViewModel_AlertTriggeredEvent;
        
        // Hide window instead of closing
        this.Closing += (s, e) => 
        {
            e.Cancel = true;
            this.Hide();
            MyNotifyIcon.ShowBalloonTip("CoreMonitor", "Minimized to tray. Running in background.", Hardcodet.Wpf.TaskbarNotification.BalloonIcon.Info);
        };
    }

    private void ViewModel_AlertTriggeredEvent(object? sender, CoreMonitor.Core.Models.AlertRule e)
    {
        Application.Current.Dispatcher.Invoke(() =>
        {
            string message = e.TriggerIfAbove 
                ? $"{e.SensorName} exceeded {e.ThresholdValue}!" 
                : $"{e.SensorName} dropped below {e.ThresholdValue}!";
            
            MyNotifyIcon.ShowBalloonTip("CoreMonitor Alert", message, Hardcodet.Wpf.TaskbarNotification.BalloonIcon.Warning);
        });
    }

    private void ShowMenuItem_Click(object sender, RoutedEventArgs e)
    {
        this.Show();
        this.WindowState = WindowState.Normal;
        this.Activate();
    }

    private void ExitMenuItem_Click(object sender, RoutedEventArgs e)
    {
        MyNotifyIcon.Dispose();
        Application.Current.Shutdown();
    }
}