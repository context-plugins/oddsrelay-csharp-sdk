using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Extensions;
using Oddsrelay.Core.Models;

namespace Oddsrelay.Models.AnyOf;

[JsonConverter(typeof(V2OddsEventResponseConverter))]
public record V2OddsEventResponse
{
    private readonly Optional<RawEvent1> _rawEvent1Value;

    private readonly Optional<Quote> _quoteValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private V2OddsEventResponse(Optional<RawEvent1> rawEvent1Value,
        Optional<Quote> quoteValue,
        Optional<UnknownArm> unknownValue)
    {
        _rawEvent1Value = rawEvent1Value;
        _quoteValue = quoteValue;
        _unknownValue = unknownValue;
    }

    public static V2OddsEventResponse RawEvent1(RawEvent1 value) =>
        new(Optional<RawEvent1>.Some(value), default, default);

    public static V2OddsEventResponse Quote(Quote value) => new(default, Optional<Quote>.Some(value), default);

    internal static V2OddsEventResponse Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetRawEvent1([NotNullWhen(true)] out RawEvent1? value) => _rawEvent1Value.TryGetValue(out value);

    public bool TryGetQuote([NotNullWhen(true)] out Quote? value) => _quoteValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator V2OddsEventResponse(RawEvent1 value) => RawEvent1(value);

    public static implicit operator V2OddsEventResponse(Quote value) => Quote(value);

    public TResult Match<TResult>(Func<RawEvent1, TResult> onRawEvent1,
        Func<Quote, TResult> onQuote,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetRawEvent1(out var rawEvent1Value) => onRawEvent1(rawEvent1Value),
            _ when TryGetQuote(out var quoteValue) => onQuote(quoteValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(V2OddsEventResponse)} holds no value.")
        };

    public void Match(Action<RawEvent1> onRawEvent1, Action<Quote> onQuote, Action<JsonElement> otherwise)
    {
        if (TryGetRawEvent1(out var rawEvent1Value)) onRawEvent1(rawEvent1Value);
        else if (TryGetQuote(out var quoteValue)) onQuote(quoteValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(V2OddsEventResponse)} holds no value.");
    }

    public virtual bool Equals(V2OddsEventResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetRawEvent1(out var value) => other.TryGetRawEvent1(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetQuote(out var value) => other.TryGetQuote(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetUnknown(out var value) => other.TryGetUnknown(out var otherValue)
                && value.ValueEquals(otherValue),
            _ => false
        };
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);

        if (TryGetRawEvent1(out var rawEvent1Value))
        {
            hash.Add(0);
            hash.AddValue(rawEvent1Value);
        }
        else if (TryGetQuote(out var quoteValue))
        {
            hash.Add(1);
            hash.AddValue(quoteValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class V2OddsEventResponseConverter : JsonConverter<V2OddsEventResponse>
{
    public override V2OddsEventResponse Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<RawEvent1>(root, options, out var rawEvent1Value))
        {
            return V2OddsEventResponse.RawEvent1(rawEvent1Value);
        }
        if (JsonSerializer.TryDeserialize<Quote>(root, options, out var quoteValue))
        {
            return V2OddsEventResponse.Quote(quoteValue);
        }
        return V2OddsEventResponse.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, V2OddsEventResponse value, JsonSerializerOptions options)
    {
        if (value.TryGetRawEvent1(out var rawEvent1Value))
        {
            JsonSerializer.Serialize(writer, rawEvent1Value, options);
        }
        else if (value.TryGetQuote(out var quoteValue))
        {
            JsonSerializer.Serialize(writer, quoteValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(V2OddsEventResponse)} contains no valid value to serialize.");
        }
    }
}
