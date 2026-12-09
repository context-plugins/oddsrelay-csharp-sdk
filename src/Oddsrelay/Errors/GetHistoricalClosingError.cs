using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Oddsrelay.Core.ErrorResponse;
using Oddsrelay.Core.Models;
using Oddsrelay.Models;

namespace Oddsrelay.Errors;

public sealed class GetHistoricalClosingError : ApiError
{
    private readonly Optional<Error400> _error400Value;

    private readonly Optional<Error401> _error401Value;

    private readonly Optional<Error403> _error403Value;

    private readonly Optional<Error4032> _error4032Value;

    private readonly Optional<Error429> _error429Value;

    private readonly Optional<Error4292> _error4292Value;

    private readonly Optional<Error503> _error503Value;

    private readonly Optional<V2HistoricalClosing404ErrorGetHistoricalClosing> _v2HistoricalClosing404ErrorGetHistoricalClosingValue;

    private GetHistoricalClosingError(Optional<Error400> error400Value,
        Optional<Error401> error401Value,
        Optional<Error403> error403Value,
        Optional<Error4032> error4032Value,
        Optional<Error429> error429Value,
        Optional<Error4292> error4292Value,
        Optional<Error503> error503Value,
        Optional<V2HistoricalClosing404ErrorGetHistoricalClosing> v2HistoricalClosing404ErrorGetHistoricalClosingValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _error400Value = error400Value;
        _error401Value = error401Value;
        _error403Value = error403Value;
        _error4032Value = error4032Value;
        _error429Value = error429Value;
        _error4292Value = error4292Value;
        _error503Value = error503Value;
        _v2HistoricalClosing404ErrorGetHistoricalClosingValue = v2HistoricalClosing404ErrorGetHistoricalClosingValue;
    }

    private static GetHistoricalClosingError AsError400(Error400 value) =>
        new(Optional<Error400>.Some(value), default, default, default, default, default, default, default, default);

    private static GetHistoricalClosingError AsError401(Error401 value) =>
        new(default, Optional<Error401>.Some(value), default, default, default, default, default, default, default);

    private static GetHistoricalClosingError AsError403(Error403 value) =>
        new(default, default, Optional<Error403>.Some(value), default, default, default, default, default, default);

    private static GetHistoricalClosingError AsError4032(Error4032 value) =>
        new(default, default, default, Optional<Error4032>.Some(value), default, default, default, default, default);

    private static GetHistoricalClosingError AsError429(Error429 value) =>
        new(default, default, default, default, Optional<Error429>.Some(value), default, default, default, default);

    private static GetHistoricalClosingError AsError4292(Error4292 value) =>
        new(default, default, default, default, default, Optional<Error4292>.Some(value), default, default, default);

    private static GetHistoricalClosingError AsError503(Error503 value) =>
        new(default, default, default, default, default, default, Optional<Error503>.Some(value), default, default);

    private static GetHistoricalClosingError AsV2HistoricalClosing404ErrorGetHistoricalClosing(V2HistoricalClosing404ErrorGetHistoricalClosing value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<V2HistoricalClosing404ErrorGetHistoricalClosing>.Some(value),
            default);

    private static GetHistoricalClosingError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetError400([NotNullWhen(true)] out Error400? value) => _error400Value.TryGetValue(out value);

    public bool TryGetError401([NotNullWhen(true)] out Error401? value) => _error401Value.TryGetValue(out value);

    public bool TryGetError403([NotNullWhen(true)] out Error403? value) => _error403Value.TryGetValue(out value);

    public bool TryGetError4032([NotNullWhen(true)] out Error4032? value) => _error4032Value.TryGetValue(out value);

    public bool TryGetError429([NotNullWhen(true)] out Error429? value) => _error429Value.TryGetValue(out value);

    public bool TryGetError4292([NotNullWhen(true)] out Error4292? value) => _error4292Value.TryGetValue(out value);

    public bool TryGetError503([NotNullWhen(true)] out Error503? value) => _error503Value.TryGetValue(out value);

    public bool TryGetV2HistoricalClosing404ErrorGetHistoricalClosing([NotNullWhen(true)] out V2HistoricalClosing404ErrorGetHistoricalClosing? value) =>
        _v2HistoricalClosing404ErrorGetHistoricalClosingValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Error400, TResult> onError400,
        Func<Error401, TResult> onError401,
        Func<Error403, TResult> onError403,
        Func<Error4032, TResult> onError4032,
        Func<Error429, TResult> onError429,
        Func<Error4292, TResult> onError4292,
        Func<Error503, TResult> onError503,
        Func<V2HistoricalClosing404ErrorGetHistoricalClosing, TResult> onV2HistoricalClosing404ErrorGetHistoricalClosing,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetError400(out var error400Value) => onError400(error400Value),
            _ when TryGetError401(out var error401Value) => onError401(error401Value),
            _ when TryGetError403(out var error403Value) => onError403(error403Value),
            _ when TryGetError4032(out var error4032Value) => onError4032(error4032Value),
            _ when TryGetError429(out var error429Value) => onError429(error429Value),
            _ when TryGetError4292(out var error4292Value) => onError4292(error4292Value),
            _ when TryGetError503(out var error503Value) => onError503(error503Value),
            _ when TryGetV2HistoricalClosing404ErrorGetHistoricalClosing(
                out var v2HistoricalClosing404ErrorGetHistoricalClosingValue) => onV2HistoricalClosing404ErrorGetHistoricalClosing(
                v2HistoricalClosing404ErrorGetHistoricalClosingValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetHistoricalClosingError)} holds no value.")
        };

    public void Match(Action<Error400> onError400,
        Action<Error401> onError401,
        Action<Error403> onError403,
        Action<Error4032> onError4032,
        Action<Error429> onError429,
        Action<Error4292> onError4292,
        Action<Error503> onError503,
        Action<V2HistoricalClosing404ErrorGetHistoricalClosing> onV2HistoricalClosing404ErrorGetHistoricalClosing,
        Action<RawError> otherwise)
    {
        if (TryGetError400(out var error400Value)) onError400(error400Value);
        else if (TryGetError401(out var error401Value)) onError401(error401Value);
        else if (TryGetError403(out var error403Value)) onError403(error403Value);
        else if (TryGetError4032(out var error4032Value)) onError4032(error4032Value);
        else if (TryGetError429(out var error429Value)) onError429(error429Value);
        else if (TryGetError4292(out var error4292Value)) onError4292(error4292Value);
        else if (TryGetError503(out var error503Value)) onError503(error503Value);
        else if (TryGetV2HistoricalClosing404ErrorGetHistoricalClosing(
            out var v2HistoricalClosing404ErrorGetHistoricalClosingValue)) onV2HistoricalClosing404ErrorGetHistoricalClosing(
            v2HistoricalClosing404ErrorGetHistoricalClosingValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetHistoricalClosingError)} holds no value.");
    }

    private static Task<GetHistoricalClosingError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<Error429>().As(AsError429),
            401 => response.Json<Error503>().As(AsError503),
            402 => response.Json<Error4292>().As(AsError4292),
            403 => response.Json<Error4032>().As(AsError4032),
            404 => response.Json<V2HistoricalClosing404ErrorGetHistoricalClosing>().As(
                AsV2HistoricalClosing404ErrorGetHistoricalClosing),
            429 => response.Json<Error401>().As(AsError401),
            500 => response.Json<Error400>().As(AsError400),
            503 => response.Json<Error403>().As(AsError403),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetHistoricalClosingError> Response { get; } = new(Create);
}
