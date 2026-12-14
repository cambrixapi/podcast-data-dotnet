using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CambrixApi.PodcastData.Models;

public sealed class Transcript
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

    /// <summary>Always "transcript".</summary>
    [JsonPropertyName("object")]
    public string Object { get; set; } = null!;

    [JsonPropertyName("episode_id")]
    public string EpisodeId { get; set; } = null!;

    /// <summary>Always "publisher".</summary>
    [JsonPropertyName("source")]
    public string Source { get; set; } = null!;

    /// <summary>Parsed text. Returned only with `include=segments`, when status is available; null otherwise.</summary>
    [JsonPropertyName("segments")]
    public IReadOnlyList<TranscriptSegment>? Segments { get; set; }

    public override string ToString() => PodcastDataApiJson.Serialize(this, GetType());
}
