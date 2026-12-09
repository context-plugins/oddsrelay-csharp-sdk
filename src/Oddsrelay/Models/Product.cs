using System;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Models;
using Oddsrelay.Models.Enums;

namespace Oddsrelay.Models;

public record Product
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

    [JsonPropertyName("status")]
    public required Status3 Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
