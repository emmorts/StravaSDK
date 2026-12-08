using System.Net;
using StravaSDK.Common;

namespace StravaSDK.Clients.Exceptions;

/// <summary>
/// Base exception for errors returned by the Strava API as an HTTP status code.
/// </summary>
public abstract class StravaHttpException : StravaException
{
    /// <summary>
    /// Gets the HTTP status code returned by the API.
    /// </summary>
    public HttpStatusCode StatusCode { get; }

    /// <summary>
    /// Gets the parsed error body returned by the API, or <c>null</c> when no body could be parsed.
    /// </summary>
    public Fault? Fault { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="StravaHttpException"/> class.
    /// </summary>
    /// <param name="statusCode">The HTTP status code returned by the API.</param>
    /// <param name="fallbackMessage">The message used when the fault body provides no more specific message.</param>
    /// <param name="fault">The optional parsed error body.</param>
    protected StravaHttpException(HttpStatusCode statusCode, string fallbackMessage, Fault? fault = null)
        : base(FormatMessage(fallbackMessage, fault))
    {
        StatusCode = statusCode;
        Fault = fault;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="StravaHttpException"/> class.
    /// </summary>
    /// <param name="statusCode">The HTTP status code returned by the API.</param>
    /// <param name="fallbackMessage">The message used when the fault body provides no more specific message.</param>
    /// <param name="fault">The optional parsed error body.</param>
    /// <param name="innerException">The exception that caused this error.</param>
    protected StravaHttpException(HttpStatusCode statusCode, string fallbackMessage, Fault? fault, Exception innerException)
        : base(FormatMessage(fallbackMessage, fault), innerException)
    {
        StatusCode = statusCode;
        Fault = fault;
    }

    /// <summary>
    /// Builds the exception message by preferring a descriptive fault message over the fallback.
    /// </summary>
    /// <param name="fallbackMessage">The message used when the fault provides no more specific message.</param>
    /// <param name="fault">The optional parsed error body.</param>
    /// <returns>The formatted message.</returns>
    protected static string FormatMessage(string fallbackMessage, Fault? fault) =>
        FaultMessages.Format(fallbackMessage, fault);
}

/// <summary>
/// Exception thrown when Strava returns <c>404 Not Found</c>.
/// </summary>
public sealed class StravaNotFoundException : StravaHttpException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="StravaNotFoundException"/> class.
    /// </summary>
    /// <param name="fault">The optional parsed error body.</param>
    public StravaNotFoundException(Fault? fault = null)
        : base(HttpStatusCode.NotFound, "The requested resource was not found.", fault) { }
}

/// <summary>
/// Exception thrown when Strava returns <c>401 Unauthorized</c>.
/// </summary>
public sealed class StravaUnauthorizedException : StravaHttpException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="StravaUnauthorizedException"/> class.
    /// </summary>
    /// <param name="fault">The optional parsed error body.</param>
    public StravaUnauthorizedException(Fault? fault = null)
        : base(HttpStatusCode.Unauthorized, "The request is unauthorized. Please check your access token.", fault) { }
}

/// <summary>
/// Exception thrown when Strava returns <c>403 Forbidden</c>.
/// </summary>
public sealed class StravaForbiddenException : StravaHttpException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="StravaForbiddenException"/> class.
    /// </summary>
    /// <param name="fault">The optional parsed error body.</param>
    public StravaForbiddenException(Fault? fault = null)
        : base(HttpStatusCode.Forbidden, "The request is forbidden. You may not have the required permissions or scope.", fault) { }
}

/// <summary>
/// Exception thrown when Strava returns <c>413 Payload Too Large</c>.
/// </summary>
public sealed class StravaPayloadTooLargeException : StravaHttpException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="StravaPayloadTooLargeException"/> class.
    /// </summary>
    /// <param name="fault">The optional parsed error body.</param>
    public StravaPayloadTooLargeException(Fault? fault = null)
        : base(HttpStatusCode.RequestEntityTooLarge, "The request payload is too large.", fault) { }
}

/// <summary>
/// Exception thrown when Strava returns <c>400 Bad Request</c>.
/// </summary>
public sealed class StravaBadRequestException : StravaHttpException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="StravaBadRequestException"/> class.
    /// </summary>
    /// <param name="fault">The optional parsed error body.</param>
    public StravaBadRequestException(Fault? fault = null)
        : base(HttpStatusCode.BadRequest, "The request is malformed or contains invalid parameters.", fault) { }
}

/// <summary>
/// Exception thrown when Strava returns <c>500 Internal Server Error</c>.
/// </summary>
public sealed class StravaServerException : StravaHttpException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="StravaServerException"/> class.
    /// </summary>
    /// <param name="fault">The optional parsed error body.</param>
    public StravaServerException(Fault? fault = null)
        : base(HttpStatusCode.InternalServerError, "An internal server error occurred.", fault) { }
}

/// <summary>
/// Exception thrown when Strava returns <c>503 Service Unavailable</c>.
/// </summary>
public sealed class StravaServiceUnavailableException : StravaHttpException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="StravaServiceUnavailableException"/> class.
    /// </summary>
    /// <param name="fault">The optional parsed error body.</param>
    public StravaServiceUnavailableException(Fault? fault = null)
        : base(HttpStatusCode.ServiceUnavailable, "The service is temporarily unavailable. Please try again later.", fault) { }
}

/// <summary>
/// Exception thrown for an HTTP error status code that has no more specific SDK exception type.
/// </summary>
public sealed class StravaHttpErrorException : StravaHttpException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="StravaHttpErrorException"/> class.
    /// </summary>
    /// <param name="statusCode">The HTTP status code returned by the API.</param>
    /// <param name="fault">The optional parsed error body.</param>
    public StravaHttpErrorException(HttpStatusCode statusCode, Fault? fault = null)
        : base(statusCode, $"HTTP error occurred: {statusCode} ({(int)statusCode})", fault) { }
}
