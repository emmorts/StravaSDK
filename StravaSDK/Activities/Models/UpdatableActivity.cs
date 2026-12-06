using System.Text.Json.Serialization;

namespace StravaSDK.Activities.Models;

public record UpdatableActivity
{
    [JsonPropertyName("commute")] public bool? Commute { get; init; }
    [JsonPropertyName("trainer")] public bool? Trainer { get; init; }
    /// <summary>
    /// Activity tags to set, keyed by tag name with a boolean value. Omitted tags are left unchanged.
    /// Cannot be combined with <see cref="Commute"/> in the same request.
    /// </summary>
    [JsonPropertyName("tags")] public ActivityTags? Tags { get; init; }
    [JsonPropertyName("hide_from_home")] public bool? HideFromHome { get; init; }
    [JsonPropertyName("description")] public string? Description { get; init; }
    [JsonPropertyName("name")] public string? Name { get; init; }
    [JsonPropertyName("type")] public ActivityType? Type { get; init; }
    [JsonPropertyName("sport_type")] public string? SportType { get; init; }
    /// <summary>
    /// The visibility of the activity. Can only be made more restrictive: <c>followers_only</c> or <c>only_me</c>.
    /// </summary>
    [JsonPropertyName("visibility")] public string? Visibility { get; init; }
    [JsonPropertyName("gear_id")] public string? GearId { get; init; }
}
