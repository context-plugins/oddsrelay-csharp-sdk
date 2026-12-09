using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Extensions;
using Oddsrelay.Core.Models;
using Oddsrelay.Models.AnyOf;
using Oddsrelay.Models.Enums;

namespace Oddsrelay.Models;

public record RawMeta2
{
    [JsonPropertyName("feed_type")]
    public string FeedType { get; } = "raw";

    /// <summary>
    /// The region read; on a list call (<c>region=us,global</c>) the listed codes, sorted and joined by commas (<c>global,us</c>).
    /// </summary>
    [JsonPropertyName("region")]
    public required string Region
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("odds_format")]
    public required OddsFormat OddsFormat
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// ISO-8601 UTC, or epoch seconds under <c>dateFormat=unix</c>.
    /// </summary>
    [JsonPropertyName("processed_at")]
    public required ProcessedAt ProcessedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Events on this page.
    /// </summary>
    [JsonPropertyName("count")]
    public required int Count { get; init; }

    [JsonPropertyName("version")]
    public required string Version
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("next_cursor")]
    public required string? NextCursor { get; init; }

    /// <summary>
    /// Events matching the query, all pages.
    /// </summary>
    [JsonPropertyName("total")]
    public required int Total { get; init; }

    /// <summary>
    /// The page's <c>X-OddsRelay-Version</c>.
    /// </summary>
    [JsonPropertyName("board_version")]
    public required int? BoardVersion { get; init; }

    /// <summary>
    /// A list call only (<c>region=us,global</c>): the codes read, sorted. Absent on a one-code call, whose reply is unchanged.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("regions")]
    public IReadOnlyList<string>? Regions { get; init; }

    /// <summary>
    /// <c>updatedSince</c> calls only, on the first page (envelope): the instant from which <c>removed</c> is complete — your <c>updatedSince</c>, or a later instant when the log does not reach back that far (removals are kept 30 minutes, and from our raw service's last start). When it is later than your <c>updatedSince</c>, something may have left the board unseen: walk the board once without <c>updatedSince</c>. Epoch seconds under <c>dateFormat=unix</c>, like every time on the page.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("removed_since")]
    public RemovedSince? RemovedSince { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("removed")]
    public RemovedRawMeta2? Removed { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RawMeta2? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FeedType.ValueEquals(other.FeedType)
            && Region.ValueEquals(other.Region)
            && OddsFormat.ValueEquals(other.OddsFormat)
            && ProcessedAt.ValueEquals(other.ProcessedAt)
            && Count.ValueEquals(other.Count)
            && Version.ValueEquals(other.Version)
            && NextCursor.ValueEquals(other.NextCursor)
            && Total.ValueEquals(other.Total)
            && BoardVersion.ValueEquals(other.BoardVersion)
            && Regions.ValueEquals(other.Regions)
            && RemovedSince.ValueEquals(other.RemovedSince)
            && Removed.ValueEquals(other.Removed)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FeedType);
        hash.AddValue(Region);
        hash.AddValue(OddsFormat);
        hash.AddValue(ProcessedAt);
        hash.AddValue(Count);
        hash.AddValue(Version);
        hash.AddValue(NextCursor);
        hash.AddValue(Total);
        hash.AddValue(BoardVersion);
        hash.AddValue(Regions);
        hash.AddValue(RemovedSince);
        hash.AddValue(Removed);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
