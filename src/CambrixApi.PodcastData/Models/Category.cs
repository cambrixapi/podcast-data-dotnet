using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CambrixApi.PodcastData.Models;

public sealed class Category
{
    [JsonPropertyName("slug")]
    public string Slug { get; set; } = null!;

    [JsonPropertyName("name")]
    public string Name { get; set; } = null!;

    [JsonPropertyName("parent_slug")]
    public string? ParentSlug { get; set; }

    /// <summary>Always "category".</summary>
    [JsonPropertyName("object")]
    public string Object { get; set; } = null!;

    public override string ToString() => PodcastDataApiJson.Serialize(this, GetType());
}
