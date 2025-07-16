using System.Text.Json.Serialization;

namespace StravaSDK.Activities.Models;

public record UpdatableActivity
{
    [JsonPropertyName("commute")] public bool? Commute { get; init; }
    [JsonPropertyName("trainer")] public bool? Trainer { get; init; }
    [JsonPropertyName("hide_from_home")] public bool? HideFromHome { get; init; }
    [JsonPropertyName("description")] public string? Description { get; init; }
    [JsonPropertyName("name")] public string? Name { get; init; }
    [JsonPropertyName("type")] public ActivityType? Type { get; init; }
    [JsonPropertyName("sport_type")] public string? SportType { get; init; }
    [JsonPropertyName("gear_id")] public string? GearId { get; init; }
}