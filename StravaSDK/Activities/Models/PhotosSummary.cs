using System.Text.Json.Serialization;

namespace StravaSDK.Activities.Models;

public record PhotosSummary
{
    [JsonPropertyName("count")] public int Count { get; init; }
    [JsonPropertyName("primary")] public PhotosSummaryPrimary Primary { get; init; }
}