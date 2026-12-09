using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Extensions;
using Oddsrelay.Core.Models;

namespace Oddsrelay.Models;

public record Venue
{
    [JsonPropertyName("key")]
    public required string Key
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("name")]
    public required string Name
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

    [JsonPropertyName("is_exchange")]
    public required bool IsExchange { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Venue? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Key.ValueEquals(other.Key)
            && Name.ValueEquals(other.Name)
            && Regions.ValueEquals(other.Regions)
            && IsExchange.ValueEquals(other.IsExchange)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Key);
        hash.AddValue(Name);
        hash.AddValue(Regions);
        hash.AddValue(IsExchange);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
