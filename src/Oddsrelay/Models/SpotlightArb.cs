using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Extensions;
using Oddsrelay.Core.Models;

namespace Oddsrelay.Models;

public record SpotlightArb
{
    [JsonPropertyName("event_id")]
    public required string EventId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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

    [JsonPropertyName("home_team")]
    public required string HomeTeam
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("away_team")]
    public required string AwayTeam
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// ISO-8601 UTC.
    /// </summary>
    [JsonPropertyName("commence_time")]
    public required string CommenceTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("market")]
    public string Market { get; } = "h2h";

    /// <summary>
    /// Home, <c>Draw</c>, away.
    /// </summary>
    [JsonPropertyName("legs")]
    [MinLength(3)]
    [MaxLength(3)]
    public required IReadOnlyList<Leg> Legs
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// 100 / Σ(1 / price), two places.
    /// </summary>
    [JsonPropertyName("rating")]
    public required double Rating { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SpotlightArb? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EventId.ValueEquals(other.EventId)
            && SportKey.ValueEquals(other.SportKey)
            && SportTitle.ValueEquals(other.SportTitle)
            && HomeTeam.ValueEquals(other.HomeTeam)
            && AwayTeam.ValueEquals(other.AwayTeam)
            && CommenceTime.ValueEquals(other.CommenceTime)
            && Market.ValueEquals(other.Market)
            && Legs.ValueEquals(other.Legs)
            && Rating.ValueEquals(other.Rating)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EventId);
        hash.AddValue(SportKey);
        hash.AddValue(SportTitle);
        hash.AddValue(HomeTeam);
        hash.AddValue(AwayTeam);
        hash.AddValue(CommenceTime);
        hash.AddValue(Market);
        hash.AddValue(Legs);
        hash.AddValue(Rating);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
