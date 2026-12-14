using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CambrixApi.PodcastData.Models;

public sealed class Feed
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = null!;

    /// <summary>Always "feed".</summary>
    [JsonPropertyName("object")]
    public string Object { get; set; } = null!;

    [JsonPropertyName("podcast_id")]
    public string PodcastId { get; set; } = null!;

    [JsonPropertyName("url")]
    public string Url { get; set; } = null!;

    [JsonPropertyName("primary")]
    public bool Primary { get; set; }

    /// <summary>One of "active", "failing", "inactive".</summary>
    [JsonPropertyName("status")]
    public string Status { get; set; } = null!;

    [JsonPropertyName("last_checked_at")]
    public string? LastCheckedAt { get; set; }

    [JsonPropertyName("consecutive_failures")]
    public long ConsecutiveFailures { get; set; }

    public override string ToString() => PodcastDataApiJson.Serialize(this, GetType());
}
