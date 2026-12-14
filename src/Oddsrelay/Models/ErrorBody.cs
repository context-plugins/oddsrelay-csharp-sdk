using System;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Models;

namespace Oddsrelay.Models;

/// <summary>
/// Every JSON 4xx and 5xx this API writes.
/// </summary>
public record ErrorBody
{
    [JsonPropertyName("error")]
    public required ErrorErrorBody Error
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
