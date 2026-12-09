using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Extensions;
using Oddsrelay.Core.Models;

namespace Oddsrelay.Models.AnyOf;

/// <summary>
/// When this venue's market last changed, to the second: a price, lay price, <c>available</c> or <c>back_available</c> moved, an outcome appeared or was withdrawn, or the market reached this event from another listing of it (a merge or re-key). It never goes backwards while the market stays. It is when we saw the change, not when the bookmaker made it, and it reaches the board shortly after: overlap <c>updatedSince</c> by 15 s. A venue's rows coming back after a few seconds off the board can move it with no price changed, and so can a restart of our raw service, once: dedupe on content. It is not a heartbeat: a quiet venue's <c>last_update</c> ages while the venue is still read (venue freshness is <c>last_seen</c> in keyed <c>/v2/coverage</c>).
/// </summary>
[JsonConverter(typeof(LastUpdateMarketConverter))]
public record LastUpdateMarket
{
    private readonly Optional<string> _stringValue;

    private readonly Optional<int> _intValue;

    private readonly Optional<JsonElement?> _jsonElementValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private LastUpdateMarket(Optional<string> stringValue,
        Optional<int> intValue,
        Optional<JsonElement?> jsonElementValue,
        Optional<UnknownArm> unknownValue)
    {
        _stringValue = stringValue;
        _intValue = intValue;
        _jsonElementValue = jsonElementValue;
        _unknownValue = unknownValue;
    }

    public static LastUpdateMarket String(string value) => new(Optional<string>.Some(value), default, default, default);

    public static LastUpdateMarket Int(int value) => new(default, Optional<int>.Some(value), default, default);

    public static LastUpdateMarket JsonElement(JsonElement? value) =>
        new(default, default, Optional<JsonElement?>.Some(value), default);

    internal static LastUpdateMarket Unknown(JsonElement value) =>
        new(default, default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetString([NotNullWhen(true)] out string? value) => _stringValue.TryGetValue(out value);

    public bool TryGetInt(out int value) => _intValue.TryGetValue(out value);

    public bool TryGetJsonElement(out JsonElement? value) => _jsonElementValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator LastUpdateMarket(string value) => String(value);

    public static implicit operator LastUpdateMarket(int value) => Int(value);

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
            _ => throw new InvalidOperationException($"{nameof(LastUpdateMarket)} holds no value.")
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
        else throw new InvalidOperationException($"{nameof(LastUpdateMarket)} holds no value.");
    }

    public virtual bool Equals(LastUpdateMarket? other)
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

file sealed class LastUpdateMarketConverter : JsonConverter<LastUpdateMarket>
{
    public override LastUpdateMarket Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (root.ValueKind == JsonValueKind.String)
        {
            var value = root.GetString()!;
            return LastUpdateMarket.String(value);
        }
        if (root.ValueKind == JsonValueKind.Number)
        {
            if (root.TryGetInt32(out var intValue))
            {
                return LastUpdateMarket.Int(intValue);
            }
        }
        if (JsonSerializer.TryDeserialize<JsonElement?>(root, options, out var jsonElementValue))
        {
            return LastUpdateMarket.JsonElement(jsonElementValue);
        }
        return LastUpdateMarket.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, LastUpdateMarket value, JsonSerializerOptions options)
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
            throw new JsonException($"{nameof(LastUpdateMarket)} contains no valid value to serialize.");
        }
    }
}
