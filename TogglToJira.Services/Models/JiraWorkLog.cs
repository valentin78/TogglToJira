using System.Text.Json.Serialization;

namespace TogglToJira.Services.Models;

public class JiraWorkLog
{
    [JsonPropertyName("startAt")]
    public int StartAt { get; set; }
    
    [JsonPropertyName("maxResults")]
    public int MaxResults { get; set; }
    
    [JsonPropertyName("total")]
    public int Total { get; set; }
    
    [JsonPropertyName("worklogs")]
    public Worklog[] Worklogs { get; set; }
}

public class Worklog
{
    [JsonPropertyName("self")]
    public string Self { get; set; }

    [JsonPropertyName("author")]
    public User? Author { get; set; }

    [JsonPropertyName("updateAuthor")]
    public User UpdateAuthor { get; set; }

    [JsonPropertyName("comment")]
    public string Comment { get; set; }

    [JsonPropertyName("created")]
    public string Created { get; set; }

    [JsonPropertyName("updated")]
    public string Updated { get; set; }

    [JsonPropertyName("started")]
    public string Started { get; set; }

    [JsonPropertyName("timeSpent")]
    public string TimeSpent { get; set; }

    [JsonPropertyName("timeSpentSeconds")]
    public int TimeSpentSeconds { get; set; }

    [JsonPropertyName("id")]
    public string Id { get; set; }

    [JsonPropertyName("issueId")]
    public string IssueId { get; set; }
}

public class User
{
    [JsonPropertyName("self")]
    public string Self { get; set; }

    [JsonPropertyName("accountId")]
    public string AccountId { get; set; }

    [JsonPropertyName("emailAddress")]
    public string EmailAddress { get; set; }

    [JsonPropertyName("avatarUrls")]
    public AvatarUrls AvatarUrls { get; set; }

    [JsonPropertyName("displayName")]
    public string DisplayName { get; set; }

    [JsonPropertyName("active")]
    public bool Active { get; set; }

    [JsonPropertyName("timeZone")]
    public string TimeZone { get; set; }

    [JsonPropertyName("accountType")]
    public string AccountType { get; set; }
}