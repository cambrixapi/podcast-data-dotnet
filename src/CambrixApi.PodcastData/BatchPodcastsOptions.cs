using System.Collections.Generic;

namespace CambrixApi.PodcastData;

/// <summary>Parameters for <c>POST /v1/podcasts/batch</c>.</summary>
public sealed class BatchPodcastsOptions
{
    /// <summary>Our podcast ids (`pod_…`).</summary>
    public IEnumerable<string>? Ids { get; set; }

    /// <summary>RSS feed URLs, matched like /v1/podcasts/lookup.</summary>
    public IEnumerable<string>? FeedUrls { get; set; }

    /// <summary>Podcasting 2.0 &lt;podcast:guid&gt; values, matched like /v1/podcasts/lookup.</summary>
    public IEnumerable<string>? PodcastGuids { get; set; }

    /// <summary>Apple Podcasts ids, matched like /v1/podcasts/lookup.</summary>
    public IEnumerable<long>? ItunesIds { get; set; }

    internal Dictionary<string, object?> Body() => new()
    {
        ["ids"] = Ids,
        ["feed_urls"] = FeedUrls,
        ["podcast_guids"] = PodcastGuids,
        ["itunes_ids"] = ItunesIds,
    };
}
