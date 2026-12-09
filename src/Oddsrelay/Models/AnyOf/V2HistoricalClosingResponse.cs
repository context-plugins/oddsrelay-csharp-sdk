using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Extensions;
using Oddsrelay.Core.Models;

namespace Oddsrelay.Models.AnyOf;

[JsonConverter(typeof(V2HistoricalClosingResponseConverter))]
public record V2HistoricalClosingResponse
{
    private readonly Optional<Quote> _quoteValue;

    private readonly Optional<ClosingEnvelope> _closingEnvelopeValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private V2HistoricalClosingResponse(Optional<Quote> quoteValue,
        Optional<ClosingEnvelope> closingEnvelopeValue,
        Optional<UnknownArm> unknownValue)
    {
        _quoteValue = quoteValue;
        _closingEnvelopeValue = closingEnvelopeValue;
        _unknownValue = unknownValue;
    }

    public static V2HistoricalClosingResponse Quote(Quote value) => new(Optional<Quote>.Some(value), default, default);

    public static V2HistoricalClosingResponse ClosingEnvelope(ClosingEnvelope value) =>
        new(default, Optional<ClosingEnvelope>.Some(value), default);

    internal static V2HistoricalClosingResponse Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetQuote([NotNullWhen(true)] out Quote? value) => _quoteValue.TryGetValue(out value);

    public bool TryGetClosingEnvelope([NotNullWhen(true)] out ClosingEnvelope? value) =>
        _closingEnvelopeValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator V2HistoricalClosingResponse(Quote value) => Quote(value);

    public static implicit operator V2HistoricalClosingResponse(ClosingEnvelope value) => ClosingEnvelope(value);

    public TResult Match<TResult>(Func<Quote, TResult> onQuote,
        Func<ClosingEnvelope, TResult> onClosingEnvelope,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetQuote(out var quoteValue) => onQuote(quoteValue),
            _ when TryGetClosingEnvelope(out var closingEnvelopeValue) => onClosingEnvelope(closingEnvelopeValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(V2HistoricalClosingResponse)} holds no value.")
        };

    public void Match(Action<Quote> onQuote, Action<ClosingEnvelope> onClosingEnvelope, Action<JsonElement> otherwise)
    {
        if (TryGetQuote(out var quoteValue)) onQuote(quoteValue);
        else if (TryGetClosingEnvelope(out var closingEnvelopeValue)) onClosingEnvelope(closingEnvelopeValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(V2HistoricalClosingResponse)} holds no value.");
    }

    public virtual bool Equals(V2HistoricalClosingResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetQuote(out var value) => other.TryGetQuote(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetClosingEnvelope(out var value) => other.TryGetClosingEnvelope(out var otherValue)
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
        else if (TryGetClosingEnvelope(out var closingEnvelopeValue))
        {
            hash.Add(1);
            hash.AddValue(closingEnvelopeValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class V2HistoricalClosingResponseConverter : JsonConverter<V2HistoricalClosingResponse>
{
    public override V2HistoricalClosingResponse Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<Quote>(root, options, out var quoteValue))
        {
            return V2HistoricalClosingResponse.Quote(quoteValue);
        }
        if (JsonSerializer.TryDeserialize<ClosingEnvelope>(root, options, out var closingEnvelopeValue))
        {
            return V2HistoricalClosingResponse.ClosingEnvelope(closingEnvelopeValue);
        }
        return V2HistoricalClosingResponse.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, V2HistoricalClosingResponse value, JsonSerializerOptions options)
    {
        if (value.TryGetQuote(out var quoteValue))
        {
            JsonSerializer.Serialize(writer, quoteValue, options);
        }
        else if (value.TryGetClosingEnvelope(out var closingEnvelopeValue))
        {
            JsonSerializer.Serialize(writer, closingEnvelopeValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(V2HistoricalClosingResponse)} contains no valid value to serialize.");
        }
    }
}
