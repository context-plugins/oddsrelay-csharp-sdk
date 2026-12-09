using System;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Enum;

namespace Oddsrelay.Models.Enums;

/// <summary>
/// <c>iso</c> (default, ISO-8601 UTC) or <c>unix</c> (integer epoch seconds) for <c>commence_time</c>, <c>processed_at</c> and <c>last_update</c>. <c>standard</c> and <c>dutching</c> serve iso only: anything else is 400.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DateFormatVariantYtqjes>))]
public sealed class DateFormatVariantYtqjes : OpenStringEnum<DateFormatVariantYtqjes>
{
    private DateFormatVariantYtqjes(string value) : base(value)
    {
    }

    public static readonly DateFormatVariantYtqjes Iso = new("iso");

    public static readonly DateFormatVariantYtqjes Unix = new("unix");

    public TResult Match<TResult>(Func<TResult> onIso, Func<TResult> onUnix, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Iso => onIso(),
            _ when this == Unix => onUnix(),
            _ => otherwise(Value)
        };

    public void Match(Action onIso, Action onUnix, Action<string> otherwise)
    {
        if (this == Iso) onIso();
        else if (this == Unix) onUnix();
        else otherwise(Value);
    }
}
