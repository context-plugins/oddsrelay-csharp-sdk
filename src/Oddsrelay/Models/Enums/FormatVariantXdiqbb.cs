using System;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Enum;

namespace Oddsrelay.Models.Enums;

/// <summary>
/// <c>envelope</c> (default): <c>{meta, data}</c>. <c>bare</c>: the <c>data</c> array alone, <c>meta</c> moved to <c>X-*</c> headers.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FormatVariantXdiqbb>))]
public sealed class FormatVariantXdiqbb : OpenStringEnum<FormatVariantXdiqbb>
{
    private FormatVariantXdiqbb(string value) : base(value)
    {
    }

    public static readonly FormatVariantXdiqbb Envelope = new("envelope");

    public static readonly FormatVariantXdiqbb Bare = new("bare");

    public TResult Match<TResult>(Func<TResult> onEnvelope, Func<TResult> onBare, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Envelope => onEnvelope(),
            _ when this == Bare => onBare(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnvelope, Action onBare, Action<string> otherwise)
    {
        if (this == Envelope) onEnvelope();
        else if (this == Bare) onBare();
        else otherwise(Value);
    }
}
