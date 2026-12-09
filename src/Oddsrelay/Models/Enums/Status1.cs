using System;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Enum;

namespace Oddsrelay.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Status1>))]
public sealed class Status1 : OpenStringEnum<Status1>
{
    private Status1(string value) : base(value)
    {
    }

    public static readonly Status1 Upcoming = new("upcoming");

    public static readonly Status1 Started = new("started");

    public TResult Match<TResult>(Func<TResult> onUpcoming, Func<TResult> onStarted, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Upcoming => onUpcoming(),
            _ when this == Started => onStarted(),
            _ => otherwise(Value)
        };

    public void Match(Action onUpcoming, Action onStarted, Action<string> otherwise)
    {
        if (this == Upcoming) onUpcoming();
        else if (this == Started) onStarted();
        else otherwise(Value);
    }
}
