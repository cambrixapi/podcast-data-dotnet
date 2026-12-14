using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CambrixApi.PodcastData.Models;

public sealed class PageMeta : ICursorMeta
{
    [JsonPropertyName("has_more")]
    public bool HasMore { get; set; }

    /// <summary>Pass as `cursor` to fetch the next page; null on the last page.</summary>
    [JsonPropertyName("next_cursor")]
    public string? NextCursor { get; set; }

    public override string ToString() => PodcastDataApiJson.Serialize(this, GetType());
}
