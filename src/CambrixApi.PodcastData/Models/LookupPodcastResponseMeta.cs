using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CambrixApi.PodcastData.Models;

public sealed class LookupPodcastResponseMeta
{
    /// <summary>
    /// One of "feed_url", "final_url", "normalized_feed_url", "podcast_guid", "itunes_id", "feed_id",
    /// "podcast_id".
    /// </summary>
    [JsonPropertyName("matched_by")]
    public string MatchedBy { get; set; } = null!;

    /// <summary>The feed that matched; null for podcast_guid matches on the podcast itself.</summary>
    [JsonPropertyName("matched_feed_id")]
    public string? MatchedFeedId { get; set; }

    public override string ToString() => PodcastDataApiJson.Serialize(this, GetType());
}
