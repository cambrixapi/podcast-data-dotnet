using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CambrixApi.PodcastData.Models;

public sealed class PodcastFundingItem
{
    [JsonPropertyName("url")]
    public string Url { get; set; } = null!;

    [JsonPropertyName("message")]
    public string? Message { get; set; }

    public override string ToString() => PodcastDataApiJson.Serialize(this, GetType());
}
