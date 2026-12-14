using CambrixApi.PodcastData.Models;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace CambrixApi.PodcastData;

/// <summary><c>client.Episodes</c></summary>
public sealed class EpisodesResource
{
    private readonly HttpCore core;

    internal EpisodesResource(HttpCore core) => this.core = core;

    /// <summary>
    /// Find an episode by its GUID. Pass the episode guid and exactly one of podcast_id, feed_id or
    /// feed_url (GUIDs repeat across podcasts). Returns the same episode object as episode detail.
    /// Costs one request.
    /// </summary>
    public Task<LookupEpisodeResponse> LookupAsync(LookupEpisodeOptions options, CancellationToken cancellationToken = default) =>
        core.RequestAsync<LookupEpisodeResponse>(HttpMethod.Get, $"/v1/episodes/lookup", options.Query(), null, cancellationToken);

    /// <summary>
    /// List the latest episodes across podcasts. Newest first, across every podcast or up to 100 you
    /// name, with the same filters as search. Episodes dated more than an hour ahead are left out.
    /// Costs one request per page.
    /// </summary>
    public Task<Page<EpisodeSummary, PageMeta>> ListLatestAsync(ListLatestEpisodesOptions? options = null, CancellationToken cancellationToken = default) =>
        ListLatestPageAsync(options ?? new(), null, cancellationToken);

    /// <summary>Every item of <see cref="ListLatestAsync"/>, fetching pages as needed.</summary>
    public async IAsyncEnumerable<EpisodeSummary> ListLatestAutoPagingAsync(ListLatestEpisodesOptions? options = null, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var page = await ListLatestAsync(options, cancellationToken).ConfigureAwait(false);
        await foreach (var item in page.AutoPagingAsync(cancellationToken).ConfigureAwait(false)) yield return item;
    }

    private async Task<Page<EpisodeSummary, PageMeta>> ListLatestPageAsync(ListLatestEpisodesOptions options, string? cursor, CancellationToken cancellationToken)
    {
        var query = options.Query();
        if (cursor != null) query["cursor"] = cursor;
        var body = await core.RequestAsync<ListLatestEpisodesResponse>(HttpMethod.Get, $"/v1/episodes", query, null, cancellationToken).ConfigureAwait(false);
        return new Page<EpisodeSummary, PageMeta>(body.Data, body.Meta, query.GetValueOrDefault("cursor") as string, (next, token) => ListLatestPageAsync(options, next, token));
    }

    /// <summary>
    /// Get up to 25 episodes. Up to 25 episode ids. Each comes back in request order with a status and
    /// the same episode object as episode detail. Costs one request per call. Starter and above.
    /// </summary>
    public Task<BatchEpisodesResponse> BatchAsync(BatchEpisodesOptions options, CancellationToken cancellationToken = default) =>
        core.RequestAsync<BatchEpisodesResponse>(HttpMethod.Post, $"/v1/episodes/batch", null, options.Body(), cancellationToken);

    /// <summary>
    /// Get an episode. One episode with its podcast summary, people, funding, alternate media, chapters
    /// link and transcript metadata. Costs one request.
    /// </summary>
    public Task<Episode> GetAsync(string episodeId, CancellationToken cancellationToken = default) =>
        core.DataAsync<Episode>(HttpMethod.Get, $"/v1/episodes/{Uri.EscapeDataString(episodeId)}", null, null, cancellationToken);
}
