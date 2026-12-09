using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Extensions;
using Oddsrelay.Core.Models;

namespace Oddsrelay.Models.AnyOf;

/// <summary>
/// The newest <c>last_update</c> of the venue's markets, or later: it also moves when one of its markets is withdrawn, and never goes backwards while the venue stays.
/// </summary>
[JsonConverter(typeof(LastUpdateConverter))]
public record LastUpdate
{
    private readonly Optional<string> _stringValue;

    private readonly Optional<int> _intValue;

    private readonly Optional<JsonElement?> _jsonElementValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private LastUpdate(Optional<string> stringValue,
        Optional<int> intValue,
        Optional<JsonElement?> jsonElementValue,
        Optional<UnknownArm> unknownValue)
    {
        _stringValue = stringValue;
        _intValue = intValue;
        _jsonElementValue = jsonElementValue;
        _unknownValue = unknownValue;
    }

    public static LastUpdate String(string value) => new(Optional<string>.Some(value), default, default, default);

    public static LastUpdate Int(int value) => new(default, Optional<int>.Some(value), default, default);

    public static LastUpdate JsonElement(JsonElement? value) =>
        new(default, default, Optional<JsonElement?>.Some(value), default);

    internal static LastUpdate Unknown(JsonElement value) =>
        new(default, default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetString([NotNullWhen(true)] out string? value) => _stringValue.TryGetValue(out value);

    public bool TryGetInt(out int value) => _intValue.TryGetValue(out value);

    public bool TryGetJsonElement(out JsonElement? value) => _jsonElementValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator LastUpdate(string value) => String(value);

    public static implicit operator LastUpdate(int value) => Int(value);

    public TResult Match<TResult>(Func<string, TResult> onString,
        Func<int, TResult> onInt,
        Func<JsonElement?, TResult> onJsonElement,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetString(out var stringValue) => onString(stringValue),
            _ when TryGetInt(out var intValue) => onInt(intValue),
            _ when TryGetJsonElement(out var jsonElementValue) => onJsonElement(jsonElementValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(LastUpdate)} holds no value.")
        };

    public void Match(Action<string> onString,
        Action<int> onInt,
        Action<JsonElement?> onJsonElement,
        Action<JsonElement> otherwise)
    {
        if (TryGetString(out var stringValue)) onString(stringValue);
        else if (TryGetInt(out var intValue)) onInt(intValue);
        else if (TryGetJsonElement(out var jsonElementValue)) onJsonElement(jsonElementValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(LastUpdate)} holds no value.");
    }

    public virtual bool Equals(LastUpdate? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetString(out var value) => other.TryGetString(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetInt(out var value) => other.TryGetInt(out var otherValue)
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

        if (TryGetString(out var stringValue))
        {
            hash.Add(0);
            hash.AddValue(stringValue);
        }
        else if (TryGetInt(out var intValue))
        {
            hash.Add(1);
            hash.AddValue(intValue);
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

file sealed class LastUpdateConverter : JsonConverter<LastUpdate>
{
    public override LastUpdate Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (root.ValueKind == JsonValueKind.String)
        {
            var value = root.GetString()!;
            return LastUpdate.String(value);
        }
        if (root.ValueKind == JsonValueKind.Number)
        {
            if (root.TryGetInt32(out var intValue))
            {
                return LastUpdate.Int(intValue);
            }
        }
        if (JsonSerializer.TryDeserialize<JsonElement?>(root, options, out var jsonElementValue))
        {
            return LastUpdate.JsonElement(jsonElementValue);
        }
        return LastUpdate.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, LastUpdate value, JsonSerializerOptions options)
    {
        if (value.TryGetString(out var stringValue))
        {
            JsonSerializer.Serialize(writer, stringValue, options);
        }
        else if (value.TryGetInt(out var intValue))
        {
            JsonSerializer.Serialize(writer, intValue, options);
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
            throw new JsonException($"{nameof(LastUpdate)} contains no valid value to serialize.");
        }
    }
}
