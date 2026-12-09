using System;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Enum;

namespace Oddsrelay.Models.Enums;

/// <summary>
/// <c>removed</c>: the event left the board. <c>in_play</c>: it is in play and on the live partition (<c>inPlay=only</c>); a call with <c>inPlay=include</c> does not list it. <c>merged</c>: found to be the same fixture as <c>merged_into</c>, which now carries it (and lists this id in <c>previous_ids</c>).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Reason2>))]
public sealed class Reason2 : OpenStringEnum<Reason2>
{
    private Reason2(string value) : base(value)
    {
    }

    public static readonly Reason2 Removed = new("removed");

    public static readonly Reason2 InPlay = new("in_play");

    public static readonly Reason2 Merged = new("merged");

    public TResult Match<TResult>(Func<TResult> onRemoved,
        Func<TResult> onInPlay,
        Func<TResult> onMerged,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Removed => onRemoved(),
            _ when this == InPlay => onInPlay(),
            _ when this == Merged => onMerged(),
            _ => otherwise(Value)
        };

    public void Match(Action onRemoved, Action onInPlay, Action onMerged, Action<string> otherwise)
    {
        if (this == Removed) onRemoved();
        else if (this == InPlay) onInPlay();
        else if (this == Merged) onMerged();
        else otherwise(Value);
    }
}
