using System.Net;
using StravaSDK.Common;

namespace StravaSDK.Clients.Exceptions;

/// <summary>
/// Base exception for HTTP-related errors from the Strava API.
/// </summary>
public abstract class StravaHttpException : Exception
{
    /// <summary>
    /// The HTTP status code returned by the API.
    /// </summary>
    public HttpStatusCode StatusCode { get; }

    /// <summary>
    /// The fault details from the API response, if available.
    /// </summary>
    public Fault? Fault { get; }

    protected StravaHttpException(HttpStatusCode statusCode, string message, Fault? fault = null, Exception? innerException = null)
        : base(message, innerException)
    {
        StatusCode = statusCode;
        Fault = fault;
    }
}

/// <summary>
/// Exception thrown when the requested resource is not found (404).
/// </summary>
public sealed class StravaNotFoundException : StravaHttpException
{
    public StravaNotFoundException(Fault? fault = null)
        : base(HttpStatusCode.NotFound, "The requested resource was not found.", fault)
    {
    }
}

/// <summary>
/// Exception thrown when the request is unauthorized (401).
/// </summary>
public sealed class StravaUnauthorizedException : StravaHttpException
{
    public StravaUnauthorizedException(Fault? fault = null)
        : base(HttpStatusCode.Unauthorized, "The request is unauthorized. Please check your access token.", fault)
    {
    }
}

/// <summary>
/// Exception thrown when the request is forbidden (403).
/// </summary>
public sealed class StravaForbiddenException : StravaHttpException
{
    public StravaForbiddenException(Fault? fault = null)
        : base(HttpStatusCode.Forbidden, "The request is forbidden. You may not have the required permissions or scope.", fault)
    {
    }
}

/// <summary>
/// Exception thrown when the request is too large (413).
/// </summary>
public sealed class StravaPayloadTooLargeException : StravaHttpException
{
    public StravaPayloadTooLargeException(Fault? fault = null)
        : base(HttpStatusCode.RequestEntityTooLarge, "The request payload is too large.", fault)
    {
    }
}

/// <summary>
/// Exception thrown when the request is malformed (400).
/// </summary>
public sealed class StravaBadRequestException : StravaHttpException
{
    public StravaBadRequestException(Fault? fault = null)
        : base(HttpStatusCode.BadRequest, "The request is malformed or contains invalid parameters.", fault)
    {
    }
}

/// <summary>
/// Exception thrown when there's an internal server error (500).
/// </summary>
public sealed class StravaServerException : StravaHttpException
{
    public StravaServerException(Fault? fault = null)
        : base(HttpStatusCode.InternalServerError, "An internal server error occurred.", fault)
    {
    }
}

/// <summary>
/// Exception thrown when the service is temporarily unavailable (503).
/// </summary>
public sealed class StravaServiceUnavailableException : StravaHttpException
{
    public StravaServiceUnavailableException(Fault? fault = null)
        : base(HttpStatusCode.ServiceUnavailable, "The service is temporarily unavailable. Please try again later.", fault)
    {
    }
}

/// <summary>
/// Exception thrown for any other HTTP error not specifically handled.
/// </summary>
public sealed class StravaHttpErrorException : StravaHttpException
{
    public StravaHttpErrorException(HttpStatusCode statusCode, Fault? fault = null)
        : base(statusCode, $"HTTP error occurred: {statusCode} ({(int)statusCode})", fault)
    {
    }
}