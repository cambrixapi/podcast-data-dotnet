using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CambrixApi.PodcastData.Models;

public sealed class BatchEpisodesResponse
{
    /// <summary>One item per requested id, in request order.</summary>
    [JsonPropertyName("data")]
    public IReadOnlyList<EpisodeBatchItem> Data { get; set; } = Array.Empty<EpisodeBatchItem>();

    [JsonPropertyName("meta")]
    public BatchEpisodesResponseMeta Meta { get; set; } = null!;

    public override string ToString() => PodcastDataApiJson.Serialize(this, GetType());
}
