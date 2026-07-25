using Refit;
using TogglToJira.Services.Models;

namespace TogglToJira.Services.Api;

public interface ITogglApi
{
    [Get("/me")]
    Task<ApiResponse<TogglProfile>> GetProfileAsync(
        [Header("Authorization")] string authorization
    );

    [Get("/me/time_entries")]
    Task<ApiResponse<TogglTimeLog[]>> GetTimeEntriesAsync(
        [Query] [AliasAs("start_date")] string startDate,
        [Query] [AliasAs("end_date")] string endDate,
        [Header("Authorization")] string authorization);
}