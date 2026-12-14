using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Extensions;
using Oddsrelay.Core.Models;
using Oddsrelay.Models.Enums;

namespace Oddsrelay.Models;

public record Health
{
    /// <summary>
    /// <c>degraded</c> when a board is past the age bound (<c>stale_boards</c>) or cannot be served (<c>missing_boards</c>). Still HTTP 200.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusHealth Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("version")]
    public required string Version
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("boards")]
    public required IReadOnlyDictionary<string, Boards> Boards
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stale_boards")]
    public IReadOnlyList<string>? StaleBoards { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("max_board_age_s")]
    public double? MaxBoardAgeS { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("missing_boards")]
    public IReadOnlyList<string>? MissingBoards { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Health? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Status.ValueEquals(other.Status)
            && Version.ValueEquals(other.Version)
            && Boards.ValueEquals(other.Boards)
            && StaleBoards.ValueEquals(other.StaleBoards)
            && MaxBoardAgeS.ValueEquals(other.MaxBoardAgeS)
            && MissingBoards.ValueEquals(other.MissingBoards)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Status);
        hash.AddValue(Version);
        hash.AddValue(Boards);
        hash.AddValue(StaleBoards);
        hash.AddValue(MaxBoardAgeS);
        hash.AddValue(MissingBoards);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
