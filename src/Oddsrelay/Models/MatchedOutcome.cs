using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Extensions;
using Oddsrelay.Core.Models;
using Oddsrelay.Models.AnyOf;

namespace Oddsrelay.Models;

public record MatchedOutcome
{
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The line, on line markets.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("point")]
    public double? Point { get; init; }

    /// <summary>
    /// Best price first.
    /// </summary>
    [JsonPropertyName("back")]
    public required IReadOnlyList<Back> Back
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Lowest price first. An array of exchange offers; on <c>each-way</c> and <c>extra-place</c> an object <c>{win, place}</c> of two such arrays; absent on <c>dutching</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lay")]
    public LayMatchedOutcomeOneOf? Lay { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MatchedOutcome? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Point.ValueEquals(other.Point)
            && Back.ValueEquals(other.Back)
            && Lay.ValueEquals(other.Lay)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Point);
        hash.AddValue(Back);
        hash.AddValue(Lay);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
