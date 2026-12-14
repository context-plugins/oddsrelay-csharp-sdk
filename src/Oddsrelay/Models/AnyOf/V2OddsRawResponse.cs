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

    private readonly Optional<IReadOnlyList<RawEvent>> _listOfRawEventValue;

    private readonly Optional<RawEnvelope> _rawEnvelopeValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private V2OddsRawResponse(Optional<Quote> quoteValue,
        Optional<IReadOnlyList<RawEvent>> listOfRawEventValue,
        Optional<RawEnvelope> rawEnvelopeValue,
        Optional<UnknownArm> unknownValue)
    {
        _quoteValue = quoteValue;
        _listOfRawEventValue = listOfRawEventValue;
        _rawEnvelopeValue = rawEnvelopeValue;
        _unknownValue = unknownValue;
    }

    public static V2OddsRawResponse Quote(Quote value) => new(Optional<Quote>.Some(value), default, default, default);

    public static V2OddsRawResponse ListOfRawEvent(IReadOnlyList<RawEvent> value) =>
        new(default, Optional<IReadOnlyList<RawEvent>>.Some(value), default, default);

    public static V2OddsRawResponse RawEnvelope(RawEnvelope value) =>
        new(default, default, Optional<RawEnvelope>.Some(value), default);

    internal static V2OddsRawResponse Unknown(JsonElement value) =>
        new(default, default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetQuote([NotNullWhen(true)] out Quote? value) => _quoteValue.TryGetValue(out value);

    public bool TryGetListOfRawEvent([NotNullWhen(true)] out IReadOnlyList<RawEvent>? value) =>
        _listOfRawEventValue.TryGetValue(out value);

    public bool TryGetRawEnvelope([NotNullWhen(true)] out RawEnvelope? value) =>
        _rawEnvelopeValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator V2OddsRawResponse(Quote value) => Quote(value);

    public static implicit operator V2OddsRawResponse(RawEnvelope value) => RawEnvelope(value);

    public TResult Match<TResult>(Func<Quote, TResult> onQuote,
        Func<IReadOnlyList<RawEvent>, TResult> onListOfRawEvent,
        Func<RawEnvelope, TResult> onRawEnvelope,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetQuote(out var quoteValue) => onQuote(quoteValue),
            _ when TryGetListOfRawEvent(out var listOfRawEventValue) => onListOfRawEvent(listOfRawEventValue),
            _ when TryGetRawEnvelope(out var rawEnvelopeValue) => onRawEnvelope(rawEnvelopeValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(V2OddsRawResponse)} holds no value.")
        };

    public void Match(Action<Quote> onQuote,
        Action<IReadOnlyList<RawEvent>> onListOfRawEvent,
        Action<RawEnvelope> onRawEnvelope,
        Action<JsonElement> otherwise)
    {
        if (TryGetQuote(out var quoteValue)) onQuote(quoteValue);
        else if (TryGetListOfRawEvent(out var listOfRawEventValue)) onListOfRawEvent(listOfRawEventValue);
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
            _ when TryGetListOfRawEvent(out var value) => other.TryGetListOfRawEvent(out var otherValue)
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
        else if (TryGetListOfRawEvent(out var listOfRawEventValue))
        {
            hash.Add(1);
            hash.AddValue(listOfRawEventValue);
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
        if (JsonSerializer.TryDeserialize<IReadOnlyList<RawEvent>>(root, options, out var listOfRawEventValue))
        {
            return V2OddsRawResponse.ListOfRawEvent(listOfRawEventValue);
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
        else if (value.TryGetListOfRawEvent(out var listOfRawEventValue))
        {
            JsonSerializer.Serialize(writer, listOfRawEventValue, options);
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
