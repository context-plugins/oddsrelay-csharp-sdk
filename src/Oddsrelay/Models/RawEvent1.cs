using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Extensions;
using Oddsrelay.Core.Models;
using Oddsrelay.Models.AnyOf;

namespace Oddsrelay.Models;

public record RawEvent1
{
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("cluster_id")]
    public required string? ClusterId { get; init; }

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

    [JsonPropertyName("commence_time")]
    public required CommenceTime CommenceTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("home_team")]
    public required string? HomeTeam { get; init; }

    [JsonPropertyName("away_team")]
    public required string? AwayTeam { get; init; }

    [JsonPropertyName("bookmakers")]
    public required IReadOnlyList<Bookmaker> Bookmakers
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RawEvent1? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && ClusterId.ValueEquals(other.ClusterId)
            && SportKey.ValueEquals(other.SportKey)
            && SportTitle.ValueEquals(other.SportTitle)
            && CommenceTime.ValueEquals(other.CommenceTime)
            && HomeTeam.ValueEquals(other.HomeTeam)
            && AwayTeam.ValueEquals(other.AwayTeam)
            && Bookmakers.ValueEquals(other.Bookmakers)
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
        hash.AddValue(CommenceTime);
        hash.AddValue(HomeTeam);
        hash.AddValue(AwayTeam);
        hash.AddValue(Bookmakers);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
