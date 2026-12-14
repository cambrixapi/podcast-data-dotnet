using CambrixApi.PodcastData.Models;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace CambrixApi.PodcastData;

/// <summary><c>client.Transcripts</c></summary>
public sealed class TranscriptsResource
{
    private readonly HttpCore core;

    internal TranscriptsResource(HttpCore core) => this.core = core;

    /// <summary>
    /// Get a transcript. Transcript metadata, and with include=segments its parsed text with timings
    /// and speakers. Costs one request.
    /// </summary>
    public Task<Transcript> GetAsync(string transcriptId, GetTranscriptOptions? options = null, CancellationToken cancellationToken = default) =>
        core.DataAsync<Transcript>(HttpMethod.Get, $"/v1/transcripts/{Uri.EscapeDataString(transcriptId)}", (options ?? new()).Query(), null, cancellationToken);
}
