using System.Text.Json;

namespace TogglToJira.Services.Models;

public class AppSettings
{
    private static string SettingsPath =>
        Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "settings.json");

    public string TogglApiToken { get; set; }

    public string JiraBaseUrl { get; set; }
    public string JiraEmail { get; set; }
    public string JiraApiToken { get; set; }

    public byte FetchEntriesByDays { get; set; } = 7;

    public static AppSettings LoadSettings()
    {
        var json = File.Exists(SettingsPath) ? File.ReadAllText(SettingsPath) : "{}";
        var settings = JsonSerializer.Deserialize<AppSettings>(json);
        return settings ?? new AppSettings();
    }
    
    public void SaveSettings()
    {
        var json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(SettingsPath, json);
    }
}