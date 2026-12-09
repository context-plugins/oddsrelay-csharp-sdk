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
[JsonConverter(typeof(LayMatchedOutcomeConverter))]
public record LayMatchedOutcome
{
    private readonly Optional<IReadOnlyList<Lay>> _listOfLayValue;

    private readonly Optional<Lay1> _lay1Value;

    private readonly Optional<UnknownArm> _unknownValue;

    private LayMatchedOutcome(Optional<IReadOnlyList<Lay>> listOfLayValue,
        Optional<Lay1> lay1Value,
        Optional<UnknownArm> unknownValue)
    {
        _listOfLayValue = listOfLayValue;
        _lay1Value = lay1Value;
        _unknownValue = unknownValue;
    }

    public static LayMatchedOutcome ListOfLay(IReadOnlyList<Lay> value) =>
        new(Optional<IReadOnlyList<Lay>>.Some(value), default, default);

    public static LayMatchedOutcome Lay1(Lay1 value) => new(default, Optional<Lay1>.Some(value), default);

    internal static LayMatchedOutcome Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetListOfLay([NotNullWhen(true)] out IReadOnlyList<Lay>? value) =>
        _listOfLayValue.TryGetValue(out value);

    public bool TryGetLay1([NotNullWhen(true)] out Lay1? value) => _lay1Value.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator LayMatchedOutcome(Lay1 value) => Lay1(value);

    public TResult Match<TResult>(Func<IReadOnlyList<Lay>, TResult> onListOfLay,
        Func<Lay1, TResult> onLay1,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetListOfLay(out var listOfLayValue) => onListOfLay(listOfLayValue),
            _ when TryGetLay1(out var lay1Value) => onLay1(lay1Value),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(LayMatchedOutcome)} holds no value.")
        };

    public void Match(Action<IReadOnlyList<Lay>> onListOfLay, Action<Lay1> onLay1, Action<JsonElement> otherwise)
    {
        if (TryGetListOfLay(out var listOfLayValue)) onListOfLay(listOfLayValue);
        else if (TryGetLay1(out var lay1Value)) onLay1(lay1Value);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(LayMatchedOutcome)} holds no value.");
    }

    public virtual bool Equals(LayMatchedOutcome? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetListOfLay(out var value) => other.TryGetListOfLay(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetLay1(out var value) => other.TryGetLay1(out var otherValue)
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
        else if (TryGetLay1(out var lay1Value))
        {
            hash.Add(1);
            hash.AddValue(lay1Value);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class LayMatchedOutcomeConverter : JsonConverter<LayMatchedOutcome>
{
    public override LayMatchedOutcome Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<IReadOnlyList<Lay>>(root, options, out var listOfLayValue))
        {
            return LayMatchedOutcome.ListOfLay(listOfLayValue);
        }
        if (JsonSerializer.TryDeserialize<Lay1>(root, options, out var lay1Value))
        {
            return LayMatchedOutcome.Lay1(lay1Value);
        }
        return LayMatchedOutcome.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, LayMatchedOutcome value, JsonSerializerOptions options)
    {
        if (value.TryGetListOfLay(out var listOfLayValue))
        {
            JsonSerializer.Serialize(writer, listOfLayValue, options);
        }
        else if (value.TryGetLay1(out var lay1Value))
        {
            JsonSerializer.Serialize(writer, lay1Value, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(LayMatchedOutcome)} contains no valid value to serialize.");
        }
    }
}
