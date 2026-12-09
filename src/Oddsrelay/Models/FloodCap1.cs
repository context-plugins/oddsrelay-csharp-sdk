using System.Text.Json.Serialization;
using Oddsrelay.Core.Models;

namespace Oddsrelay.Models;

/// <summary>
/// This account's flood cap: the requests it may make per 10 seconds and per minute (a dashboard key: its own, separate bucket). Accounts can hold different caps; this is yours.
/// </summary>
public record FloodCap1
{
    [JsonPropertyName("per_10s")]
    public required int Per10S { get; init; }

    [JsonPropertyName("per_min")]
    public required int PerMin { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
