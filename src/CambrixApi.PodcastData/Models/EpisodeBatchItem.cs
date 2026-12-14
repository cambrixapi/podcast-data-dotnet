using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CambrixApi.PodcastData.Models;

public sealed class EpisodeBatchItem
{
    /// <summary>The id as sent.</summary>
    [JsonPropertyName("requested")]
    public string Requested { get; set; } = null!;

    /// <summary>
    /// found: `episode` is set (the canonical episode if the id was merged). One of "found",
    /// "not_found".
    /// </summary>
    [JsonPropertyName("status")]
    public string Status { get; set; } = null!;

    [JsonPropertyName("episode")]
    public Episode? Episode { get; set; }

    public override string ToString() => PodcastDataApiJson.Serialize(this, GetType());
}
