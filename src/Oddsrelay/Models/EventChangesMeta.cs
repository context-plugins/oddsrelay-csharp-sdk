using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Models;
using Oddsrelay.Models.AnyOf;

namespace Oddsrelay.Models;

public record EventChangesMeta
{
    [JsonPropertyName("feed_type")]
    public string FeedType { get; } = "events_changes";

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
    /// Always null: page with <c>next_since</c>.
    /// </summary>
    [JsonPropertyName("next_cursor")]
    public required string? NextCursor { get; init; }

    /// <summary>
    /// The <c>since</c> for your next call.
    /// </summary>
    [JsonPropertyName("next_since")]
    [RegularExpression("^[0-9a-f]{8}\\.[0-9]+$")]
    public required string NextSince
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// True when more of the log lies beyond <c>next_since</c> now: call again at once with it (a reply can be empty and still have <c>more</c>).
    /// </summary>
    [JsonPropertyName("more")]
    public required bool More { get; init; }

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
    /// The oldest <c>since</c> this lane serves now (the log keeps 14 days).
    /// </summary>
    [JsonPropertyName("oldest_since")]
    [RegularExpression("^[0-9a-f]{8}\\.[0-9]+$")]
    public required string OldestSince
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
