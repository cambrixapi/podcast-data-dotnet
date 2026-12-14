namespace CambrixApi.PodcastData.Models;

/// <summary>
/// How the identifier matched: feed_url (exact), final_url (the feed's redirect target),
/// normalized_feed_url (http/https, www, trailing-slash or letter-case variant), podcast_guid,
/// itunes_id, feed_id or podcast_id. Values the API sends today; new values may be added.
/// </summary>
public static class LookupMatch
{
    public const string FeedUrl = "feed_url";
    public const string FinalUrl = "final_url";
    public const string NormalizedFeedUrl = "normalized_feed_url";
    public const string PodcastGuid = "podcast_guid";
    public const string ItunesId = "itunes_id";
    public const string FeedId = "feed_id";
    public const string PodcastId = "podcast_id";
}
