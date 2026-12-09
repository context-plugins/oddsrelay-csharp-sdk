using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Extensions;
using Oddsrelay.Core.Models;

namespace Oddsrelay.Models;

/// <summary>
/// <c>updatedSince</c> calls only, on the first page (envelope): what LEFT the board since <c>removed_since</c> and is not back on it now (an event or bookmaker back on it with less names the bookmakers and markets that did not come back), after the call's own filters (region, sports, leagues, bookmakers, markets, eventIds, kick-off window). Apply it before <c>data</c>. Times are second-precision UTC, when the board dropped the item. It mirrors the board's own churn — books drop markets and lines all the time (in-play halves, handicap and team-total lines), and a book read late leaves the board until its next read — so an unfiltered few-minute window can name thousands of markets; filters, and polling often, keep it small.
/// </summary>
public record Removed
{
    [JsonPropertyName("events")]
    public required IReadOnlyList<Event1> Events
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("bookmakers")]
    public required IReadOnlyList<Bookmaker2> Bookmakers
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("markets")]
    public required IReadOnlyList<Market3> Markets
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Removed? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Events.ValueEquals(other.Events)
            && Bookmakers.ValueEquals(other.Bookmakers)
            && Markets.ValueEquals(other.Markets)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Events);
        hash.AddValue(Bookmakers);
        hash.AddValue(Markets);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
