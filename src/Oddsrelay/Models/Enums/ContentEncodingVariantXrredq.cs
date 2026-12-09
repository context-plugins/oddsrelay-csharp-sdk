using System;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Enum;

namespace Oddsrelay.Models.Enums;

/// <summary>
/// <c>gzip</c> when the body is gzip (see the gzip rules in the description).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ContentEncodingVariantXrredq>))]
public sealed class ContentEncodingVariantXrredq : OpenStringEnum<ContentEncodingVariantXrredq>
{
    private ContentEncodingVariantXrredq(string value) : base(value)
    {
    }

    public static readonly ContentEncodingVariantXrredq Gzip = new("gzip");

    public TResult Match<TResult>(Func<TResult> onGzip, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Gzip => onGzip(),
            _ => otherwise(Value)
        };

    public void Match(Action onGzip, Action<string> otherwise)
    {
        if (this == Gzip) onGzip();
        else otherwise(Value);
    }
}
