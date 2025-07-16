using System.Text.Json.Serialization;
using StravaSDK.Athletes.Models;

namespace StravaSDK.Activities.Models;

public record Comment
{
    [JsonPropertyName("id")] public long Id { get; init; }
    [JsonPropertyName("activity_id")] public long ActivityId { get; init; }
    [JsonPropertyName("text")] public string Text { get; init; } = string.Empty;
    [JsonPropertyName("athlete")] public SummaryAthlete Athlete { get; init; } = new();
    [JsonPropertyName("created_at")] public DateTime CreatedAt { get; init; }
    [JsonPropertyName("cursor")] public string? Cursor { get; init; }
}