using System.Windows;
using System.Windows.Threading;
using Microsoft.Extensions.DependencyInjection;
using TogglToJira.UI.Core;

namespace TogglToJira.UI;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App
{
    public static ServiceProvider ServiceProvider { get; set; } = null!;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // 1. Catch exceptions from background worker threads (Non-UI threads)
        AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;

        // 2. Catch exceptions from async Task operations without an awaited catch block
        TaskScheduler.UnobservedTaskException += TaskScheduler_UnobservedTaskException;

        var services = new ServiceCollection();
        services.ConfigureServices();

        ServiceProvider = services.BuildServiceProvider();

        var mainWindow = ServiceProvider.GetRequiredService<MainWindow>();
        mainWindow.Closed += (_, _) => Shutdown();
        mainWindow.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        ServiceProvider?.Dispose();
        base.OnExit(e);
    }

    // Handles UI Thread Exceptions
    private void Application_DispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        LogAndShowException(e.Exception, "UI Thread");

        // Set to true to prevent the application from crashing/closing immediately
        e.Handled = true;
    }

    // Handles Background/Worker Thread Exceptions
    private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
    {
        if (e.ExceptionObject is Exception ex)
        {
            LogAndShowException(ex, "Background Thread");
        }
        // Note: Background thread exceptions cannot be prevented from crashing the app (e.IsTerminating is true)
    }

    // Handles Async Task Exceptions
    private void TaskScheduler_UnobservedTaskException(object sender, UnobservedTaskExceptionEventArgs e)
    {
        LogAndShowException(e.Exception, "Async Task");

        // Prevents the exception from triggering the AppDomain.UnhandledException policy
        e.SetObserved();
    }

    // Central logic for reporting the error
    private void LogAndShowException(Exception ex, string source)
    {
        // TODO: Put your logging framework (Serilog, NLog, etc.) here
        string errorMessage = $"An unhandled exception occurred in ({source}):\n\n{ex.Message}";

        // Always dispatch to the UI thread if showing a MessageBox from a background thread
        Dispatcher.Invoke(() =>
        {
            MessageBox.Show(errorMessage, $"Critical Error in {source}", MessageBoxButton.OK, MessageBoxImage.Error);
        });
    }
}