namespace CambrixApi.PodcastData.Models;

/// <summary>
/// found: `episode` is set (the canonical episode if the id was merged). Values the API sends
/// today; new values may be added.
/// </summary>
public static class EpisodeBatchItemStatus
{
    public const string Found = "found";
    public const string NotFound = "not_found";
}
