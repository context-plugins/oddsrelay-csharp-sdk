using System;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Enum;

namespace Oddsrelay.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<BookmakersOnly>))]
public sealed class BookmakersOnly : OpenStringEnum<BookmakersOnly>
{
    private BookmakersOnly(string value) : base(value)
    {
    }

    public static readonly BookmakersOnly True = new("true");

    public static readonly BookmakersOnly False = new("false");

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
