using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Extensions;
using Oddsrelay.Core.Models;
using Oddsrelay.Models.Enums;

namespace Oddsrelay.Models;

public record StatusOddsRelayServiceApi
{
    [JsonPropertyName("region")]
    public required string Region
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// ISO-8601 UTC, whole seconds.
    /// </summary>
    [JsonPropertyName("generated_at")]
    public required string GeneratedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The products served in the region, in canonical order.
    /// </summary>
    [JsonPropertyName("products")]
    public required IReadOnlyDictionary<string, Products> Products
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StatusOddsRelayServiceApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Region.ValueEquals(other.Region)
            && GeneratedAt.ValueEquals(other.GeneratedAt)
            && Products.ValueEquals(other.Products)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Region);
        hash.AddValue(GeneratedAt);
        hash.AddValue(Products);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
