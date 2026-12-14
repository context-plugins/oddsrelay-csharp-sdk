using System;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Enum;

namespace Oddsrelay.Models.Enums;

/// <summary>
/// Stable machine code; branch on this, never on <c>message</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CodeTooManyRequests>))]
public sealed class CodeTooManyRequests : OpenStringEnum<CodeTooManyRequests>
{
    private CodeTooManyRequests(string value) : base(value)
    {
    }

    public static readonly CodeTooManyRequests TooManyRequests = new("too_many_requests");

    public static readonly CodeTooManyRequests TooManyFromAddress = new("too_many_from_address");

    public TResult Match<TResult>(Func<TResult> onTooManyRequests,
        Func<TResult> onTooManyFromAddress,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == TooManyRequests => onTooManyRequests(),
            _ when this == TooManyFromAddress => onTooManyFromAddress(),
            _ => otherwise(Value)
        };

    public void Match(Action onTooManyRequests, Action onTooManyFromAddress, Action<string> otherwise)
    {
        if (this == TooManyRequests) onTooManyRequests();
        else if (this == TooManyFromAddress) onTooManyFromAddress();
        else otherwise(Value);
    }
}
