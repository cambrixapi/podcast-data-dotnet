using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CambrixApi.PodcastData.Models;

public sealed class BatchPodcastsResponseMeta
{
    [JsonPropertyName("found")]
    public long Found { get; set; }

    [JsonPropertyName("not_found")]
    public long NotFound { get; set; }

    [JsonPropertyName("ambiguous")]
    public long Ambiguous { get; set; }

    public override string ToString() => PodcastDataApiJson.Serialize(this, GetType());
}
