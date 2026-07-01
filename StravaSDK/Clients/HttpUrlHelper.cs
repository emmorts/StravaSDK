namespace StravaSDK.Clients;

internal static class HttpUrlHelper
{
    internal static string SanitizeForLogging(string url)
    {
        var queryIndex = url.IndexOf('?', StringComparison.Ordinal);
        return queryIndex >= 0 ? url[..queryIndex] + "?..." : url;
    }
}
