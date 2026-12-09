using System;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Models;

namespace Oddsrelay.Models;

public record V2Spotlight404Error
{
    [JsonPropertyName("error")]
    public required Error44 Error
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
