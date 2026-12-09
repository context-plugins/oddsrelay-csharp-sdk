using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Oddsrelay.Core.ErrorResponse;
using Oddsrelay.Core.Models;
using Oddsrelay.Models;

namespace Oddsrelay.Errors;

public sealed class ListSportsError : ApiError
{
    private readonly Optional<Error400> _error400Value;

    private readonly Optional<Error401> _error401Value;

    private readonly Optional<Error403> _error403Value;

    private readonly Optional<Error429> _error429Value;

    private readonly Optional<Error4292> _error4292Value;

    private readonly Optional<Error503> _error503Value;

    private readonly Optional<RawError> _noContentValue;

    private readonly Optional<V2Sports404ErrorListSports> _v2Sports404ErrorListSportsValue;

    private ListSportsError(Optional<Error400> error400Value,
        Optional<Error401> error401Value,
        Optional<Error403> error403Value,
        Optional<Error429> error429Value,
        Optional<Error4292> error4292Value,
        Optional<Error503> error503Value,
        Optional<RawError> noContentValue,
        Optional<V2Sports404ErrorListSports> v2Sports404ErrorListSportsValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _error400Value = error400Value;
        _error401Value = error401Value;
        _error403Value = error403Value;
        _error429Value = error429Value;
        _error4292Value = error4292Value;
        _error503Value = error503Value;
        _noContentValue = noContentValue;
        _v2Sports404ErrorListSportsValue = v2Sports404ErrorListSportsValue;
    }

    private static ListSportsError AsError400(Error400 value) =>
        new(Optional<Error400>.Some(value), default, default, default, default, default, default, default, default);

    private static ListSportsError AsError401(Error401 value) =>
        new(default, Optional<Error401>.Some(value), default, default, default, default, default, default, default);

    private static ListSportsError AsError403(Error403 value) =>
        new(default, default, Optional<Error403>.Some(value), default, default, default, default, default, default);

    private static ListSportsError AsError429(Error429 value) =>
        new(default, default, default, Optional<Error429>.Some(value), default, default, default, default, default);

    private static ListSportsError AsError4292(Error4292 value) =>
        new(default, default, default, default, Optional<Error4292>.Some(value), default, default, default, default);

    private static ListSportsError AsError503(Error503 value) =>
        new(default, default, default, default, default, Optional<Error503>.Some(value), default, default, default);

    private static ListSportsError AsNoContent(RawError value) =>
        new(default, default, default, default, default, default, Optional<RawError>.Some(value), default, default);

    private static ListSportsError AsV2Sports404ErrorListSports(V2Sports404ErrorListSports value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<V2Sports404ErrorListSports>.Some(value),
            default);

    private static ListSportsError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetError400([NotNullWhen(true)] out Error400? value) => _error400Value.TryGetValue(out value);

    public bool TryGetError401([NotNullWhen(true)] out Error401? value) => _error401Value.TryGetValue(out value);

    public bool TryGetError403([NotNullWhen(true)] out Error403? value) => _error403Value.TryGetValue(out value);

    public bool TryGetError429([NotNullWhen(true)] out Error429? value) => _error429Value.TryGetValue(out value);

    public bool TryGetError4292([NotNullWhen(true)] out Error4292? value) => _error4292Value.TryGetValue(out value);

    public bool TryGetError503([NotNullWhen(true)] out Error503? value) => _error503Value.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public bool TryGetV2Sports404ErrorListSports([NotNullWhen(true)] out V2Sports404ErrorListSports? value) =>
        _v2Sports404ErrorListSportsValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Error400, TResult> onError400,
        Func<Error401, TResult> onError401,
        Func<Error403, TResult> onError403,
        Func<Error429, TResult> onError429,
        Func<Error4292, TResult> onError4292,
        Func<Error503, TResult> onError503,
        Func<RawError, TResult> onNoContent,
        Func<V2Sports404ErrorListSports, TResult> onV2Sports404ErrorListSports,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetError400(out var error400Value) => onError400(error400Value),
            _ when TryGetError401(out var error401Value) => onError401(error401Value),
            _ when TryGetError403(out var error403Value) => onError403(error403Value),
            _ when TryGetError429(out var error429Value) => onError429(error429Value),
            _ when TryGetError4292(out var error4292Value) => onError4292(error4292Value),
            _ when TryGetError503(out var error503Value) => onError503(error503Value),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetV2Sports404ErrorListSports(
                out var v2Sports404ErrorListSportsValue) => onV2Sports404ErrorListSports(
                v2Sports404ErrorListSportsValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(ListSportsError)} holds no value.")
        };

    public void Match(Action<Error400> onError400,
        Action<Error401> onError401,
        Action<Error403> onError403,
        Action<Error429> onError429,
        Action<Error4292> onError4292,
        Action<Error503> onError503,
        Action<RawError> onNoContent,
        Action<V2Sports404ErrorListSports> onV2Sports404ErrorListSports,
        Action<RawError> otherwise)
    {
        if (TryGetError400(out var error400Value)) onError400(error400Value);
        else if (TryGetError401(out var error401Value)) onError401(error401Value);
        else if (TryGetError403(out var error403Value)) onError403(error403Value);
        else if (TryGetError429(out var error429Value)) onError429(error429Value);
        else if (TryGetError4292(out var error4292Value)) onError4292(error4292Value);
        else if (TryGetError503(out var error503Value)) onError503(error503Value);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetV2Sports404ErrorListSports(
            out var v2Sports404ErrorListSportsValue)) onV2Sports404ErrorListSports(v2Sports404ErrorListSportsValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ListSportsError)} holds no value.");
    }

    private static Task<ListSportsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<Error429>().As(AsError429),
            401 => response.Json<Error503>().As(AsError503),
            403 => response.Json<Error4292>().As(AsError4292),
            404 => response.Json<V2Sports404ErrorListSports>().As(AsV2Sports404ErrorListSports),
            429 => response.Json<Error401>().As(AsError401),
            500 => response.Json<Error400>().As(AsError400),
            502 => response.RawBody().As(AsNoContent),
            503 => response.Json<Error403>().As(AsError403),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ListSportsError> Response { get; } = new(Create);
}
