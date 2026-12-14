using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CambrixApi.PodcastData.Models;

public sealed class EpisodeSearchResult : SearchResult
{
    [JsonPropertyName("podcast_id")]
    public string PodcastId { get; set; } = null!;

    [JsonPropertyName("podcast")]
    public PodcastSummary Podcast { get; set; } = null!;

    /// <summary>
    /// The publisher's RSS GUID for the episode. When the feed gives the episode none, its audio URL,
    /// as Apple Podcasts uses.
    /// </summary>
    [JsonPropertyName("guid")]
    public string Guid { get; set; } = null!;

    [JsonPropertyName("published_at")]
    public string? PublishedAt { get; set; }

    [JsonPropertyName("duration_seconds")]
    public long? DurationSeconds { get; set; }

    [JsonPropertyName("season_number")]
    public long? SeasonNumber { get; set; }

    [JsonPropertyName("episode_number")]
    public long? EpisodeNumber { get; set; }

    /// <summary>Episode artwork; null when the episode has none of its own.</summary>
    [JsonPropertyName("artwork_url")]
    public string? ArtworkUrl { get; set; }

    [JsonPropertyName("media")]
    public EpisodeMedia? Media { get; set; }

    [JsonPropertyName("highlight")]
    public EpisodeSearchResultHighlight Highlight { get; set; } = null!;

    public override string ToString() => PodcastDataApiJson.Serialize(this, GetType());
}
