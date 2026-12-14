using System;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Enum;

namespace Oddsrelay.Models.Enums;

/// <summary>
/// Stable machine code; branch on this, never on <c>message</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CodeTemporarilyUnavailable>))]
public sealed class CodeTemporarilyUnavailable : OpenStringEnum<CodeTemporarilyUnavailable>
{
    private CodeTemporarilyUnavailable(string value) : base(value)
    {
    }

    public static readonly CodeTemporarilyUnavailable TemporarilyUnavailable = new("temporarily_unavailable");

    public static readonly CodeTemporarilyUnavailable RawNotEnabled = new("raw_not_enabled");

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
