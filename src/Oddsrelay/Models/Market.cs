using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Extensions;
using Oddsrelay.Core.Models;
using Oddsrelay.Models.AnyOf;

namespace Oddsrelay.Models;

public record Market
{
    [JsonPropertyName("key")]
    public required string Key
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// When this venue's market last changed, to the second: a price, lay price, <c>available</c> or <c>back_available</c> moved, an outcome appeared or was withdrawn, or the market reached this event from another listing of it (a merge or re-key). It never goes backwards while the market stays. It is when we saw the change, not when the bookmaker made it, and it reaches the board shortly after: overlap <c>updatedSince</c> by 15 s. A venue's rows coming back after a few seconds off the board can move it with no price changed, and so can a restart of our raw service, once: dedupe on content. It is not a heartbeat: a quiet venue's <c>last_update</c> ages while the venue is still read (venue freshness is <c>last_seen</c> in keyed <c>/v2/coverage</c>).
    /// </summary>
    [JsonPropertyName("last_update")]
    public required LastUpdateMarket LastUpdate
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("outcomes")]
    public required IReadOnlyList<RawOutcome> Outcomes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A market sold each-way (<c>outright_winner</c>, golf's <c>outright_winner_ew_&lt;places&gt;</c>, an exchange's <c>outright_each_way</c>; golf, horse and greyhound racing): the places paid. Present only with the venue's each-way terms, beside <c>place_fraction</c> and <c>extra_place</c>; absent on a win-only market.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("places")]
    public int? Places { get; init; }

    /// <summary>
    /// The place terms as a fraction of the win odds (<c>1/5</c> is 0.2), as on the each-way board.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("place_fraction")]
    public double? PlaceFraction { get; init; }

    /// <summary>
    /// <c>true</c> when the venue pays more places on this market than its standard terms for the event (an extra-places offer).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("extra_place")]
    public bool? ExtraPlace { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Market? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Key.ValueEquals(other.Key)
            && LastUpdate.ValueEquals(other.LastUpdate)
            && Outcomes.ValueEquals(other.Outcomes)
            && Places.ValueEquals(other.Places)
            && PlaceFraction.ValueEquals(other.PlaceFraction)
            && ExtraPlace.ValueEquals(other.ExtraPlace)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Key);
        hash.AddValue(LastUpdate);
        hash.AddValue(Outcomes);
        hash.AddValue(Places);
        hash.AddValue(PlaceFraction);
        hash.AddValue(ExtraPlace);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
