using System;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Enum;

namespace Oddsrelay.Models.Enums;

/// <summary>
/// Stable machine code; branch on this, never on <c>message</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Code3>))]
public sealed class Code3 : OpenStringEnum<Code3>
{
    private Code3(string value) : base(value)
    {
    }

    public static readonly Code3 TemporarilyUnavailable = new("temporarily_unavailable");

    public static readonly Code3 RawNotEnabled = new("raw_not_enabled");

    public TResult Match<TResult>(Func<TResult> onTemporarilyUnavailable,
        Func<TResult> onRawNotEnabled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == TemporarilyUnavailable => onTemporarilyUnavailable(),
            _ when this == RawNotEnabled => onRawNotEnabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onTemporarilyUnavailable, Action onRawNotEnabled, Action<string> otherwise)
    {
        if (this == TemporarilyUnavailable) onTemporarilyUnavailable();
        else if (this == RawNotEnabled) onRawNotEnabled();
        else otherwise(Value);
    }
}
