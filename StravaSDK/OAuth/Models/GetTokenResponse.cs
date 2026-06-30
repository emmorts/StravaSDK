using System.Text.Json.Serialization;
using StravaSDK.Athletes.Models;

namespace StravaSDK.OAuth.Models;

public record GetTokenResponse
{
    [JsonPropertyName("expires_at")] public int ExpiresAt { get; set; }
    [JsonPropertyName("expires_in")] public int ExpiresIn { get; set; }
    [JsonPropertyName("access_token")] public string AccessToken { get; set; }
    [JsonPropertyName("refresh_token")] public string RefreshToken { get; set; }
    [JsonPropertyName("athlete")] public SummaryAthlete Athlete { get; set; }
    [JsonPropertyName("scope")] public string Scope { get; set; }
}