using System.Text.Json.Serialization;

namespace TogglToJira.Services.Models;

public class TogglProfile
{
    [JsonPropertyName("id")] public int Id { get; set; }

    [JsonPropertyName("api_token")] public string ApiToken { get; set; }

    [JsonPropertyName("email")] public string Email { get; set; }

    [JsonPropertyName("fullname")] public string Fullname { get; set; }

    [JsonPropertyName("timezone")] public string Timezone { get; set; }

    [JsonPropertyName("2fa_enabled")] public bool TwoFactorEnabled { get; set; }

    [JsonPropertyName("toggl_accounts_id")]
    public string TogglAccountsId { get; set; }

    [JsonPropertyName("user_account_id")] public int UserAccountId { get; set; }

    [JsonPropertyName("default_workspace_id")]
    public int DefaultWorkspaceId { get; set; }

    [JsonPropertyName("beginning_of_week")]
    public int BeginningOfWeek { get; set; }

    [JsonPropertyName("image_url")] public string ImageUrl { get; set; }

    [JsonPropertyName("created_at")] public DateTime CreatedAt { get; set; }

    [JsonPropertyName("updated_at")] public DateTime UpdatedAt { get; set; }

    [JsonPropertyName("openid_email")] public string OpenidEmail { get; set; }

    [JsonPropertyName("openid_enabled")] public bool OpenidEnabled { get; set; }

    [JsonPropertyName("country_id")] public int CountryId { get; set; }

    [JsonPropertyName("has_password")] public bool HasPassword { get; set; }

    [JsonPropertyName("at")] public DateTime At { get; set; }

    [JsonPropertyName("oauth_providers")] public List<string> OauthProviders { get; set; }

    [JsonPropertyName("authorization_updated_at")]
    public DateTime AuthorizationUpdatedAt { get; set; }
}