using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CambrixApi.PodcastData.Models;

public sealed class LookupPodcastResponse
{
    [JsonPropertyName("data")]
    public Podcast Data { get; set; } = null!;

    [JsonPropertyName("meta")]
    public LookupPodcastResponseMeta Meta { get; set; } = null!;

    public override string ToString() => PodcastDataApiJson.Serialize(this, GetType());
}
