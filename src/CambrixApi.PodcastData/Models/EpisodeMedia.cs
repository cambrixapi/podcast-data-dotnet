using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CambrixApi.PodcastData.Models;

public sealed class EpisodeMedia
{
    [JsonPropertyName("url")]
    public string Url { get; set; } = null!;

    [JsonPropertyName("type")]
    public string? Type { get; set; }

    [JsonPropertyName("length_bytes")]
    public long? LengthBytes { get; set; }

    public override string ToString() => PodcastDataApiJson.Serialize(this, GetType());
}
