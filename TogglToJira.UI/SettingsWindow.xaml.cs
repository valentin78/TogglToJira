using System.Windows;
using System.Windows.Navigation;
using TogglToJira.Services.Models;

namespace TogglToJira.UI;

public partial class SettingsWindow
{
    public SettingsWindow(AppSettings appSettings)
    {
        InitializeComponent();
        DataContext = appSettings;
    }

    private void HyperLink_RequestNavigate(object sender, RequestNavigateEventArgs e)
    {
        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(e.Uri.ToString()) { UseShellExecute = true });
        e.Handled = true;
    }

    private void SaveSettings_OnClick(object sender, RoutedEventArgs e)
    {
        (DataContext as AppSettings)!.SaveSettings();
        MessageBox.Show("Settings saved!", "Save settings", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void TestSettings_OnClick(object sender, RoutedEventArgs e)
    {
        _ = TestSettingsAsync();
    }

    private async Task TestSettingsAsync()
    {
        var parentVm = (Owner as MainWindow)!.DataContext as MainWindowViewModel;
        var suceeded = await parentVm!.TryLoadProfilesAsync();
        if (suceeded)
            MessageBox.Show("Settings verification passed", "Test settings", MessageBoxButton.OK, MessageBoxImage.Information);
    }
}