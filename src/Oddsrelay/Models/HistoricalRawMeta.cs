using System;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Models;
using Oddsrelay.Models.Enums;

namespace Oddsrelay.Models;

/// <summary>
/// <c>/v2/odds/raw</c>'s meta as it was at <c>timestamp</c>, plus the four historical fields.
/// </summary>
public record HistoricalRawMeta
{
    [JsonPropertyName("feed_type")]
    public string FeedType { get; } = "raw";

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
    /// = <c>timestamp</c>.
    /// </summary>
    [JsonPropertyName("processed_at")]
    public required string ProcessedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
    /// Events matching the query at that instant.
    /// </summary>
    [JsonPropertyName("total")]
    public required int Total { get; init; }

    /// <summary>
    /// <c>timestamp</c> in epoch ms: the <c>X-OddsRelay-Version</c> /v2/odds/raw served at that instant.
    /// </summary>
    [JsonPropertyName("board_version")]
    public required int BoardVersion { get; init; }

    [JsonPropertyName("historical")]
    public bool Historical { get; } = true;

    /// <summary>
    /// The board version served: the latest at or before <c>date</c>.
    /// </summary>
    [JsonPropertyName("timestamp")]
    public required string Timestamp
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The version before it.
    /// </summary>
    [JsonPropertyName("previous_timestamp")]
    public required DateTimeOffset? PreviousTimestamp { get; init; }

    /// <summary>
    /// The next instant the board changed after <c>date</c> (a version, or where a recording gap began); null at the archive's end.
    /// </summary>
    [JsonPropertyName("next_timestamp")]
    public required DateTimeOffset? NextTimestamp { get; init; }

    /// <summary>
    /// false inside a recording gap: only the events re-recorded since it are present.
    /// </summary>
    [JsonPropertyName("complete")]
    public required bool Complete { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
