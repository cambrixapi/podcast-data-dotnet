namespace CambrixApi.PodcastData.Models;

/// <summary>
/// Whether this is the publisher's own podcast. `real`: the publisher's podcast, or no evidence
/// otherwise. `copy`: the same title and episodes as an earlier, better established podcast, such
/// as a re-upload by someone else or a feed the publisher replaced; `duplicate_of` names that
/// podcast. `junk`: no playable audio, or placeholder episode titles. Copies and junk are left out
/// of search and /v1/episodes; this object and its episode list still work. Values the API sends
/// today; new values may be added.
/// </summary>
public static class PodcastProvenance
{
    public const string Real = "real";
    public const string Copy = "copy";
    public const string Junk = "junk";
}
