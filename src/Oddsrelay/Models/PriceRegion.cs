using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Extensions;
using Oddsrelay.Core.Models;

namespace Oddsrelay.Models;

/// <summary>
/// One region's prices: every product's whole-call points and the points of each filter that narrows it, and, when historical odds are sold there, their prices.
/// </summary>
public record PriceRegion
{
    /// <summary>
    /// Per product slug: <c>whole</c> (a positive integer: the whole call's points) and <c>dims</c> (the filters that narrow its price).
    /// </summary>
    [JsonPropertyName("products")]
    public required IReadOnlyDictionary<string, JsonElement> Products
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// Per product slug and filter (<c>dims</c>): each value's points.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("points")]
    public IReadOnlyDictionary<string, JsonElement>? Points
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("historical")]
    public Historical? Historical { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PriceRegion? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Products.ValueEquals(other.Products)
            && Points.ValueEquals(other.Points)
            && Historical.ValueEquals(other.Historical)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Products);
        hash.AddValue(Points);
        hash.AddValue(Historical);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
