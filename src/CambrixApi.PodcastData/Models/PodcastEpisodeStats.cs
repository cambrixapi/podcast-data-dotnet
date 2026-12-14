using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CambrixApi.PodcastData.Models;

/// <summary>
/// Counted the same way as the episode list. Podcast responses are cached for up to 5 minutes, so
/// right after an episode becomes visible the list can be ahead.
/// </summary>
public sealed class PodcastEpisodeStats
{
    /// <summary>
    /// Every undated episode plus every dated one up to an hour ahead, as the episode list returns
    /// them.
    /// </summary>
    [JsonPropertyName("total")]
    public long Total { get; set; }

    [JsonPropertyName("first_published_at")]
    public string? FirstPublishedAt { get; set; }

    /// <summary>Newest dated episode, ignoring episodes dated more than an hour ahead.</summary>
    [JsonPropertyName("latest_published_at")]
    public string? LatestPublishedAt { get; set; }

    /// <summary>The episode at latest_published_at.</summary>
    [JsonPropertyName("latest_episode_id")]
    public string? LatestEpisodeId { get; set; }

    public override string ToString() => PodcastDataApiJson.Serialize(this, GetType());
}
