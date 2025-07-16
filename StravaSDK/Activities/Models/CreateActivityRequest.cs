using System.Text.Json.Serialization;

namespace StravaSDK.Activities.Models;

public record CreateActivityRequest
{
    [JsonPropertyName("name")] public string Name { get; init; } = string.Empty;
    [JsonPropertyName("type")] public string? Type { get; init; }
    [JsonPropertyName("sport_type")] public string SportType { get; init; } = string.Empty;
    [JsonPropertyName("start_date_local")] public DateTime StartDateLocal { get; init; }
    [JsonPropertyName("elapsed_time")] public int ElapsedTime { get; init; }
    [JsonPropertyName("description")] public string? Description { get; init; }
    [JsonPropertyName("distance")] public float? Distance { get; init; }
    [JsonPropertyName("trainer")] public int? Trainer { get; init; }
    [JsonPropertyName("commute")] public int? Commute { get; init; }
}