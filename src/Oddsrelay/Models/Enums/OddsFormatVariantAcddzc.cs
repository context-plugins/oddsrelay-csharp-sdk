using System;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Enum;

namespace Oddsrelay.Models.Enums;

/// <summary>
/// <c>decimal</c> (default) or <c>american</c> (a signed integer; null for a price at or below 1.0). <c>standard</c> and <c>dutching</c> serve decimal only: anything else is 400.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OddsFormatVariantAcddzc>))]
public sealed class OddsFormatVariantAcddzc : OpenStringEnum<OddsFormatVariantAcddzc>
{
    private OddsFormatVariantAcddzc(string value) : base(value)
    {
    }

    public static readonly OddsFormatVariantAcddzc Decimal = new("decimal");

    public static readonly OddsFormatVariantAcddzc American = new("american");

    public TResult Match<TResult>(Func<TResult> onDecimal, Func<TResult> onAmerican, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Decimal => onDecimal(),
            _ when this == American => onAmerican(),
            _ => otherwise(Value)
        };

    public void Match(Action onDecimal, Action onAmerican, Action<string> otherwise)
    {
        if (this == Decimal) onDecimal();
        else if (this == American) onAmerican();
        else otherwise(Value);
    }
}
