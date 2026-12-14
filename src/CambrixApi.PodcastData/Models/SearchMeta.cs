using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CambrixApi.PodcastData.Models;

public sealed class SearchMeta : ICursorMeta
{
    /// <summary>
    /// all_words: every word matched. most_words: nothing matched every word, so about 60% of them had
    /// to match. corrected: podcast names after spelling correction. One of "all_words", "most_words",
    /// "corrected".
    /// </summary>
    [JsonPropertyName("matched")]
    public string Matched { get; set; } = null!;

    /// <summary>Matching results, capped at 1,000 (the maximum depth).</summary>
    [JsonPropertyName("total_estimate")]
    public long TotalEstimate { get; set; }

    [JsonPropertyName("has_more")]
    public bool HasMore { get; set; }

    [JsonPropertyName("next_cursor")]
    public string? NextCursor { get; set; }

    public override string ToString() => PodcastDataApiJson.Serialize(this, GetType());
}
