using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Extensions;
using Oddsrelay.Core.Models;
using Oddsrelay.Models.AnyOf;

namespace Oddsrelay.Models;

public record RawEvent2
{
    /// <summary>
    /// The event's id: opaque, one per fixture, the same on every route, and never changed once served, whatever its exchanges, spellings or kick-off do next. An id found to name the same fixture as one served earlier is merged into it and listed in that event's <c>previous_ids</c>.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("cluster_id")]
    public required string? ClusterId { get; init; }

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
    /// The ids merged into this event: ids served for its fixture before they were found to be one fixture with it. Often several for an event many bookmakers list; empty when none were; never this event's own id. Each answers on <c>/v2/odds/event/{id}</c> and in <c>eventIds</c> as this event while this event is on the board, and again if its fixture is listed again within 60 days.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("previous_ids")]
    public IReadOnlyList<string>? PreviousIds { get; init; }

    /// <summary>
    /// The kick-off (UTC). It moves when the fixture is rescheduled: it follows the exchange where one lists the event, else most bookmakers.
    /// </summary>
    [JsonPropertyName("commence_time")]
    public required CommenceTimeEvent2 CommenceTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Team sports: the side, kept under the id while any bookmaker still lists it that way (home and away never swap while one lists them in that order). Null on a race (see <c>venue</c>) and on an event with no two teams (see <c>event_name</c>).
    /// </summary>
    [JsonPropertyName("home_team")]
    public required string? HomeTeam { get; init; }

    /// <summary>
    /// Team sports: the side, kept under the id while any bookmaker still lists it that way (home and away never swap while one lists them in that order). Null on a race (see <c>venue</c>) and on an event with no two teams (see <c>event_name</c>).
    /// </summary>
    [JsonPropertyName("away_team")]
    public required string? AwayTeam { get; init; }

    /// <summary>
    /// Racing (horse and greyhound): the course, e.g. <c>Cheltenham</c>, <c>Doomben (AUS)</c>. Present only on a race. The same string on every route that serves this id (<c>/v2/odds/raw</c>, <c>/v2/odds/event/{id}</c>, the matched boards, <c>/v2/events</c>, <c>/v2/historical</c>), kept under the id while any bookmaker still lists the race under that spelling. One string per course (since 2026-11-14): its country tag in one spelling — <c>(AUS)</c>, <c>(US)</c>, <c>(NZL)</c>, <c>(HK)</c>, <c>(JPN)</c>… — an overseas course our course table holds tagged even when no bookmaker tags it (<c>Fukushima (JPN)</c>, <c>Woodbine (CAN)</c>; one it does not hold yet keeps the bookmakers' spelling), a UK or Irish course plain, and a greyhound track and a racecourse of one name two courses (<c>The Meadows (AUS)</c> greyhounds, <c>The Meadows (US)</c> harness); a greyhound meeting's words dropped (<c>Hove</c>, not <c>Hove Bags</c>). An ante-post market carries its festival's course (<c>Cheltenham</c>), or none, and its category as <c>event_name</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("venue")]
    public string? Venue { get; init; }

    /// <summary>
    /// An event with no two teams that is not a race (a golf tournament, an outright, a special): its name, e.g. <c>Austin Championship 2026</c>; and an ante-post race market: its category (<c>Ante-Post Cheltenham Festival</c>), beside its festival's course as <c>venue</c> when it names one. Present only on such an event; the same string on every route that serves this id. Any other race (horse or greyhound) carries <c>venue</c> alone, except that a greyhound race a matched board lists (<c>standard</c>) keeps there the name it was first served with (<c>21:04 Central Park</c>) beside <c>venue</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("event_name")]
    public string? EventName { get; init; }

    [JsonPropertyName("bookmakers")]
    public required IReadOnlyList<Bookmaker> Bookmakers
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// <c>inPlay=include</c> or <c>only</c> only: <c>true</c> when the event's venues show it in play.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("in_play")]
    public bool? InPlay { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RawEvent2? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && ClusterId.ValueEquals(other.ClusterId)
            && SportKey.ValueEquals(other.SportKey)
            && SportTitle.ValueEquals(other.SportTitle)
            && CompetitionKey.ValueEquals(other.CompetitionKey)
            && PreviousIds.ValueEquals(other.PreviousIds)
            && CommenceTime.ValueEquals(other.CommenceTime)
            && HomeTeam.ValueEquals(other.HomeTeam)
            && AwayTeam.ValueEquals(other.AwayTeam)
            && Venue.ValueEquals(other.Venue)
            && EventName.ValueEquals(other.EventName)
            && Bookmakers.ValueEquals(other.Bookmakers)
            && InPlay.ValueEquals(other.InPlay)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(ClusterId);
        hash.AddValue(SportKey);
        hash.AddValue(SportTitle);
        hash.AddValue(CompetitionKey);
        hash.AddValue(PreviousIds);
        hash.AddValue(CommenceTime);
        hash.AddValue(HomeTeam);
        hash.AddValue(AwayTeam);
        hash.AddValue(Venue);
        hash.AddValue(EventName);
        hash.AddValue(Bookmakers);
        hash.AddValue(InPlay);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
