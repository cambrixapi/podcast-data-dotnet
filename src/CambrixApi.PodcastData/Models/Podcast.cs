using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CambrixApi.PodcastData.Models;

public sealed class Podcast
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = null!;

    /// <summary>Always "podcast".</summary>
    [JsonPropertyName("object")]
    public string Object { get; set; } = null!;

    [JsonPropertyName("title")]
    public string? Title { get; set; }

    [JsonPropertyName("subtitle")]
    public string? Subtitle { get; set; }

    /// <summary>Plain text; publisher HTML is removed.</summary>
    [JsonPropertyName("description")]
    public string? Description { get; set; }

    /// <summary>Primary BCP-47 language subtag.</summary>
    [JsonPropertyName("language")]
    public string? Language { get; set; }

    [JsonPropertyName("explicit")]
    public bool? Explicit { get; set; }

    /// <summary>One of "episodic", "serial".</summary>
    [JsonPropertyName("type")]
    public string? Type { get; set; }

    /// <summary>True when the feed declares that no more episodes will be published.</summary>
    [JsonPropertyName("is_complete")]
    public bool IsComplete { get; set; }

    [JsonPropertyName("website_url")]
    public string? WebsiteUrl { get; set; }

    [JsonPropertyName("author_name")]
    public string? AuthorName { get; set; }

    [JsonPropertyName("owner_name")]
    public string? OwnerName { get; set; }

    /// <summary>
    /// Contact email the publisher declares in the feed (itunes:owner). Paid plans only; null on Free.
    /// Shared hosting placeholder addresses are null on every plan.
    /// </summary>
    [JsonPropertyName("owner_email")]
    public string? OwnerEmail { get; set; }

    [JsonPropertyName("copyright")]
    public string? Copyright { get; set; }

    [JsonPropertyName("artwork")]
    public PodcastArtwork? Artwork { get; set; }

    [JsonPropertyName("identifiers")]
    public PodcastIdentifiers Identifiers { get; set; } = null!;

    /// <summary>
    /// Whether this is the publisher's own podcast. `real`: the publisher's podcast, or no evidence
    /// otherwise. `copy`: the same title and episodes as an earlier, better established podcast, such
    /// as a re-upload by someone else or a feed the publisher replaced; `duplicate_of` names that
    /// podcast. `junk`: no playable audio, or placeholder episode titles. Copies and junk are left out
    /// of search and /v1/episodes; this object and its episode list still work. One of "real", "copy",
    /// "junk".
    /// </summary>
    [JsonPropertyName("provenance")]
    public string Provenance { get; set; } = null!;

    /// <summary>Set when `provenance` is `copy`: the id of the podcast this one copies.</summary>
    [JsonPropertyName("duplicate_of")]
    public string? DuplicateOf { get; set; }

    [JsonPropertyName("categories")]
    public IReadOnlyList<CategorySummary> Categories { get; set; } = Array.Empty<CategorySummary>();

    /// <summary>
    /// People the publisher declares with Podcasting 2.0 &lt;podcast:person&gt; tags. Empty when the
    /// feed declares none, which is common for large commercial shows; hosts are not inferred from
    /// descriptions.
    /// </summary>
    [JsonPropertyName("people")]
    public IReadOnlyList<PodcastPerson> People { get; set; } = Array.Empty<PodcastPerson>();

    [JsonPropertyName("funding")]
    public IReadOnlyList<PodcastFundingItem> Funding { get; set; } = Array.Empty<PodcastFundingItem>();

    /// <summary>
    /// Every RSS feed resolved to this podcast, primary first, including feeds of podcasts merged into
    /// it.
    /// </summary>
    [JsonPropertyName("feeds")]
    public IReadOnlyList<Feed> Feeds { get; set; } = Array.Empty<Feed>();

    /// <summary>
    /// Counted the same way as the episode list. Podcast responses are cached for up to 5 minutes, so
    /// right after an episode becomes visible the list can be ahead.
    /// </summary>
    [JsonPropertyName("episode_stats")]
    public PodcastEpisodeStats EpisodeStats { get; set; } = null!;

    public override string ToString() => PodcastDataApiJson.Serialize(this, GetType());
}
