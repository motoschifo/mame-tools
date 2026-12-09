#nullable enable
using System;
using System.Net;

namespace ArcadeDatabaseSdk.Net48.Common;

/// <summary>
/// Exception thrown when the server responds with an HTTP error status code.
/// Contains the HTTP status code to avoid parsing the error message.
/// </summary>
[Serializable]
public class HttpStatusException : Exception
{
    public HttpStatusCode StatusCode { get; }

    public HttpStatusException(HttpStatusCode statusCode, string? message = null)
        : base(message ?? "" + (int)statusCode + " " + statusCode)
    {
        StatusCode = statusCode;
    }

    public HttpStatusException(HttpStatusCode statusCode, string? message, Exception? inner)
        : base(message ?? "" + (int)statusCode + " " + statusCode, inner)
    {
        StatusCode = statusCode;
    }
}
