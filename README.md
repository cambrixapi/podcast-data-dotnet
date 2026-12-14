# PodcastDataAPI .NET library

The official .NET client for [PodcastDataAPI](https://podcastdataapi.com): podcast and episode metadata from publishers' RSS feeds, transcripts, and full-text search. Typed models, async throughout, no dependencies.

See the [API documentation](https://podcastdataapi.com/documentation) for every endpoint, field and error code.

## Requirements

.NET 8 or newer. The package targets `net8.0` and `net10.0` and has no dependencies beyond the framework. Building it from source needs the .NET 10 SDK (`dotnet build` in this folder).

## Install

```sh
dotnet add package CambrixApi.PodcastData
```

## Usage

```csharp
using CambrixApi.PodcastData;
using CambrixApi.PodcastData.Models;

var client = new PodcastDataApiClient();

var results = await client.SearchAsync(new SearchOptions { Q = "gardening", Type = "podcast", Language = ["en"], Limit = 5 });
foreach (var result in results.Data) Console.WriteLine($"{result.Id} {result.Title}");
if (results.Data.Count == 0) return;

var podcast = await client.Podcasts.GetAsync(results.Data[0].Id);

await foreach (var episode in client.Podcasts.ListEpisodesAutoPagingAsync(podcast.Id, new ListPodcastEpisodesOptions { Limit = 100 }))
{
    Console.WriteLine($"{episode.PublishedAt} {episode.Title}");
}
```

## Example

[`examples/`](https://github.com/cambrixapi/podcast-data-dotnet/tree/main/examples) has a complete program that finds an episode with transcript text, then prints its podcast, the podcast's latest episodes and the start of the transcript, with the steps to run it.

## Configuration

```csharp
var client = new PodcastDataApiClient(new PodcastDataApiClientOptions
{
    ApiKey = Environment.GetEnvironmentVariable("PODCASTDATA_API_KEY"),
    BaseUrl = "https://api.podcastdataapi.com",
    Timeout = TimeSpan.FromSeconds(20),
    MaxRetries = 5,
    HttpHandler = new SocketsHttpHandler { Proxy = new System.Net.WebProxy("http://proxy.example.com:3128"), AllowAutoRedirect = false },
});
```

| Option | Default | |
|---|---|---|
| `ApiKey` | the `PODCASTDATA_API_KEY` environment variable | Get a key at [podcastdataapi.com](https://podcastdataapi.com). `new PodcastDataApiClient("key")` sets only the key. |
| `BaseUrl` | `https://api.podcastdataapi.com` | |
| `Timeout` | 60 seconds | Covers each attempt, from connecting to reading the whole response. Must be positive. A `CancellationToken` also applies. |
| `MaxRetries` | 2 | See [Retries](#retries). 0 turns retries off. |
| `HttpHandler` | a new `SocketsHttpHandler` | Your own `HttpMessageHandler`, for a proxy, logging or a test double. It must have `AllowAutoRedirect = false`; a handler that follows redirects is rejected, so the API key is never sent to another host. The client does not dispose it. |

The client is thread-safe; create one and reuse it.

## Methods

| Method | Endpoint | Description |
|---|---|---|
| `client.Podcasts.LookupAsync()` | `GET /v1/podcasts/lookup` | Find a podcast by feed URL, podcast GUID, Apple Podcasts id or feed id |
| `client.Episodes.LookupAsync()` | `GET /v1/episodes/lookup` | Find an episode by its GUID |
| `client.SearchAsync()` | `GET /v1/search` | Search podcasts or episodes |
| `client.Episodes.ListLatestAsync()` | `GET /v1/episodes` | List the latest episodes across podcasts |
| `client.Categories.ListAsync()` | `GET /v1/categories` | List categories |
| `client.Podcasts.BatchAsync()` | `POST /v1/podcasts/batch` | Get up to 25 podcasts |
| `client.Episodes.BatchAsync()` | `POST /v1/episodes/batch` | Get up to 25 episodes |
| `client.Podcasts.GetAsync()` | `GET /v1/podcasts/{podcast_id}` | Get a podcast |
| `client.Podcasts.ListEpisodesAsync()` | `GET /v1/podcasts/{podcast_id}/episodes` | List the episodes of a podcast |
| `client.Episodes.GetAsync()` | `GET /v1/episodes/{episode_id}` | Get an episode |
| `client.Transcripts.GetAsync()` | `GET /v1/transcripts/{transcript_id}` | Get a transcript |

`GetAsync` and `ListAsync` return the data itself (a `Podcast`, a list of `Category`), and list methods a `Page`. `LookupAsync` and `BatchAsync` return the whole response: the result in `Data` and details in `Meta` (how the identifier matched; how many ids were found):

```csharp
var found = await client.Podcasts.LookupAsync(new LookupPodcastOptions { FeedUrl = podcast.Feeds[0].Url });
Console.WriteLine($"{found.Meta.MatchedBy} {found.Data.Id}");

var batch = await client.Podcasts.BatchAsync(new BatchPodcastsOptions { Ids = [podcast.Id] });
foreach (var item in batch.Data) Console.WriteLine($"{item.Requested} {item.Status}");
```

Every method takes an optional `CancellationToken`. Parameters are set on options classes named after the operation (`SearchOptions`, `ListLatestEpisodesOptions`). Model properties are PascalCase versions of the API's fields (`PublishedAt` for `published_at`), and `ToString()` prints the API's JSON. Dates are ISO 8601 strings. Enum fields are strings, with the known values as constants (`PodcastType.Episodic`), so a new value never breaks parsing. A search result of a kind added after this release comes back as `UnknownSearchResult`, with its other fields in `Raw`.

## Pagination

List methods return a `Page`:

```csharp
var page = await client.Episodes.ListLatestAsync(new ListLatestEpisodesOptions { Limit = 50 });
foreach (var episode in page.Data) Console.WriteLine(episode.Title);
if (page.HasNextPage)
{
    var next = await page.GetNextPageAsync();
    Console.WriteLine($"{next.Data.Count} more");
}

await foreach (var episode in page)
{
    Console.WriteLine(episode.Id);
}
```

Enumerating a page walks it and every page after it, fetching pages as needed. Each list method also has an `AutoPagingAsync` form (`client.Episodes.ListLatestAutoPagingAsync()`) that does the same from the first page. `GetNextPageAsync` throws `InvalidOperationException` when `HasNextPage` is false.

## Errors

Failed requests throw a subclass of `ApiException` with `Status`, `Code` (e.g. `podcast_not_found`), `Message` and `Param`, plus `Candidates` (the matching podcasts, on `ambiguous_identifier`) and the response `Headers`:

| Status | Exception |
|---|---|
| 400 | `BadRequestException` |
| 401 | `AuthenticationException` |
| 403 | `PermissionDeniedException` |
| 404 | `NotFoundException` |
| 409 | `ConflictException` |
| 429 | `RateLimitException` |
| 5xx | `InternalServerException` |
| other, or a success response that isn't JSON | `ApiException` |
| no response | `ApiConnectionException`, `ApiTimeoutException` |

```csharp
try
{
    await client.Podcasts.GetAsync("pod_00000000000000000000000000");
}
catch (NotFoundException error)
{
    Console.WriteLine(error.Code);
}
```

All of them extend `PodcastDataApiException`.

## Retries

Connection errors, timeouts, `408`, `429` (except `quota_exceeded`) and 5xx responses are retried up to 2 times with exponential backoff. When the API sends `Retry-After`, the library waits that long; if it asks for more than 60 seconds, the exception is thrown at once instead.

A merged podcast, episode or transcript (`308`) is followed once to its canonical id, and only on the API's own host.

## Versioning

Semantic versioning: new API fields and endpoints are minor releases. See the [changelog](https://github.com/cambrixapi/podcast-data-dotnet/blob/main/CHANGELOG.md).

## Contributing

This library is generated from the [PodcastDataAPI OpenAPI file](https://api.podcastdataapi.com/openapi.yaml), so changes are made in the generator rather than here. Report bugs and requests in [issues](https://github.com/cambrixapi/podcast-data-dotnet/issues); see [CONTRIBUTING.md](https://github.com/cambrixapi/podcast-data-dotnet/blob/main/CONTRIBUTING.md).

## Security

See [SECURITY.md](https://github.com/cambrixapi/podcast-data-dotnet/blob/main/SECURITY.md).
