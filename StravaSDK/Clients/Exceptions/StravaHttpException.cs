using System.Net;
using StravaSDK.Common;

namespace StravaSDK.Clients.Exceptions;

public abstract class StravaHttpException : StravaException
{
    public HttpStatusCode StatusCode { get; }
    public Fault? Fault { get; }

    protected StravaHttpException(HttpStatusCode statusCode, string fallbackMessage, Fault? fault = null)
        : base(FormatMessage(fallbackMessage, fault))
    {
        StatusCode = statusCode;
        Fault = fault;
    }

    protected StravaHttpException(HttpStatusCode statusCode, string fallbackMessage, Fault? fault, Exception innerException)
        : base(FormatMessage(fallbackMessage, fault), innerException)
    {
        StatusCode = statusCode;
        Fault = fault;
    }

    protected static string FormatMessage(string fallbackMessage, Fault? fault) =>
        !string.IsNullOrWhiteSpace(fault?.Message) ? fault.Message : fallbackMessage;
}

public sealed class StravaNotFoundException : StravaHttpException
{
    public StravaNotFoundException(Fault? fault = null)
        : base(HttpStatusCode.NotFound, "The requested resource was not found.", fault) { }
}

public sealed class StravaUnauthorizedException : StravaHttpException
{
    public StravaUnauthorizedException(Fault? fault = null)
        : base(HttpStatusCode.Unauthorized, "The request is unauthorized. Please check your access token.", fault) { }
}

public sealed class StravaForbiddenException : StravaHttpException
{
    public StravaForbiddenException(Fault? fault = null)
        : base(HttpStatusCode.Forbidden, "The request is forbidden. You may not have the required permissions or scope.", fault) { }
}

public sealed class StravaPayloadTooLargeException : StravaHttpException
{
    public StravaPayloadTooLargeException(Fault? fault = null)
        : base(HttpStatusCode.RequestEntityTooLarge, "The request payload is too large.", fault) { }
}

public sealed class StravaBadRequestException : StravaHttpException
{
    public StravaBadRequestException(Fault? fault = null)
        : base(HttpStatusCode.BadRequest, "The request is malformed or contains invalid parameters.", fault) { }
}

public sealed class StravaServerException : StravaHttpException
{
    public StravaServerException(Fault? fault = null)
        : base(HttpStatusCode.InternalServerError, "An internal server error occurred.", fault) { }
}

public sealed class StravaServiceUnavailableException : StravaHttpException
{
    public StravaServiceUnavailableException(Fault? fault = null)
        : base(HttpStatusCode.ServiceUnavailable, "The service is temporarily unavailable. Please try again later.", fault) { }
}

public sealed class StravaHttpErrorException : StravaHttpException
{
    public StravaHttpErrorException(HttpStatusCode statusCode, Fault? fault = null)
        : base(statusCode, $"HTTP error occurred: {statusCode} ({(int)statusCode})", fault) { }
}
