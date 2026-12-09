using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.Logging;
using StravaSDK.Telemetry;

namespace StravaSDK.Serialization;

/// <summary>
/// Deserializes Strava responses tolerantly: fast-path deserialization runs directly with zero
/// intermediate DOM allocations, and if a property fails conversion, that property is removed
/// from a fallback JSON DOM and deserialization is retried.
/// </summary>
internal static class ResilientJsonDeserializer
{
    private const int MaxRecoveryAttempts = 32;

    /// <summary>
    /// Deserializes UTF-8 <paramref name="utf8Json"/> into <typeparamref name="T"/>, falling back
    /// to property-level recovery only when direct deserialization throws <see cref="JsonException"/>.
    /// </summary>
    public static T? Deserialize<T>(ReadOnlySpan<byte> utf8Json, JsonSerializerOptions options, ILogger? logger)
    {
        try
        {
            return JsonSerializer.Deserialize<T>(utf8Json, options);
        }
        catch (JsonException)
        {
            JsonNode? node;
            try
            {
                node = JsonNode.Parse(utf8Json);
            }
            catch (JsonException ex)
            {
                throw new JsonException($"Failed to parse JSON response as {typeof(T).Name}.", ex);
            }

            return DeserializeWithRecovery<T>(node, options, logger);
        }
    }

    /// <summary>
    /// Deserializes <paramref name="json"/> into <typeparamref name="T"/>, removing individual
    /// properties that fail conversion and retrying, up to 32 recovery attempts.
    /// </summary>
    public static T? Deserialize<T>(string json, JsonSerializerOptions options, ILogger? logger)
    {
        try
        {
            return JsonSerializer.Deserialize<T>(json, options);
        }
        catch (JsonException)
        {
            JsonNode? node;
            try
            {
                node = JsonNode.Parse(json);
            }
            catch (JsonException ex)
            {
                throw new JsonException($"Failed to parse JSON response as {typeof(T).Name}.", ex);
            }

            return DeserializeWithRecovery<T>(node, options, logger);
        }
    }

    private static T? DeserializeWithRecovery<T>(JsonNode? node, JsonSerializerOptions options, ILogger? logger)
    {
        if (node is null)
        {
            return default;
        }

        for (var attempt = 0; attempt <= MaxRecoveryAttempts; attempt++)
        {
            try
            {
                return node.Deserialize<T>(options);
            }
            catch (JsonException ex) when (ex.Path is { Length: > 0 } path && attempt < MaxRecoveryAttempts)
            {
                var rawValue = TryGetRawValue(node, path);
                if (!TryRemoveAtPath(node, path))
                {
                    throw CreateDeserializeException<T>(ex, path, rawValue);
                }

                if (logger is not null)
                {
                    StravaLog.RemovedUnparseableJson(
                        logger,
                        ex,
                        path,
                        rawValue ?? "(unknown)",
                        typeof(T).Name);
                }
            }
        }

        throw new JsonException(
            $"Failed to deserialize {typeof(T).Name} after {MaxRecoveryAttempts} recovery attempts.");
    }

    private static JsonException CreateDeserializeException<T>(JsonException ex, string path, string? rawValue)
    {
        var message = rawValue is not null
            ? $"Failed to deserialize {typeof(T).Name} at {path}: JSON value was '{rawValue}'."
            : $"Failed to deserialize {typeof(T).Name} at {path}.";

        return new JsonException(message, ex);
    }

    private static string? TryGetRawValue(JsonNode root, string path)
    {
        if (!TryNavigate(root, path, out var node))
        {
            return null;
        }

        return node switch
        {
            null => "null",
            JsonValue value => value.ToJsonString(),
            _ => node.ToJsonString()
        };
    }

    private static bool TryRemoveAtPath(JsonNode root, string path)
    {
        var segments = ParsePath(path);
        if (segments.Count == 0)
        {
            return false;
        }

        if (segments.Count == 1)
        {
            return RemoveSegment(root, null, segments[0]);
        }

        JsonNode? current = root;
        for (var i = 0; i < segments.Count - 1; i++)
        {
            current = GetChild(current, segments[i]);
            if (current is null)
            {
                return false;
            }
        }

        return RemoveSegment(current, GetParentContainer(root, segments), segments[^1]);
    }

    private static bool TryNavigate(JsonNode root, string path, out JsonNode? node)
    {
        node = root;
        foreach (var segment in ParsePath(path))
        {
            node = GetChild(node, segment);
            if (node is null)
            {
                return false;
            }
        }

        return true;
    }

    private static JsonNode? GetParentContainer(JsonNode root, IReadOnlyList<PathSegment> segments)
    {
        if (segments.Count < 2)
        {
            return null;
        }

        JsonNode? current = root;
        for (var i = 0; i < segments.Count - 2; i++)
        {
            current = GetChild(current, segments[i]);
            if (current is null)
            {
                return null;
            }
        }

        return current;
    }

    private static JsonNode? GetChild(JsonNode? node, PathSegment segment) =>
        segment switch
        {
            PropertySegment property when node is JsonObject obj =>
                obj.TryGetPropertyValue(property.Name, out var value) ? value : null,
            IndexSegment index when node is JsonArray array && index.Index >= 0 && index.Index < array.Count =>
                array[index.Index],
            _ => null
        };

    private static bool RemoveSegment(JsonNode? node, JsonNode? parent, PathSegment segment)
    {
        switch (segment)
        {
            case PropertySegment property when node is JsonObject obj:
                return obj.Remove(property.Name);
            case IndexSegment index when parent is JsonArray parentArray && index.Index >= 0 && index.Index < parentArray.Count:
                parentArray.RemoveAt(index.Index);
                return true;
            case IndexSegment index when parent is null && node is JsonArray rootArray && index.Index >= 0 && index.Index < rootArray.Count:
                rootArray.RemoveAt(index.Index);
                return true;
            default:
                return false;
        }
    }

    private static List<PathSegment> ParsePath(string path)
    {
        var segments = new List<PathSegment>();
        var index = 0;

        if (path.StartsWith('$'))
        {
            index = 1;
        }

        while (index < path.Length)
        {
            switch (path[index])
            {
                case '.':
                    index++;
                    break;
                case '[':
                {
                    var closeIndex = path.IndexOf(']', index);
                    if (closeIndex < 0)
                    {
                        return segments;
                    }

                    if (!int.TryParse(path.AsSpan(index + 1, closeIndex - index - 1), out var arrayIndex))
                    {
                        return segments;
                    }

                    segments.Add(new IndexSegment(arrayIndex));
                    index = closeIndex + 1;
                    break;
                }
                default:
                {
                    var start = index;
                    while (index < path.Length && path[index] is not '.' and not '[')
                    {
                        index++;
                    }

                    segments.Add(new PropertySegment(path[start..index]));
                    break;
                }
            }
        }

        return segments;
    }

    private abstract record PathSegment;

    private sealed record PropertySegment(string Name) : PathSegment;

    private sealed record IndexSegment(int Index) : PathSegment;
}
