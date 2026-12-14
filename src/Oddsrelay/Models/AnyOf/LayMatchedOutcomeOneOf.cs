using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Extensions;
using Oddsrelay.Core.Models;

namespace Oddsrelay.Models.AnyOf;

/// <summary>
/// Lowest price first. An array of exchange offers; on <c>each-way</c> and <c>extra-place</c> an object <c>{win, place}</c> of two such arrays; absent on <c>dutching</c>.
/// </summary>
[JsonConverter(typeof(LayMatchedOutcomeOneOfConverter))]
public record LayMatchedOutcomeOneOf
{
    private readonly Optional<IReadOnlyList<Lay>> _listOfLayValue;

    private readonly Optional<LayMatchedOutcome> _layMatchedOutcomeValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private LayMatchedOutcomeOneOf(Optional<IReadOnlyList<Lay>> listOfLayValue,
        Optional<LayMatchedOutcome> layMatchedOutcomeValue,
        Optional<UnknownArm> unknownValue)
    {
        _listOfLayValue = listOfLayValue;
        _layMatchedOutcomeValue = layMatchedOutcomeValue;
        _unknownValue = unknownValue;
    }

    public static LayMatchedOutcomeOneOf ListOfLay(IReadOnlyList<Lay> value) =>
        new(Optional<IReadOnlyList<Lay>>.Some(value), default, default);

    public static LayMatchedOutcomeOneOf LayMatchedOutcome(LayMatchedOutcome value) =>
        new(default, Optional<LayMatchedOutcome>.Some(value), default);

    internal static LayMatchedOutcomeOneOf Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetListOfLay([NotNullWhen(true)] out IReadOnlyList<Lay>? value) =>
        _listOfLayValue.TryGetValue(out value);

    public bool TryGetLayMatchedOutcome([NotNullWhen(true)] out LayMatchedOutcome? value) =>
        _layMatchedOutcomeValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator LayMatchedOutcomeOneOf(LayMatchedOutcome value) => LayMatchedOutcome(value);

    public TResult Match<TResult>(Func<IReadOnlyList<Lay>, TResult> onListOfLay,
        Func<LayMatchedOutcome, TResult> onLayMatchedOutcome,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetListOfLay(out var listOfLayValue) => onListOfLay(listOfLayValue),
            _ when TryGetLayMatchedOutcome(out var layMatchedOutcomeValue) => onLayMatchedOutcome(
                layMatchedOutcomeValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(LayMatchedOutcomeOneOf)} holds no value.")
        };

    public void Match(Action<IReadOnlyList<Lay>> onListOfLay,
        Action<LayMatchedOutcome> onLayMatchedOutcome,
        Action<JsonElement> otherwise)
    {
        if (TryGetListOfLay(out var listOfLayValue)) onListOfLay(listOfLayValue);
        else if (TryGetLayMatchedOutcome(out var layMatchedOutcomeValue)) onLayMatchedOutcome(layMatchedOutcomeValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(LayMatchedOutcomeOneOf)} holds no value.");
    }

    public virtual bool Equals(LayMatchedOutcomeOneOf? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetListOfLay(out var value) => other.TryGetListOfLay(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetLayMatchedOutcome(out var value) => other.TryGetLayMatchedOutcome(out var otherValue)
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

        if (TryGetListOfLay(out var listOfLayValue))
        {
            hash.Add(0);
            hash.AddValue(listOfLayValue);
        }
        else if (TryGetLayMatchedOutcome(out var layMatchedOutcomeValue))
        {
            hash.Add(1);
            hash.AddValue(layMatchedOutcomeValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class LayMatchedOutcomeOneOfConverter : JsonConverter<LayMatchedOutcomeOneOf>
{
    public override LayMatchedOutcomeOneOf Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<IReadOnlyList<Lay>>(root, options, out var listOfLayValue))
        {
            return LayMatchedOutcomeOneOf.ListOfLay(listOfLayValue);
        }
        if (JsonSerializer.TryDeserialize<LayMatchedOutcome>(root, options, out var layMatchedOutcomeValue))
        {
            return LayMatchedOutcomeOneOf.LayMatchedOutcome(layMatchedOutcomeValue);
        }
        return LayMatchedOutcomeOneOf.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, LayMatchedOutcomeOneOf value, JsonSerializerOptions options)
    {
        if (value.TryGetListOfLay(out var listOfLayValue))
        {
            JsonSerializer.Serialize(writer, listOfLayValue, options);
        }
        else if (value.TryGetLayMatchedOutcome(out var layMatchedOutcomeValue))
        {
            JsonSerializer.Serialize(writer, layMatchedOutcomeValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(LayMatchedOutcomeOneOf)} contains no valid value to serialize.");
        }
    }
}
