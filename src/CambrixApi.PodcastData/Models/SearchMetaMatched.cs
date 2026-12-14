namespace CambrixApi.PodcastData.Models;

/// <summary>
/// all_words: every word matched. most_words: nothing matched every word, so about 60% of them had
/// to match. corrected: podcast names after spelling correction. Values the API sends today; new
/// values may be added.
/// </summary>
public static class SearchMetaMatched
{
    public const string AllWords = "all_words";
    public const string MostWords = "most_words";
    public const string Corrected = "corrected";
}
