namespace CambrixApi.PodcastData.Models;

/// <summary>
/// itunes:episodeType; `full` when the feed omits it, null for values outside the spec. Values the
/// API sends today; new values may be added.
/// </summary>
public static class EpisodeType
{
    public const string Full = "full";
    public const string Trailer = "trailer";
    public const string Bonus = "bonus";
}
