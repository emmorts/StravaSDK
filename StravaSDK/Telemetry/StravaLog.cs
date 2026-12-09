using System.Net;
using Microsoft.Extensions.Logging;

namespace StravaSDK.Telemetry;

internal static partial class StravaLog
{
    [LoggerMessage(Level = LogLevel.Debug, Message = "{Method} {Url}")]
    public static partial void HttpRequest(ILogger logger, HttpMethod method, string url);

    [LoggerMessage(Level = LogLevel.Error, Message = "HTTP error {StatusCode}: {Message}")]
    public static partial void HttpError(ILogger logger, HttpStatusCode statusCode, string message);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Failed to parse error response for status {StatusCode}")]
    public static partial void ErrorResponseParseFailed(ILogger logger, Exception exception, HttpStatusCode statusCode);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Retrying Strava request (attempt {Attempt}/{MaxAttempts}) due to {Reason}")]
    public static partial void RetryingRequest(ILogger logger, int attempt, int maxAttempts, string reason);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Removed unparseable JSON at {JsonPath} (value: {JsonValue}) while deserializing {TypeName}")]
    public static partial void RemovedUnparseableJson(
        ILogger logger,
        Exception exception,
        string jsonPath,
        string jsonValue,
        string typeName);
}
