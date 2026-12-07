using System.Windows;
using System.Windows.Threading;
using Calendar.App.ViewModels;
using Calendar.App.Views;
using Calendar.Core.Time;
using Calendar.Core.Weeks;

namespace Calendar.App;

/// <summary>
/// Application entry point. Composes the object graph (composition root) and shows the main window.
/// </summary>
public partial class App : Application
{
    private static readonly TimeSpan RefreshInterval = TimeSpan.FromMinutes(1);

    private DispatcherTimer? _refreshTimer;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        DispatcherUnhandledException += OnUnhandledException;

        var viewModel = new MainViewModel(new SwedishWeekProvider(new SystemClock()));

        // Keeps the view current if the app stays open past midnight.
        _refreshTimer = new DispatcherTimer { Interval = RefreshInterval };
        _refreshTimer.Tick += (_, _) => viewModel.Refresh();
        _refreshTimer.Start();

        MainWindow = new MainWindow { DataContext = viewModel };
        MainWindow.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _refreshTimer?.Stop();
        base.OnExit(e);
    }

    private static void OnUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        MessageBox.Show($"Ett fel uppstod: {e.Exception.Message}", "CalendarApp",
            MessageBoxButton.OK, MessageBoxImage.Error);
        e.Handled = true;
    }
}
