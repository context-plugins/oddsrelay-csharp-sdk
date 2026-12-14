using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Oddsrelay.Core.ErrorResponse;
using Oddsrelay.Core.Models;
using Oddsrelay.Models;

namespace Oddsrelay.Errors;

public sealed class GetStatusError : ApiError
{
    private readonly Optional<Error400> _error400Value;

    private readonly Optional<Error404OddsRelayServiceApi> _error404OddsRelayServiceApiValue;

    private readonly Optional<Error429> _error429Value;

    private readonly Optional<Error500> _error500Value;

    private readonly Optional<Error503OddsRelayDiscoveryApi> _error503OddsRelayDiscoveryApiValue;

    private readonly Optional<RawError> _noContentValue;

    private GetStatusError(Optional<Error400> error400Value,
        Optional<Error404OddsRelayServiceApi> error404OddsRelayServiceApiValue,
        Optional<Error429> error429Value,
        Optional<Error500> error500Value,
        Optional<Error503OddsRelayDiscoveryApi> error503OddsRelayDiscoveryApiValue,
        Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _error400Value = error400Value;
        _error404OddsRelayServiceApiValue = error404OddsRelayServiceApiValue;
        _error429Value = error429Value;
        _error500Value = error500Value;
        _error503OddsRelayDiscoveryApiValue = error503OddsRelayDiscoveryApiValue;
        _noContentValue = noContentValue;
    }

    private static GetStatusError AsError400(Error400 value) =>
        new(Optional<Error400>.Some(value), default, default, default, default, default, default);

    private static GetStatusError AsError404OddsRelayServiceApi(Error404OddsRelayServiceApi value) =>
        new(default, Optional<Error404OddsRelayServiceApi>.Some(value), default, default, default, default, default);

    private static GetStatusError AsError429(Error429 value) =>
        new(default, default, Optional<Error429>.Some(value), default, default, default, default);

    private static GetStatusError AsError500(Error500 value) =>
        new(default, default, default, Optional<Error500>.Some(value), default, default, default);

    private static GetStatusError AsError503OddsRelayDiscoveryApi(Error503OddsRelayDiscoveryApi value) =>
        new(default, default, default, default, Optional<Error503OddsRelayDiscoveryApi>.Some(value), default, default);

    private static GetStatusError AsNoContent(RawError value) =>
        new(default, default, default, default, default, Optional<RawError>.Some(value), default);

    private static GetStatusError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetError400([NotNullWhen(true)] out Error400? value) => _error400Value.TryGetValue(out value);

    public bool TryGetError404OddsRelayServiceApi([NotNullWhen(true)] out Error404OddsRelayServiceApi? value) =>
        _error404OddsRelayServiceApiValue.TryGetValue(out value);

    public bool TryGetError429([NotNullWhen(true)] out Error429? value) => _error429Value.TryGetValue(out value);

    public bool TryGetError500([NotNullWhen(true)] out Error500? value) => _error500Value.TryGetValue(out value);

    public bool TryGetError503OddsRelayDiscoveryApi([NotNullWhen(true)] out Error503OddsRelayDiscoveryApi? value) =>
        _error503OddsRelayDiscoveryApiValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Error400, TResult> onError400,
        Func<Error404OddsRelayServiceApi, TResult> onError404OddsRelayServiceApi,
        Func<Error429, TResult> onError429,
        Func<Error500, TResult> onError500,
        Func<Error503OddsRelayDiscoveryApi, TResult> onError503OddsRelayDiscoveryApi,
        Func<RawError, TResult> onNoContent,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetError400(out var error400Value) => onError400(error400Value),
            _ when TryGetError404OddsRelayServiceApi(
                out var error404OddsRelayServiceApiValue) => onError404OddsRelayServiceApi(
                error404OddsRelayServiceApiValue),
            _ when TryGetError429(out var error429Value) => onError429(error429Value),
            _ when TryGetError500(out var error500Value) => onError500(error500Value),
            _ when TryGetError503OddsRelayDiscoveryApi(
                out var error503OddsRelayDiscoveryApiValue) => onError503OddsRelayDiscoveryApi(
                error503OddsRelayDiscoveryApiValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetStatusError)} holds no value.")
        };

    public void Match(Action<Error400> onError400,
        Action<Error404OddsRelayServiceApi> onError404OddsRelayServiceApi,
        Action<Error429> onError429,
        Action<Error500> onError500,
        Action<Error503OddsRelayDiscoveryApi> onError503OddsRelayDiscoveryApi,
        Action<RawError> onNoContent,
        Action<RawError> otherwise)
    {
        if (TryGetError400(out var error400Value)) onError400(error400Value);
        else if (TryGetError404OddsRelayServiceApi(
            out var error404OddsRelayServiceApiValue)) onError404OddsRelayServiceApi(error404OddsRelayServiceApiValue);
        else if (TryGetError429(out var error429Value)) onError429(error429Value);
        else if (TryGetError500(out var error500Value)) onError500(error500Value);
        else if (TryGetError503OddsRelayDiscoveryApi(
            out var error503OddsRelayDiscoveryApiValue)) onError503OddsRelayDiscoveryApi(
            error503OddsRelayDiscoveryApiValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetStatusError)} holds no value.");
    }

    private static Task<GetStatusError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<Error400>().As(AsError400),
            404 => response.Json<Error404OddsRelayServiceApi>().As(AsError404OddsRelayServiceApi),
            429 => response.Json<Error429>().As(AsError429),
            500 => response.Json<Error500>().As(AsError500),
            502 => response.RawBody().As(AsNoContent),
            503 => response.Json<Error503OddsRelayDiscoveryApi>().As(AsError503OddsRelayDiscoveryApi),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetStatusError> Response { get; } = new(Create);
}
