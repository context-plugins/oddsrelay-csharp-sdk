using System;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Models;

namespace Oddsrelay.Models;

public record Error429ErrorOddsRelayDiscoveryApi
{
    [JsonPropertyName("error")]
    public required ErrorWithCodeAsCode Error
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
