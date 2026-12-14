using System;
using System.Net.Http;

namespace CambrixApi.PodcastData;

public sealed class PodcastDataApiClientOptions
{
    /// <summary>Your API key. Defaults to the PODCASTDATA_API_KEY environment variable.</summary>
    public string? ApiKey { get; set; }

    /// <summary>Defaults to https://api.podcastdataapi.com.</summary>
    public string? BaseUrl { get; set; }

    /// <summary>Time allowed for one request attempt, from connecting to reading the whole body. Default 60 seconds. Must be positive.</summary>
    public TimeSpan Timeout { get; set; } = TimeSpan.FromMilliseconds(SdkDefaults.TimeoutMs);

    /// <summary>Retries after a connection error, timeout, 408, 429 (except quota_exceeded) or 5xx. Default 2.</summary>
    public int MaxRetries { get; set; } = SdkDefaults.MaxRetries;

    /// <summary>
    /// Your own handler (a proxy, logging, a test double). It must not follow redirects: an HttpClientHandler or
    /// SocketsHttpHandler with AllowAutoRedirect = true, alone or inside DelegatingHandlers, is rejected, so the API key
    /// is never sent to another host. The library follows merge redirects itself and does not dispose the handler.
    /// </summary>
    public HttpMessageHandler? HttpHandler { get; set; }
}
