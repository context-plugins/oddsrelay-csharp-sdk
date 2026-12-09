using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Extensions;
using Oddsrelay.Core.Models;
using Oddsrelay.Models.AnyOf;

namespace Oddsrelay.Models;

public record Market2
{
    [JsonPropertyName("key")]
    public required string Key
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// When this venue's market last changed (second precision): a price, a lay price or <c>available</c> moved, or a row appeared, including a venue's rows coming back after a few seconds off the board (see the Freshness note). A service restart can also move it once with nothing changed: dedupe on content. It is not a heartbeat: a quiet venue's <c>last_update</c> ages while the venue is still read (venue freshness is <c>last_seen</c> in keyed <c>/v2/coverage</c>).
    /// </summary>
    [JsonPropertyName("last_update")]
    public required LastUpdateMarket2 LastUpdate
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("outcomes")]
    public required IReadOnlyList<RawOutcome1> Outcomes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Market2? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Key.ValueEquals(other.Key)
            && LastUpdate.ValueEquals(other.LastUpdate)
            && Outcomes.ValueEquals(other.Outcomes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Key);
        hash.AddValue(LastUpdate);
        hash.AddValue(Outcomes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
