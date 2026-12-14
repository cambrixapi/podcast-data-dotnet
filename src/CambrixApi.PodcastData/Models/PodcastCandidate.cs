using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CambrixApi.PodcastData.Models;

/// <summary>One of several podcasts sharing a GUID, with enough to choose between them.</summary>
public sealed class PodcastCandidate
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = null!;

    [JsonPropertyName("title")]
    public string? Title { get; set; }

    /// <summary>The podcast's primary feed URL.</summary>
    [JsonPropertyName("feed_url")]
    public string? FeedUrl { get; set; }

    [JsonPropertyName("episode_count")]
    public long EpisodeCount { get; set; }

    [JsonPropertyName("latest_published_at")]
    public string? LatestPublishedAt { get; set; }

    public override string ToString() => PodcastDataApiJson.Serialize(this, GetType());
}
