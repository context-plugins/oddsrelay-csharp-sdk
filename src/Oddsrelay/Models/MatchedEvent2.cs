using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Extensions;
using Oddsrelay.Core.Models;
using Oddsrelay.Models.AnyOf;

namespace Oddsrelay.Models;

/// <summary>
/// One fixture. Ids are opaque and the same on every route: one fixture is one id, and that id never changes for it.
/// </summary>
public record MatchedEvent2
{
    /// <summary>
    /// The event's id: opaque, one per fixture, the same on every route, and never changed once served, whatever its exchanges, spellings or kick-off do next. An id found to name the same fixture as one served earlier is merged into it and listed in that event's <c>previous_ids</c>.
    /// </summary>
    [JsonPropertyName("event_id")]
    public required string EventId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The sport, and the league its venues file the event under (<c>soccer_premier_league</c>; a horse race <c>horse_racing</c>). An event keeps the <c>sport_key</c> and <c>sport_title</c> it was first served with for as long as it is served (one that had no league may gain one once); filter a competition by <c>competition_key</c>. An event whose venues name no competition is served under its sport's catch-all key, the sport's name twice (<c>golf_golf</c>, <c>tennis_tennis</c>, <c>greyhound_racing_greyhound_racing</c>); horse racing is <c>horse_racing</c>.
    /// </summary>
    [JsonPropertyName("sport_key")]
    public required string SportKey
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("sport_title")]
    public required string SportTitle
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The event's COMPETITION: one key per competition, the same on every route that serves the event, built from what its venues call it (<c>sports=&lt;this key&gt;</c> returns the competition whole). Shaped <c>&lt;sport&gt;_&lt;name&gt;</c>, so a sport base still prefixes it. Null when no venue's name for it identifies one competition, and on every racing event. An event keeps the <c>competition_key</c> it was first served with for as long as it is served (a null may become a key once; a key never changes for the event), and a key is never renamed or reused.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("competition_key")]
    public string? CompetitionKey { get; init; }

    /// <summary>
    /// The ids merged into this event: ids served for its fixture before they were found to be one fixture with it, on this board or on <c>/v2/odds/raw</c> (the same list raw serves). Often several for an event many bookmakers list; empty when none were; never this event's own id. Each answers on <c>/v2/odds/event/{id}</c> and in <c>eventIds</c> as this event while this event is on the board, and again if its fixture is listed again within 60 days. Since 2026-11-14.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("previous_ids")]
    public IReadOnlyList<string>? PreviousIds { get; init; }

    [JsonPropertyName("commence_time")]
    public required CommenceTime CommenceTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Team sports.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("home_team")]
    public string? HomeTeam { get; init; }

    /// <summary>
    /// Team sports.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("away_team")]
    public string? AwayTeam { get; init; }

    /// <summary>
    /// An event with no two teams that is not a horse race (a golf tournament, an outright): its name, and an ante-post race market: its category (<c>Ante-Post Cheltenham Festival</c>) — the same string every route serves for this id. A greyhound race keeps, on the matched boards that list one (<c>standard</c>), the name it was first served with — its UK off time and course (<c>21:04 Central Park</c>) — beside <c>venue</c>; <c>/v2/odds/raw</c>, the event route and <c>/v2/events</c> serve a greyhound race's <c>venue</c> alone, as for every race.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("event_name")]
    public string? EventName { get; init; }

    /// <summary>
    /// Racing (horse and greyhound): the course, the same string every route serves for this id. One string per course (since 2026-11-14): its country tag in one spelling — <c>(AUS)</c>, <c>(US)</c>, <c>(NZL)</c>, <c>(HK)</c>, <c>(JPN)</c>… — an overseas course our course table holds tagged even when no bookmaker tags it (<c>Fukushima (JPN)</c>, <c>Woodbine (CAN)</c>; one it does not hold yet keeps the bookmakers' spelling), a UK or Irish course plain, and a greyhound track and a racecourse of one name two courses (<c>The Meadows (AUS)</c> greyhounds, <c>The Meadows (US)</c> harness); a greyhound meeting's words dropped (<c>Hove</c>, not <c>Hove Bags</c>). An ante-post market carries its festival's course (<c>Cheltenham</c>), or none, and its category as <c>event_name</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("venue")]
    public string? Venue { get; init; }

    /// <summary>
    /// <c>inPlay=only</c> only: <c>true</c> when the event's venues show it in play.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("in_play")]
    public bool? InPlay { get; init; }

    [JsonPropertyName("markets")]
    public required IReadOnlyList<Market11> Markets
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MatchedEvent2? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EventId.ValueEquals(other.EventId)
            && SportKey.ValueEquals(other.SportKey)
            && SportTitle.ValueEquals(other.SportTitle)
            && CompetitionKey.ValueEquals(other.CompetitionKey)
            && PreviousIds.ValueEquals(other.PreviousIds)
            && CommenceTime.ValueEquals(other.CommenceTime)
            && HomeTeam.ValueEquals(other.HomeTeam)
            && AwayTeam.ValueEquals(other.AwayTeam)
            && EventName.ValueEquals(other.EventName)
            && Venue.ValueEquals(other.Venue)
            && InPlay.ValueEquals(other.InPlay)
            && Markets.ValueEquals(other.Markets)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EventId);
        hash.AddValue(SportKey);
        hash.AddValue(SportTitle);
        hash.AddValue(CompetitionKey);
        hash.AddValue(PreviousIds);
        hash.AddValue(CommenceTime);
        hash.AddValue(HomeTeam);
        hash.AddValue(AwayTeam);
        hash.AddValue(EventName);
        hash.AddValue(Venue);
        hash.AddValue(InPlay);
        hash.AddValue(Markets);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
