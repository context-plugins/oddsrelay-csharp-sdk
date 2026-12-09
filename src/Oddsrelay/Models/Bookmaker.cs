using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Extensions;
using Oddsrelay.Core.Models;
using Oddsrelay.Models.AnyOf;

namespace Oddsrelay.Models;

public record Bookmaker
{
    [JsonPropertyName("key")]
    public required string Key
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

    [JsonPropertyName("region")]
    public required string Region
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The newest <c>last_update</c> of the venue's markets, or later: it also moves when one of its markets is withdrawn, and never goes backwards while the venue stays.
    /// </summary>
    [JsonPropertyName("last_update")]
    public required LastUpdate LastUpdate
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// <c>includeLinks=true</c> only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("link")]
    public string? Link { get; init; }

    [JsonPropertyName("markets")]
    public required IReadOnlyList<Market> Markets
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Bookmaker? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Key.ValueEquals(other.Key)
            && Title.ValueEquals(other.Title)
            && Region.ValueEquals(other.Region)
            && LastUpdate.ValueEquals(other.LastUpdate)
            && Link.ValueEquals(other.Link)
            && Markets.ValueEquals(other.Markets)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Key);
        hash.AddValue(Title);
        hash.AddValue(Region);
        hash.AddValue(LastUpdate);
        hash.AddValue(Link);
        hash.AddValue(Markets);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
