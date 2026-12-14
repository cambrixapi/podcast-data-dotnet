using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CambrixApi.PodcastData.Models;

public sealed class TranscriptSegment
{
    [JsonPropertyName("start_seconds")]
    public double? StartSeconds { get; set; }

    [JsonPropertyName("end_seconds")]
    public double? EndSeconds { get; set; }

    [JsonPropertyName("speaker")]
    public string? Speaker { get; set; }

    [JsonPropertyName("text")]
    public string Text { get; set; } = null!;

    public override string ToString() => PodcastDataApiJson.Serialize(this, GetType());
}
