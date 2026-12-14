using CambrixApi.PodcastData.Models;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace CambrixApi.PodcastData;

/// <summary><c>client.Categories</c></summary>
public sealed class CategoriesResource
{
    private readonly HttpCore core;

    internal CategoriesResource(HttpCore core) => this.core = core;

    /// <summary>
    /// List categories. Every category slug that podcasts carry and the category filters accept. Needs
    /// an API key; not billed.
    /// </summary>
    public Task<IReadOnlyList<Category>> ListAsync(CancellationToken cancellationToken = default) =>
        core.DataAsync<IReadOnlyList<Category>>(HttpMethod.Get, $"/v1/categories", null, null, cancellationToken);
}
