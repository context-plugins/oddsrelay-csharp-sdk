using System;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Enum;

namespace Oddsrelay.Models.Enums;

/// <summary>
/// Stable machine code; branch on this, never on <c>message</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Code71>))]
public sealed class Code71 : OpenStringEnum<Code71>
{
    private Code71(string value) : base(value)
    {
    }

    public static readonly Code71 NotFound = new("not_found");

    public static readonly Code71 UnknownType = new("unknown_type");

    public static readonly Code71 UnknownRegion = new("unknown_region");

    public static readonly Code71 UnknownEvent = new("unknown_event");

    public static readonly Code71 NoHistory = new("no_history");

    public TResult Match<TResult>(Func<TResult> onNotFound,
        Func<TResult> onUnknownType,
        Func<TResult> onUnknownRegion,
        Func<TResult> onUnknownEvent,
        Func<TResult> onNoHistory,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NotFound => onNotFound(),
            _ when this == UnknownType => onUnknownType(),
            _ when this == UnknownRegion => onUnknownRegion(),
            _ when this == UnknownEvent => onUnknownEvent(),
            _ when this == NoHistory => onNoHistory(),
            _ => otherwise(Value)
        };

    public void Match(Action onNotFound,
        Action onUnknownType,
        Action onUnknownRegion,
        Action onUnknownEvent,
        Action onNoHistory,
        Action<string> otherwise)
    {
        if (this == NotFound) onNotFound();
        else if (this == UnknownType) onUnknownType();
        else if (this == UnknownRegion) onUnknownRegion();
        else if (this == UnknownEvent) onUnknownEvent();
        else if (this == NoHistory) onNoHistory();
        else otherwise(Value);
    }
}
