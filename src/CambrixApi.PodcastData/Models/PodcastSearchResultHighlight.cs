using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CambrixApi.PodcastData.Models;

public sealed class PodcastSearchResultHighlight
{
    /// <summary>
    /// HTML-escaped text with matched words wrapped in &lt;em&gt;; safe to insert as HTML. Null when
    /// this field did not match.
    /// </summary>
    [JsonPropertyName("title")]
    public string? Title { get; set; }

    /// <summary>
    /// HTML-escaped text with matched words wrapped in &lt;em&gt;; safe to insert as HTML. Null when
    /// this field did not match.
    /// </summary>
    [JsonPropertyName("author")]
    public string? Author { get; set; }

    public override string ToString() => PodcastDataApiJson.Serialize(this, GetType());
}
