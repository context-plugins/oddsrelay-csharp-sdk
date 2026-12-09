using System;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Enum;

namespace Oddsrelay.Models.Enums;

/// <summary>
/// <c>false</c>: leave out an exchange's stakes, <c>available</c> beside its <c>lay_price</c> and <c>back_available</c> beside its back price. Default <c>true</c>. <c>true</c> or <c>false</c>, else 400.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IncludeLiquidityGetHistoricalRaw>))]
public sealed class IncludeLiquidityGetHistoricalRaw : OpenStringEnum<IncludeLiquidityGetHistoricalRaw>
{
    private IncludeLiquidityGetHistoricalRaw(string value) : base(value)
    {
    }

    public static readonly IncludeLiquidityGetHistoricalRaw True = new("true");

    public static readonly IncludeLiquidityGetHistoricalRaw False = new("false");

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
