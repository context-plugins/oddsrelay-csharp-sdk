using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Extensions;
using Oddsrelay.Core.Models;
using Oddsrelay.Models.AnyOf;
using Oddsrelay.Models.Enums;

namespace Oddsrelay.Models;

public record Event
{
    [JsonPropertyName("id")]
    public required string Id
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

    [JsonPropertyName("status")]
    public required Status1 Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The matched boards carrying it.
    /// </summary>
    [JsonPropertyName("has_coverage")]
    public required IReadOnlyList<string> HasCoverage
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Event? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && SportKey.ValueEquals(other.SportKey)
            && SportTitle.ValueEquals(other.SportTitle)
            && CommenceTime.ValueEquals(other.CommenceTime)
            && HomeTeam.ValueEquals(other.HomeTeam)
            && AwayTeam.ValueEquals(other.AwayTeam)
            && Status.ValueEquals(other.Status)
            && HasCoverage.ValueEquals(other.HasCoverage)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(SportKey);
        hash.AddValue(SportTitle);
        hash.AddValue(CommenceTime);
        hash.AddValue(HomeTeam);
        hash.AddValue(AwayTeam);
        hash.AddValue(Status);
        hash.AddValue(HasCoverage);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
