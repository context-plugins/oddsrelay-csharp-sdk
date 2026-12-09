using System;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Models;
using Oddsrelay.Models.AnyOf;
using Oddsrelay.Models.Enums;

namespace Oddsrelay.Models;

public record Event1
{
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// When the board dropped it: ISO-8601 UTC, or epoch seconds under <c>dateFormat=unix</c>.
    /// </summary>
    [JsonPropertyName("at")]
    public required AtBookmaker2 At
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("reason")]
    public required Reason2 Reason
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// <c>merged</c> only: the surviving event id.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("merged_into")]
    public string? MergedInto { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
