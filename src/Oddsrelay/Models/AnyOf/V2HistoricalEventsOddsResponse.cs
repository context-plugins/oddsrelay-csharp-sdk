using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Extensions;
using Oddsrelay.Core.Models;

namespace Oddsrelay.Models.AnyOf;

[JsonConverter(typeof(V2HistoricalEventsOddsResponseConverter))]
public record V2HistoricalEventsOddsResponse
{
    private readonly Optional<Quote> _quoteValue;

    private readonly Optional<HistoricalEventEnvelope> _historicalEventEnvelopeValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private V2HistoricalEventsOddsResponse(Optional<Quote> quoteValue,
        Optional<HistoricalEventEnvelope> historicalEventEnvelopeValue,
        Optional<UnknownArm> unknownValue)
    {
        _quoteValue = quoteValue;
        _historicalEventEnvelopeValue = historicalEventEnvelopeValue;
        _unknownValue = unknownValue;
    }

    public static V2HistoricalEventsOddsResponse Quote(Quote value) =>
        new(Optional<Quote>.Some(value), default, default);

    public static V2HistoricalEventsOddsResponse HistoricalEventEnvelope(HistoricalEventEnvelope value) =>
        new(default, Optional<HistoricalEventEnvelope>.Some(value), default);

    internal static V2HistoricalEventsOddsResponse Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetQuote([NotNullWhen(true)] out Quote? value) => _quoteValue.TryGetValue(out value);

    public bool TryGetHistoricalEventEnvelope([NotNullWhen(true)] out HistoricalEventEnvelope? value) =>
        _historicalEventEnvelopeValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator V2HistoricalEventsOddsResponse(Quote value) => Quote(value);

    public static implicit operator V2HistoricalEventsOddsResponse(HistoricalEventEnvelope value) =>
        HistoricalEventEnvelope(value);

    public TResult Match<TResult>(Func<Quote, TResult> onQuote,
        Func<HistoricalEventEnvelope, TResult> onHistoricalEventEnvelope,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetQuote(out var quoteValue) => onQuote(quoteValue),
            _ when TryGetHistoricalEventEnvelope(out var historicalEventEnvelopeValue) => onHistoricalEventEnvelope(
                historicalEventEnvelopeValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(V2HistoricalEventsOddsResponse)} holds no value.")
        };

    public void Match(Action<Quote> onQuote,
        Action<HistoricalEventEnvelope> onHistoricalEventEnvelope,
        Action<JsonElement> otherwise)
    {
        if (TryGetQuote(out var quoteValue)) onQuote(quoteValue);
        else if (TryGetHistoricalEventEnvelope(out var historicalEventEnvelopeValue)) onHistoricalEventEnvelope(
            historicalEventEnvelopeValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(V2HistoricalEventsOddsResponse)} holds no value.");
    }

    public virtual bool Equals(V2HistoricalEventsOddsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetQuote(out var value) => other.TryGetQuote(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetHistoricalEventEnvelope(out var value) => other.TryGetHistoricalEventEnvelope(
                    out var otherValue)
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
        else if (TryGetHistoricalEventEnvelope(out var historicalEventEnvelopeValue))
        {
            hash.Add(1);
            hash.AddValue(historicalEventEnvelopeValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class V2HistoricalEventsOddsResponseConverter : JsonConverter<V2HistoricalEventsOddsResponse>
{
    public override V2HistoricalEventsOddsResponse Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<Quote>(root, options, out var quoteValue))
        {
            return V2HistoricalEventsOddsResponse.Quote(quoteValue);
        }
        if (JsonSerializer.TryDeserialize<HistoricalEventEnvelope>(root, options, out var historicalEventEnvelopeValue))
        {
            return V2HistoricalEventsOddsResponse.HistoricalEventEnvelope(historicalEventEnvelopeValue);
        }
        return V2HistoricalEventsOddsResponse.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        V2HistoricalEventsOddsResponse value,
        JsonSerializerOptions options)
    {
        if (value.TryGetQuote(out var quoteValue))
        {
            JsonSerializer.Serialize(writer, quoteValue, options);
        }
        else if (value.TryGetHistoricalEventEnvelope(out var historicalEventEnvelopeValue))
        {
            JsonSerializer.Serialize(writer, historicalEventEnvelopeValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(V2HistoricalEventsOddsResponse)} contains no valid value to serialize.");
        }
    }
}
