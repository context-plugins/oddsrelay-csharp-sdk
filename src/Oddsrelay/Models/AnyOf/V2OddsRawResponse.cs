using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Extensions;
using Oddsrelay.Core.Models;

namespace Oddsrelay.Models.AnyOf;

[JsonConverter(typeof(V2OddsRawResponseConverter))]
public record V2OddsRawResponse
{
    private readonly Optional<Quote> _quoteValue;

    private readonly Optional<IReadOnlyList<RawEvent1>> _listOfRawEvent1Value;

    private readonly Optional<RawEnvelope> _rawEnvelopeValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private V2OddsRawResponse(Optional<Quote> quoteValue,
        Optional<IReadOnlyList<RawEvent1>> listOfRawEvent1Value,
        Optional<RawEnvelope> rawEnvelopeValue,
        Optional<UnknownArm> unknownValue)
    {
        _quoteValue = quoteValue;
        _listOfRawEvent1Value = listOfRawEvent1Value;
        _rawEnvelopeValue = rawEnvelopeValue;
        _unknownValue = unknownValue;
    }

    public static V2OddsRawResponse Quote(Quote value) => new(Optional<Quote>.Some(value), default, default, default);

    public static V2OddsRawResponse ListOfRawEvent1(IReadOnlyList<RawEvent1> value) =>
        new(default, Optional<IReadOnlyList<RawEvent1>>.Some(value), default, default);

    public static V2OddsRawResponse RawEnvelope(RawEnvelope value) =>
        new(default, default, Optional<RawEnvelope>.Some(value), default);

    internal static V2OddsRawResponse Unknown(JsonElement value) =>
        new(default, default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetQuote([NotNullWhen(true)] out Quote? value) => _quoteValue.TryGetValue(out value);

    public bool TryGetListOfRawEvent1([NotNullWhen(true)] out IReadOnlyList<RawEvent1>? value) =>
        _listOfRawEvent1Value.TryGetValue(out value);

    public bool TryGetRawEnvelope([NotNullWhen(true)] out RawEnvelope? value) =>
        _rawEnvelopeValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator V2OddsRawResponse(Quote value) => Quote(value);

    public static implicit operator V2OddsRawResponse(RawEnvelope value) => RawEnvelope(value);

    public TResult Match<TResult>(Func<Quote, TResult> onQuote,
        Func<IReadOnlyList<RawEvent1>, TResult> onListOfRawEvent1,
        Func<RawEnvelope, TResult> onRawEnvelope,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetQuote(out var quoteValue) => onQuote(quoteValue),
            _ when TryGetListOfRawEvent1(out var listOfRawEvent1Value) => onListOfRawEvent1(listOfRawEvent1Value),
            _ when TryGetRawEnvelope(out var rawEnvelopeValue) => onRawEnvelope(rawEnvelopeValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(V2OddsRawResponse)} holds no value.")
        };

    public void Match(Action<Quote> onQuote,
        Action<IReadOnlyList<RawEvent1>> onListOfRawEvent1,
        Action<RawEnvelope> onRawEnvelope,
        Action<JsonElement> otherwise)
    {
        if (TryGetQuote(out var quoteValue)) onQuote(quoteValue);
        else if (TryGetListOfRawEvent1(out var listOfRawEvent1Value)) onListOfRawEvent1(listOfRawEvent1Value);
        else if (TryGetRawEnvelope(out var rawEnvelopeValue)) onRawEnvelope(rawEnvelopeValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(V2OddsRawResponse)} holds no value.");
    }

    public virtual bool Equals(V2OddsRawResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetQuote(out var value) => other.TryGetQuote(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetListOfRawEvent1(out var value) => other.TryGetListOfRawEvent1(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetRawEnvelope(out var value) => other.TryGetRawEnvelope(out var otherValue)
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

        if (TryGetQuote(out var quoteValue))
        {
            hash.Add(0);
            hash.AddValue(quoteValue);
        }
        else if (TryGetListOfRawEvent1(out var listOfRawEvent1Value))
        {
            hash.Add(1);
            hash.AddValue(listOfRawEvent1Value);
        }
        else if (TryGetRawEnvelope(out var rawEnvelopeValue))
        {
            hash.Add(2);
            hash.AddValue(rawEnvelopeValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(3);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class V2OddsRawResponseConverter : JsonConverter<V2OddsRawResponse>
{
    public override V2OddsRawResponse Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<Quote>(root, options, out var quoteValue))
        {
            return V2OddsRawResponse.Quote(quoteValue);
        }
        if (JsonSerializer.TryDeserialize<IReadOnlyList<RawEvent1>>(root, options, out var listOfRawEvent1Value))
        {
            return V2OddsRawResponse.ListOfRawEvent1(listOfRawEvent1Value);
        }
        if (JsonSerializer.TryDeserialize<RawEnvelope>(root, options, out var rawEnvelopeValue))
        {
            return V2OddsRawResponse.RawEnvelope(rawEnvelopeValue);
        }
        return V2OddsRawResponse.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, V2OddsRawResponse value, JsonSerializerOptions options)
    {
        if (value.TryGetQuote(out var quoteValue))
        {
            JsonSerializer.Serialize(writer, quoteValue, options);
        }
        else if (value.TryGetListOfRawEvent1(out var listOfRawEvent1Value))
        {
            JsonSerializer.Serialize(writer, listOfRawEvent1Value, options);
        }
        else if (value.TryGetRawEnvelope(out var rawEnvelopeValue))
        {
            JsonSerializer.Serialize(writer, rawEnvelopeValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(V2OddsRawResponse)} contains no valid value to serialize.");
        }
    }
}
