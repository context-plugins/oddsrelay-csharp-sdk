using System;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Enum;

namespace Oddsrelay.Models.Enums;

/// <summary>
/// <c>true</c>: each venue's <c>link</c> (its primary event page; left out when it has none). Default <c>false</c>. <c>true</c> or <c>false</c>, else 400.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BookmakersOnlyVariantQidgfg>))]
public sealed class BookmakersOnlyVariantQidgfg : OpenStringEnum<BookmakersOnlyVariantQidgfg>
{
    private BookmakersOnlyVariantQidgfg(string value) : base(value)
    {
    }

    public static readonly BookmakersOnlyVariantQidgfg True = new("true");

    public static readonly BookmakersOnlyVariantQidgfg False = new("false");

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
