using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using CambrixApi.PodcastData.Models;

namespace CambrixApi.PodcastData;

internal sealed class HttpCore
{
    internal const string Version = SdkDefaults.Version;
    private static readonly TimeSpan RetryAfterCap = TimeSpan.FromSeconds(SdkDefaults.RetryAfterCapSeconds);
    private static readonly string UserAgent = $"{SdkDefaults.UserAgentPrefix}/{Version} dotnet/{Environment.Version}";
    private static readonly HttpClient SharedHttp = new(new SocketsHttpHandler
    {
        AllowAutoRedirect = false,
        PooledConnectionLifetime = TimeSpan.FromMinutes(5),
    })
    {
        Timeout = System.Threading.Timeout.InfiniteTimeSpan,
    };

    private readonly string apiKey;
    private readonly Uri baseUrl;
    private readonly TimeSpan timeout;
    private readonly int maxRetries;
    private readonly HttpClient http;

    internal HttpCore(PodcastDataApiClientOptions options)
    {
        var key = options.ApiKey ?? Environment.GetEnvironmentVariable(SdkDefaults.ApiKeyEnv);
        if (string.IsNullOrEmpty(key)) throw new ArgumentException($"Missing API key: set ApiKey or {SdkDefaults.ApiKeyEnv}.", nameof(options));
        if (!key.All(c => c >= '\x21' && c <= '\x7e')) throw new ArgumentException("The API key has spaces, line breaks or other characters an HTTP header cannot carry.", nameof(options));
        if (options.Timeout <= TimeSpan.Zero && options.Timeout != System.Threading.Timeout.InfiniteTimeSpan)
        {
            throw new ArgumentOutOfRangeException(nameof(options), "Timeout must be positive.");
        }
        if (options.MaxRetries < 0) throw new ArgumentOutOfRangeException(nameof(options), "MaxRetries must be 0 or more.");
        apiKey = key;
        baseUrl = new Uri((options.BaseUrl ?? SdkDefaults.BaseUrl).TrimEnd('/'));
        timeout = options.Timeout;
        maxRetries = options.MaxRetries;
        if (options.HttpHandler is { } handler)
        {
            if (FollowsRedirects(handler))
            {
                throw new ArgumentException("HttpHandler must not follow redirects: set AllowAutoRedirect = false. The library follows merge redirects itself, only to the API's own host.", nameof(options));
            }
            http = new HttpClient(handler, disposeHandler: false) { Timeout = System.Threading.Timeout.InfiniteTimeSpan };
        }
        else
        {
            http = SharedHttp;
        }
    }

    private static bool FollowsRedirects(HttpMessageHandler? handler)
    {
        while (handler != null)
        {
            switch (handler)
            {
                case HttpClientHandler client:
                    return client.AllowAutoRedirect;
                case SocketsHttpHandler sockets:
                    return sockets.AllowAutoRedirect;
                case DelegatingHandler delegating:
                    handler = delegating.InnerHandler;
                    break;
                default:
                    return false;
            }
        }
        return false;
    }

    internal async Task<T> DataAsync<T>(HttpMethod method, string path, Dictionary<string, object?>? query, Dictionary<string, object?>? body, CancellationToken cancellationToken)
    {
        var response = await RequestAsync<DataResponse<T>>(method, path, query, body, cancellationToken).ConfigureAwait(false);
        return response.Data;
    }

    internal async Task<T> RequestAsync<T>(HttpMethod method, string path, Dictionary<string, object?>? query, Dictionary<string, object?>? body, CancellationToken cancellationToken)
    {
        var uri = new Uri(baseUrl.GetLeftPart(UriPartial.Authority) + baseUrl.AbsolutePath.TrimEnd('/') + path + QueryString(query));
        var json = body == null
            ? null
            : JsonSerializer.Serialize(body.Where(entry => entry.Value != null).ToDictionary(entry => entry.Key, entry => entry.Value), PodcastDataApiJson.Options);
        var redirected = false;
        for (var attempt = 0; ; attempt++)
        {
            HttpResponseMessage response;
            string text;
            try
            {
                (response, text) = await SendAsync(uri, method, json, cancellationToken).ConfigureAwait(false);
            }
            catch (ApiConnectionException) when (attempt < maxRetries)
            {
                await Task.Delay(Backoff(attempt), cancellationToken).ConfigureAwait(false);
                continue;
            }
            using (response)
            {
                var status = (int)response.StatusCode;
                if (status == 308 && !redirected && response.Headers.Location is { } location
                    && Uri.TryCreate(baseUrl, location, out var target) && SameOrigin(target, baseUrl))
                {
                    uri = target;
                    redirected = true;
                    attempt--;
                    continue;
                }
                if (status >= 200 && status < 300)
                {
                    T? value = default;
                    JsonException? unreadable = null;
                    if (!string.IsNullOrWhiteSpace(text))
                    {
                        try
                        {
                            value = JsonSerializer.Deserialize<T>(text, PodcastDataApiJson.Options);
                        }
                        catch (JsonException error)
                        {
                            unreadable = error;
                        }
                    }
                    return value ?? throw new ApiException(status, "Could not read the API response.", response.Headers, unreadable);
                }
                var failure = ErrorFrom(status, text, response.Headers);
                if (ShouldRetry(failure) && attempt < maxRetries)
                {
                    var wait = RetryAfter(response.Headers);
                    if (wait > RetryAfterCap) throw failure;
                    await Task.Delay(wait ?? Backoff(attempt), cancellationToken).ConfigureAwait(false);
                    continue;
                }
                throw failure;
            }
        }
    }

    private async Task<(HttpResponseMessage, string)> SendAsync(Uri uri, HttpMethod method, string? json, CancellationToken cancellationToken)
    {
        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        deadline.CancelAfter(timeout);
        using var request = new HttpRequestMessage(method, uri);
        request.Headers.TryAddWithoutValidation("X-API-KEY", apiKey);
        request.Headers.TryAddWithoutValidation("Accept", "application/json");
        request.Headers.TryAddWithoutValidation("User-Agent", UserAgent);
        if (json != null) request.Content = new StringContent(json, Encoding.UTF8, "application/json");
        HttpResponseMessage? response = null;
        try
        {
            response = await http.SendAsync(request, HttpCompletionOption.ResponseContentRead, deadline.Token).ConfigureAwait(false);
            var text = await response.Content.ReadAsStringAsync(deadline.Token).ConfigureAwait(false);
            return (response, text);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            response?.Dispose();
            throw new ApiTimeoutException();
        }
        catch (HttpRequestException error)
        {
            response?.Dispose();
            throw new ApiConnectionException(error);
        }
    }

    private static string QueryString(Dictionary<string, object?>? query)
    {
        if (query == null) return "";
        var parts = new List<string>();
        foreach (var (name, value) in query)
        {
            if (value == null || value is ICollection { Count: 0 }) continue;
            parts.Add($"{Uri.EscapeDataString(name)}={Uri.EscapeDataString(Format(value))}");
        }
        return parts.Count == 0 ? "" : "?" + string.Join("&", parts);
    }

    private static string Format(object value) => value switch
    {
        string text => text,
        bool flag => flag ? "true" : "false",
        IFormattable number => number.ToString(null, CultureInfo.InvariantCulture),
        IEnumerable items => string.Join(",", items.Cast<object>().Select(Format)),
        _ => value.ToString() ?? "",
    };

    private static bool SameOrigin(Uri a, Uri b) =>
        string.Equals(a.Scheme, b.Scheme, StringComparison.OrdinalIgnoreCase)
        && string.Equals(a.Host, b.Host, StringComparison.OrdinalIgnoreCase)
        && a.Port == b.Port;

    private static bool ShouldRetry(ApiException error)
    {
        if (error.Status == 429) return error.Code != "quota_exceeded";
        return error.Status == 408 || error.Status >= 500;
    }

    private static TimeSpan Backoff(int attempt) =>
        TimeSpan.FromMilliseconds(Math.Min(500 * Math.Pow(2, attempt), 8_000) * (1 - Random.Shared.NextDouble() * 0.25));

    private static TimeSpan? RetryAfter(HttpResponseHeaders headers)
    {
        var value = headers.RetryAfter;
        if (value?.Delta is { } delta) return delta > TimeSpan.Zero ? delta : TimeSpan.Zero;
        if (value?.Date is { } date)
        {
            var wait = date - DateTimeOffset.UtcNow;
            return wait > TimeSpan.Zero ? wait : TimeSpan.Zero;
        }
        return null;
    }

    private static ApiException ErrorFrom(int status, string text, HttpResponseHeaders headers)
    {
        ErrorBody? body = null;
        try
        {
            body = JsonSerializer.Deserialize<ErrorBody>(text, PodcastDataApiJson.Options);
        }
        catch (JsonException)
        {
        }
        var detail = body?.Error;
        var message = detail?.Message ?? $"HTTP {status}";
        var code = detail?.Code;
        var param = detail?.Param;
        var candidates = detail?.Candidates;
        return status switch
        {
            400 => new BadRequestException(status, message, code, param, candidates, headers),
            401 => new AuthenticationException(status, message, code, param, candidates, headers),
            403 => new PermissionDeniedException(status, message, code, param, candidates, headers),
            404 => new NotFoundException(status, message, code, param, candidates, headers),
            409 => new ConflictException(status, message, code, param, candidates, headers),
            429 => new RateLimitException(status, message, code, param, candidates, headers),
            >= 500 => new InternalServerException(status, message, code, param, candidates, headers),
            _ => new ApiException(status, message, code, param, candidates, headers),
        };
    }

    private sealed class DataResponse<T>
    {
        [JsonPropertyName("data")]
        public T Data { get; set; } = default!;
    }

    private sealed class ErrorBody
    {
        [JsonPropertyName("error")]
        public ErrorDetail? Error { get; set; }
    }

    private sealed class ErrorDetail
    {
        [JsonPropertyName("code")]
        public string? Code { get; set; }

        [JsonPropertyName("message")]
        public string? Message { get; set; }

        [JsonPropertyName("param")]
        public string? Param { get; set; }

        [JsonPropertyName("candidates")]
        public IReadOnlyList<PodcastCandidate>? Candidates { get; set; }
    }
}
