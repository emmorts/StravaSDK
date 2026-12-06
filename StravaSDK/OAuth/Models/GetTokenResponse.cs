using System.Text.Json.Serialization;
using StravaSDK.Athletes.Models;

namespace StravaSDK.OAuth.Models;

public record GetTokenResponse
{
    [JsonPropertyName("expires_at")] public long ExpiresAt { get; set; }
    [JsonPropertyName("expires_in")] public int ExpiresIn { get; set; }
    [JsonPropertyName("access_token")] public required string AccessToken { get; set; }
    [JsonPropertyName("refresh_token")] public required string RefreshToken { get; set; }
    [JsonPropertyName("athlete")] public SummaryAthlete? Athlete { get; set; }
    [JsonPropertyName("scope")] public required string Scope { get; set; }
}