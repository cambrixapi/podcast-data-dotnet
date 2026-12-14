using System.Collections.Generic;

namespace CambrixApi.PodcastData;

/// <summary>Parameters for <c>GET /v1/podcasts/lookup</c>.</summary>
public sealed class LookupPodcastOptions
{
    /// <summary>
    /// An http(s) RSS feed URL. Matched exactly, then against the feed's redirect target, then
    /// http/https, www and trailing-slash variants, then ignoring letter case when that leaves one
    /// podcast.
    /// </summary>
    public string? FeedUrl { get; set; }

    /// <summary>The Podcasting 2.0 &lt;podcast:guid&gt;.</summary>
    public string? PodcastGuid { get; set; }

    /// <summary>An Apple Podcasts id, the number in an Apple Podcasts link (…/id152249110).</summary>
    public long? ItunesId { get; set; }

    /// <summary>One of our feed ids (`feed_…`), from podcast.feeds.</summary>
    public string? FeedId { get; set; }

    internal Dictionary<string, object?> Query() => new()
    {
        ["feed_url"] = FeedUrl,
        ["podcast_guid"] = PodcastGuid,
        ["itunes_id"] = ItunesId,
        ["feed_id"] = FeedId,
    };
}
