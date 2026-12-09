using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Extensions;
using Oddsrelay.Core.Models;
using Oddsrelay.Models.AnyOf;
using Oddsrelay.Models.Enums;

namespace Oddsrelay.Models;

/// <summary>
/// One event's state in the register: its fate, judged across every venue we read, and what identifies it.
/// </summary>
public record EventState
{
    /// <summary>
    /// The event id, the same as on every route.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("state")]
    public required State State
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Null on every row for now. Values may follow, such as <c>rescheduled</c>, <c>cancelled</c>, <c>abandoned</c>, <c>unconfirmed</c>, <c>duplicate</c> and <c>replaced</c>: ignore a value you do not know.
    /// </summary>
    [JsonPropertyName("reason")]
    public required string? Reason { get; init; }

    /// <summary>
    /// When the evidence for the current state happened (<c>listed</c>/<c>returned</c>: the sighting; <c>started</c>: the in-play sighting or the kick-off plus K; <c>gone</c>: the last pre-match sighting; <c>merged</c>: the identity build that merged it). Second-precision ISO-8601 UTC, or epoch seconds under <c>dateFormat=unix</c>.
    /// </summary>
    [JsonPropertyName("state_since")]
    public required StateSince StateSince
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// <c>merged</c> only: the final surviving id (never itself merged); else null.
    /// </summary>
    [JsonPropertyName("merged_into")]
    public required string? MergedInto { get; init; }

    /// <summary>
    /// As on raw for this id.
    /// </summary>
    [JsonPropertyName("sport_key")]
    public required string? SportKey { get; init; }

    /// <summary>
    /// As on raw for this id.
    /// </summary>
    [JsonPropertyName("sport_title")]
    public required string? SportTitle { get; init; }

    /// <summary>
    /// As on raw for this id; null on races and where no competition is identified.
    /// </summary>
    [JsonPropertyName("competition_key")]
    public required string? CompetitionKey { get; init; }

    /// <summary>
    /// Null for races and teamless events.
    /// </summary>
    [JsonPropertyName("home_team")]
    public required string? HomeTeam { get; init; }

    /// <summary>
    /// Null for races and teamless events.
    /// </summary>
    [JsonPropertyName("away_team")]
    public required string? AwayTeam { get; init; }

    /// <summary>
    /// The course, races only; else null.
    /// </summary>
    [JsonPropertyName("venue")]
    public required string? Venue { get; init; }

    /// <summary>
    /// Teamless non-race events only (an outright's name); else null.
    /// </summary>
    [JsonPropertyName("event_name")]
    public required string? EventName { get; init; }

    /// <summary>
    /// Raw's served kick-off for the id (races included): second-precision ISO-8601 UTC, or epoch seconds under <c>dateFormat=unix</c>.
    /// </summary>
    [JsonPropertyName("commence_time")]
    public required CommenceTimeEventState CommenceTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Every id ever merged into this one, directly or through a chain, sorted; never its own id.
    /// </summary>
    [JsonPropertyName("previous_ids")]
    public required IReadOnlyList<string> PreviousIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The region codes whose venues listed it in the last 30 minutes, sorted; in region <c>uk</c> it is always <c>["uk"]</c> once the event is listed (the 30 minutes apply to the other codes). Never hide an event because a code left this list: an event belongs, for its whole life, to every region whose reply lists it.
    /// </summary>
    [JsonPropertyName("regions")]
    public required IReadOnlyList<string> Regions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// When the register first saw the id: second-precision ISO-8601 UTC, or epoch seconds under <c>dateFormat=unix</c>.
    /// </summary>
    [JsonPropertyName("first_seen")]
    public required FirstSeen FirstSeen
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The seq of the last change written for this id in its lane (0 for a row recorded without one). Keep it: a change with a higher seq replaces the row.
    /// </summary>
    [JsonPropertyName("seq")]
    public required int Seq { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EventState? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && State.ValueEquals(other.State)
            && Reason.ValueEquals(other.Reason)
            && StateSince.ValueEquals(other.StateSince)
            && MergedInto.ValueEquals(other.MergedInto)
            && SportKey.ValueEquals(other.SportKey)
            && SportTitle.ValueEquals(other.SportTitle)
            && CompetitionKey.ValueEquals(other.CompetitionKey)
            && HomeTeam.ValueEquals(other.HomeTeam)
            && AwayTeam.ValueEquals(other.AwayTeam)
            && Venue.ValueEquals(other.Venue)
            && EventName.ValueEquals(other.EventName)
            && CommenceTime.ValueEquals(other.CommenceTime)
            && PreviousIds.ValueEquals(other.PreviousIds)
            && Regions.ValueEquals(other.Regions)
            && FirstSeen.ValueEquals(other.FirstSeen)
            && Seq.ValueEquals(other.Seq)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(State);
        hash.AddValue(Reason);
        hash.AddValue(StateSince);
        hash.AddValue(MergedInto);
        hash.AddValue(SportKey);
        hash.AddValue(SportTitle);
        hash.AddValue(CompetitionKey);
        hash.AddValue(HomeTeam);
        hash.AddValue(AwayTeam);
        hash.AddValue(Venue);
        hash.AddValue(EventName);
        hash.AddValue(CommenceTime);
        hash.AddValue(PreviousIds);
        hash.AddValue(Regions);
        hash.AddValue(FirstSeen);
        hash.AddValue(Seq);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
