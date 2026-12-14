using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace CambrixApi.PodcastData;

/// <summary>Pagination fields shared by every paged response.</summary>
public interface ICursorMeta
{
    bool HasMore { get; }

    string? NextCursor { get; }
}

/// <summary>One page of results. Enumerate it with <c>await foreach</c> to walk this page and every page after it.</summary>
public sealed class Page<T, TMeta> : IAsyncEnumerable<T> where TMeta : ICursorMeta
{
    private readonly Func<string, CancellationToken, Task<Page<T, TMeta>>> fetchPage;
    private readonly string? cursor;

    internal Page(IReadOnlyList<T> data, TMeta meta, string? cursor, Func<string, CancellationToken, Task<Page<T, TMeta>>> fetchPage)
    {
        Data = data;
        Meta = meta;
        this.cursor = cursor;
        this.fetchPage = fetchPage;
    }

    public IReadOnlyList<T> Data { get; }

    public TMeta Meta { get; }

    public bool HasNextPage => Meta.HasMore && Meta.NextCursor != null && Meta.NextCursor != cursor;

    public Task<Page<T, TMeta>> GetNextPageAsync(CancellationToken cancellationToken = default)
    {
        if (!HasNextPage || Meta.NextCursor is not { } cursor) throw new InvalidOperationException("No more pages.");
        return fetchPage(cursor, cancellationToken);
    }

    /// <summary>Every item across this page and the ones after it, fetching pages as needed.</summary>
    public async IAsyncEnumerable<T> AutoPagingAsync([EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var page = this;
        while (true)
        {
            foreach (var item in page.Data) yield return item;
            if (!page.HasNextPage) yield break;
            page = await page.GetNextPageAsync(cancellationToken).ConfigureAwait(false);
        }
    }

    public IAsyncEnumerator<T> GetAsyncEnumerator(CancellationToken cancellationToken = default) =>
        AutoPagingAsync(cancellationToken).GetAsyncEnumerator(cancellationToken);
}
