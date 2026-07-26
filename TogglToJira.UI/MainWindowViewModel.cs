using System.Windows;
using TogglToJira.Services.Extensions;
using TogglToJira.Services.Models;
using TogglToJira.Services.Services;

namespace TogglToJira.UI;

public sealed class MainWindowViewModel(
    TogglService togglService,
    JiraService jiraService,
    AppSettings settings) : ViewModelBase
{
    public DateTime StartDate
    {
        get;
        set
        {
            SetField(ref field, value);
            _ = LoadTimeEntriesAsync();
        }
    }

    public DateTime EndDate
    {
        get;
        set
        {
            SetField(ref field, value);
            _ = LoadTimeEntriesAsync();
        }
    }

    public EntryViewModel[] EntriesList
    {
        get;
        set => SetField(ref field, value);
    } = [];

    public TogglProfile? TogglProfile
    {
        get;
        set => SetField(ref field, value, dependencies: nameof(DisplayUserDetails));
    }

    public JiraProfile? JiraProfile
    {
        get;
        set => SetField(ref field, value, dependencies: nameof(DisplayUserDetails));
    }

    public string DisplayUserDetails
    {
        get
        {
            var togglInfo = TogglProfile != null
                ? $"Toggl: {TogglProfile.Fullname} ({TogglProfile.Email})"
                : "";
            var jiraInfo = JiraProfile != null
                ? $"Jira: {JiraProfile.DisplayName} ({JiraProfile.EmailAddress})"
                : "";
            return string.Join(" | ", new[] { togglInfo, jiraInfo }.Where(i => !string.IsNullOrEmpty(i)));
        }
    }

    public bool IsLoading
    {
        get;
        set => SetField(ref field, value);
    }

    public bool AllowSetPeriod => !IsLoading;

    public async Task<bool> InitializeAsync()
    {
        StartDate = DateTime.Now.AddDays(-settings.FetchEntriesByDays + 1);
        EndDate = DateTime.Now.AddDays(1);

        var suceeded = await TryLoadProfilesAsync();
        if (suceeded)
            await LoadTimeEntriesAsync();

        return suceeded;
    }

    public async Task<bool> TryLoadProfilesAsync()
    {
        IsLoading = true;
        TogglProfile = await LoadTogglProfileAsync();
        JiraProfile = await LoadJiraProfileAsync();
        IsLoading = false;

        return TogglProfile != null && JiraProfile != null;
    }

    private async Task<TogglProfile?> LoadTogglProfileAsync()
    {
        var response = await togglService.LoadProfile();
        if (response.IsSuccessful)
            return response.Content;

        MessageBox.Show($"Failed load Toggl Profile: {response.Error}", "API issue", MessageBoxButton.OK, MessageBoxImage.Error);
        return null;
    }

    private async Task<JiraProfile?> LoadJiraProfileAsync()
    {
        var response = await jiraService.LoadProfile();
        if (response.IsSuccessStatusCode)
            return response.Content;

        if (response.IsSuccessful)
            MessageBox.Show($"Failed load Jira Profile: {response.Error}", "API issue", MessageBoxButton.OK, MessageBoxImage.Error);

        return null;
    }

    public async Task LoadTimeEntriesAsync()
    {
        if (TogglProfile == null || JiraProfile == null)
        {
            Console.WriteLine("Either Toggl Profile or Jira Profile is null, skipping load toggl entries");
            return;
        }

        if (IsLoading)
        {
            Console.WriteLine("Fetching toggl entries already in progress, ignore event");
            return;
        }

        EntriesList = [];

        IsLoading = true;
        var response = await togglService.LoadTimeEntriesAsync(StartDate, EndDate);
        if (!response.IsSuccessful)
        {
            MessageBox.Show($"Error: {response.Error}", "API issue", MessageBoxButton.OK, MessageBoxImage.Error);
            IsLoading = false;
            return;
        }

        var entries = response.Content!
            .Select(entry => entry.ToView())
            .Where(e => e != null)
            .Cast<EntryViewModel>()
            .ToArray();

        EntriesList = entries;

        try
        {
            await jiraService.MatchToggleWithJiraAsync(entries, JiraProfile);
        }
        finally
        {
            IsLoading = false;
        }
    }

    public async Task PostWorklogsAsync()
    {
        var list = EntriesList
            .Where(e => e.IsReady)
            .Where(e => e.EnableSubmit)
            .Where(e => e.Checked)
            .ToArray();

        if (list.Length == 0)
            MessageBox.Show(
                "No worklog entries were detected for push. Review and select worklogs to synchronize.",
                "Warning",
                MessageBoxButton.OK,
                MessageBoxImage.Warning
            );

        await jiraService.PostWorklogAsync(list);
    }
}