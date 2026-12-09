using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Extensions;
using Oddsrelay.Core.Models;
using Oddsrelay.Models.AnyOf;

namespace Oddsrelay.Models;

public record EventStateMeta
{
    [JsonPropertyName("feed_type")]
    public string FeedType { get; } = "events_state";

    [JsonPropertyName("region")]
    public required string Region
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Always <c>decimal</c>: no odds here.
    /// </summary>
    [JsonPropertyName("odds_format")]
    public string OddsFormat { get; } = "decimal";

    /// <summary>
    /// <c>as_of</c> as millisecond-precision ISO-8601 UTC, whatever <c>dateFormat</c> says.
    /// </summary>
    [JsonPropertyName("processed_at")]
    public required string ProcessedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Rows on this page.
    /// </summary>
    [JsonPropertyName("count")]
    public required int Count { get; init; }

    [JsonPropertyName("version")]
    public required string Version
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The next page's <c>cursor</c>; null on the last page and on every <c>eventIds</c> call.
    /// </summary>
    [JsonPropertyName("next_cursor")]
    public required string? NextCursor { get; init; }

    /// <summary>
    /// The log position this page was read at. Keep the FIRST page's: follow <c>/v2/events/changes</c> from it with the same <c>region</c> and filters.
    /// </summary>
    [JsonPropertyName("since")]
    [RegularExpression("^[0-9a-f]{8}\\.[0-9]+$")]
    public required string Since
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The publish instant of the last raw board version the register has applied (its <c>X-OddsRelay-Version</c> in ms): second-precision ISO-8601 UTC, or epoch seconds under <c>dateFormat=unix</c>.
    /// </summary>
    [JsonPropertyName("as_of")]
    public required AsOf AsOf
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// True when the register is more than 120 s behind the raw board or has not reported for 120 s. Keep applying changes, and infer nothing from an event's absence, while it is true.
    /// </summary>
    [JsonPropertyName("stale")]
    public required bool Stale { get; init; }

    /// <summary>
    /// Whole seconds between the newest raw board version seen and <c>as_of</c>.
    /// </summary>
    [JsonPropertyName("lag_s")]
    public required int LagS { get; init; }

    /// <summary>
    /// True while new verdicts are held: keep applying changes, and infer nothing from an event's absence.
    /// </summary>
    [JsonPropertyName("verdicts_held")]
    public required bool VerdictsHeld { get; init; }

    /// <summary>
    /// <c>eventIds</c> calls: the ids asked for that the register has no row for here, or that are outside your account's scope (and a merged id's survivor outside it); [] otherwise.
    /// </summary>
    [JsonPropertyName("unknown_ids")]
    public required IReadOnlyList<string> UnknownIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EventStateMeta? other)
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
            && Since.ValueEquals(other.Since)
            && AsOf.ValueEquals(other.AsOf)
            && Stale.ValueEquals(other.Stale)
            && LagS.ValueEquals(other.LagS)
            && VerdictsHeld.ValueEquals(other.VerdictsHeld)
            && UnknownIds.ValueEquals(other.UnknownIds)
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
        hash.AddValue(Since);
        hash.AddValue(AsOf);
        hash.AddValue(Stale);
        hash.AddValue(LagS);
        hash.AddValue(VerdictsHeld);
        hash.AddValue(UnknownIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
