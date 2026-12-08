using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using StravaSDK.Clients.Exceptions;
using StravaSDK.Common;
using StravaSDK.Serialization;
using StravaSDK.Telemetry;

namespace StravaSDK.Clients;

/// <summary>
/// Translates unsuccessful Strava HTTP responses into SDK exceptions.
/// </summary>
internal static class StravaHttpResponseHandler
{
    /// <summary>
    /// Throws a mapped <see cref="StravaHttpException"/> when the response has an unsuccessful status code.
    /// An error body is parsed as a <see cref="Fault"/> when possible; parse failures are logged and ignored.
    /// </summary>
    /// <param name="response">The HTTP response to inspect.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <exception cref="StravaHttpException">Thrown when the response has an unsuccessful status code.</exception>
    internal static async Task ThrowIfFaultAsync(
        HttpResponseMessage response,
        ILogger logger,
        CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        Fault? fault = null;
        try
        {
            fault = await response.Content
                .ReadFromJsonAsync<Fault>(StravaJsonOptions.Default, cancellationToken)
                .ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Failed to parse error response for status {StatusCode}", response.StatusCode);
        }

        var exception = CreateException(response.StatusCode, fault, isClientSideThrottled: false);

        StravaTelemetry.HttpErrors.Add(1);
        if (exception is StravaRateLimitExceededException)
        {
            StravaTelemetry.RateLimitExceeded.Add(1);
        }

        logger.LogError("HTTP error {StatusCode}: {Message}", response.StatusCode, exception.Message);
        throw exception;
    }

    /// <summary>
    /// Maps an HTTP status code to the corresponding <see cref="StravaHttpException"/> subtype.
    /// </summary>
    /// <param name="statusCode">The HTTP status code.</param>
    /// <param name="fault">The optional parsed error body.</param>
    /// <param name="isClientSideThrottled">Whether a 429 response originated from the SDK's local rate limiter.</param>
    /// <returns>The mapped exception.</returns>
    internal static StravaHttpException CreateException(
        HttpStatusCode statusCode,
        Fault? fault,
        bool isClientSideThrottled)
    {
        return statusCode switch
        {
            HttpStatusCode.BadRequest => new StravaBadRequestException(fault),
            HttpStatusCode.Unauthorized => new StravaUnauthorizedException(fault),
            HttpStatusCode.Forbidden => new StravaForbiddenException(fault),
            HttpStatusCode.NotFound => new StravaNotFoundException(fault),
            HttpStatusCode.RequestEntityTooLarge => new StravaPayloadTooLargeException(fault),
            HttpStatusCode.TooManyRequests => new StravaRateLimitExceededException(fault, isClientSideThrottled),
            HttpStatusCode.InternalServerError => new StravaServerException(fault),
            HttpStatusCode.ServiceUnavailable => new StravaServiceUnavailableException(fault),
            _ => new StravaHttpErrorException(statusCode, fault)
        };
    }
}
