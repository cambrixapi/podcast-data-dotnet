using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CambrixApi.PodcastData.Models;

public sealed class EpisodeSearchResultHighlight
{
    /// <summary>
    /// HTML-escaped text with matched words wrapped in &lt;em&gt;; safe to insert as HTML. Null when
    /// this field did not match.
    /// </summary>
    [JsonPropertyName("title")]
    public string? Title { get; set; }

    /// <summary>
    /// An excerpt of about 240 characters around the first match, HTML-escaped with &lt;em&gt; marks;
    /// falls back to the start of the description.
    /// </summary>
    [JsonPropertyName("description")]
    public string? Description { get; set; }

    public override string ToString() => PodcastDataApiJson.Serialize(this, GetType());
}
