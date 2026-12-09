using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Extensions;
using Oddsrelay.Core.Models;

namespace Oddsrelay.Models.AnyOf;

[JsonConverter(typeof(V2OddsResponseConverter))]
public record V2OddsResponse
{
    private readonly Optional<Quote> _quoteValue;

    private readonly Optional<IReadOnlyList<MatchedEvent>> _listOfMatchedEventValue;

    private readonly Optional<MatchedEnvelope> _matchedEnvelopeValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private V2OddsResponse(Optional<Quote> quoteValue,
        Optional<IReadOnlyList<MatchedEvent>> listOfMatchedEventValue,
        Optional<MatchedEnvelope> matchedEnvelopeValue,
        Optional<UnknownArm> unknownValue)
    {
        _quoteValue = quoteValue;
        _listOfMatchedEventValue = listOfMatchedEventValue;
        _matchedEnvelopeValue = matchedEnvelopeValue;
        _unknownValue = unknownValue;
    }

    public static V2OddsResponse Quote(Quote value) => new(Optional<Quote>.Some(value), default, default, default);

    public static V2OddsResponse ListOfMatchedEvent(IReadOnlyList<MatchedEvent> value) =>
        new(default, Optional<IReadOnlyList<MatchedEvent>>.Some(value), default, default);

    public static V2OddsResponse MatchedEnvelope(MatchedEnvelope value) =>
        new(default, default, Optional<MatchedEnvelope>.Some(value), default);

    internal static V2OddsResponse Unknown(JsonElement value) =>
        new(default, default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetQuote([NotNullWhen(true)] out Quote? value) => _quoteValue.TryGetValue(out value);

    public bool TryGetListOfMatchedEvent([NotNullWhen(true)] out IReadOnlyList<MatchedEvent>? value) =>
        _listOfMatchedEventValue.TryGetValue(out value);

    public bool TryGetMatchedEnvelope([NotNullWhen(true)] out MatchedEnvelope? value) =>
        _matchedEnvelopeValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator V2OddsResponse(Quote value) => Quote(value);

    public static implicit operator V2OddsResponse(MatchedEnvelope value) => MatchedEnvelope(value);

    public TResult Match<TResult>(Func<Quote, TResult> onQuote,
        Func<IReadOnlyList<MatchedEvent>, TResult> onListOfMatchedEvent,
        Func<MatchedEnvelope, TResult> onMatchedEnvelope,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetQuote(out var quoteValue) => onQuote(quoteValue),
            _ when TryGetListOfMatchedEvent(out var listOfMatchedEventValue) => onListOfMatchedEvent(
                listOfMatchedEventValue),
            _ when TryGetMatchedEnvelope(out var matchedEnvelopeValue) => onMatchedEnvelope(matchedEnvelopeValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(V2OddsResponse)} holds no value.")
        };

    public void Match(Action<Quote> onQuote,
        Action<IReadOnlyList<MatchedEvent>> onListOfMatchedEvent,
        Action<MatchedEnvelope> onMatchedEnvelope,
        Action<JsonElement> otherwise)
    {
        if (TryGetQuote(out var quoteValue)) onQuote(quoteValue);
        else if (TryGetListOfMatchedEvent(out var listOfMatchedEventValue)) onListOfMatchedEvent(
            listOfMatchedEventValue);
        else if (TryGetMatchedEnvelope(out var matchedEnvelopeValue)) onMatchedEnvelope(matchedEnvelopeValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(V2OddsResponse)} holds no value.");
    }

    public virtual bool Equals(V2OddsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetQuote(out var value) => other.TryGetQuote(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetListOfMatchedEvent(out var value) => other.TryGetListOfMatchedEvent(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetMatchedEnvelope(out var value) => other.TryGetMatchedEnvelope(out var otherValue)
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
        else if (TryGetListOfMatchedEvent(out var listOfMatchedEventValue))
        {
            hash.Add(1);
            hash.AddValue(listOfMatchedEventValue);
        }
        else if (TryGetMatchedEnvelope(out var matchedEnvelopeValue))
        {
            hash.Add(2);
            hash.AddValue(matchedEnvelopeValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(3);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class V2OddsResponseConverter : JsonConverter<V2OddsResponse>
{
    public override V2OddsResponse Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<Quote>(root, options, out var quoteValue))
        {
            return V2OddsResponse.Quote(quoteValue);
        }
        if (JsonSerializer.TryDeserialize<IReadOnlyList<MatchedEvent>>(root, options, out var listOfMatchedEventValue))
        {
            return V2OddsResponse.ListOfMatchedEvent(listOfMatchedEventValue);
        }
        if (JsonSerializer.TryDeserialize<MatchedEnvelope>(root, options, out var matchedEnvelopeValue))
        {
            return V2OddsResponse.MatchedEnvelope(matchedEnvelopeValue);
        }
        return V2OddsResponse.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, V2OddsResponse value, JsonSerializerOptions options)
    {
        if (value.TryGetQuote(out var quoteValue))
        {
            JsonSerializer.Serialize(writer, quoteValue, options);
        }
        else if (value.TryGetListOfMatchedEvent(out var listOfMatchedEventValue))
        {
            JsonSerializer.Serialize(writer, listOfMatchedEventValue, options);
        }
        else if (value.TryGetMatchedEnvelope(out var matchedEnvelopeValue))
        {
            JsonSerializer.Serialize(writer, matchedEnvelopeValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(V2OddsResponse)} contains no valid value to serialize.");
        }
    }
}
