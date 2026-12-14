using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Extensions;
using Oddsrelay.Core.Models;

namespace Oddsrelay.Models;

public record Regions
{
    [JsonPropertyName("version")]
    public required string Version
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("default_region")]
    public required string DefaultRegion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("regions")]
    public required IReadOnlyList<RegionsWithCode> RegionsValue
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Regions? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Version.ValueEquals(other.Version)
            && DefaultRegion.ValueEquals(other.DefaultRegion)
            && RegionsValue.ValueEquals(other.RegionsValue)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Version);
        hash.AddValue(DefaultRegion);
        hash.AddValue(RegionsValue);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
