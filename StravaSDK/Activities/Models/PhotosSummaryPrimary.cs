using System.Text.Json.Serialization;

namespace StravaSDK.Activities.Models;

public record PhotosSummaryPrimary
{
    [JsonPropertyName("id")] public long Id { get; init; }
    [JsonPropertyName("source")] public int Source { get; init; }
    [JsonPropertyName("unique_id")] public string UniqueId { get; init; }
    [JsonPropertyName("urls")] public string Urls { get; init; }
}