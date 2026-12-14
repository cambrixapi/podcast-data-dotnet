using CambrixApi.PodcastData;
using CambrixApi.PodcastData.Models;

var query = args.Length > 0 ? args[0] : "history";
var client = new PodcastDataApiClient();

try
{
    await Run();
}
catch (ApiException error)
{
    Console.Error.WriteLine($"API error {error.Status} {error.Code}: {error.Message}");
    return 1;
}
return 0;

static string Clock(double? seconds)
{
    if (seconds is null) return "--:--";
    var whole = (long)Math.Floor(seconds.Value);
    return $"{whole / 60:00}:{whole % 60:00}";
}

async Task Run()
{
    var results = await client.SearchAsync(new SearchOptions { Q = query, Type = "episode", HasTranscript = true, Limit = 10 });
    foreach (var result in results.Data)
    {
        var episode = await client.Episodes.GetAsync(result.Id);
        var available = episode.Transcripts.FirstOrDefault(item => item.Status == "available");
        if (available is null) continue;

        var podcast = await client.Podcasts.GetAsync(episode.PodcastId);
        Console.WriteLine($"Podcast: {podcast.Title ?? "(untitled)"} ({podcast.Id})");
        var latest = await client.Podcasts.ListEpisodesAsync(podcast.Id, new ListPodcastEpisodesOptions { Limit = 5 });
        Console.WriteLine("Latest episodes:");
        foreach (var item in latest.Data)
        {
            Console.WriteLine($"  {item.PublishedAt?[..10] ?? "undated"}  {item.Title ?? "(untitled)"}");
        }

        var transcript = await client.Transcripts.GetAsync(available.Id, new GetTranscriptOptions { Include = "segments" });
        Console.WriteLine($"Transcript of \"{episode.Title ?? "(untitled)"}\":");
        foreach (TranscriptSegment segment in (transcript.Segments ?? Array.Empty<TranscriptSegment>()).Take(5))
        {
            Console.WriteLine($"  [{Clock(segment.StartSeconds)}] {segment.Text}");
        }
        return;
    }
    Console.WriteLine($"No episode with transcript text found for \"{query}\".");
}
