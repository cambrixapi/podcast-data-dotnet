using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CambrixApi.PodcastData.Models;

public sealed class LookupEpisodeResponse
{
    [JsonPropertyName("data")]
    public Episode Data { get; set; } = null!;

    [JsonPropertyName("meta")]
    public LookupEpisodeResponseMeta Meta { get; set; } = null!;

    public override string ToString() => PodcastDataApiJson.Serialize(this, GetType());
}
