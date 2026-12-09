using System;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Enum;

namespace Oddsrelay.Models.Enums;

/// <summary>
/// <c>false</c>: leave out <c>available</c> beside an exchange's <c>lay_price</c>. Default <c>true</c>. <c>true</c> or <c>false</c>, else 400.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BookmakersOnlyVariantVgaztr>))]
public sealed class BookmakersOnlyVariantVgaztr : OpenStringEnum<BookmakersOnlyVariantVgaztr>
{
    private BookmakersOnlyVariantVgaztr(string value) : base(value)
    {
    }

    public static readonly BookmakersOnlyVariantVgaztr True = new("true");

    public static readonly BookmakersOnlyVariantVgaztr False = new("false");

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
