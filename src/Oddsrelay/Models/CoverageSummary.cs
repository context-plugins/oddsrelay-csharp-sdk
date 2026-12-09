using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Extensions;
using Oddsrelay.Core.Models;

namespace Oddsrelay.Models;

/// <summary>
/// The keyless view.
/// </summary>
public record CoverageSummary
{
    [JsonPropertyName("region")]
    public required string Region
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("generated_at")]
    public required string GeneratedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("products")]
    public required IReadOnlyDictionary<string, IReadOnlyDictionary<string, JsonElement>> Products
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// Per product the region serves, the market keys it carries, sorted: each one a value that product's <c>markets</c> filter takes while this document is current (2up, each-way, extra-place and bog carry one each). A key under one product and not another is 400 <c>unknown_market</c> on the other's route when that route does not know it, naming the products that carry it in <c>products</c>.
    /// </summary>
    [JsonPropertyName("markets")]
    public required IReadOnlyDictionary<string, JsonElement> Markets
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CoverageSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Region.ValueEquals(other.Region)
            && GeneratedAt.ValueEquals(other.GeneratedAt)
            && Products.ValueEquals(other.Products)
            && Markets.ValueEquals(other.Markets)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Region);
        hash.AddValue(GeneratedAt);
        hash.AddValue(Products);
        hash.AddValue(Markets);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
