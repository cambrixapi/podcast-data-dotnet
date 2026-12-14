namespace CambrixApi.PodcastData;

internal static class SdkDefaults
{
    internal const string Version = "1.0.0";
    internal const string BaseUrl = "https://api.podcastdataapi.com";
    internal const int TimeoutMs = 60000;
    internal const int MaxRetries = 2;
    internal const int RetryAfterCapSeconds = 60;
    internal const string ApiKeyEnv = "PODCASTDATA_API_KEY";
    internal const string UserAgentPrefix = "CambrixAPI-Podcast";
}
