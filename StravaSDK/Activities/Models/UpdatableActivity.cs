using System.Text.Json.Serialization;

namespace StravaSDK.Activities.Models;

/// <summary>
/// Represents the fields that can be changed when updating an activity.
/// Properties left <see langword="null"/> are omitted from the request.
/// </summary>
public record UpdatableActivity
{
    /// <summary>Whether the activity is a commute.</summary>
    [JsonPropertyName("commute")] public bool? Commute { get; init; }
    /// <summary>Whether the activity was recorded on a trainer.</summary>
    [JsonPropertyName("trainer")] public bool? Trainer { get; init; }
    /// <summary>
    /// Activity tags to set. A <see langword="true"/> value adds a tag and <see langword="false"/> removes it;
    /// omitted tags are left unchanged. Cannot be combined with <see cref="Commute"/> in the same request.
    /// </summary>
    [JsonPropertyName("tags")] public ActivityTags? Tags { get; init; }
    /// <summary>Whether the activity is hidden from the athlete's home feed.</summary>
    [JsonPropertyName("hide_from_home")] public bool? HideFromHome { get; init; }
    /// <summary>The description of the activity.</summary>
    [JsonPropertyName("description")] public string? Description { get; init; }
    /// <summary>The name of the activity.</summary>
    [JsonPropertyName("name")] public string? Name { get; init; }
    /// <summary>The legacy activity type.</summary>
    [JsonPropertyName("type")] public ActivityType? Type { get; init; }
    /// <summary>The sport type of the activity, such as <c>Run</c> or <c>Ride</c>.</summary>
    [JsonPropertyName("sport_type")] public string? SportType { get; init; }
    /// <summary>
    /// The visibility of the activity. Can only be made more restrictive: <c>followers_only</c> or <c>only_me</c>.
    /// </summary>
    [JsonPropertyName("visibility")] public string? Visibility { get; init; }
    /// <summary>The identifier of the gear used for the activity.</summary>
    [JsonPropertyName("gear_id")] public string? GearId { get; init; }
}
