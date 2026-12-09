using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Extensions;
using Oddsrelay.Core.Models;

namespace Oddsrelay.Models;

public record Meta2
{
    [JsonPropertyName("feed_type")]
    public string FeedType { get; } = "historical_event";

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("region")]
    public string? Region { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("odds_format")]
    public string? OddsFormat { get; init; }

    [JsonPropertyName("event_id")]
    public required string EventId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The event and every id merged with it.
    /// </summary>
    [JsonPropertyName("ids")]
    public required IReadOnlyList<string> Ids
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sport_key")]
    public string? SportKey { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sport_title")]
    public string? SportTitle { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("commence_time")]
    public string? CommenceTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("home_team")]
    public string? HomeTeam { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("away_team")]
    public string? AwayTeam { get; init; }

    /// <summary>
    /// Racing (horse and greyhound): the course, e.g. <c>Cheltenham</c>, <c>Doomben (AUS)</c>. Present only on a race. The same string on every route that serves this id (<c>/v2/odds/raw</c>, <c>/v2/odds/event/{id}</c>, the matched boards, <c>/v2/events</c>, <c>/v2/historical</c>), kept under the id while any bookmaker still lists the race under that spelling. One string per course (since 2026-11-14): its country tag in one spelling — <c>(AUS)</c>, <c>(US)</c>, <c>(NZL)</c>, <c>(HK)</c>, <c>(JPN)</c>… — an overseas course tagged even when no bookmaker tags it (<c>Fukushima (JPN)</c>, <c>Woodbine (CAN)</c>), a UK or Irish course plain; a greyhound meeting's words dropped (<c>Hove</c>, not <c>Hove Bags</c>). An ante-post market carries its festival's course (<c>Cheltenham</c>), or none, and its category as <c>event_name</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("venue")]
    public string? Venue { get; init; }

    /// <summary>
    /// An event with no two teams that is not a race (a golf tournament, an outright, a special): its name, e.g. <c>Austin Championship 2026</c>. Present only on such an event; the same string on every route that serves this id. A race (horse or greyhound) carries <c>venue</c> instead; the matched boards alone keep a greyhound race's served <c>event_name</c> (<c>21:04 Central Park</c>).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("event_name")]
    public string? EventName { get; init; }

    [JsonPropertyName("from")]
    public required string From
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("to")]
    public required string To
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("count")]
    public required int Count { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("version")]
    public string? Version { get; init; }

    [JsonPropertyName("next_cursor")]
    public required string? NextCursor { get; init; }

    [JsonPropertyName("historical")]
    public required bool Historical { get; init; }

    /// <summary>
    /// Recording gaps read on this page: prices are unknown from a gap until the event's next row.
    /// </summary>
    [JsonPropertyName("gaps")]
    public required IReadOnlyList<Gap> Gaps
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Meta2? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FeedType.ValueEquals(other.FeedType)
            && Region.ValueEquals(other.Region)
            && OddsFormat.ValueEquals(other.OddsFormat)
            && EventId.ValueEquals(other.EventId)
            && Ids.ValueEquals(other.Ids)
            && SportKey.ValueEquals(other.SportKey)
            && SportTitle.ValueEquals(other.SportTitle)
            && CommenceTime.ValueEquals(other.CommenceTime)
            && HomeTeam.ValueEquals(other.HomeTeam)
            && AwayTeam.ValueEquals(other.AwayTeam)
            && Venue.ValueEquals(other.Venue)
            && EventName.ValueEquals(other.EventName)
            && From.ValueEquals(other.From)
            && To.ValueEquals(other.To)
            && Count.ValueEquals(other.Count)
            && Version.ValueEquals(other.Version)
            && NextCursor.ValueEquals(other.NextCursor)
            && Historical.ValueEquals(other.Historical)
            && Gaps.ValueEquals(other.Gaps)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FeedType);
        hash.AddValue(Region);
        hash.AddValue(OddsFormat);
        hash.AddValue(EventId);
        hash.AddValue(Ids);
        hash.AddValue(SportKey);
        hash.AddValue(SportTitle);
        hash.AddValue(CommenceTime);
        hash.AddValue(HomeTeam);
        hash.AddValue(AwayTeam);
        hash.AddValue(Venue);
        hash.AddValue(EventName);
        hash.AddValue(From);
        hash.AddValue(To);
        hash.AddValue(Count);
        hash.AddValue(Version);
        hash.AddValue(NextCursor);
        hash.AddValue(Historical);
        hash.AddValue(Gaps);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
