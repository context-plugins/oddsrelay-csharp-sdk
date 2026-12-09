using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Extensions;
using Oddsrelay.Core.Models;
using Oddsrelay.Models.Enums;

namespace Oddsrelay.Models;

public record Key
{
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("kind")]
    public required Kind Kind
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("products")]
    public required IReadOnlyList<string> Products
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("regions")]
    public required IReadOnlyList<string> Regions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("token_cap")]
    public required string? TokenCap { get; init; }

    [JsonPropertyName("tokens_used")]
    public required string? TokensUsed { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Key? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Kind.ValueEquals(other.Kind)
            && Products.ValueEquals(other.Products)
            && Regions.ValueEquals(other.Regions)
            && TokenCap.ValueEquals(other.TokenCap)
            && TokensUsed.ValueEquals(other.TokensUsed)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Kind);
        hash.AddValue(Products);
        hash.AddValue(Regions);
        hash.AddValue(TokenCap);
        hash.AddValue(TokensUsed);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
