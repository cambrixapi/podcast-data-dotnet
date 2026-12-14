using System.Collections.Generic;

namespace CambrixApi.PodcastData;

/// <summary>Parameters for <c>GET /v1/search</c>.</summary>
public sealed class SearchOptions
{
    /// <summary>
    /// Search text. Every word must match; if nothing does, about 60% of the words must (meta.matched
    /// says which). Quote "a phrase" to require it.
    /// </summary>
    public required string Q { get; set; }

    /// <summary>
    /// Default episode. One type per call. To find episodes with a person, search episodes for their
    /// name, e.g. q="jane doe". One of "episode", "podcast".
    /// </summary>
    public string? Type { get; set; }

    /// <summary>
    /// Comma list of fields to search. Episodes: title, description, people. Podcasts: title, author,
    /// people. Default: all. Applies to type=episode,podcast; any other type returns 400
    /// unsupported_parameter.
    /// </summary>
    public IEnumerable<string>? OnlyIn { get; set; }

    /// <summary>
    /// Default relevance. Applies to type=episode,podcast; any other type returns 400
    /// unsupported_parameter. One of "relevance", "newest".
    /// </summary>
    public string? Sort { get; set; }

    /// <summary>Results per page, 1–100. Default 20. Results end at 1,000 deep.</summary>
    public long? Limit { get; set; }

    /// <summary>`meta.next_cursor` from the previous page; only valid for the same search.</summary>
    public string? Cursor { get; set; }

    /// <summary>
    /// Comma list of language codes, e.g. en,es. Applies to type=episode,podcast; any other type
    /// returns 400 unsupported_parameter.
    /// </summary>
    public IEnumerable<string>? Language { get; set; }

    /// <summary>
    /// true: only explicit; false: only not explicit. Applies to type=episode,podcast; any other type
    /// returns 400 unsupported_parameter.
    /// </summary>
    public bool? Explicit { get; set; }

    /// <summary>
    /// Comma list of category slugs from /v1/categories. Applies to type=episode,podcast; any other
    /// type returns 400 unsupported_parameter.
    /// </summary>
    public IEnumerable<string>? Category { get; set; }

    /// <summary>
    /// Episodes: published at or after. Podcasts: latest episode at or after. Applies to
    /// type=episode,podcast; any other type returns 400 unsupported_parameter.
    /// </summary>
    public string? PublishedAfter { get; set; }

    /// <summary>Exclusive. Applies to type=episode,podcast; any other type returns 400 unsupported_parameter.</summary>
    public string? PublishedBefore { get; set; }

    /// <summary>Seconds. Applies to type=episode; any other type returns 400 unsupported_parameter.</summary>
    public long? DurationMin { get; set; }

    /// <summary>Seconds. Applies to type=episode; any other type returns 400 unsupported_parameter.</summary>
    public long? DurationMax { get; set; }

    /// <summary>
    /// Only episodes of this itunes:episodeType. Applies to type=episode; any other type returns 400
    /// unsupported_parameter. One of "full", "trailer", "bonus".
    /// </summary>
    public string? EpisodeType { get; set; }

    /// <summary>
    /// Only episodes with a publisher transcript. Applies to type=episode; any other type returns 400
    /// unsupported_parameter.
    /// </summary>
    public bool? HasTranscript { get; set; }

    /// <summary>
    /// Only these podcasts, up to 5 pod_ ids. Applies to type=episode; any other type returns 400
    /// unsupported_parameter.
    /// </summary>
    public IEnumerable<string>? PodcastId { get; set; }

    /// <summary>
    /// Not these podcasts, up to 5 pod_ ids. Applies to type=episode; any other type returns 400
    /// unsupported_parameter.
    /// </summary>
    public IEnumerable<string>? ExcludePodcastId { get; set; }

    /// <summary>
    /// At most one episode per podcast. Applies to type=episode; any other type returns 400
    /// unsupported_parameter.
    /// </summary>
    public bool? UniquePodcasts { get; set; }

    /// <summary>
    /// Podcasts with at least this many episodes. Applies to type=podcast; any other type returns 400
    /// unsupported_parameter.
    /// </summary>
    public long? EpisodeCountMin { get; set; }

    /// <summary>
    /// Podcasts with at most this many episodes. Applies to type=podcast; any other type returns 400
    /// unsupported_parameter.
    /// </summary>
    public long? EpisodeCountMax { get; set; }

    /// <summary>
    /// Only podcasts whose feed currently works. Applies to type=podcast; any other type returns 400
    /// unsupported_parameter.
    /// </summary>
    public bool? Active { get; set; }

    internal Dictionary<string, object?> Query() => new()
    {
        ["q"] = Q,
        ["type"] = Type,
        ["only_in"] = OnlyIn,
        ["sort"] = Sort,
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
        ["podcast_id"] = PodcastId,
        ["exclude_podcast_id"] = ExcludePodcastId,
        ["unique_podcasts"] = UniquePodcasts,
        ["episode_count_min"] = EpisodeCountMin,
        ["episode_count_max"] = EpisodeCountMax,
        ["active"] = Active,
    };
}
