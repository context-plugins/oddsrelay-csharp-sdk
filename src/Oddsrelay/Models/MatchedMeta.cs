using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Extensions;
using Oddsrelay.Core.Models;
using Oddsrelay.Models.AnyOf;
using Oddsrelay.Models.Enums;

namespace Oddsrelay.Models;

public record MatchedMeta
{
    [JsonPropertyName("feed_type")]
    public required string FeedType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
    /// The board time (<c>X-Processed-At</c>).
    /// </summary>
    [JsonPropertyName("processed_at")]
    public required ProcessedAtMatchedMeta ProcessedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// <c>{bookmaker key: {sport key base: ISO-8601 Z}}</c>: the last instant each venue and sport was read, the oldest observation behind the board, so <c>now - last_seen</c> is an upper bound on that venue's price age. The region's venues only, cut to a filtered body's venues and sports; always ISO; absent until the board carries the table; never on <c>format=bare</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("last_seen")]
    public IReadOnlyDictionary<string, string>? LastSeen
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Events in <c>data</c>.
    /// </summary>
    [JsonPropertyName("count")]
    public required int Count { get; init; }

    [JsonInclude]
    [JsonPropertyName("version")]
    public string Version { get; private init; } = "v2";

    [JsonPropertyName("next_cursor")]
    public required string? NextCursor { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MatchedMeta? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FeedType.ValueEquals(other.FeedType)
            && Region.ValueEquals(other.Region)
            && OddsFormat.ValueEquals(other.OddsFormat)
            && ProcessedAt.ValueEquals(other.ProcessedAt)
            && LastSeen.ValueEquals(other.LastSeen)
            && Count.ValueEquals(other.Count)
            && Version.ValueEquals(other.Version)
            && NextCursor.ValueEquals(other.NextCursor)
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
        hash.AddValue(LastSeen);
        hash.AddValue(Count);
        hash.AddValue(Version);
        hash.AddValue(NextCursor);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
