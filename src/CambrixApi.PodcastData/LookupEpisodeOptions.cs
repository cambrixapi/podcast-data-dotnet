using System.Collections.Generic;

namespace CambrixApi.PodcastData;

/// <summary>Parameters for <c>GET /v1/episodes/lookup</c>.</summary>
public sealed class LookupEpisodeOptions
{
    /// <summary>The episode's RSS &lt;guid&gt;.</summary>
    public required string Guid { get; set; }

    /// <summary>Our podcast id (`pod_…`).</summary>
    public string? PodcastId { get; set; }

    /// <summary>Our feed id (`feed_…`).</summary>
    public string? FeedId { get; set; }

    /// <summary>
    /// An http(s) RSS feed URL. Matched exactly, then against the feed's redirect target, then
    /// http/https, www and trailing-slash variants, then ignoring letter case when that leaves one
    /// podcast.
    /// </summary>
    public string? FeedUrl { get; set; }

    internal Dictionary<string, object?> Query() => new()
    {
        ["guid"] = Guid,
        ["podcast_id"] = PodcastId,
        ["feed_id"] = FeedId,
        ["feed_url"] = FeedUrl,
    };
}
