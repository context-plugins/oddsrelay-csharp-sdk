using System.Text.Json.Serialization;
using Oddsrelay.Core.Models;
using Oddsrelay.Core.Validation.Attributes;

namespace Oddsrelay.Models;

public record FeeModel2
{
    [JsonPropertyName("type")]
    public string Type { get; } = "commission_on_net_winnings";

    [JsonPropertyName("rate")]
    [Minimum(0.0)]
    public required double Rate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
