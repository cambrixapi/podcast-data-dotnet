using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using CambrixApi.PodcastData.Models;

namespace CambrixApi.PodcastData;

/// <summary>Base class of every exception the library throws.</summary>
public class PodcastDataApiException : Exception
{
    public PodcastDataApiException(string message, Exception? innerException = null) : base(message, innerException) { }
}

/// <summary>The API answered with an error status.</summary>
public class ApiException : PodcastDataApiException
{
    public ApiException(int status, string message, string? code, string? param, IReadOnlyList<PodcastCandidate>? candidates, HttpResponseHeaders? headers)
        : base(message)
    {
        Status = status;
        Code = code;
        Param = param;
        Candidates = candidates;
        Headers = headers;
    }

    internal ApiException(int status, string message, HttpResponseHeaders? headers, Exception? innerException)
        : base(message, innerException)
    {
        Status = status;
        Headers = headers;
    }

    /// <summary>HTTP status code.</summary>
    public int Status { get; }

    /// <summary>Machine-readable error code, e.g. <c>podcast_not_found</c>. New codes may be added.</summary>
    public string? Code { get; }

    /// <summary>On 400 errors: the parameter or body field at fault.</summary>
    public string? Param { get; }

    /// <summary>On <c>ambiguous_identifier</c>: the matching podcasts.</summary>
    public IReadOnlyList<PodcastCandidate>? Candidates { get; }

    public HttpResponseHeaders? Headers { get; }
}

/// <summary>HTTP 400.</summary>
public class BadRequestException(int status, string message, string? code, string? param, IReadOnlyList<PodcastCandidate>? candidates, HttpResponseHeaders? headers)
    : ApiException(status, message, code, param, candidates, headers);

/// <summary>HTTP 401.</summary>
public class AuthenticationException(int status, string message, string? code, string? param, IReadOnlyList<PodcastCandidate>? candidates, HttpResponseHeaders? headers)
    : ApiException(status, message, code, param, candidates, headers);

/// <summary>HTTP 403.</summary>
public class PermissionDeniedException(int status, string message, string? code, string? param, IReadOnlyList<PodcastCandidate>? candidates, HttpResponseHeaders? headers)
    : ApiException(status, message, code, param, candidates, headers);

/// <summary>HTTP 404.</summary>
public class NotFoundException(int status, string message, string? code, string? param, IReadOnlyList<PodcastCandidate>? candidates, HttpResponseHeaders? headers)
    : ApiException(status, message, code, param, candidates, headers);

/// <summary>HTTP 409.</summary>
public class ConflictException(int status, string message, string? code, string? param, IReadOnlyList<PodcastCandidate>? candidates, HttpResponseHeaders? headers)
    : ApiException(status, message, code, param, candidates, headers);

/// <summary>HTTP 429.</summary>
public class RateLimitException(int status, string message, string? code, string? param, IReadOnlyList<PodcastCandidate>? candidates, HttpResponseHeaders? headers)
    : ApiException(status, message, code, param, candidates, headers);

/// <summary>HTTP 5xx.</summary>
public class InternalServerException(int status, string message, string? code, string? param, IReadOnlyList<PodcastCandidate>? candidates, HttpResponseHeaders? headers)
    : ApiException(status, message, code, param, candidates, headers);

/// <summary>The request never got an HTTP response.</summary>
public class ApiConnectionException : PodcastDataApiException
{
    public ApiConnectionException(Exception? innerException = null, string message = "Could not connect to the PodcastDataAPI.")
        : base(message, innerException) { }
}

/// <summary>The request timed out.</summary>
public class ApiTimeoutException : ApiConnectionException
{
    public ApiTimeoutException() : base(null, "The request timed out.") { }
}
