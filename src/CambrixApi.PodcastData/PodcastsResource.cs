using CambrixApi.PodcastData.Models;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace CambrixApi.PodcastData;

/// <summary><c>client.Podcasts</c></summary>
public sealed class PodcastsResource
{
    private readonly HttpCore core;

    internal PodcastsResource(HttpCore core) => this.core = core;

    /// <summary>
    /// Find a podcast by feed URL, podcast GUID, Apple Podcasts id or feed id. Pass exactly one
    /// identifier. Returns the same podcast object as podcast detail, always the canonical podcast,
    /// with meta describing how it matched. Costs one request.
    /// </summary>
    public Task<LookupPodcastResponse> LookupAsync(LookupPodcastOptions? options = null, CancellationToken cancellationToken = default) =>
        core.RequestAsync<LookupPodcastResponse>(HttpMethod.Get, $"/v1/podcasts/lookup", (options ?? new()).Query(), null, cancellationToken);

    /// <summary>
    /// Get up to 25 podcasts. Send exactly one of ids, feed_urls, podcast_guids or itunes_ids, up to 25
    /// items. Each item comes back in request order with a status and the same podcast object as
    /// podcast detail. Costs one request per call. Starter and above.
    /// </summary>
    public Task<BatchPodcastsResponse> BatchAsync(BatchPodcastsOptions? options = null, CancellationToken cancellationToken = default) =>
        core.RequestAsync<BatchPodcastsResponse>(HttpMethod.Post, $"/v1/podcasts/batch", null, (options ?? new()).Body(), cancellationToken);

    /// <summary>
    /// Get a podcast. Publisher metadata, every feed with its health, and episode statistics for one
    /// podcast. Costs one request.
    /// </summary>
    public Task<Podcast> GetAsync(string podcastId, CancellationToken cancellationToken = default) =>
        core.DataAsync<Podcast>(HttpMethod.Get, $"/v1/podcasts/{Uri.EscapeDataString(podcastId)}", null, null, cancellationToken);

    /// <summary>
    /// List the episodes of a podcast. Episodes of one podcast, newest or oldest first, with cursor
    /// pagination and no depth limit. Merged duplicate episodes are excluded. Costs one request per
    /// page.
    /// </summary>
    public Task<Page<EpisodeSummary, PageMeta>> ListEpisodesAsync(string podcastId, ListPodcastEpisodesOptions? options = null, CancellationToken cancellationToken = default) =>
        ListEpisodesPageAsync(podcastId, options ?? new(), null, cancellationToken);

    /// <summary>Every item of <see cref="ListEpisodesAsync"/>, fetching pages as needed.</summary>
    public async IAsyncEnumerable<EpisodeSummary> ListEpisodesAutoPagingAsync(string podcastId, ListPodcastEpisodesOptions? options = null, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var page = await ListEpisodesAsync(podcastId, options, cancellationToken).ConfigureAwait(false);
        await foreach (var item in page.AutoPagingAsync(cancellationToken).ConfigureAwait(false)) yield return item;
    }

    private async Task<Page<EpisodeSummary, PageMeta>> ListEpisodesPageAsync(string podcastId, ListPodcastEpisodesOptions options, string? cursor, CancellationToken cancellationToken)
    {
        var query = options.Query();
        if (cursor != null) query["cursor"] = cursor;
        var body = await core.RequestAsync<ListPodcastEpisodesResponse>(HttpMethod.Get, $"/v1/podcasts/{Uri.EscapeDataString(podcastId)}/episodes", query, null, cancellationToken).ConfigureAwait(false);
        return new Page<EpisodeSummary, PageMeta>(body.Data, body.Meta, query.GetValueOrDefault("cursor") as string, (next, token) => ListEpisodesPageAsync(podcastId, options, next, token));
    }
}
