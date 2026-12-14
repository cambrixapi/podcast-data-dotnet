namespace CambrixApi.PodcastData.Models;

/// <summary>
/// found: `podcast` is set (the canonical podcast if the id was merged). ambiguous: several
/// podcasts share the GUID; `candidates` lists them. Values the API sends today; new values may be
/// added.
/// </summary>
public static class PodcastBatchItemStatus
{
    public const string Found = "found";
    public const string NotFound = "not_found";
    public const string Ambiguous = "ambiguous";
}
