using System;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Models;
using Oddsrelay.Models.AnyOf;

namespace Oddsrelay.Models;

/// <summary>
/// <c>quote=true</c>: this request's price. Free.
/// </summary>
public record Quote
{
    [JsonPropertyName("cost")]
    public required int Cost { get; init; }

    /// <summary>
    /// Tokens left, <c>unlimited</c>, or null when unknown.
    /// </summary>
    [JsonPropertyName("remaining")]
    public required RemainingQuote Remaining
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("rate_card")]
    public required string RateCard
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
