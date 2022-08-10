using System.Text.Json.Serialization;

namespace StravaSDK.Common;

public record Error
{
    [JsonPropertyName("resource")] public string Resource { get; init; }
    [JsonPropertyName("field")] public string Field { get; init; }
    [JsonPropertyName("code")] public string Code { get; init; }
}