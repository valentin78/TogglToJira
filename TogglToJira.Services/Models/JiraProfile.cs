using System.Text.Json.Serialization;

namespace TogglToJira.Services.Models;

public class JiraProfile
{
    [JsonPropertyName("self")]
    public string Self { get; set; }

    [JsonPropertyName("accountId")]
    public string AccountId { get; set; }

    [JsonPropertyName("accountType")]
    public string AccountType { get; set; }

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

    [JsonPropertyName("locale")]
    public string Locale { get; set; }

    [JsonPropertyName("groups")]
    public GroupInfo Groups { get; set; }

    [JsonPropertyName("applicationRoles")]
    public GroupInfo ApplicationRoles { get; set; }

    [JsonPropertyName("expand")]
    public string Expand { get; set; }
}

public class AvatarUrls
{
    [JsonPropertyName("48x48")]
    public string Size48 { get; set; }

    [JsonPropertyName("24x24")]
    public string Size24 { get; set; }

    [JsonPropertyName("16x16")]
    public string Size16 { get; set; }

    [JsonPropertyName("32x32")]
    public string Size32 { get; set; }
}

public class GroupInfo
{
    [JsonPropertyName("size")] public int Size { get; set; }

    [JsonPropertyName("items")] public List<object> Items { get; set; }
}