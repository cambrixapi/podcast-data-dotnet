namespace CambrixApi.PodcastData.Models;

/// <summary>
/// available: parsed text can be fetched from the transcript endpoint. pending: not fetched or
/// parsed yet, or being retried. unavailable: unsupported format or blocked. Values the API sends
/// today; new values may be added.
/// </summary>
public static class TranscriptSummaryStatus
{
    public const string Available = "available";
    public const string Pending = "pending";
    public const string Unavailable = "unavailable";
}
