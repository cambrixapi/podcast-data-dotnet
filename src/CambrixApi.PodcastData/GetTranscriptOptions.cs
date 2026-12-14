using System.Collections.Generic;

namespace CambrixApi.PodcastData;

/// <summary>Parameters for <c>GET /v1/transcripts/{transcript_id}</c>.</summary>
public sealed class GetTranscriptOptions
{
    /// <summary>`segments` returns the parsed text. Always "segments".</summary>
    public string? Include { get; set; }

    internal Dictionary<string, object?> Query() => new()
    {
        ["include"] = Include,
    };
}
