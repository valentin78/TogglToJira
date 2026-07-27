namespace TogglToJira.Services.Models;

public class EntryViewModel: ViewModelBase
{
    /// <summary>
    /// Toggl entry Id
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// string like CCM-xxx
    /// </summary>
    public string Issue { get; set; } = null!;

    public bool EnableSubmit => TimeSpentInt > 0;
    
    public int TimeSpentInt
    {
        get;
        set => SetField(ref field, value, dependencies: [nameof(EnableSubmit), nameof(TimeSpentDisplay)]);
    }

    public string TimeSpentDisplay =>
        TimeSpentInt > 0 
            ? TimeSpan.FromSeconds(TimeSpentInt).ToString("hh\\:mm") 
            : "still running ...";

    public string? TogglDescription { get; set; } 

    public string? Comment
    {
        get;
        set => SetField(ref field, value, dependencies: [nameof(IsLogged), nameof(IsEnabled)]);
    }

    public DateTime Started
    {
        get;
        set => SetField(ref field, value, dependencies: [nameof(StartedDisplay)]);
    }
    
    public string StartedDisplay => Started.ToLocalTime().ToString("MMM dd hh.mm");
    
    public bool IsLogged
    {
        get;
        set => SetField(ref field, value, dependencies: [nameof(IsEnabled)]);
    }

    public bool WorkLogFaulted
    {
        get;
        set => SetField(ref field, value);
    }

    public bool IsReady
    {
        get;
        set => SetField(ref field, value, dependencies: [nameof(IsEnabled)]);
    }
    
    public bool IsEnabled => !IsLogged && IsReady && TimeSpentInt > 0;

    public bool Checked
    {
        get;
        set => SetField(ref field, value);
    }
}