using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CambrixApi.PodcastData.Models;

public sealed class TranscriptSummary
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = null!;

    [JsonPropertyName("language")]
    public string Language { get; set; } = null!;

    /// <summary>One of "transcript", "captions".</summary>
    [JsonPropertyName("kind")]
    public string Kind { get; set; } = null!;

    /// <summary>
    /// available: parsed text can be fetched from the transcript endpoint. pending: not fetched or
    /// parsed yet, or being retried. unavailable: unsupported format or blocked. One of "available",
    /// "pending", "unavailable".
    /// </summary>
    [JsonPropertyName("status")]
    public string Status { get; set; } = null!;

    /// <summary>
    /// Every transcript URL the publisher declared for this transcript, across its feeds, without
    /// duplicates and sorted by URL. Declared links are not re-validated and may no longer resolve.
    /// </summary>
    [JsonPropertyName("sources")]
    public IReadOnlyList<TranscriptSummarySourcesItem> Sources { get; set; } = Array.Empty<TranscriptSummarySourcesItem>();

    public override string ToString() => PodcastDataApiJson.Serialize(this, GetType());
}
