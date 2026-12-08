namespace StravaSDK.Clients;

/// <summary>
/// Helpers for preparing URLs for logging and telemetry.
/// </summary>
internal static class HttpUrlHelper
{
    /// <summary>
    /// Strips the query string from a URL so that query parameters (including tokens) are not logged.
    /// </summary>
    /// <param name="url">The URL to sanitize.</param>
    /// <returns>The URL up to the first <c>?</c>, followed by <c>?...</c> when a query string was present.</returns>
    internal static string SanitizeForLogging(string url)
    {
        var queryIndex = url.IndexOf('?', StringComparison.Ordinal);
        return queryIndex >= 0 ? url[..queryIndex] + "?..." : url;
    }
}
