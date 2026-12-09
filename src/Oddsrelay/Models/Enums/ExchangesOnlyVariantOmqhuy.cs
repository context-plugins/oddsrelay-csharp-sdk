using System;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Enum;

namespace Oddsrelay.Models.Enums;

/// <summary>
/// <c>true</c>: exchanges alone. While exchange history is switched off, <c>true</c> is 403 <c>exchange_history_unavailable</c>; beside <c>bookmakersOnly=true</c> it is 400.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ExchangesOnlyVariantOmqhuy>))]
public sealed class ExchangesOnlyVariantOmqhuy : OpenStringEnum<ExchangesOnlyVariantOmqhuy>
{
    private ExchangesOnlyVariantOmqhuy(string value) : base(value)
    {
    }

    public static readonly ExchangesOnlyVariantOmqhuy True = new("true");

    public static readonly ExchangesOnlyVariantOmqhuy False = new("false");

    public TResult Match<TResult>(Func<TResult> onTrue, Func<TResult> onFalse, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == True => onTrue(),
            _ when this == False => onFalse(),
            _ => otherwise(Value)
        };

    public void Match(Action onTrue, Action onFalse, Action<string> otherwise)
    {
        if (this == True) onTrue();
        else if (this == False) onFalse();
        else otherwise(Value);
    }
}
