using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CambrixApi.PodcastData.Models;

public sealed class BatchPodcastsResponse
{
    /// <summary>One item per requested identifier, in request order.</summary>
    [JsonPropertyName("data")]
    public IReadOnlyList<PodcastBatchItem> Data { get; set; } = Array.Empty<PodcastBatchItem>();

    [JsonPropertyName("meta")]
    public BatchPodcastsResponseMeta Meta { get; set; } = null!;

    public override string ToString() => PodcastDataApiJson.Serialize(this, GetType());
}
