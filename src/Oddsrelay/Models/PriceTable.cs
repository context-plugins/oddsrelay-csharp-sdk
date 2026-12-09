using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Extensions;
using Oddsrelay.Core.Models;

namespace Oddsrelay.Models;

/// <summary>
/// The price table the feed prices every call from, byte for byte. A call costs max(1, ceil(whole x each named filter's points / 100)).
/// </summary>
public record PriceTable
{
    [JsonPropertyName("rate_card")]
    public required string RateCard
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("provisional")]
    public bool? Provisional { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("captured_at")]
    public string? CapturedAt { get; init; }

    [JsonPropertyName("recent")]
    public required Recent Recent
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("regions")]
    public required IReadOnlyDictionary<string, JsonElement> Regions
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PriceTable? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RateCard.ValueEquals(other.RateCard)
            && Provisional.ValueEquals(other.Provisional)
            && CapturedAt.ValueEquals(other.CapturedAt)
            && Recent.ValueEquals(other.Recent)
            && Regions.ValueEquals(other.Regions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RateCard);
        hash.AddValue(Provisional);
        hash.AddValue(CapturedAt);
        hash.AddValue(Recent);
        hash.AddValue(Regions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
