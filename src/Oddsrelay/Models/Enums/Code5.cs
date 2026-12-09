using System;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Enum;

namespace Oddsrelay.Models.Enums;

/// <summary>
/// Stable machine code; branch on this, never on <c>message</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Code5>))]
public sealed class Code5 : OpenStringEnum<Code5>
{
    private Code5(string value) : base(value)
    {
    }

    public static readonly Code5 TooManyRequests = new("too_many_requests");

    public static readonly Code5 TooManyFromAddress = new("too_many_from_address");

    public static readonly Code5 TooManyDownloads = new("too_many_downloads");

    public TResult Match<TResult>(Func<TResult> onTooManyRequests,
        Func<TResult> onTooManyFromAddress,
        Func<TResult> onTooManyDownloads,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == TooManyRequests => onTooManyRequests(),
            _ when this == TooManyFromAddress => onTooManyFromAddress(),
            _ when this == TooManyDownloads => onTooManyDownloads(),
            _ => otherwise(Value)
        };

    public void Match(Action onTooManyRequests,
        Action onTooManyFromAddress,
        Action onTooManyDownloads,
        Action<string> otherwise)
    {
        if (this == TooManyRequests) onTooManyRequests();
        else if (this == TooManyFromAddress) onTooManyFromAddress();
        else if (this == TooManyDownloads) onTooManyDownloads();
        else otherwise(Value);
    }
}
