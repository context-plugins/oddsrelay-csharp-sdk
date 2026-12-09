using System;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Enum;

namespace Oddsrelay.Models.Enums;

/// <summary>
/// What the region's rows are: <c>matched</c> back-vs-lay, <c>dutching</c> back-only dutching, <c>raw</c> the raw board alone (a region that serves raw only).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CoverageModel1>))]
public sealed class CoverageModel1 : OpenStringEnum<CoverageModel1>
{
    private CoverageModel1(string value) : base(value)
    {
    }

    public static readonly CoverageModel1 Matched = new("matched");

    public static readonly CoverageModel1 Dutching = new("dutching");

    public static readonly CoverageModel1 Raw = new("raw");

    public TResult Match<TResult>(Func<TResult> onMatched,
        Func<TResult> onDutching,
        Func<TResult> onRaw,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Matched => onMatched(),
            _ when this == Dutching => onDutching(),
            _ when this == Raw => onRaw(),
            _ => otherwise(Value)
        };

    public void Match(Action onMatched, Action onDutching, Action onRaw, Action<string> otherwise)
    {
        if (this == Matched) onMatched();
        else if (this == Dutching) onDutching();
        else if (this == Raw) onRaw();
        else otherwise(Value);
    }
}
