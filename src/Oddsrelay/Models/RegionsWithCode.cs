using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Extensions;
using Oddsrelay.Core.Models;
using Oddsrelay.Models.Enums;

namespace Oddsrelay.Models;

public record RegionsWithCode
{
    [JsonPropertyName("code")]
    public required string Code
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("requestable")]
    public required bool Requestable { get; init; }

    /// <summary>
    /// Bookmakers with rows now.
    /// </summary>
    [JsonPropertyName("bookmakers")]
    public required int Bookmakers { get; init; }

    [JsonPropertyName("exchanges")]
    public required IReadOnlyList<string> Exchanges
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("matched_coverage")]
    public required bool MatchedCoverage { get; init; }

    [JsonPropertyName("coverage_model")]
    public required CoverageModel CoverageModel
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("exchange_available")]
    public required bool ExchangeAvailable { get; init; }

    [JsonPropertyName("board")]
    public required Board Board
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RegionsWithCode? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Code.ValueEquals(other.Code)
            && Name.ValueEquals(other.Name)
            && Requestable.ValueEquals(other.Requestable)
            && Bookmakers.ValueEquals(other.Bookmakers)
            && Exchanges.ValueEquals(other.Exchanges)
            && MatchedCoverage.ValueEquals(other.MatchedCoverage)
            && CoverageModel.ValueEquals(other.CoverageModel)
            && ExchangeAvailable.ValueEquals(other.ExchangeAvailable)
            && Board.ValueEquals(other.Board)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Code);
        hash.AddValue(Name);
        hash.AddValue(Requestable);
        hash.AddValue(Bookmakers);
        hash.AddValue(Exchanges);
        hash.AddValue(MatchedCoverage);
        hash.AddValue(CoverageModel);
        hash.AddValue(ExchangeAvailable);
        hash.AddValue(Board);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
