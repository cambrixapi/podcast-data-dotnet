using CambrixApi.PodcastData.Models;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace CambrixApi.PodcastData;

/// <summary>PodcastDataAPI client. Create one and reuse it; it is thread-safe.</summary>
public sealed class PodcastDataApiClient
{
    private readonly HttpCore core;

    public PodcastDataApiClient(PodcastDataApiClientOptions? options = null)
    {
        core = new HttpCore(options ?? new PodcastDataApiClientOptions());
        Podcasts = new PodcastsResource(core);
        Episodes = new EpisodesResource(core);
        Categories = new CategoriesResource(core);
        Transcripts = new TranscriptsResource(core);
    }

    public PodcastDataApiClient(string apiKey)
        : this(new PodcastDataApiClientOptions { ApiKey = apiKey })
    {
    }

    public PodcastsResource Podcasts { get; }

    public EpisodesResource Episodes { get; }

    public CategoriesResource Categories { get; }

    public TranscriptsResource Transcripts { get; }

    /// <summary>
    /// Search podcasts or episodes. Full-text search with filters. Results are the same objects as
    /// detail plus `highlight`; podcast names are spelling-corrected. Costs one request, including zero
    /// results. Search has its own rate limit, shared by all your keys, on top of the per-key limit.
    /// </summary>
    public Task<Page<SearchResult, SearchMeta>> SearchAsync(SearchOptions options, CancellationToken cancellationToken = default) =>
        SearchPageAsync(options, null, cancellationToken);

    /// <summary>Every item of <see cref="SearchAsync"/>, fetching pages as needed.</summary>
    public async IAsyncEnumerable<SearchResult> SearchAutoPagingAsync(SearchOptions options, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var page = await SearchAsync(options, cancellationToken).ConfigureAwait(false);
        await foreach (var item in page.AutoPagingAsync(cancellationToken).ConfigureAwait(false)) yield return item;
    }

    private async Task<Page<SearchResult, SearchMeta>> SearchPageAsync(SearchOptions options, string? cursor, CancellationToken cancellationToken)
    {
        var query = options.Query();
        if (cursor != null) query["cursor"] = cursor;
        var body = await core.RequestAsync<SearchResponse>(HttpMethod.Get, $"/v1/search", query, null, cancellationToken).ConfigureAwait(false);
        return new Page<SearchResult, SearchMeta>(body.Data, body.Meta, query.GetValueOrDefault("cursor") as string, (next, token) => SearchPageAsync(options, next, token));
    }
}
