using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Extensions;
using Oddsrelay.Core.Models;

namespace Oddsrelay.Models;

public record Sport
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

    [JsonPropertyName("regions")]
    public required IReadOnlyList<string> Regions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Market keys seen under it on the matched boards.
    /// </summary>
    [JsonPropertyName("markets")]
    public required IReadOnlyList<string> Markets
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Sport? other)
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
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
