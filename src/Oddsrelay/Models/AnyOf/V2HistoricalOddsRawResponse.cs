using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Extensions;
using Oddsrelay.Core.Models;

namespace Oddsrelay.Models.AnyOf;

[JsonConverter(typeof(V2HistoricalOddsRawResponseConverter))]
public record V2HistoricalOddsRawResponse
{
    private readonly Optional<Quote> _quoteValue;

    private readonly Optional<IReadOnlyList<RawEvent>> _listOfRawEventValue;

    private readonly Optional<HistoricalRawEnvelope> _historicalRawEnvelopeValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private V2HistoricalOddsRawResponse(Optional<Quote> quoteValue,
        Optional<IReadOnlyList<RawEvent>> listOfRawEventValue,
        Optional<HistoricalRawEnvelope> historicalRawEnvelopeValue,
        Optional<UnknownArm> unknownValue)
    {
        _quoteValue = quoteValue;
        _listOfRawEventValue = listOfRawEventValue;
        _historicalRawEnvelopeValue = historicalRawEnvelopeValue;
        _unknownValue = unknownValue;
    }

    public static V2HistoricalOddsRawResponse Quote(Quote value) =>
        new(Optional<Quote>.Some(value), default, default, default);

    public static V2HistoricalOddsRawResponse ListOfRawEvent(IReadOnlyList<RawEvent> value) =>
        new(default, Optional<IReadOnlyList<RawEvent>>.Some(value), default, default);

    public static V2HistoricalOddsRawResponse HistoricalRawEnvelope(HistoricalRawEnvelope value) =>
        new(default, default, Optional<HistoricalRawEnvelope>.Some(value), default);

    internal static V2HistoricalOddsRawResponse Unknown(JsonElement value) =>
        new(default, default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetQuote([NotNullWhen(true)] out Quote? value) => _quoteValue.TryGetValue(out value);

    public bool TryGetListOfRawEvent([NotNullWhen(true)] out IReadOnlyList<RawEvent>? value) =>
        _listOfRawEventValue.TryGetValue(out value);

    public bool TryGetHistoricalRawEnvelope([NotNullWhen(true)] out HistoricalRawEnvelope? value) =>
        _historicalRawEnvelopeValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator V2HistoricalOddsRawResponse(Quote value) => Quote(value);

    public static implicit operator V2HistoricalOddsRawResponse(HistoricalRawEnvelope value) =>
        HistoricalRawEnvelope(value);

    public TResult Match<TResult>(Func<Quote, TResult> onQuote,
        Func<IReadOnlyList<RawEvent>, TResult> onListOfRawEvent,
        Func<HistoricalRawEnvelope, TResult> onHistoricalRawEnvelope,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetQuote(out var quoteValue) => onQuote(quoteValue),
            _ when TryGetListOfRawEvent(out var listOfRawEventValue) => onListOfRawEvent(listOfRawEventValue),
            _ when TryGetHistoricalRawEnvelope(out var historicalRawEnvelopeValue) => onHistoricalRawEnvelope(
                historicalRawEnvelopeValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(V2HistoricalOddsRawResponse)} holds no value.")
        };

    public void Match(Action<Quote> onQuote,
        Action<IReadOnlyList<RawEvent>> onListOfRawEvent,
        Action<HistoricalRawEnvelope> onHistoricalRawEnvelope,
        Action<JsonElement> otherwise)
    {
        if (TryGetQuote(out var quoteValue)) onQuote(quoteValue);
        else if (TryGetListOfRawEvent(out var listOfRawEventValue)) onListOfRawEvent(listOfRawEventValue);
        else if (TryGetHistoricalRawEnvelope(out var historicalRawEnvelopeValue)) onHistoricalRawEnvelope(
            historicalRawEnvelopeValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(V2HistoricalOddsRawResponse)} holds no value.");
    }

    public virtual bool Equals(V2HistoricalOddsRawResponse? other)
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
            _ when TryGetHistoricalRawEnvelope(out var value) => other.TryGetHistoricalRawEnvelope(out var otherValue)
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
        else if (TryGetHistoricalRawEnvelope(out var historicalRawEnvelopeValue))
        {
            hash.Add(2);
            hash.AddValue(historicalRawEnvelopeValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(3);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class V2HistoricalOddsRawResponseConverter : JsonConverter<V2HistoricalOddsRawResponse>
{
    public override V2HistoricalOddsRawResponse Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<Quote>(root, options, out var quoteValue))
        {
            return V2HistoricalOddsRawResponse.Quote(quoteValue);
        }
        if (JsonSerializer.TryDeserialize<IReadOnlyList<RawEvent>>(root, options, out var listOfRawEventValue))
        {
            return V2HistoricalOddsRawResponse.ListOfRawEvent(listOfRawEventValue);
        }
        if (JsonSerializer.TryDeserialize<HistoricalRawEnvelope>(root, options, out var historicalRawEnvelopeValue))
        {
            return V2HistoricalOddsRawResponse.HistoricalRawEnvelope(historicalRawEnvelopeValue);
        }
        return V2HistoricalOddsRawResponse.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, V2HistoricalOddsRawResponse value, JsonSerializerOptions options)
    {
        if (value.TryGetQuote(out var quoteValue))
        {
            JsonSerializer.Serialize(writer, quoteValue, options);
        }
        else if (value.TryGetListOfRawEvent(out var listOfRawEventValue))
        {
            JsonSerializer.Serialize(writer, listOfRawEventValue, options);
        }
        else if (value.TryGetHistoricalRawEnvelope(out var historicalRawEnvelopeValue))
        {
            JsonSerializer.Serialize(writer, historicalRawEnvelopeValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(V2HistoricalOddsRawResponse)} contains no valid value to serialize.");
        }
    }
}
