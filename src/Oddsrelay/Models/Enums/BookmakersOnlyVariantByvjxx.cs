using System;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Enum;

namespace Oddsrelay.Models.Enums;

/// <summary>
/// <c>true</c>: bookmakers alone, no exchange — the answer this route gave before exchanges were added. Default <c>false</c> (bookmakers and exchanges; BETDAQ never). <c>true</c> or <c>false</c>, else 400; <c>true</c> beside <c>exchanges</c> or <c>exchangesOnly=true</c> is 400.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BookmakersOnlyVariantByvjxx>))]
public sealed class BookmakersOnlyVariantByvjxx : OpenStringEnum<BookmakersOnlyVariantByvjxx>
{
    private BookmakersOnlyVariantByvjxx(string value) : base(value)
    {
    }

    public static readonly BookmakersOnlyVariantByvjxx True = new("true");

    public static readonly BookmakersOnlyVariantByvjxx False = new("false");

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
