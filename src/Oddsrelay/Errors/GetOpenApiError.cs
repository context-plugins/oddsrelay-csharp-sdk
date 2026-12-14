using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Oddsrelay.Core.ErrorResponse;
using Oddsrelay.Core.Models;
using Oddsrelay.Models;

namespace Oddsrelay.Errors;

public sealed class GetOpenApiError : ApiError
{
    private readonly Optional<Error400> _error400Value;

    private readonly Optional<Error429> _error429Value;

    private readonly Optional<Error500> _error500Value;

    private readonly Optional<RawError> _noContentValue;

    private GetOpenApiError(Optional<Error400> error400Value,
        Optional<Error429> error429Value,
        Optional<Error500> error500Value,
        Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _error400Value = error400Value;
        _error429Value = error429Value;
        _error500Value = error500Value;
        _noContentValue = noContentValue;
    }

    private static GetOpenApiError AsError400(Error400 value) =>
        new(Optional<Error400>.Some(value), default, default, default, default);

    private static GetOpenApiError AsError429(Error429 value) =>
        new(default, Optional<Error429>.Some(value), default, default, default);

    private static GetOpenApiError AsError500(Error500 value) =>
        new(default, default, Optional<Error500>.Some(value), default, default);

    private static GetOpenApiError AsNoContent(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value), default);

    private static GetOpenApiError AsFallback(RawError value) =>
        new(default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetError400([NotNullWhen(true)] out Error400? value) => _error400Value.TryGetValue(out value);

    public bool TryGetError429([NotNullWhen(true)] out Error429? value) => _error429Value.TryGetValue(out value);

    public bool TryGetError500([NotNullWhen(true)] out Error500? value) => _error500Value.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Error400, TResult> onError400,
        Func<Error429, TResult> onError429,
        Func<Error500, TResult> onError500,
        Func<RawError, TResult> onNoContent,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetError400(out var error400Value) => onError400(error400Value),
            _ when TryGetError429(out var error429Value) => onError429(error429Value),
            _ when TryGetError500(out var error500Value) => onError500(error500Value),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetOpenApiError)} holds no value.")
        };

    public void Match(Action<Error400> onError400,
        Action<Error429> onError429,
        Action<Error500> onError500,
        Action<RawError> onNoContent,
        Action<RawError> otherwise)
    {
        if (TryGetError400(out var error400Value)) onError400(error400Value);
        else if (TryGetError429(out var error429Value)) onError429(error429Value);
        else if (TryGetError500(out var error500Value)) onError500(error500Value);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetOpenApiError)} holds no value.");
    }

    private static Task<GetOpenApiError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<Error400>().As(AsError400),
            429 => response.Json<Error429>().As(AsError429),
            500 => response.Json<Error500>().As(AsError500),
            502 => response.RawBody().As(AsNoContent),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetOpenApiError> Response { get; } = new(Create);
}
