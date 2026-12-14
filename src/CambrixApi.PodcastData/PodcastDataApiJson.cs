using CambrixApi.PodcastData.Models;
using System;
using System.Text.Json;

namespace CambrixApi.PodcastData;

/// <summary>Reads and writes API JSON with the field names the API uses.</summary>
public static class PodcastDataApiJson
{
    internal static readonly JsonSerializerOptions Options = Create();

    public static string Serialize(object? value, Type type) => JsonSerializer.Serialize(value, type, Options);

    public static string Serialize<T>(T value) => JsonSerializer.Serialize(value, Options);

    public static T? Deserialize<T>(string json) => JsonSerializer.Deserialize<T>(json, Options);

    private static JsonSerializerOptions Create()
    {
        var options = new JsonSerializerOptions();
        options.Converters.Add(new SearchResultConverter());
        return options;
    }
}
