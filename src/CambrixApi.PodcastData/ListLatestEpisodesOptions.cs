using System.Collections.Generic;

namespace CambrixApi.PodcastData;

/// <summary>Parameters for <c>GET /v1/episodes</c>.</summary>
public sealed class ListLatestEpisodesOptions
{
    /// <summary>
    /// Only these podcasts, up to 100 comma-separated pod_ ids. With podcast_id there is no age limit;
    /// without it, episodes from the last 30 days.
    /// </summary>
    public IEnumerable<string>? PodcastId { get; set; }

    /// <summary>Episodes per page, 1–100. Default 20.</summary>
    public long? Limit { get; set; }

    /// <summary>
    /// `meta.next_cursor` from the previous page; only valid with the same filters. Episodes published
    /// while you page do not shift pages.
    /// </summary>
    public string? Cursor { get; set; }

    /// <summary>Comma list of language codes, e.g. en,es.</summary>
    public IEnumerable<string>? Language { get; set; }

    /// <summary>true: only explicit; false: only not explicit.</summary>
    public bool? Explicit { get; set; }

    /// <summary>Comma list of category slugs from /v1/categories; a parent includes its children.</summary>
    public IEnumerable<string>? Category { get; set; }

    /// <summary>At or after this time. Without podcast_id, no earlier than 30 days ago.</summary>
    public string? PublishedAfter { get; set; }

    /// <summary>Exclusive.</summary>
    public string? PublishedBefore { get; set; }

    /// <summary>Seconds.</summary>
    public long? DurationMin { get; set; }

    /// <summary>Seconds.</summary>
    public long? DurationMax { get; set; }

    /// <summary>Only episodes of this itunes:episodeType. One of "full", "trailer", "bonus".</summary>
    public string? EpisodeType { get; set; }

    /// <summary>Only episodes with a publisher transcript.</summary>
    public bool? HasTranscript { get; set; }

    internal Dictionary<string, object?> Query() => new()
    {
        ["podcast_id"] = PodcastId,
        ["limit"] = Limit,
        ["cursor"] = Cursor,
        ["language"] = Language,
        ["explicit"] = Explicit,
        ["category"] = Category,
        ["published_after"] = PublishedAfter,
        ["published_before"] = PublishedBefore,
        ["duration_min"] = DurationMin,
        ["duration_max"] = DurationMax,
        ["episode_type"] = EpisodeType,
        ["has_transcript"] = HasTranscript,
    };
}
