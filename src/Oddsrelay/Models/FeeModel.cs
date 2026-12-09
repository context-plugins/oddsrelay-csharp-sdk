using System.Text.Json.Serialization;
using Oddsrelay.Core.Models;
using Oddsrelay.Core.Validation.Attributes;

namespace Oddsrelay.Models;

public record FeeModel
{
    [JsonPropertyName("type")]
    public string Type { get; } = "quadratic";

    [JsonPropertyName("taker_coef")]
    [Minimum(0.0)]
    public required double TakerCoef { get; init; }

    [JsonPropertyName("maker_coef")]
    [Minimum(0.0)]
    public required double MakerCoef { get; init; }

    [JsonPropertyName("multiplier")]
    [Minimum(0.0)]
    public required double Multiplier { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
