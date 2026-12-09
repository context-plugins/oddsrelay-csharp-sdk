using System.Text.Json.Serialization;
using Oddsrelay.Core.Models;

namespace Oddsrelay.Models;

public record FloodCap
{
    [JsonPropertyName("per_10s")]
    public required int Per10S { get; init; }

    [JsonPropertyName("per_min")]
    public required int PerMin { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
