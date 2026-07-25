using System.Text;
using System.Windows;
using Refit;
using TogglToJira.Services.Api;
using TogglToJira.Services.Models;

namespace TogglToJira.Services.Services;

public class JiraService(IJiraApi api, AppSettings settings)
{
    private string AuthorizeHeader
    {
        get
        {
            var bytes = Encoding.UTF8.GetBytes($"{settings.JiraEmail}:{settings.JiraApiToken}");
            return Convert.ToBase64String(bytes);
        }
    }

    public async Task<ApiResponse<JiraProfile>> LoadProfile()
    {
        return await api.GetProfileAsync($"Basic {AuthorizeHeader}");
    }

    public async Task PostWorklogAsync(EntryViewModel[] entriesList)
    {
        var list = entriesList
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

        foreach (var entry in list)
        {
            if (entry.WorkLogFaulted)
            {
                entry.Comment = "";
                entry.WorkLogFaulted = false;
            }

            entry.IsReady = false;
        }

        await Parallel.ForEachAsync(list, async (entry, cancellationToken) =>
        {
            entry.Comment = string.IsNullOrWhiteSpace(entry.Comment) ? entry.TogglDescription : entry.Comment ?? "";
            var workLogBody = new PostWorkLogBody
            {
                Comment = entry.Comment!,
                Started = entry.Started.ToUniversalTime().ToString("yyyy-MM-dd'T'HH:mm:ss") + ".000-0000",
                TimeSpent = TimeSpan.FromSeconds(entry.TimeSpentInt).ToString(@"hh\h\ mm\m")
            };
            /*comment	"investigate"
            started	"2026-07-23T13:28:18.000-0000"
            timeSpent	"00h 31m"*/
            var response = await api.PostWorkLogsAsync(
                entry.Issue, workLogBody,
                $"Basic {AuthorizeHeader}",
                cancellationToken
            );
            if (response.IsSuccessful)
            {
                entry.Checked = false;
                entry.IsReady = true;
                entry.IsLogged = true;
                return;
            }

            entry.IsReady = true;
            entry.IsLogged = false;
            entry.WorkLogFaulted = true;
            entry.Comment = $"Sync issue: {response.Error}";
        });
    }

    private async Task ProcessIssueAsync(EntryViewModel[] entriesList, JiraProfile jiraProfile)
    {
        var issue = entriesList.First().Issue;
        var worklogsResult = await api.GetIssueWorkLogsAsync(issue, $"Basic {AuthorizeHeader}");

        if (!worklogsResult.IsSuccessful)
        {
            MessageBox.Show($"Error getting worklogs for issue: '{issue}': {worklogsResult.Error}", "API issue",
                MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        var worklogs = worklogsResult.Content;
        foreach (var entry in entriesList.Where(e => e.Issue == issue))
        {
            foreach (var worklog in worklogs!.Worklogs)
            {
                // if the entry isn't yours we can skip it
                if (worklog.Author?.EmailAddress != jiraProfile.EmailAddress)
                    continue;

                var dateTimeMatch = false;
                var worklogStarted = DateTime.Parse(worklog.Started);

                // config.mergeEntriesBy == 'no-merge'
                if (true)
                {
                    // we need to match on each specific entry by day/month/start time
                    dateTimeMatch = worklogStarted.ToString("yyyyMMddhhmm") == entry.Started.ToString("yyyyMMddhhmm");
                }
                else
                {
                    // we can match on just day/month
                    dateTimeMatch = worklogStarted.ToString("yyyyMMdd") == entry.Started.ToString("yyyyMMdd");
                }

                if (!dateTimeMatch) continue;

                // calculate diff in minutes
                var diff = Math.Floor((decimal)worklog.TimeSpentSeconds / 60) -
                           Math.Floor((decimal)entry.TimeSpentInt / 60);

                // if duration is within 4 minutes because JIRA is rounding worklog minutes :facepalm:
                if (diff is > -4 and < 4)
                {
                    entry.IsLogged = true;
                    entry.Checked = false;
                    entry.Comment = worklog.Comment;
                    entry.IsReady = true;
                    break;
                }
            }

            if (!entry.IsLogged)
            {
                entry.Checked = entry.TimeSpentInt > 0;
                entry.IsReady = true;
            }
        }
    }

    public async Task MatchToggleWithJiraAsync(EntryViewModel[] entriesList, JiraProfile jiraProfile)
    {
        var issues = entriesList
            .Select(e => e.Issue)
            .Distinct();

        await Parallel.ForEachAsync(issues, async (issue, cancellationToken) =>
        {
            var issueEntries = entriesList.Where(e => e.Issue == issue).ToArray();
            await ProcessIssueAsync(issueEntries, jiraProfile);
        });

        ForceReleaseMemory();
    }

    private static void ForceReleaseMemory()
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
    }
}