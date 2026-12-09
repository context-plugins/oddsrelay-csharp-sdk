using System;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Models;

namespace Oddsrelay.Models;

public record V2HistoricalEventsOdds404ErrorGetHistoricalEventOdds
{
    [JsonPropertyName("error")]
    public required Error4 Error
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
