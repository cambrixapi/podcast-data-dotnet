using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CambrixApi.PodcastData.Models;

public sealed class PodcastArtwork
{
    [JsonPropertyName("url")]
    public string Url { get; set; } = null!;

    /// <summary>Always "publisher".</summary>
    [JsonPropertyName("source")]
    public string Source { get; set; } = null!;

    public override string ToString() => PodcastDataApiJson.Serialize(this, GetType());
}
