using System.Collections.Generic;

namespace CambrixApi.PodcastData;

/// <summary>Parameters for <c>GET /v1/podcasts/{podcast_id}/episodes</c>.</summary>
public sealed class ListPodcastEpisodesOptions
{
    /// <summary>Episodes per page, 1–100. Default 20.</summary>
    public long? Limit { get; set; }

    /// <summary>
    /// Default `newest`. Episodes without a publication date come last when sorting newest first and
    /// first when sorting oldest first. One of "newest", "oldest".
    /// </summary>
    public string? Sort { get; set; }

    /// <summary>
    /// `meta.next_cursor` from the previous page. Only valid with the same podcast, sort and date
    /// filters.
    /// </summary>
    public string? Cursor { get; set; }

    /// <summary>
    /// Only episodes published at or after this RFC 3339 time. Undated episodes are excluded when any
    /// date filter is set.
    /// </summary>
    public string? PublishedAfter { get; set; }

    /// <summary>Only episodes published before this RFC 3339 time.</summary>
    public string? PublishedBefore { get; set; }

    internal Dictionary<string, object?> Query() => new()
    {
        ["limit"] = Limit,
        ["sort"] = Sort,
        ["cursor"] = Cursor,
        ["published_after"] = PublishedAfter,
        ["published_before"] = PublishedBefore,
    };
}
