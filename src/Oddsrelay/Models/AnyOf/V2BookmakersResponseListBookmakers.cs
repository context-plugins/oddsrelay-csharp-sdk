using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Extensions;
using Oddsrelay.Core.Models;

namespace Oddsrelay.Models.AnyOf;

[JsonConverter(typeof(V2BookmakersResponseListBookmakersConverter))]
public record V2BookmakersResponseListBookmakers
{
    private readonly Optional<V2BookmakersResponse> _v2BookmakersResponseValue;

    private readonly Optional<IReadOnlyList<Venue>> _listOfVenueValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private V2BookmakersResponseListBookmakers(Optional<V2BookmakersResponse> v2BookmakersResponseValue,
        Optional<IReadOnlyList<Venue>> listOfVenueValue,
        Optional<UnknownArm> unknownValue)
    {
        _v2BookmakersResponseValue = v2BookmakersResponseValue;
        _listOfVenueValue = listOfVenueValue;
        _unknownValue = unknownValue;
    }

    public static V2BookmakersResponseListBookmakers V2BookmakersResponse(V2BookmakersResponse value) =>
        new(Optional<V2BookmakersResponse>.Some(value), default, default);

    public static V2BookmakersResponseListBookmakers ListOfVenue(IReadOnlyList<Venue> value) =>
        new(default, Optional<IReadOnlyList<Venue>>.Some(value), default);

    internal static V2BookmakersResponseListBookmakers Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetV2BookmakersResponse([NotNullWhen(true)] out V2BookmakersResponse? value) =>
        _v2BookmakersResponseValue.TryGetValue(out value);

    public bool TryGetListOfVenue([NotNullWhen(true)] out IReadOnlyList<Venue>? value) =>
        _listOfVenueValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator V2BookmakersResponseListBookmakers(V2BookmakersResponse value) =>
        V2BookmakersResponse(value);

    public TResult Match<TResult>(Func<V2BookmakersResponse, TResult> onV2BookmakersResponse,
        Func<IReadOnlyList<Venue>, TResult> onListOfVenue,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetV2BookmakersResponse(out var v2BookmakersResponseValue) => onV2BookmakersResponse(
                v2BookmakersResponseValue),
            _ when TryGetListOfVenue(out var listOfVenueValue) => onListOfVenue(listOfVenueValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(V2BookmakersResponseListBookmakers)} holds no value.")
        };

    public void Match(Action<V2BookmakersResponse> onV2BookmakersResponse,
        Action<IReadOnlyList<Venue>> onListOfVenue,
        Action<JsonElement> otherwise)
    {
        if (TryGetV2BookmakersResponse(out var v2BookmakersResponseValue)) onV2BookmakersResponse(
            v2BookmakersResponseValue);
        else if (TryGetListOfVenue(out var listOfVenueValue)) onListOfVenue(listOfVenueValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(V2BookmakersResponseListBookmakers)} holds no value.");
    }

    public virtual bool Equals(V2BookmakersResponseListBookmakers? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetV2BookmakersResponse(out var value) => other.TryGetV2BookmakersResponse(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetListOfVenue(out var value) => other.TryGetListOfVenue(out var otherValue)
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

        if (TryGetV2BookmakersResponse(out var v2BookmakersResponseValue))
        {
            hash.Add(0);
            hash.AddValue(v2BookmakersResponseValue);
        }
        else if (TryGetListOfVenue(out var listOfVenueValue))
        {
            hash.Add(1);
            hash.AddValue(listOfVenueValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class V2BookmakersResponseListBookmakersConverter : JsonConverter<V2BookmakersResponseListBookmakers>
{
    public override V2BookmakersResponseListBookmakers Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<V2BookmakersResponse>(root, options, out var v2BookmakersResponseValue))
        {
            return V2BookmakersResponseListBookmakers.V2BookmakersResponse(v2BookmakersResponseValue);
        }
        if (JsonSerializer.TryDeserialize<IReadOnlyList<Venue>>(root, options, out var listOfVenueValue))
        {
            return V2BookmakersResponseListBookmakers.ListOfVenue(listOfVenueValue);
        }
        return V2BookmakersResponseListBookmakers.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        V2BookmakersResponseListBookmakers value,
        JsonSerializerOptions options)
    {
        if (value.TryGetV2BookmakersResponse(out var v2BookmakersResponseValue))
        {
            JsonSerializer.Serialize(writer, v2BookmakersResponseValue, options);
        }
        else if (value.TryGetListOfVenue(out var listOfVenueValue))
        {
            JsonSerializer.Serialize(writer, listOfVenueValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException(
                $"{nameof(V2BookmakersResponseListBookmakers)} contains no valid value to serialize.");
        }
    }
}
