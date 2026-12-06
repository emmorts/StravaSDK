using System.Text.Json.Serialization;

namespace StravaSDK.Activities.Models;

/// <summary>
/// Activity tags to set. A <c>true</c> value adds the tag, <c>false</c> removes it;
/// omitted tags are left unchanged.
/// </summary>
public record ActivityTags
{
    /// <summary>Whether the activity was done with a pet.</summary>
    [JsonPropertyName("WithPet")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? WithPet { get; init; }

    /// <summary>Whether the activity is a recovery activity.</summary>
    [JsonPropertyName("Recovery")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Recovery { get; init; }

    /// <summary>Whether the activity is a competition.</summary>
    [JsonPropertyName("Competition")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Competition { get; init; }

    /// <summary>Whether the activity supports a cause.</summary>
    [JsonPropertyName("ForACause")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? ForACause { get; init; }

    /// <summary>Whether the activity is a commute.</summary>
    [JsonPropertyName("Commute")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Commute { get; init; }

    internal IEnumerable<KeyValuePair<string, bool>> EnumerateSet()
    {
        if (WithPet is bool withPet) yield return new("WithPet", withPet);
        if (Recovery is bool recovery) yield return new("Recovery", recovery);
        if (Competition is bool competition) yield return new("Competition", competition);
        if (ForACause is bool forACause) yield return new("ForACause", forACause);
        if (Commute is bool commute) yield return new("Commute", commute);
    }
}
