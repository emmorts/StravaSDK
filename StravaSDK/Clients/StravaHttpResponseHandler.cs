using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using StravaSDK.Clients.Exceptions;
using StravaSDK.Common;
using StravaSDK.Serialization;
using StravaSDK.Telemetry;

namespace StravaSDK.Clients;

internal static class StravaHttpResponseHandler
{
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
