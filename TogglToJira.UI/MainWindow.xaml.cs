using System.Windows;
using System.Windows.Navigation;
using Microsoft.Extensions.DependencyInjection;
using TogglToJira.Services.Models;

namespace TogglToJira.UI;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow
{
    private readonly AppSettings _settings;
    private readonly MainWindowViewModel _vm;

    public MainWindow(MainWindowViewModel vm, AppSettings settings)
    {
        _vm = vm;
        _settings = settings;

        DataContext = vm;
        Loaded += async (_, _) =>
        {
            var succeeded = await vm.InitializeAsync();
            if (!succeeded) OpenSettings();
        };
        InitializeComponent();
    }

    private void Hyperlink_RequestNavigate(object sender, RequestNavigateEventArgs e)
    {
        var url = $"{_settings.JiraBaseUrl}/browse/{e.Uri}";
        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(url) { UseShellExecute = true });
        e.Handled = true;
    }

    private void OpenDialog_Click(object sender, RoutedEventArgs e)
    {
        OpenSettings();
    }

    private void OpenSettings()
    {
        var win = App.ServiceProvider.GetRequiredService<SettingsWindow>();
        win.Owner = this;
        win.ShowDialog();
    }

    private void Refresh_Click(object sender, RoutedEventArgs e)
    {
        _ = _vm.LoadTimeEntriesAsync();
    }

    private void Sync_Click(object sender, RoutedEventArgs e)
    {
        _ = _vm.PostWorklogsAsync();
    }
}