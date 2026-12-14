using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CambrixApi.PodcastData.Models;

public sealed class PodcastBatchItem
{
    /// <summary>The identifier as sent.</summary>
    [JsonPropertyName("requested")]
    public string Requested { get; set; } = null!;

    /// <summary>
    /// found: `podcast` is set (the canonical podcast if the id was merged). ambiguous: several
    /// podcasts share the GUID; `candidates` lists them. One of "found", "not_found", "ambiguous".
    /// </summary>
    [JsonPropertyName("status")]
    public string Status { get; set; } = null!;

    [JsonPropertyName("podcast")]
    public Podcast? Podcast { get; set; }

    /// <summary>Podcasts sharing an ambiguous GUID (at most 20); empty otherwise.</summary>
    [JsonPropertyName("candidates")]
    public IReadOnlyList<PodcastCandidate> Candidates { get; set; } = Array.Empty<PodcastCandidate>();

    public override string ToString() => PodcastDataApiJson.Serialize(this, GetType());
}
