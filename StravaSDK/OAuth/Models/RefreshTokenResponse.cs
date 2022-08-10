using System.Text.Json.Serialization;

namespace StravaSDK.OAuth.Models;

public record RefreshTokenResponse
{
    [JsonPropertyName("token_type")] public string TokenType { get; init; }
    [JsonPropertyName("access_token")] public string AccessToken { get; init; }
    [JsonPropertyName("refresh_token")] public string RefreshToken { get; init; }
    [JsonPropertyName("expires_at")] public long ExpiresAt { get; init; }
}