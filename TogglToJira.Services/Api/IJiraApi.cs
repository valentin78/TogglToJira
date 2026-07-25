using Refit;
using TogglToJira.Services.Models;

namespace TogglToJira.Services.Api;

public interface IJiraApi
{
    [Get("/rest/api/2/myself")]
    Task<ApiResponse<JiraProfile>> GetProfileAsync(
        [Header("Authorization")] string authorization
    );
    
    [Get("/rest/api/latest/issue/{issue}/worklog")]
    Task<ApiResponse<JiraWorkLog>> GetIssueWorkLogsAsync(
        string issue,
        [Header("Authorization")] string authorization
    );
    
    [Post("/rest/api/latest/issue/{issue}/worklog")]
    Task<ApiResponse<string>> PostWorkLogsAsync(
        string issue,
        [Body] PostWorkLogBody jiraWorkLog,
        [Header("Authorization")] string authorization,
        CancellationToken cancellationToken = default
    );
}