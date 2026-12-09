using System.Text.Json.Serialization;
using Oddsrelay.Core.Models;
using Oddsrelay.Core.Validation.Attributes;

namespace Oddsrelay.Models;

public record FeeModel1
{
    [JsonPropertyName("type")]
    public string Type { get; } = "live_only";

    [JsonPropertyName("coef")]
    [Minimum(0.0)]
    public required double Coef { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
