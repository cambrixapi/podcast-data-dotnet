using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CambrixApi.PodcastData.Models;

public sealed class PodcastPerson
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = null!;

    [JsonPropertyName("name")]
    public string Name { get; set; } = null!;

    /// <summary>Podcasting 2.0 role, for example host or guest.</summary>
    [JsonPropertyName("role")]
    public string Role { get; set; } = null!;

    /// <summary>Podcasting 2.0 group, for example cast or writing.</summary>
    [JsonPropertyName("group")]
    public string Group { get; set; } = null!;

    public override string ToString() => PodcastDataApiJson.Serialize(this, GetType());
}
