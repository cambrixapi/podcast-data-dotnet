using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CambrixApi.PodcastData.Models;

public sealed class PodcastIdentifiers
{
    [JsonPropertyName("podcast_guid")]
    public string? PodcastGuid { get; set; }

    /// <summary>
    /// Apple Podcasts id of one of the podcast's feeds (primary first), from public podcast
    /// directories.
    /// </summary>
    [JsonPropertyName("itunes_id")]
    public long? ItunesId { get; set; }

    public override string ToString() => PodcastDataApiJson.Serialize(this, GetType());
}
