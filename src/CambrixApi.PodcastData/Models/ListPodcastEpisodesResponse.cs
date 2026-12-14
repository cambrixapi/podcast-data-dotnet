using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CambrixApi.PodcastData.Models;

public sealed class ListPodcastEpisodesResponse
{
    [JsonPropertyName("data")]
    public IReadOnlyList<EpisodeSummary> Data { get; set; } = Array.Empty<EpisodeSummary>();

    [JsonPropertyName("meta")]
    public PageMeta Meta { get; set; } = null!;

    public override string ToString() => PodcastDataApiJson.Serialize(this, GetType());
}
