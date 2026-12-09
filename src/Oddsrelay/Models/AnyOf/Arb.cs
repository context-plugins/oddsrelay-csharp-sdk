using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Extensions;
using Oddsrelay.Core.Models;

namespace Oddsrelay.Models.AnyOf;

/// <summary>
/// Null when no set passes.
/// </summary>
[JsonConverter(typeof(ArbConverter))]
public record Arb
{
    private readonly Optional<SpotlightArb> _spotlightArbValue;

    private readonly Optional<JsonElement?> _jsonElementValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private Arb(Optional<SpotlightArb> spotlightArbValue,
        Optional<JsonElement?> jsonElementValue,
        Optional<UnknownArm> unknownValue)
    {
        _spotlightArbValue = spotlightArbValue;
        _jsonElementValue = jsonElementValue;
        _unknownValue = unknownValue;
    }

    public static Arb SpotlightArb(SpotlightArb value) => new(Optional<SpotlightArb>.Some(value), default, default);

    public static Arb JsonElement(JsonElement? value) => new(default, Optional<JsonElement?>.Some(value), default);

    internal static Arb Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetSpotlightArb([NotNullWhen(true)] out SpotlightArb? value) =>
        _spotlightArbValue.TryGetValue(out value);

    public bool TryGetJsonElement(out JsonElement? value) => _jsonElementValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator Arb(SpotlightArb value) => SpotlightArb(value);

    public TResult Match<TResult>(Func<SpotlightArb, TResult> onSpotlightArb,
        Func<JsonElement?, TResult> onJsonElement,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetSpotlightArb(out var spotlightArbValue) => onSpotlightArb(spotlightArbValue),
            _ when TryGetJsonElement(out var jsonElementValue) => onJsonElement(jsonElementValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(Arb)} holds no value.")
        };

    public void Match(Action<SpotlightArb> onSpotlightArb,
        Action<JsonElement?> onJsonElement,
        Action<JsonElement> otherwise)
    {
        if (TryGetSpotlightArb(out var spotlightArbValue)) onSpotlightArb(spotlightArbValue);
        else if (TryGetJsonElement(out var jsonElementValue)) onJsonElement(jsonElementValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(Arb)} holds no value.");
    }

    public virtual bool Equals(Arb? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetSpotlightArb(out var value) => other.TryGetSpotlightArb(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetJsonElement(out var value) => other.TryGetJsonElement(out var otherValue)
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

        if (TryGetSpotlightArb(out var spotlightArbValue))
        {
            hash.Add(0);
            hash.AddValue(spotlightArbValue);
        }
        else if (TryGetJsonElement(out var jsonElementValue))
        {
            hash.Add(1);
            hash.AddValue(jsonElementValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class ArbConverter : JsonConverter<Arb>
{
    public override Arb Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<SpotlightArb>(root, options, out var spotlightArbValue))
        {
            return Arb.SpotlightArb(spotlightArbValue);
        }
        if (JsonSerializer.TryDeserialize<JsonElement?>(root, options, out var jsonElementValue))
        {
            return Arb.JsonElement(jsonElementValue);
        }
        return Arb.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, Arb value, JsonSerializerOptions options)
    {
        if (value.TryGetSpotlightArb(out var spotlightArbValue))
        {
            JsonSerializer.Serialize(writer, spotlightArbValue, options);
        }
        else if (value.TryGetJsonElement(out var jsonElementValue))
        {
            JsonSerializer.Serialize(writer, jsonElementValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(Arb)} contains no valid value to serialize.");
        }
    }
}
