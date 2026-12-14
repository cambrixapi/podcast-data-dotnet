using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CambrixApi.PodcastData.Models;

public sealed class SearchResponse
{
    /// <summary>One type per response, chosen by `type`; each item says which with `object`.</summary>
    [JsonPropertyName("data")]
    public IReadOnlyList<SearchResult> Data { get; set; } = Array.Empty<SearchResult>();

    [JsonPropertyName("meta")]
    public SearchMeta Meta { get; set; } = null!;

    public override string ToString() => PodcastDataApiJson.Serialize(this, GetType());
}
