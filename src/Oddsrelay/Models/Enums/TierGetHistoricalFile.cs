using System;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Enum;

namespace Oddsrelay.Models.Enums;

/// <summary>
/// <c>closing</c>, <c>60s</c> and <c>changes</c> nightly; <c>5s</c> and <c>1s</c> where cut by arrangement.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TierGetHistoricalFile>))]
public sealed class TierGetHistoricalFile : OpenStringEnum<TierGetHistoricalFile>
{
    private TierGetHistoricalFile(string value) : base(value)
    {
    }

    public static readonly TierGetHistoricalFile Closing = new("closing");

    public static readonly TierGetHistoricalFile _60S = new("60s");

    public static readonly TierGetHistoricalFile _5S = new("5s");

    public static readonly TierGetHistoricalFile _1S = new("1s");

    public static readonly TierGetHistoricalFile Changes = new("changes");

    public TResult Match<TResult>(Func<TResult> onClosing,
        Func<TResult> on_60S,
        Func<TResult> on_5S,
        Func<TResult> on_1S,
        Func<TResult> onChanges,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Closing => onClosing(),
            _ when this == _60S => on_60S(),
            _ when this == _5S => on_5S(),
            _ when this == _1S => on_1S(),
            _ when this == Changes => onChanges(),
            _ => otherwise(Value)
        };

    public void Match(Action onClosing,
        Action on_60S,
        Action on_5S,
        Action on_1S,
        Action onChanges,
        Action<string> otherwise)
    {
        if (this == Closing) onClosing();
        else if (this == _60S) on_60S();
        else if (this == _5S) on_5S();
        else if (this == _1S) on_1S();
        else if (this == Changes) onChanges();
        else otherwise(Value);
    }
}
