using System;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Models;
using Oddsrelay.Models.AnyOf;

namespace Oddsrelay.Models;

public record TokensVariantIjdflb
{
    [JsonPropertyName("used")]
    public required int? Used { get; init; }

    [JsonPropertyName("remaining")]
    public required Remaining Remaining
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("limit")]
    public required Limit Limit
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// When the pool resets; on a trial, the trial's end when that comes first.
    /// </summary>
    [JsonPropertyName("resets_at")]
    public required string? ResetsAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
