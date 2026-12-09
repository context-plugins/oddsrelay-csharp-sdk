using System;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Enum;

namespace Oddsrelay.Models.Enums;

/// <summary>
/// <c>iso</c> (default, second-precision ISO-8601 UTC) or <c>unix</c> (epoch seconds) for <c>commence_time</c>, <c>from_commence_time</c>, <c>state_since</c>, <c>first_seen</c>, <c>at</c> and <c>meta.as_of</c>. <c>board_version</c>, <c>X-OddsRelay-Version</c> and <c>meta.processed_at</c> never change.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DateFormatVariantKwnvlu>))]
public sealed class DateFormatVariantKwnvlu : OpenStringEnum<DateFormatVariantKwnvlu>
{
    private DateFormatVariantKwnvlu(string value) : base(value)
    {
    }

    public static readonly DateFormatVariantKwnvlu Iso = new("iso");

    public static readonly DateFormatVariantKwnvlu Unix = new("unix");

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
