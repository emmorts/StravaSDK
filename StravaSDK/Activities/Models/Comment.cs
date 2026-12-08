using System.Text.Json.Serialization;
using StravaSDK.Athletes.Models;

namespace StravaSDK.Activities.Models;

/// <summary>
/// Represents a comment on an activity.
/// </summary>
public record Comment
{
    /// <summary>The unique identifier of the comment.</summary>
    [JsonPropertyName("id")] public long Id { get; init; }
    /// <summary>The identifier of the activity the comment belongs to.</summary>
    [JsonPropertyName("activity_id")] public long ActivityId { get; init; }
    /// <summary>The text of the comment.</summary>
    [JsonPropertyName("text")] public string Text { get; init; } = string.Empty;
    /// <summary>The athlete who wrote the comment.</summary>
    [JsonPropertyName("athlete")] public SummaryAthlete Athlete { get; init; } = new();
    /// <summary>The time the comment was created.</summary>
    [JsonPropertyName("created_at")] public DateTime CreatedAt { get; init; }
    /// <summary>The cursor used to request the next page of comments.</summary>
    [JsonPropertyName("cursor")] public string? Cursor { get; init; }
}
