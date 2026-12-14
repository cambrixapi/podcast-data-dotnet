using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CambrixApi.PodcastData.Models;

public sealed class Episode
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = null!;

    /// <summary>Always "episode".</summary>
    [JsonPropertyName("object")]
    public string Object { get; set; } = null!;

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

    [JsonPropertyName("title")]
    public string? Title { get; set; }

    [JsonPropertyName("subtitle")]
    public string? Subtitle { get; set; }

    /// <summary>Full description as plain text; publisher HTML is removed.</summary>
    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("published_at")]
    public string? PublishedAt { get; set; }

    [JsonPropertyName("duration_seconds")]
    public long? DurationSeconds { get; set; }

    [JsonPropertyName("explicit")]
    public bool? Explicit { get; set; }

    /// <summary>
    /// itunes:episodeType; `full` when the feed omits it, null for values outside the spec. One of
    /// "full", "trailer", "bonus".
    /// </summary>
    [JsonPropertyName("type")]
    public string? Type { get; set; }

    [JsonPropertyName("season_number")]
    public long? SeasonNumber { get; set; }

    [JsonPropertyName("episode_number")]
    public long? EpisodeNumber { get; set; }

    [JsonPropertyName("website_url")]
    public string? WebsiteUrl { get; set; }

    /// <summary>Episode artwork; null when the episode has none of its own.</summary>
    [JsonPropertyName("artwork_url")]
    public string? ArtworkUrl { get; set; }

    [JsonPropertyName("media")]
    public EpisodeMedia? Media { get; set; }

    /// <summary>The feed whose values this episode currently reflects.</summary>
    [JsonPropertyName("feed_id")]
    public string FeedId { get; set; } = null!;

    [JsonPropertyName("author_name")]
    public string? AuthorName { get; set; }

    /// <summary>People the publisher declares on this episode with &lt;podcast:person&gt; tags.</summary>
    [JsonPropertyName("people")]
    public IReadOnlyList<PodcastPerson> People { get; set; } = Array.Empty<PodcastPerson>();

    [JsonPropertyName("funding")]
    public IReadOnlyList<PodcastFundingItem> Funding { get; set; } = Array.Empty<PodcastFundingItem>();

    [JsonPropertyName("alternate_media")]
    public IReadOnlyList<EpisodeAlternateMediaItem> AlternateMedia { get; set; } = Array.Empty<EpisodeAlternateMediaItem>();

    /// <summary>The publisher's chapters file (Podcasting 2.0 JSON chapters).</summary>
    [JsonPropertyName("chapters")]
    public EpisodeChapters? Chapters { get; set; }

    /// <summary>Publisher transcripts. Metadata only; the text is served by the transcript endpoint.</summary>
    [JsonPropertyName("transcripts")]
    public IReadOnlyList<TranscriptSummary> Transcripts { get; set; } = Array.Empty<TranscriptSummary>();

    public override string ToString() => PodcastDataApiJson.Serialize(this, GetType());
}
