using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Extensions;
using Oddsrelay.Core.Models;

namespace Oddsrelay.Models.AnyOf;

/// <summary>
/// A prediction market's fee formula. Prices are gross (the venue's own); apply this to compute what a taker receives. <c>quadratic</c>: fee = coefficient x contracts x price x (1 - price), <c>taker_coef</c> for a taker, <c>maker_coef</c> for a maker, times <c>multiplier</c>. <c>live_only</c>: <c>coef</c> charged only once the event is live, none before. <c>commission_on_net_winnings</c>: <c>rate</c> of net winnings.
/// </summary>
[JsonConverter(typeof(FeeModel3Converter))]
public record FeeModel3
{
    private readonly Optional<FeeModel> _feeModelValue;

    private readonly Optional<FeeModel1> _feeModel1Value;

    private readonly Optional<FeeModel2> _feeModel2Value;

    private readonly Optional<UnknownArm> _unknownValue;

    private FeeModel3(Optional<FeeModel> feeModelValue,
        Optional<FeeModel1> feeModel1Value,
        Optional<FeeModel2> feeModel2Value,
        Optional<UnknownArm> unknownValue)
    {
        _feeModelValue = feeModelValue;
        _feeModel1Value = feeModel1Value;
        _feeModel2Value = feeModel2Value;
        _unknownValue = unknownValue;
    }

    public static FeeModel3 FeeModel(FeeModel value) => new(Optional<FeeModel>.Some(value), default, default, default);

    public static FeeModel3 FeeModel1(FeeModel1 value) =>
        new(default, Optional<FeeModel1>.Some(value), default, default);

    public static FeeModel3 FeeModel2(FeeModel2 value) =>
        new(default, default, Optional<FeeModel2>.Some(value), default);

    internal static FeeModel3 Unknown(JsonElement value) =>
        new(default, default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetFeeModel([NotNullWhen(true)] out FeeModel? value) => _feeModelValue.TryGetValue(out value);

    public bool TryGetFeeModel1([NotNullWhen(true)] out FeeModel1? value) => _feeModel1Value.TryGetValue(out value);

    public bool TryGetFeeModel2([NotNullWhen(true)] out FeeModel2? value) => _feeModel2Value.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator FeeModel3(FeeModel value) => FeeModel(value);

    public static implicit operator FeeModel3(FeeModel1 value) => FeeModel1(value);

    public static implicit operator FeeModel3(FeeModel2 value) => FeeModel2(value);

    public TResult Match<TResult>(Func<FeeModel, TResult> onFeeModel,
        Func<FeeModel1, TResult> onFeeModel1,
        Func<FeeModel2, TResult> onFeeModel2,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetFeeModel(out var feeModelValue) => onFeeModel(feeModelValue),
            _ when TryGetFeeModel1(out var feeModel1Value) => onFeeModel1(feeModel1Value),
            _ when TryGetFeeModel2(out var feeModel2Value) => onFeeModel2(feeModel2Value),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(FeeModel3)} holds no value.")
        };

    public void Match(Action<FeeModel> onFeeModel,
        Action<FeeModel1> onFeeModel1,
        Action<FeeModel2> onFeeModel2,
        Action<JsonElement> otherwise)
    {
        if (TryGetFeeModel(out var feeModelValue)) onFeeModel(feeModelValue);
        else if (TryGetFeeModel1(out var feeModel1Value)) onFeeModel1(feeModel1Value);
        else if (TryGetFeeModel2(out var feeModel2Value)) onFeeModel2(feeModel2Value);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(FeeModel3)} holds no value.");
    }

    public virtual bool Equals(FeeModel3? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetFeeModel(out var value) => other.TryGetFeeModel(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetFeeModel1(out var value) => other.TryGetFeeModel1(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetFeeModel2(out var value) => other.TryGetFeeModel2(out var otherValue)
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

        if (TryGetFeeModel(out var feeModelValue))
        {
            hash.Add(0);
            hash.AddValue(feeModelValue);
        }
        else if (TryGetFeeModel1(out var feeModel1Value))
        {
            hash.Add(1);
            hash.AddValue(feeModel1Value);
        }
        else if (TryGetFeeModel2(out var feeModel2Value))
        {
            hash.Add(2);
            hash.AddValue(feeModel2Value);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(3);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class FeeModel3Converter : JsonConverter<FeeModel3>
{
    public override FeeModel3 Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<FeeModel>(root, options, out var feeModelValue))
        {
            return FeeModel3.FeeModel(feeModelValue);
        }
        if (JsonSerializer.TryDeserialize<FeeModel1>(root, options, out var feeModel1Value))
        {
            return FeeModel3.FeeModel1(feeModel1Value);
        }
        if (JsonSerializer.TryDeserialize<FeeModel2>(root, options, out var feeModel2Value))
        {
            return FeeModel3.FeeModel2(feeModel2Value);
        }
        return FeeModel3.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, FeeModel3 value, JsonSerializerOptions options)
    {
        if (value.TryGetFeeModel(out var feeModelValue))
        {
            JsonSerializer.Serialize(writer, feeModelValue, options);
        }
        else if (value.TryGetFeeModel1(out var feeModel1Value))
        {
            JsonSerializer.Serialize(writer, feeModel1Value, options);
        }
        else if (value.TryGetFeeModel2(out var feeModel2Value))
        {
            JsonSerializer.Serialize(writer, feeModel2Value, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(FeeModel3)} contains no valid value to serialize.");
        }
    }
}
