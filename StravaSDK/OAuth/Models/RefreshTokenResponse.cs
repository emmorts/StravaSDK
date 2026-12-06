using System.Text.Json.Serialization;

namespace StravaSDK.OAuth.Models;

public record RefreshTokenResponse
{
    [JsonPropertyName("token_type")] public required string TokenType { get; init; }
    [JsonPropertyName("access_token")] public required string AccessToken { get; init; }
    [JsonPropertyName("refresh_token")] public required string RefreshToken { get; init; }
    [JsonPropertyName("expires_at")] public long ExpiresAt { get; init; }
    [JsonPropertyName("expires_in")] public int ExpiresIn { get; init; }
    [JsonPropertyName("scope")] public required string Scope { get; init; }
}