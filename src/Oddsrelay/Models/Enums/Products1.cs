using System;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Enum;

namespace Oddsrelay.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Products1>))]
public sealed class Products1 : OpenStringEnum<Products1>
{
    private Products1(string value) : base(value)
    {
    }

    public static readonly Products1 Ok = new("ok");

    public static readonly Products1 Slow = new("slow");

    public static readonly Products1 Stale = new("stale");

    public TResult Match<TResult>(Func<TResult> onOk,
        Func<TResult> onSlow,
        Func<TResult> onStale,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ok => onOk(),
            _ when this == Slow => onSlow(),
            _ when this == Stale => onStale(),
            _ => otherwise(Value)
        };

    public void Match(Action onOk, Action onSlow, Action onStale, Action<string> otherwise)
    {
        if (this == Ok) onOk();
        else if (this == Slow) onSlow();
        else if (this == Stale) onStale();
        else otherwise(Value);
    }
}
