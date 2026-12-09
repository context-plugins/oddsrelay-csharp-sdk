using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Extensions;
using Oddsrelay.Core.Models;
using Oddsrelay.Models.AnyOf;

namespace Oddsrelay.Models;

/// <summary>
/// One change in the lane's ordered log. Apply it by replacing your row for <c>event.id</c> with <c>event</c> whenever its <c>seq</c> is above your row's, whatever <c>change</c> says.
/// </summary>
public record EventChange
{
    /// <summary>
    /// The change's position in its lane's log, dense and increasing.
    /// </summary>
    [JsonPropertyName("seq")]
    public required int Seq { get; init; }

    /// <summary>
    /// The raw board publish instant at which the change was written: second-precision ISO-8601 UTC, or epoch seconds under <c>dateFormat=unix</c>. When the evidence happened is <c>event.state_since</c>.
    /// </summary>
    [JsonPropertyName("at")]
    public required At At
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// What changed: <c>listed</c> (first seen; <c>scheduled</c>, or <c>started</c> when first seen in play), <c>kickoff</c> (a new kick-off held 60 s; <c>from_commence_time</c> is the old one), <c>descriptors</c> (a public field moved; <c>from_descriptors</c> holds the old values), <c>started</c>, <c>gone</c>, <c>returned</c> (back to <c>scheduled</c>), <c>merged</c>, <c>unmerged</c> (a merge undone: the id is its own fixture again), <c>split</c> (<c>split_to</c> or <c>split_from</c>), <c>regions</c> (<c>regions_added</c>, <c>regions_removed</c>). More values may follow: apply a change you do not know exactly like one you do.
    /// </summary>
    [JsonPropertyName("change")]
    public required string Change
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// <c>at</c> in epoch milliseconds, whatever <c>dateFormat</c> says.
    /// </summary>
    [JsonPropertyName("board_version")]
    public required int BoardVersion { get; init; }

    /// <summary>
    /// <c>kickoff</c> changes only: the kick-off before the change.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("from_commence_time")]
    public FromCommenceTime? FromCommenceTime { get; init; }

    /// <summary>
    /// <c>descriptors</c> changes only: the previous values of the fields that changed, by name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("from_descriptors")]
    public IReadOnlyDictionary<string, JsonElement>? FromDescriptors
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// <c>split</c> changes only, on the old id: the separate fixture split off it.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("split_to")]
    public string? SplitTo { get; init; }

    /// <summary>
    /// <c>split</c> changes only, on the new id: the id it was split from.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("split_from")]
    public string? SplitFrom { get; init; }

    /// <summary>
    /// <c>regions</c> changes only: the codes that joined <c>regions</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("regions_added")]
    public IReadOnlyList<string>? RegionsAdded { get; init; }

    /// <summary>
    /// <c>regions</c> changes only: the codes that left <c>regions</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("regions_removed")]
    public IReadOnlyList<string>? RegionsRemoved { get; init; }

    [JsonPropertyName("event")]
    public required EventEventChange Event
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EventChange? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Seq.ValueEquals(other.Seq)
            && At.ValueEquals(other.At)
            && Change.ValueEquals(other.Change)
            && BoardVersion.ValueEquals(other.BoardVersion)
            && FromCommenceTime.ValueEquals(other.FromCommenceTime)
            && FromDescriptors.ValueEquals(other.FromDescriptors)
            && SplitTo.ValueEquals(other.SplitTo)
            && SplitFrom.ValueEquals(other.SplitFrom)
            && RegionsAdded.ValueEquals(other.RegionsAdded)
            && RegionsRemoved.ValueEquals(other.RegionsRemoved)
            && Event.ValueEquals(other.Event)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Seq);
        hash.AddValue(At);
        hash.AddValue(Change);
        hash.AddValue(BoardVersion);
        hash.AddValue(FromCommenceTime);
        hash.AddValue(FromDescriptors);
        hash.AddValue(SplitTo);
        hash.AddValue(SplitFrom);
        hash.AddValue(RegionsAdded);
        hash.AddValue(RegionsRemoved);
        hash.AddValue(Event);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
