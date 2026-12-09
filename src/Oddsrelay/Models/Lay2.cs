using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Models;

namespace Oddsrelay.Models;

public record Lay2
{
    [JsonPropertyName("exchange")]
    public required string Exchange
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("price")]
    public required double Price { get; init; }

    [JsonPropertyName("available")]
    public required double Available { get; init; }

    /// <summary>
    /// This venue's page for the event, as the board carries it: https only, left out where the board has none.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("link")]
    [RegularExpression("^https://")]
    public string? Link { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
