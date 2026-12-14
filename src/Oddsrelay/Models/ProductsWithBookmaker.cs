using System;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Models;
using Oddsrelay.Models.Enums;

namespace Oddsrelay.Models;

public record ProductsWithBookmaker
{
    /// <summary>
    /// Venue key, bookmakers then exchanges.
    /// </summary>
    [JsonPropertyName("bookmaker")]
    public required string Bookmaker
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Sport key base.
    /// </summary>
    [JsonPropertyName("sport")]
    public required string Sport
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// <c>live</c>: we are publishing odds for this venue and sport right now. <c>interrupted_24h</c>: we are not — no rows at this instant, or the venue's feed is interrupted now; it was publishing within the last 24 hours, which is why it is listed at all.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusProducts Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
