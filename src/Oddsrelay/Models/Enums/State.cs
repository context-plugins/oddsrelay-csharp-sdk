using System;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Enum;

namespace Oddsrelay.Models.Enums;

/// <summary>
/// <c>scheduled</c>: not known to be over or withdrawn (it may have no prices right now: raw answers that). <c>started</c>: pre-match is over (in play seen, or its kick-off plus K reached with no venue listing it pre-match); not a claim it was played, and it returns to <c>scheduled</c> (<c>returned</c>) if venues list it pre-match again. <c>gone</c>: withdrawn before kick-off by every venue that listed it, confirmed; not issued yet (the changelog dates its start). <c>merged</c>: a duplicate of <c>merged_into</c>, always the final survivor; it can be undone (<c>unmerged</c>).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<State>))]
public sealed class State : OpenStringEnum<State>
{
    private State(string value) : base(value)
    {
    }

    public static readonly State Scheduled = new("scheduled");

    public static readonly State Started = new("started");

    public static readonly State Gone = new("gone");

    public static readonly State Merged = new("merged");

    public TResult Match<TResult>(Func<TResult> onScheduled,
        Func<TResult> onStarted,
        Func<TResult> onGone,
        Func<TResult> onMerged,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Scheduled => onScheduled(),
            _ when this == Started => onStarted(),
            _ when this == Gone => onGone(),
            _ when this == Merged => onMerged(),
            _ => otherwise(Value)
        };

    public void Match(Action onScheduled, Action onStarted, Action onGone, Action onMerged, Action<string> otherwise)
    {
        if (this == Scheduled) onScheduled();
        else if (this == Started) onStarted();
        else if (this == Gone) onGone();
        else if (this == Merged) onMerged();
        else otherwise(Value);
    }
}
