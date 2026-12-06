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
    /// <summary>
    /// Sets the activity's visibility to <c>followers_only</c> or <c>only_me</c>.
    /// </summary>
    [JsonPropertyName("visibility")] public string? Visibility { get; init; }
    /// <summary>
    /// Activity tags to set. Cannot be combined with <see cref="Commute"/> in the same request.
    /// </summary>
    [JsonPropertyName("tags")] public ActivityTags? Tags { get; init; }
}
