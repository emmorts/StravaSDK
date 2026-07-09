using System.Text.Json.Serialization;

namespace StravaSDK.Common;

public record Error
{
    [JsonPropertyName("resource")] public required string Resource { get; init; }
    [JsonPropertyName("field")] public required string Field { get; init; }
    [JsonPropertyName("code")] public required string Code { get; init; }
}