using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Oddsrelay.Core.ErrorResponse;
using Oddsrelay.Core.Models;
using Oddsrelay.Models;

namespace Oddsrelay.Errors;

public sealed class EventChangesError : ApiError
{
    private readonly Optional<Error400> _error400Value;

    private readonly Optional<Error4002> _error4002Value;

    private readonly Optional<Error403> _error403Value;

    private readonly Optional<Error4032> _error4032Value;

    private readonly Optional<Error410> _error410Value;

    private readonly Optional<Error4292> _error4292Value;

    private readonly Optional<Error503> _error503Value;

    private readonly Optional<RawError> _noContentValue;

    private EventChangesError(Optional<Error400> error400Value,
        Optional<Error4002> error4002Value,
        Optional<Error403> error403Value,
        Optional<Error4032> error4032Value,
        Optional<Error410> error410Value,
        Optional<Error4292> error4292Value,
        Optional<Error503> error503Value,
        Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _error400Value = error400Value;
        _error4002Value = error4002Value;
        _error403Value = error403Value;
        _error4032Value = error4032Value;
        _error410Value = error410Value;
        _error4292Value = error4292Value;
        _error503Value = error503Value;
        _noContentValue = noContentValue;
    }

    private static EventChangesError AsError400(Error400 value) =>
        new(Optional<Error400>.Some(value), default, default, default, default, default, default, default, default);

    private static EventChangesError AsError4002(Error4002 value) =>
        new(default, Optional<Error4002>.Some(value), default, default, default, default, default, default, default);

    private static EventChangesError AsError403(Error403 value) =>
        new(default, default, Optional<Error403>.Some(value), default, default, default, default, default, default);

    private static EventChangesError AsError4032(Error4032 value) =>
        new(default, default, default, Optional<Error4032>.Some(value), default, default, default, default, default);

    private static EventChangesError AsError410(Error410 value) =>
        new(default, default, default, default, Optional<Error410>.Some(value), default, default, default, default);

    private static EventChangesError AsError4292(Error4292 value) =>
        new(default, default, default, default, default, Optional<Error4292>.Some(value), default, default, default);

    private static EventChangesError AsError503(Error503 value) =>
        new(default, default, default, default, default, default, Optional<Error503>.Some(value), default, default);

    private static EventChangesError AsNoContent(RawError value) =>
        new(default, default, default, default, default, default, default, Optional<RawError>.Some(value), default);

    private static EventChangesError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetError400([NotNullWhen(true)] out Error400? value) => _error400Value.TryGetValue(out value);

    public bool TryGetError4002([NotNullWhen(true)] out Error4002? value) => _error4002Value.TryGetValue(out value);

    public bool TryGetError403([NotNullWhen(true)] out Error403? value) => _error403Value.TryGetValue(out value);

    public bool TryGetError4032([NotNullWhen(true)] out Error4032? value) => _error4032Value.TryGetValue(out value);

    public bool TryGetError410([NotNullWhen(true)] out Error410? value) => _error410Value.TryGetValue(out value);

    public bool TryGetError4292([NotNullWhen(true)] out Error4292? value) => _error4292Value.TryGetValue(out value);

    public bool TryGetError503([NotNullWhen(true)] out Error503? value) => _error503Value.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Error400, TResult> onError400,
        Func<Error4002, TResult> onError4002,
        Func<Error403, TResult> onError403,
        Func<Error4032, TResult> onError4032,
        Func<Error410, TResult> onError410,
        Func<Error4292, TResult> onError4292,
        Func<Error503, TResult> onError503,
        Func<RawError, TResult> onNoContent,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetError400(out var error400Value) => onError400(error400Value),
            _ when TryGetError4002(out var error4002Value) => onError4002(error4002Value),
            _ when TryGetError403(out var error403Value) => onError403(error403Value),
            _ when TryGetError4032(out var error4032Value) => onError4032(error4032Value),
            _ when TryGetError410(out var error410Value) => onError410(error410Value),
            _ when TryGetError4292(out var error4292Value) => onError4292(error4292Value),
            _ when TryGetError503(out var error503Value) => onError503(error503Value),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(EventChangesError)} holds no value.")
        };

    public void Match(Action<Error400> onError400,
        Action<Error4002> onError4002,
        Action<Error403> onError403,
        Action<Error4032> onError4032,
        Action<Error410> onError410,
        Action<Error4292> onError4292,
        Action<Error503> onError503,
        Action<RawError> onNoContent,
        Action<RawError> otherwise)
    {
        if (TryGetError400(out var error400Value)) onError400(error400Value);
        else if (TryGetError4002(out var error4002Value)) onError4002(error4002Value);
        else if (TryGetError403(out var error403Value)) onError403(error403Value);
        else if (TryGetError4032(out var error4032Value)) onError4032(error4032Value);
        else if (TryGetError410(out var error410Value)) onError410(error410Value);
        else if (TryGetError4292(out var error4292Value)) onError4292(error4292Value);
        else if (TryGetError503(out var error503Value)) onError503(error503Value);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(EventChangesError)} holds no value.");
    }

    private static Task<EventChangesError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 403 => response.Json<Error4032>().As(AsError4032),
            401 => response.Json<Error503>().As(AsError503),
            404 => response.Json<Error4002>().As(AsError4002),
            410 => response.Json<Error410>().As(AsError410),
            429 => response.Json<Error4292>().As(AsError4292),
            500 => response.Json<Error400>().As(AsError400),
            502 => response.RawBody().As(AsNoContent),
            503 => response.Json<Error403>().As(AsError403),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<EventChangesError> Response { get; } = new(Create);
}
