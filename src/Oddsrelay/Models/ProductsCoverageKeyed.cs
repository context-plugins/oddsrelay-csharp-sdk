using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Extensions;
using Oddsrelay.Core.Models;

namespace Oddsrelay.Models;

public record ProductsCoverageKeyed
{
    [JsonPropertyName("bookmakers")]
    public required IReadOnlyList<BookmakerOddsRelayServiceApi> Bookmakers
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("exchanges")]
    public required IReadOnlyList<Exchange> Exchanges
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ProductsCoverageKeyed? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Bookmakers.ValueEquals(other.Bookmakers)
            && Exchanges.ValueEquals(other.Exchanges)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Bookmakers);
        hash.AddValue(Exchanges);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
