using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CambrixApi.PodcastData.Models;

/// <summary>One of <see cref="EpisodeSearchResult"/> or <see cref="PodcastSearchResult"/>, told apart by <c>object</c>; <see cref="UnknownSearchResult"/> for kinds added later.</summary>
public abstract class SearchResult
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = null!;

    /// <summary>
    /// Which kind of result this is: "episode", "podcast". New kinds may be added; they are read as
    /// UnknownSearchResult.
    /// </summary>
    [JsonPropertyName("object")]
    public string Object { get; set; } = null!;

    [JsonPropertyName("title")]
    public string? Title { get; set; }

    [JsonPropertyName("subtitle")]
    public string? Subtitle { get; set; }

    /// <summary>
    /// On episode results: Full description as plain text; publisher HTML is removed. On podcast
    /// results: Plain text; publisher HTML is removed.
    /// </summary>
    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("explicit")]
    public bool? Explicit { get; set; }

    /// <summary>
    /// On episode results: itunes:episodeType; `full` when the feed omits it, null for values outside
    /// the spec. One of "full", "trailer", "bonus". On podcast results: one of "episodic", "serial".
    /// </summary>
    [JsonPropertyName("type")]
    public string? Type { get; set; }

    [JsonPropertyName("website_url")]
    public string? WebsiteUrl { get; set; }
}

/// <summary>A SearchResult whose <c>object</c> this version of the library does not know yet. <see cref="Raw"/> holds its other fields.</summary>
public sealed class UnknownSearchResult : SearchResult
{
    /// <summary>Every field the API sent beyond the shared properties.</summary>
    [JsonExtensionData]
    public Dictionary<string, JsonElement> Raw { get; set; } = new();

    public override string ToString() => PodcastDataApiJson.Serialize(this, GetType());
}

internal sealed class SearchResultConverter : JsonConverter<SearchResult>
{
    public override SearchResult? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var kind = document.RootElement.TryGetProperty("object", out var value) ? value.GetString() : null;
        return kind switch
        {
            "episode" => document.RootElement.Deserialize<EpisodeSearchResult>(options),
            "podcast" => document.RootElement.Deserialize<PodcastSearchResult>(options),
            _ => document.RootElement.Deserialize<UnknownSearchResult>(options),
        };
    }

    public override void Write(Utf8JsonWriter writer, SearchResult value, JsonSerializerOptions options) =>
        JsonSerializer.Serialize(writer, value, value.GetType(), options);
}
