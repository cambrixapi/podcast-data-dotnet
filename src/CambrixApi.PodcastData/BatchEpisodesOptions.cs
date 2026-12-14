using System.Collections.Generic;

namespace CambrixApi.PodcastData;

/// <summary>Parameters for <c>POST /v1/episodes/batch</c>.</summary>
public sealed class BatchEpisodesOptions
{
    /// <summary>Our episode ids (`ep_…`).</summary>
    public required IEnumerable<string> Ids { get; set; }

    internal Dictionary<string, object?> Body() => new()
    {
        ["ids"] = Ids,
    };
}
