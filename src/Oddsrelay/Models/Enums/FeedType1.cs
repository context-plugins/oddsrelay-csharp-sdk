using System;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Enum;

namespace Oddsrelay.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<FeedType1>))]
public sealed class FeedType1 : OpenStringEnum<FeedType1>
{
    private FeedType1(string value) : base(value)
    {
    }

    public static readonly FeedType1 HistoricalClosing = new("historical_closing");

    public TResult Match<TResult>(Func<TResult> onHistoricalClosing, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == HistoricalClosing => onHistoricalClosing(),
            _ => otherwise(Value)
        };

    public void Match(Action onHistoricalClosing, Action<string> otherwise)
    {
        if (this == HistoricalClosing) onHistoricalClosing();
        else otherwise(Value);
    }
}
