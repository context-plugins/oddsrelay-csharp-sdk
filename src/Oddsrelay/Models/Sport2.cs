using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Extensions;
using Oddsrelay.Core.Models;

namespace Oddsrelay.Models;

public record Sport2
{
    [JsonPropertyName("key")]
    public required string Key
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("group")]
    public required string Group
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("title")]
    public required string Title
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("description")]
    public required string Description
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("active")]
    public required bool Active { get; init; }

    [JsonPropertyName("has_outrights")]
    public required bool HasOutrights { get; init; }

    /// <summary>
    /// The region codes this row is listed for. A raw-only region's row is its own: a call returns one row per key.
    /// </summary>
    [JsonPropertyName("regions")]
    public required IReadOnlyList<string> Regions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Market keys seen under it on the matched boards; empty for a sport only <c>/v2/odds/raw</c> serves (greyhound racing: raw lists each event's markets).
    /// </summary>
    [JsonPropertyName("markets")]
    public required IReadOnlyList<string> Markets
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The competition this row's <c>key</c> belongs to: the row's own key for a competition's row, the competition an older key wholly belongs to, else null (a key several competitions share). Every competition on a board has a row whose <c>key</c> equals its <c>competition_key</c>. Null on a row says its key's spelling is used by more than one competition (bare <c>Premier League</c>): filter by an event's own <c>competition_key</c> instead.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("competition_key")]
    public string? CompetitionKey { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Sport2? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Key.ValueEquals(other.Key)
            && Group.ValueEquals(other.Group)
            && Title.ValueEquals(other.Title)
            && Description.ValueEquals(other.Description)
            && Active.ValueEquals(other.Active)
            && HasOutrights.ValueEquals(other.HasOutrights)
            && Regions.ValueEquals(other.Regions)
            && Markets.ValueEquals(other.Markets)
            && CompetitionKey.ValueEquals(other.CompetitionKey)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Key);
        hash.AddValue(Group);
        hash.AddValue(Title);
        hash.AddValue(Description);
        hash.AddValue(Active);
        hash.AddValue(HasOutrights);
        hash.AddValue(Regions);
        hash.AddValue(Markets);
        hash.AddValue(CompetitionKey);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
