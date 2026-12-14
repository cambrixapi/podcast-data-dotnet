namespace CambrixApi.PodcastData.Models;

/// <summary>
/// Whether we can retrieve the feed: active (fetching normally), failing (fetches are being
/// retried) or inactive (blocked or disabled). It does not describe how often the podcast
/// publishes. Values the API sends today; new values may be added.
/// </summary>
public static class FeedStatus
{
    public const string Active = "active";
    public const string Failing = "failing";
    public const string Inactive = "inactive";
}
