using System.Text.Json.Serialization;

namespace StravaSDK.Activities.Models;

/// <summary>
/// Represents the fields sent when creating a manual activity.
/// </summary>
public record CreateActivityRequest
{
    /// <summary>The name of the activity.</summary>
    [JsonPropertyName("name")] public string Name { get; init; } = string.Empty;
    /// <summary>The legacy activity type, such as <c>Run</c>. Optional when <see cref="SportType"/> is set.</summary>
    [JsonPropertyName("type")] public string? Type { get; init; }
    /// <summary>The sport type of the activity, such as <c>Run</c> or <c>Ride</c>.</summary>
    [JsonPropertyName("sport_type")] public string SportType { get; init; } = string.Empty;
    /// <summary>The start time of the activity in local time. Sent without a time zone offset.</summary>
    [JsonPropertyName("start_date_local")] public DateTime StartDateLocal { get; init; }
    /// <summary>The elapsed time of the activity, in seconds.</summary>
    [JsonPropertyName("elapsed_time")] public int ElapsedTime { get; init; }
    /// <summary>The description of the activity.</summary>
    [JsonPropertyName("description")] public string? Description { get; init; }
    /// <summary>The distance of the activity, in metres.</summary>
    [JsonPropertyName("distance")] public float? Distance { get; init; }
    /// <summary>Whether the activity was recorded on a trainer, as <c>1</c> (trainer) or <c>0</c> (not a trainer).</summary>
    [JsonPropertyName("trainer")] public int? Trainer { get; init; }
    /// <summary>Whether the activity is a commute, as <c>1</c> (commute) or <c>0</c> (not a commute).</summary>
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
