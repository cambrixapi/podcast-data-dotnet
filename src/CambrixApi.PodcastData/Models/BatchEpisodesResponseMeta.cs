using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CambrixApi.PodcastData.Models;

public sealed class BatchEpisodesResponseMeta
{
    [JsonPropertyName("found")]
    public long Found { get; set; }

    [JsonPropertyName("not_found")]
    public long NotFound { get; set; }

    public override string ToString() => PodcastDataApiJson.Serialize(this, GetType());
}
