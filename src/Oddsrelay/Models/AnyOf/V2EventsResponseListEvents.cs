using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Oddsrelay.Core.Extensions;
using Oddsrelay.Core.Models;

namespace Oddsrelay.Models.AnyOf;

[JsonConverter(typeof(V2EventsResponseListEventsConverter))]
public record V2EventsResponseListEvents
{
    private readonly Optional<V2EventsResponse> _v2EventsResponseValue;

    private readonly Optional<IReadOnlyList<Event>> _listOfEventValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private V2EventsResponseListEvents(Optional<V2EventsResponse> v2EventsResponseValue,
        Optional<IReadOnlyList<Event>> listOfEventValue,
        Optional<UnknownArm> unknownValue)
    {
        _v2EventsResponseValue = v2EventsResponseValue;
        _listOfEventValue = listOfEventValue;
        _unknownValue = unknownValue;
    }

    public static V2EventsResponseListEvents V2EventsResponse(V2EventsResponse value) =>
        new(Optional<V2EventsResponse>.Some(value), default, default);

    public static V2EventsResponseListEvents ListOfEvent(IReadOnlyList<Event> value) =>
        new(default, Optional<IReadOnlyList<Event>>.Some(value), default);

    internal static V2EventsResponseListEvents Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetV2EventsResponse([NotNullWhen(true)] out V2EventsResponse? value) =>
        _v2EventsResponseValue.TryGetValue(out value);

    public bool TryGetListOfEvent([NotNullWhen(true)] out IReadOnlyList<Event>? value) =>
        _listOfEventValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator V2EventsResponseListEvents(V2EventsResponse value) => V2EventsResponse(value);

    public TResult Match<TResult>(Func<V2EventsResponse, TResult> onV2EventsResponse,
        Func<IReadOnlyList<Event>, TResult> onListOfEvent,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetV2EventsResponse(out var v2EventsResponseValue) => onV2EventsResponse(v2EventsResponseValue),
            _ when TryGetListOfEvent(out var listOfEventValue) => onListOfEvent(listOfEventValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(V2EventsResponseListEvents)} holds no value.")
        };

    public void Match(Action<V2EventsResponse> onV2EventsResponse,
        Action<IReadOnlyList<Event>> onListOfEvent,
        Action<JsonElement> otherwise)
    {
        if (TryGetV2EventsResponse(out var v2EventsResponseValue)) onV2EventsResponse(v2EventsResponseValue);
        else if (TryGetListOfEvent(out var listOfEventValue)) onListOfEvent(listOfEventValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(V2EventsResponseListEvents)} holds no value.");
    }

    public virtual bool Equals(V2EventsResponseListEvents? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetV2EventsResponse(out var value) => other.TryGetV2EventsResponse(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetListOfEvent(out var value) => other.TryGetListOfEvent(out var otherValue)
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

        if (TryGetV2EventsResponse(out var v2EventsResponseValue))
        {
            hash.Add(0);
            hash.AddValue(v2EventsResponseValue);
        }
        else if (TryGetListOfEvent(out var listOfEventValue))
        {
            hash.Add(1);
            hash.AddValue(listOfEventValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class V2EventsResponseListEventsConverter : JsonConverter<V2EventsResponseListEvents>
{
    public override V2EventsResponseListEvents Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<V2EventsResponse>(root, options, out var v2EventsResponseValue))
        {
            return V2EventsResponseListEvents.V2EventsResponse(v2EventsResponseValue);
        }
        if (JsonSerializer.TryDeserialize<IReadOnlyList<Event>>(root, options, out var listOfEventValue))
        {
            return V2EventsResponseListEvents.ListOfEvent(listOfEventValue);
        }
        return V2EventsResponseListEvents.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, V2EventsResponseListEvents value, JsonSerializerOptions options)
    {
        if (value.TryGetV2EventsResponse(out var v2EventsResponseValue))
        {
            JsonSerializer.Serialize(writer, v2EventsResponseValue, options);
        }
        else if (value.TryGetListOfEvent(out var listOfEventValue))
        {
            JsonSerializer.Serialize(writer, listOfEventValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(V2EventsResponseListEvents)} contains no valid value to serialize.");
        }
    }
}
