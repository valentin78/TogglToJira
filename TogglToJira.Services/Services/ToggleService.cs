using System.Text;
using Refit;
using TogglToJira.Services.Api;
using TogglToJira.Services.Extensions;
using TogglToJira.Services.Models;

namespace TogglToJira.Services.Services;

public class TogglService(ITogglApi api, AppSettings settings)
{
    private string AuthorizeHeader
    {
        get
        {
            byte[] bytes = Encoding.UTF8.GetBytes($"{settings.TogglApiToken}:api_token");
            return Convert.ToBase64String(bytes);
        }
    }

    public async Task<ApiResponse<TogglProfile>> LoadProfile()
    {
        return await api.GetProfileAsync($"Basic {AuthorizeHeader}");
    }

    public async Task<ApiResponse<TogglTimeLog[]>> LoadTimeEntriesAsync(DateTime startDate, DateTime endDate)
    {
        return await api.GetTimeEntriesAsync(
            startDate.ToTogglFormat(),
            endDate.ToTogglFormat(),
            $"Basic {AuthorizeHeader}");
    }
}