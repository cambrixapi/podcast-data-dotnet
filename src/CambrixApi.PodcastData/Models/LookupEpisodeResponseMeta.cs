using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CambrixApi.PodcastData.Models;

public sealed class LookupEpisodeResponseMeta
{
    /// <summary>Always "guid".</summary>
    [JsonPropertyName("matched_by")]
    public string MatchedBy { get; set; } = null!;

    /// <summary>
    /// One of "feed_url", "final_url", "normalized_feed_url", "podcast_guid", "itunes_id", "feed_id",
    /// "podcast_id".
    /// </summary>
    [JsonPropertyName("podcast_matched_by")]
    public string PodcastMatchedBy { get; set; } = null!;

    public override string ToString() => PodcastDataApiJson.Serialize(this, GetType());
}
