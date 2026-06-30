using System.Text.Json;

namespace StravaSDK.Serialization;

internal static class JsonPathValueExtractor
{
    public static string? TryGetValue(string json, string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return null;
        }

        try
        {
            using var document = JsonDocument.Parse(json);
            var element = document.RootElement;
            var segments = path.Split('.', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            foreach (var segment in segments)
            {
                if (segment.StartsWith('$'))
                {
                    continue;
                }

                if (segment.StartsWith('[') && segment.EndsWith(']') &&
                    int.TryParse(segment.AsSpan(1, segment.Length - 2), out var index))
                {
                    if (element.ValueKind != JsonValueKind.Array || index >= element.GetArrayLength())
                    {
                        return null;
                    }

                    element = element[index];
                    continue;
                }

                if (!element.TryGetProperty(segment, out element))
                {
                    return null;
                }
            }

            return element.ValueKind switch
            {
                JsonValueKind.String => element.GetString(),
                JsonValueKind.Number => element.GetRawText(),
                JsonValueKind.True => "true",
                JsonValueKind.False => "false",
                JsonValueKind.Null => "null",
                _ => element.GetRawText()
            };
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
