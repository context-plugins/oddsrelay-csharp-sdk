using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Extensions;
using Oddsrelay.Core.Models;
using Oddsrelay.Models.AnyOf;

namespace Oddsrelay.Models;

public record Spotlight
{
    [JsonPropertyName("region")]
    public required string Region
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// ISO-8601 UTC, whole seconds: the older board's <c>processed_at</c>, or the reply's own time when no board is held.
    /// </summary>
    [JsonPropertyName("generated_at")]
    public required string GeneratedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Null when no set passes.
    /// </summary>
    [JsonPropertyName("arb")]
    public required Arb Arb
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("pairs")]
    [MaxLength(5)]
    public required IReadOnlyList<SpotlightPair> Pairs
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Spotlight? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Region.ValueEquals(other.Region)
            && GeneratedAt.ValueEquals(other.GeneratedAt)
            && Arb.ValueEquals(other.Arb)
            && Pairs.ValueEquals(other.Pairs)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Region);
        hash.AddValue(GeneratedAt);
        hash.AddValue(Arb);
        hash.AddValue(Pairs);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
