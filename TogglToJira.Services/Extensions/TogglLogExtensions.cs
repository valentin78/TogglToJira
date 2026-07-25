using TogglToJira.Services.Models;

namespace TogglToJira.Services.Extensions;

public static class TogglLogExtensions
{
    public static EntryViewModel? ToView(this TogglTimeLog entry)
    {
        var description = entry.Description ?? "No description";
        var issue = description.Split(' ')[0];

        if (!issue.Contains('-') || !Int32.TryParse(issue.Split('-')[1], out var a) || !(a > 0))
            return null;

        var timeSpent = RoundUpTogglDuration(entry.Duration, 0);
        return new EntryViewModel
        {
            Id = entry.Id,
            Issue = issue,
            TimeSpentInt = timeSpent,
            Started = ToJiraWhateverDateTime(entry.Start),
            TogglDescription = description.Substring(issue.Length + 1),
            IsReady = false
        };
    }

    private static int RoundUpTogglDuration(int initialDurationSeconds, int roundingMinutes)
    {
        var minutesDuration = initialDurationSeconds / 60; // initialDuration is in seconds
        if (minutesDuration == 0 || roundingMinutes == 0)
        {
            // no rounding required
            return initialDurationSeconds;
        }

        // make sure minium `minutes` are tracked
        var roundedDuration = (Math.Floor((decimal)minutesDuration / roundingMinutes) + 1) * roundingMinutes;
        return (int)(roundedDuration * 60); // convert back to seconds
    }

    // Toggl time should look like jira time (otherwise 500 Server Error is raised)
    // Toggl always returns the time in UTC so we just need to reformat but otherwise not mess with it
    private static DateTime ToJiraWhateverDateTime(string togglDateString)
    {
        // TOGGL:           start: "2020-05-20T03:00:05+00:00"
        // JIRA:     "started": "2012-02-15T17:34:37.937-0600"
        var jiraDateString = togglDateString.Substring(0, togglDateString.Length - 6); // slice of the last "+00:00"
        jiraDateString += ".000"; // add the milliseconds
        jiraDateString += "-0000"; // add the timezone, which will always be UTC thanks to Toggl
        return DateTime.Parse(jiraDateString);
    }
}