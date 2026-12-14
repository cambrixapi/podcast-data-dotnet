using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CambrixApi.PodcastData.Models;

public sealed class TranscriptSummarySourcesItem
{
    [JsonPropertyName("url")]
    public string Url { get; set; } = null!;

    /// <summary>MIME type exactly as the publisher declared it, e.g. text/vtt.</summary>
    [JsonPropertyName("type")]
    public string? Type { get; set; }

    public override string ToString() => PodcastDataApiJson.Serialize(this, GetType());
}
