using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Extensions;
using Oddsrelay.Core.Models;

namespace Oddsrelay.Models.AnyOf;

[JsonConverter(typeof(CloseAvailableConverter))]
public record CloseAvailable
{
    private readonly Optional<int> _intValue;

    private readonly Optional<double> _doubleValue;

    private readonly Optional<JsonElement?> _jsonElementValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private CloseAvailable(Optional<int> intValue,
        Optional<double> doubleValue,
        Optional<JsonElement?> jsonElementValue,
        Optional<UnknownArm> unknownValue)
    {
        _intValue = intValue;
        _doubleValue = doubleValue;
        _jsonElementValue = jsonElementValue;
        _unknownValue = unknownValue;
    }

    public static CloseAvailable Int(int value) => new(Optional<int>.Some(value), default, default, default);

    public static CloseAvailable Double(double value) => new(default, Optional<double>.Some(value), default, default);

    public static CloseAvailable JsonElement(JsonElement? value) =>
        new(default, default, Optional<JsonElement?>.Some(value), default);

    internal static CloseAvailable Unknown(JsonElement value) =>
        new(default, default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetInt(out int value) => _intValue.TryGetValue(out value);

    public bool TryGetDouble(out double value) => _doubleValue.TryGetValue(out value);

    public bool TryGetJsonElement(out JsonElement? value) => _jsonElementValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator CloseAvailable(int value) => Int(value);

    public static implicit operator CloseAvailable(double value) => Double(value);

    public TResult Match<TResult>(Func<int, TResult> onInt,
        Func<double, TResult> onDouble,
        Func<JsonElement?, TResult> onJsonElement,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetInt(out var intValue) => onInt(intValue),
            _ when TryGetDouble(out var doubleValue) => onDouble(doubleValue),
            _ when TryGetJsonElement(out var jsonElementValue) => onJsonElement(jsonElementValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(CloseAvailable)} holds no value.")
        };

    public void Match(Action<int> onInt,
        Action<double> onDouble,
        Action<JsonElement?> onJsonElement,
        Action<JsonElement> otherwise)
    {
        if (TryGetInt(out var intValue)) onInt(intValue);
        else if (TryGetDouble(out var doubleValue)) onDouble(doubleValue);
        else if (TryGetJsonElement(out var jsonElementValue)) onJsonElement(jsonElementValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(CloseAvailable)} holds no value.");
    }

    public virtual bool Equals(CloseAvailable? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetInt(out var value) => other.TryGetInt(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetDouble(out var value) => other.TryGetDouble(out var otherValue)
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

        if (TryGetInt(out var intValue))
        {
            hash.Add(0);
            hash.AddValue(intValue);
        }
        else if (TryGetDouble(out var doubleValue))
        {
            hash.Add(1);
            hash.AddValue(doubleValue);
        }
        else if (TryGetJsonElement(out var jsonElementValue))
        {
            hash.Add(2);
            hash.AddValue(jsonElementValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(3);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class CloseAvailableConverter : JsonConverter<CloseAvailable>
{
    public override CloseAvailable Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (root.ValueKind == JsonValueKind.Number)
        {
            if (root.TryGetInt32(out var intValue))
            {
                return CloseAvailable.Int(intValue);
            }
        }
        if (JsonSerializer.TryDeserialize<double>(root, options, out var doubleValue))
        {
            return CloseAvailable.Double(doubleValue);
        }
        if (JsonSerializer.TryDeserialize<JsonElement?>(root, options, out var jsonElementValue))
        {
            return CloseAvailable.JsonElement(jsonElementValue);
        }
        return CloseAvailable.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, CloseAvailable value, JsonSerializerOptions options)
    {
        if (value.TryGetInt(out var intValue))
        {
            JsonSerializer.Serialize(writer, intValue, options);
        }
        else if (value.TryGetDouble(out var doubleValue))
        {
            JsonSerializer.Serialize(writer, doubleValue, options);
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
            throw new JsonException($"{nameof(CloseAvailable)} contains no valid value to serialize.");
        }
    }
}
